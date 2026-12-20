/*
 * Copyright (c) 2015-2026 GraphDefined GmbH <achim.friedland@graphdefined.com>
 * This file is part of WWCP OCPI <https://github.com/OpenChargingCloud/WWCP_OCPI>
 *
 * Licensed under the Affero GPL license, Version 3.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.gnu.org/licenses/agpl.html
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

#region Usings

using System.Net.Sockets;
using System.Text;

using Newtonsoft.Json.Linq;

using NUnit.Framework;

using org.GraphDefined.Vanaheimr.Aegir;
using org.GraphDefined.Vanaheimr.Illias;
using org.GraphDefined.Vanaheimr.Hermod;
using org.GraphDefined.Vanaheimr.Hermod.HTTP;

using cloud.charging.open.protocols.OCPI;
using org.GraphDefined.Vanaheimr.MetrologicalCBOR;

#endregion

namespace cloud.charging.open.protocols.OCPIv2_2_1.UnitTests.HUBTests
{

    /// <summary>
    /// A hub with two CPOs and two EMSPs: each of them is given, and may
    /// change or delete, only what is its own - an EMSP the sessions and
    /// charge detail records of its own tokens, a CPO what it filed under
    /// its own party, an EMSP the tokens of its own party.
    /// </summary>
    [TestFixture]
    public class HubPartyAccessTests
    {

        #region Data

        private static readonly Party_Idv3   hubId        = Party_Idv3.From(CountryCode.Parse("DE"), Party_Id.Parse("GDH"));
        private static readonly Party_Idv3   cpo1Id       = Party_Idv3.From(CountryCode.Parse("DE"), Party_Id.Parse("CP1"));
        private static readonly Party_Idv3   cpo2Id       = Party_Idv3.From(CountryCode.Parse("DE"), Party_Id.Parse("CP2"));
        private static readonly Party_Idv3   emsp1Id      = Party_Idv3.From(CountryCode.Parse("DE"), Party_Id.Parse("EM1"));
        private static readonly Party_Idv3   emsp2Id      = Party_Idv3.From(CountryCode.Parse("DE"), Party_Id.Parse("EM2"));

        private static readonly AccessToken  cpo1Token    = AccessToken.Parse("the-token-of-cpo-1");
        private static readonly AccessToken  cpo2Token    = AccessToken.Parse("the-token-of-cpo-2");
        private static readonly AccessToken  emsp1Token   = AccessToken.Parse("the-token-of-emsp-1");
        private static readonly AccessToken  emsp2Token   = AccessToken.Parse("the-token-of-emsp-2");

        private String       directory  = default!;
        private CommonAPI    api        = default!;
        private HUB_HTTPAPI  hubAPI     = default!;
        private HTTPServer?  server;
        private IPPort       port;
        private String       hubURL     = default!;

        #endregion

        #region SetUp / TearDown

        [SetUp]
        public async Task SetUp()
        {

            directory  = Path.Combine(Path.GetTempPath(), $"WWCP_OCPI_Tests-{Guid.NewGuid():N}");

            Directory.CreateDirectory(directory);

            for (var attempt = 1; ; attempt++)
            {

                port    = FreePort();
                server  = new HTTPServer(IPAddress: IPv4Address.Localhost, TCPPort: port);
                api     = ACommonAPI(server, port);

                try
                {
                    await server.Start();
                    break;
                }
                catch (SocketException) when (attempt < 5)
                { }

            }

            hubAPI  = new HUB_HTTPAPI(api,
                                      DisableLogging:  true,
                                      LoggingPath:     directory);

            hubURL  = $"http://127.0.0.1:{port}{hubAPI.URLPathPrefix}".TrimEnd('/');

            await AddRemoteParty(cpo1Id,  Role.CPO,  cpo1Token);
            await AddRemoteParty(cpo2Id,  Role.CPO,  cpo2Token);
            await AddRemoteParty(emsp1Id, Role.EMSP, emsp1Token);
            await AddRemoteParty(emsp2Id, Role.EMSP, emsp2Token);

            // One of each kind under the hub's own party, too: what a path
            // naming the hub reached.
            foreach (var cdr in new[] {
                                    ACDR("CDR0", hubId,  emsp1Id),
                                    ACDR("CDR1", cpo1Id, emsp1Id),
                                    ACDR("CDR2", cpo1Id, emsp2Id),
                                    ACDR("CDR3", cpo2Id, emsp1Id)
                                })
            {
                var added = await api.AddCDR(cdr);
                Assert.That(added.IsSuccess, Is.True, $"The hub did not keep {cdr.Id}: {added.ErrorResponse}");
            }

            foreach (var session in new[] {
                                        ASession("S0", hubId,  emsp1Id),
                                        ASession("S1", cpo1Id, emsp1Id),
                                        ASession("S2", cpo2Id, emsp2Id)
                                    })
            {
                var added = await api.AddOrUpdateSession(session);
                Assert.That(added.IsSuccess, Is.True, $"The hub did not keep {session.Id}: {added.ErrorResponse}");
            }

            // The single ones of a CPO are looked up among the hub's remote
            // CPOs, where they are filed apart from the lists - a charge
            // detail record under the party of its token.
            foreach (var cpoId in new[] { cpo1Id, cpo2Id })
            {
                var addedCPO = await hubAPI.AddRemoteCPO(new PartyData(cpoId, Role.CPO, new BusinessDetails($"CPO {cpoId}")));
                Assert.That(addedCPO.IsSuccess, Is.True, $"The hub did not keep the CPO {cpoId}: {addedCPO.ErrorResponse}");
            }

            var remoteCDR      = await hubAPI.AddRemoteCDR    (ACDR    ("CDR4", cpo1Id, cpo1Id));
            var remoteSession  = await hubAPI.AddRemoteSession(ASession("S1",   cpo1Id, emsp1Id));

            Assert.Multiple(() => {
                Assert.That(remoteCDR.    IsSuccess, Is.True, $"The hub did not keep CDR4 of CPO #1: {remoteCDR.    ErrorResponse}");
                Assert.That(remoteSession.IsSuccess, Is.True, $"The hub did not keep S1 of CPO #1: {remoteSession.ErrorResponse}");
            });

        }

        [TearDown]
        public async Task TearDown()
        {

            await api.BaseAPI.DisposeAsync();

            if (server is not null)
                await server.DisposeAsync();

            try
            {
                Directory.Delete(directory, true);
            }
            catch (IOException)
            { }
            catch (UnauthorizedAccessException)
            { }

        }

        #endregion


        #region EachEMSPGetsTheCDRsOfItsOwnTokens()

        [Test]
        public async Task EachEMSPGetsTheCDRsOfItsOwnTokens()
        {

            var ofEMSP1 = await Send(HttpMethod.Get, $"{hubURL}/cdrs", emsp1Token);
            var ofEMSP2 = await Send(HttpMethod.Get, $"{hubURL}/cdrs", emsp2Token);

            Assert.Multiple(() => {
                Assert.That(ofEMSP1.StatusCode, Is.EqualTo(1000), ofEMSP1.Text);
                Assert.That(ofEMSP2.StatusCode, Is.EqualTo(1000), ofEMSP2.Text);
                Assert.That(ofEMSP1.Ids, Is.EquivalentTo(new[] { "CDR0", "CDR1", "CDR3" }), "EMSP #1 is not given the CDRs of its own tokens alone.");
                Assert.That(ofEMSP2.Ids, Is.EquivalentTo(new[] { "CDR2" }),                 "EMSP #2 is not given the CDRs of its own tokens alone.");
            });

        }

        #endregion

        #region AnEMSPGetsNoCDROfAnotherEMSPsToken()

        [Test]
        public async Task AnEMSPGetsNoCDROfAnotherEMSPsToken()
        {

            var own    = await Send(HttpMethod.Get, $"{hubURL}/cdrs/CDR1", emsp1Token);
            var other  = await Send(HttpMethod.Get, $"{hubURL}/cdrs/CDR2", emsp1Token);
            var hubs   = await Send(HttpMethod.Get, $"{hubURL}/cdrs/CDR0", emsp2Token);

            Assert.Multiple(() => {
                Assert.That(own.StatusCode, Is.EqualTo(1000),                       own.Text);
                Assert.That(own.Ids,        Is.EquivalentTo(new[] { "CDR1" }),      "EMSP #1 is not given the CDR of its own token.");
                Assert.That(IsRefused(other), Is.True,                              $"EMSP #1 is given the CDR of EMSP #2's token: {other.Text}");
                Assert.That(IsRefused(hubs),  Is.True,                              $"EMSP #2 is given the CDR of EMSP #1's token: {hubs.Text}");
            });

        }

        #endregion

        #region EachEMSPGetsTheSessionsOfItsOwnTokens()

        [Test]
        public async Task EachEMSPGetsTheSessionsOfItsOwnTokens()
        {

            var ofEMSP1  = await Send(HttpMethod.Get, $"{hubURL}/sessions",    emsp1Token);
            var ofEMSP2  = await Send(HttpMethod.Get, $"{hubURL}/sessions",    emsp2Token);
            var other    = await Send(HttpMethod.Get, $"{hubURL}/sessions/S2", emsp1Token);
            var hubs     = await Send(HttpMethod.Get, $"{hubURL}/sessions/S0", emsp2Token);

            Assert.Multiple(() => {
                Assert.That(ofEMSP1.StatusCode, Is.EqualTo(1000), ofEMSP1.Text);
                Assert.That(ofEMSP2.StatusCode, Is.EqualTo(1000), ofEMSP2.Text);
                Assert.That(ofEMSP1.Ids, Is.EquivalentTo(new[] { "S0", "S1" }), "EMSP #1 is not given the sessions of its own tokens alone.");
                Assert.That(ofEMSP2.Ids, Is.EquivalentTo(new[] { "S2" }),       "EMSP #2 is not given the sessions of its own tokens alone.");
                Assert.That(IsRefused(other), Is.True, $"EMSP #1 is given the session of EMSP #2's token: {other.Text}");
                Assert.That(IsRefused(hubs),  Is.True, $"EMSP #2 is given the session of EMSP #1's token: {hubs.Text}");
            });

        }

        #endregion


        #region ACPOGetsTheCDRsOfItsOwnPartyAlone()

        [Test]
        public async Task ACPOGetsTheCDRsOfItsOwnPartyAlone()
        {

            var own        = await Send(HttpMethod.Get, $"{hubURL}/receiver/cdrs/DE/CP1", cpo1Token);
            var withoutAny = await Send(HttpMethod.Get, $"{hubURL}/receiver/cdrs",        cpo1Token);
            var other      = await Send(HttpMethod.Get, $"{hubURL}/receiver/cdrs/DE/CP1", cpo2Token);
            var hubs       = await Send(HttpMethod.Get, $"{hubURL}/receiver/cdrs/DE/GDH", cpo2Token);

            Assert.Multiple(() => {
                Assert.That(own.StatusCode,        Is.EqualTo(1000),                          own.Text);
                Assert.That(own.Ids,               Is.EquivalentTo(new[] { "CDR1", "CDR2" }), "CPO #1 is not given the CDRs of its own party alone.");
                Assert.That(withoutAny.StatusCode, Is.EqualTo(1000),                          withoutAny.Text);
                Assert.That(withoutAny.Ids,        Is.EquivalentTo(new[] { "CDR1", "CDR2" }), "CPO #1 is not given the CDRs of its own party alone.");
                Assert.That(IsRefused(other),      Is.True,                                   $"CPO #2 is given the CDRs of CPO #1: {other.Text}");
                Assert.That(IsRefused(hubs),       Is.True,                                   $"CPO #2 is given CDRs of the hub's party: {hubs.Text}");
            });

        }

        #endregion

        #region ACPODeletesNoCDROfAnotherParty()

        [Test]
        public async Task ACPODeletesNoCDROfAnotherParty()
        {

            var other  = await Send(HttpMethod.Delete, $"{hubURL}/receiver/cdrs/DE/CP1",      cpo2Token);
            var hubs   = await Send(HttpMethod.Delete, $"{hubURL}/receiver/cdrs/DE/GDH",      cpo2Token);
            var one    = await Send(HttpMethod.Delete, $"{hubURL}/receiver/cdrs/DE/CP1/CDR4", cpo2Token);

            Assert.Multiple(() => {
                Assert.That(IsRefused(other), Is.True, $"CPO #2 deleted the CDRs of CPO #1: {other.Text}");
                Assert.That(IsRefused(hubs),  Is.True, $"CPO #2 deleted the CDRs of the hub's party: {hubs.Text}");
                Assert.That(IsRefused(one),   Is.True, $"CPO #2 deleted a CDR of CPO #1: {one.Text}");
                Assert.That(hubAPI.TryGetRemoteCDR(cpo1Id, CDR_Id.Parse("CDR4"), out _), Is.True, "A single CDR of CPO #1 is gone.");
                Assert.That(api.GetCDRs().Select(cdr => cdr.Id.ToString()),
                            Is.EquivalentTo(new[] { "CDR0", "CDR1", "CDR2", "CDR3" }),
                            "A CDR of another party is gone.");
            });

            var own    = await Send(HttpMethod.Delete, $"{hubURL}/receiver/cdrs/DE/CP2", cpo2Token);

            Assert.Multiple(() => {
                Assert.That(own.StatusCode, Is.EqualTo(1000), own.Text);
                Assert.That(api.GetCDRs().Select(cdr => cdr.Id.ToString()),
                            Is.EquivalentTo(new[] { "CDR0", "CDR1", "CDR2" }),
                            "CPO #2 could not delete the CDRs of its own party, or deleted others.");
            });

        }

        #endregion

        #region ACPOReadsNoSingleCDROfAnotherParty()

        [Test]
        public async Task ACPOReadsNoSingleCDROfAnotherParty()
        {

            var own    = await Send(HttpMethod.Get, $"{hubURL}/receiver/cdrs/DE/CP1/CDR4", cpo1Token);
            var other  = await Send(HttpMethod.Get, $"{hubURL}/receiver/cdrs/DE/CP1/CDR4", cpo2Token);

            Assert.Multiple(() => {
                Assert.That(own.StatusCode,   Is.EqualTo(1000),                  own.Text);
                Assert.That(own.Ids,          Is.EquivalentTo(new[] { "CDR4" }), "CPO #1 is not given its own CDR.");
                Assert.That(IsRefused(other), Is.True,                           $"CPO #2 is given a CDR of CPO #1: {other.Text}");
            });

        }

        #endregion

        #region ACPOPostsNoCDRForAnotherParty()

        [Test]
        public async Task ACPOPostsNoCDRForAnotherParty()
        {

            var forged = await Send(HttpMethod.Post,
                                    $"{hubURL}/receiver/cdrs",
                                    cpo2Token,
                                    ACDR("CDR9", cpo1Id, emsp2Id).ToJSON());

            Assert.Multiple(() => {
                Assert.That(IsRefused(forged), Is.True, $"CPO #2 filed a CDR under the party of CPO #1: {forged.Text}");
                Assert.That(api.GetCDRs().Select(cdr => cdr.Id.ToString()), Does.Not.Contain("CDR9"), "The CDR filed for another party is kept.");
            });

        }

        #endregion


        #region ACPOGetsAndDeletesNoSessionOfAnotherParty()

        [Test]
        public async Task ACPOGetsAndDeletesNoSessionOfAnotherParty()
        {

            var own      = await Send(HttpMethod.Get,    $"{hubURL}/receiver/sessions/DE/CP1",    cpo1Token);
            var hubs     = await Send(HttpMethod.Get,    $"{hubURL}/receiver/sessions/DE/GDH",    cpo1Token);
            var one      = await Send(HttpMethod.Get,    $"{hubURL}/receiver/sessions/DE/CP1/S1", cpo2Token);
            var deleted  = await Send(HttpMethod.Delete, $"{hubURL}/receiver/sessions/DE/GDH",    cpo1Token);
            var deleted1 = await Send(HttpMethod.Delete, $"{hubURL}/receiver/sessions/DE/CP1/S1", cpo2Token);

            Assert.Multiple(() => {
                Assert.That(own.StatusCode,      Is.EqualTo(1000),                 own.Text);
                Assert.That(own.Ids,             Is.EquivalentTo(new[] { "S1" }),  "CPO #1 is not given the sessions of its own party alone.");
                Assert.That(IsRefused(hubs),     Is.True,                          $"CPO #1 is given sessions of the hub's party: {hubs.Text}");
                Assert.That(IsRefused(one),      Is.True,                          $"CPO #2 is given a session of CPO #1: {one.Text}");
                Assert.That(IsRefused(deleted),  Is.True,                          $"CPO #1 deleted the sessions of the hub's party: {deleted.Text}");
                Assert.That(IsRefused(deleted1), Is.True,                          $"CPO #2 deleted a session of CPO #1: {deleted1.Text}");
                Assert.That(api.GetSessions().Select(session => session.Id.ToString()),
                            Is.EquivalentTo(new[] { "S0", "S1", "S2" }),
                            "A session of another party is gone.");
            });

        }

        #endregion

        #region AnEMSPGetsAndDeletesNoTokensOfAnotherParty()

        [Test]
        public async Task AnEMSPGetsAndDeletesNoTokensOfAnotherParty()
        {

            var hubs     = await Send(HttpMethod.Get,    $"{hubURL}/receiver/tokens/DE/GDH", emsp1Token);
            var other    = await Send(HttpMethod.Get,    $"{hubURL}/receiver/tokens/DE/EM2", emsp1Token);
            var deleted  = await Send(HttpMethod.Delete, $"{hubURL}/receiver/tokens/DE/GDH", emsp1Token);
            var own      = await Send(HttpMethod.Get,    $"{hubURL}/receiver/tokens/DE/EM1", emsp1Token);

            Assert.Multiple(() => {
                Assert.That(IsRefused(hubs),    Is.True,          $"EMSP #1 is given the tokens of the hub's party: {hubs.Text}");
                Assert.That(IsRefused(other),   Is.True,          $"EMSP #1 is given the tokens of EMSP #2: {other.Text}");
                Assert.That(IsRefused(deleted), Is.True,          $"EMSP #1 deleted the tokens of the hub's party: {deleted.Text}");
                Assert.That(own.StatusCode,     Is.EqualTo(1000), $"EMSP #1 is not given the tokens of its own party: {own.Text}");
            });

        }

        #endregion

        #region ACPOChangesNoLocationOrTariffOfAnotherParty()

        [Test]
        public async Task ACPOChangesNoLocationOrTariffOfAnotherParty()
        {

            var locations  = await Send(HttpMethod.Get,    $"{hubURL}/receiver/locations/DE/GDH",      cpo1Token);
            var location   = await Send(HttpMethod.Delete, $"{hubURL}/receiver/locations/DE/CP2/LOC1", cpo1Token);
            var tariffs    = await Send(HttpMethod.Delete, $"{hubURL}/receiver/tariffs/DE/GDH",        cpo1Token);
            var tariff     = await Send(HttpMethod.Get,    $"{hubURL}/receiver/tariffs/DE/CP2/T1",     cpo1Token);

            Assert.Multiple(() => {
                Assert.That(Status(locations), Is.EqualTo(403), $"CPO #1 is not refused the locations of the hub's party: {locations.Text}");
                Assert.That(Status(location),  Is.EqualTo(403), $"CPO #1 is not refused a location of CPO #2: {location.Text}");
                Assert.That(Status(tariffs),   Is.EqualTo(403), $"CPO #1 is not refused the tariffs of the hub's party: {tariffs.Text}");
                Assert.That(Status(tariff),    Is.EqualTo(403), $"CPO #1 is not refused a tariff of CPO #2: {tariff.Text}");
            });

        }

        #endregion


        #region ACommandResultIsTakenFromTheCPOItWentToAlone()

        /// <summary>
        /// The hub sent CPO #1 a command: its result is taken from CPO #1
        /// alone - not without an access token, not from CPO #2 or an EMSP,
        /// and not at the URL for the result of a command of another kind.
        /// </summary>
        [Test]
        public async Task ACommandResultIsTakenFromTheCPOItWentToAlone()
        {

            var commandId  = Command_Id.NewRandom();
            var command    = new StopSessionCommand(Session_Id.Parse("S1"),
                                                    URL.Parse($"{hubURL}/commands/STOP_SESSION/{commandId}"),
                                                    commandId);

            api.CommandValueStore[commandId] = CommandValues.FromCommand(command, RemoteParty_Id.Parse("DE-CP1_CPO"));

            var result     = new JObject(new JProperty("result", "ACCEPTED"));

            var none       = await Send(HttpMethod.Post, $"{hubURL}/commands/STOP_SESSION/{commandId}",  null,        result);
            var cpo2       = await Send(HttpMethod.Post, $"{hubURL}/commands/STOP_SESSION/{commandId}",  cpo2Token,   result);
            var emsp1      = await Send(HttpMethod.Post, $"{hubURL}/commands/STOP_SESSION/{commandId}",  emsp1Token,  result);
            var otherKind  = await Send(HttpMethod.Post, $"{hubURL}/commands/START_SESSION/{commandId}", cpo1Token,   result);

            Assert.Multiple(() => {
                Assert.That(IsRefused(none),                          Is.True, $"The hub took a result without an access token: {none.Text}");
                Assert.That(IsRefused(cpo2),                          Is.True, $"The hub took the result of CPO #1's command from CPO #2: {cpo2.Text}");
                Assert.That(IsRefused(emsp1),                         Is.True, $"The hub took the result of CPO #1's command from EMSP #1: {emsp1.Text}");
                Assert.That(IsRefused(otherKind),                     Is.True, $"The hub took the result of a STOP_SESSION as one of a START_SESSION: {otherKind.Text}");
                Assert.That(api.CommandValueStore[commandId].Result,  Is.Null, "The hub took a result not from CPO #1.");
            });

            var own        = await Send(HttpMethod.Post, $"{hubURL}/commands/STOP_SESSION/{commandId}",  cpo1Token,   result);

            Assert.Multiple(() => {
                Assert.That(own.StatusCode,                                   Is.EqualTo(1000),                      own.Text);
                Assert.That(api.CommandValueStore[commandId].Result?.Result,  Is.EqualTo(CommandResultTypes.ACCEPTED), "The hub did not keep the result of CPO #1.");
            });

        }

        #endregion


        #region OnlyAnEMSPSendsCommands()

        /// <summary>
        /// A CPO sends the hub no commands: an EMSP does.
        /// </summary>
        [Test]
        public async Task OnlyAnEMSPSendsCommands()
        {

            var unlock  = new UnlockConnectorCommand(Location_Id. Parse("LOC0001"),
                                                     EVSE_UId.    Parse("DE*CP1*E*LOC0001*1"),
                                                     Connector_Id.Parse("1"),
                                                     URL.Parse("http://127.0.0.1/emsp/commands/UNLOCK_CONNECTOR/1")).ToJSON();

            var cpo1    = await Send(HttpMethod.Post, $"{hubURL}/commands/UNLOCK_CONNECTOR", cpo1Token,  unlock);
            var emsp1   = await Send(HttpMethod.Post, $"{hubURL}/commands/UNLOCK_CONNECTOR", emsp1Token, unlock);

            Assert.Multiple(() => {
                Assert.That(Status(cpo1),      Is.EqualTo(403),             $"The hub took a command from CPO #1: {cpo1.Text}");
                Assert.That(emsp1.StatusCode,  Is.EqualTo(1000),            emsp1.Text);
                Assert.That(ResultOf(emsp1),   Is.EqualTo("NOT_SUPPORTED"), emsp1.Text);
            });

        }

        #endregion

        #region AnEMSPSendsCommandsWithItsOwnTokensAlone()

        /// <summary>
        /// An EMSP starts sessions and reserves with the tokens of its own
        /// party alone, not with those of another EMSP.
        /// </summary>
        [Test]
        public async Task AnEMSPSendsCommandsWithItsOwnTokensAlone()
        {

            var responseURL   = URL.Parse("http://127.0.0.1/emsp/commands/1");

            var startOther    = await Send(HttpMethod.Post, $"{hubURL}/commands/START_SESSION", emsp1Token,
                                           new StartSessionCommand(ACommandToken(emsp2Id), Location_Id.Parse("LOC0001"), responseURL).ToJSON());
            var startOwn      = await Send(HttpMethod.Post, $"{hubURL}/commands/START_SESSION", emsp1Token,
                                           new StartSessionCommand(ACommandToken(emsp1Id), Location_Id.Parse("LOC0001"), responseURL).ToJSON());

            var reserveOther  = await Send(HttpMethod.Post, $"{hubURL}/commands/RESERVE_NOW",   emsp1Token,
                                           AReservation(ACommandToken(emsp2Id), responseURL));
            var reserveOwn    = await Send(HttpMethod.Post, $"{hubURL}/commands/RESERVE_NOW",   emsp1Token,
                                           AReservation(ACommandToken(emsp1Id), responseURL));

            Assert.Multiple(() => {
                Assert.That(Status(startOther),     Is.EqualTo(403),             $"EMSP #1 started a session with a token of EMSP #2: {startOther.Text}");
                Assert.That(Status(reserveOther),   Is.EqualTo(403),             $"EMSP #1 reserved with a token of EMSP #2: {reserveOther.Text}");
                Assert.That(startOwn.  StatusCode,  Is.EqualTo(1000),            startOwn.  Text);
                Assert.That(reserveOwn.StatusCode,  Is.EqualTo(1000),            reserveOwn.Text);
                Assert.That(ResultOf(startOwn),     Is.EqualTo("NOT_SUPPORTED"), startOwn.  Text);
                Assert.That(ResultOf(reserveOwn),   Is.EqualTo("NOT_SUPPORTED"), reserveOwn.Text);
            });

        }

        #endregion

        #region AnEMSPStopsTheSessionsOfItsOwnTokensAlone()

        /// <summary>
        /// An EMSP stops the sessions of its own tokens alone: one of another
        /// EMSP's token is answered as one the hub does not know.
        /// </summary>
        [Test]
        public async Task AnEMSPStopsTheSessionsOfItsOwnTokensAlone()
        {

            var responseURL  = URL.Parse("http://127.0.0.1/emsp/commands/STOP_SESSION/1");

            var other        = await Send(HttpMethod.Post, $"{hubURL}/commands/STOP_SESSION", emsp1Token,
                                          new StopSessionCommand(Session_Id.Parse("S2"), responseURL).ToJSON());
            var unknown      = await Send(HttpMethod.Post, $"{hubURL}/commands/STOP_SESSION", emsp1Token,
                                          new StopSessionCommand(Session_Id.Parse("S9"), responseURL).ToJSON());
            var own          = await Send(HttpMethod.Post, $"{hubURL}/commands/STOP_SESSION", emsp1Token,
                                          new StopSessionCommand(Session_Id.Parse("S1"), responseURL).ToJSON());
            var ofEMSP2      = await Send(HttpMethod.Post, $"{hubURL}/commands/STOP_SESSION", emsp2Token,
                                          new StopSessionCommand(Session_Id.Parse("S2"), responseURL).ToJSON());

            Assert.Multiple(() => {
                Assert.That(ResultOf(other),    Is.EqualTo("UNKNOWN_SESSION"), $"EMSP #1 stopped a session of EMSP #2: {other.Text}");
                Assert.That(ResultOf(unknown),  Is.EqualTo("UNKNOWN_SESSION"), unknown.Text);
                Assert.That(ResultOf(own),      Is.EqualTo("NOT_SUPPORTED"),   own.    Text);
                Assert.That(ResultOf(ofEMSP2),  Is.EqualTo("NOT_SUPPORTED"),   ofEMSP2.Text);
            });

        }

        #endregion


        #region (private) AddRemoteParty(PartyId, Role, Token)

        private async Task AddRemoteParty(Party_Idv3   PartyId,
                                          Role         Role,
                                          AccessToken  Token)
        {

            var added = await api.AddRemoteParty(RemoteParty_Id.Parse($"{PartyId.CountryCode}-{PartyId.PartyId}_{Role}"),
                                                 [
                                                     new CredentialsRole(
                                                         PartyId.CountryCode,
                                                         PartyId.PartyId,
                                                         Role,
                                                         new BusinessDetails($"{Role} {PartyId}")
                                                     )
                                                 ],
                                                 Token,
                                                 LocalAccessTokenBase64Encoding: false);

            Assert.That(added.IsSuccess, Is.True, $"{PartyId} could not be added: {added.ErrorResponse}");

        }

        #endregion

        #region (private) ACDR(Id, PartyId, EMSPId) / ASession(Id, PartyId, EMSPId)

        /// <summary>
        /// A charge detail record filed under the given party, of a token of
        /// the given EMSP.
        /// </summary>
        private static CDR ACDR(String Id, Party_Idv3 PartyId, Party_Idv3 EMSPId)

            => new (
                   PartyId.CountryCode,
                   PartyId.PartyId,
                   CDR_Id.Parse(Id),
                   new DateTimeOffset(2026, 10, 1,  8, 0, 0, TimeSpan.Zero),
                   new DateTimeOffset(2026, 10, 1,  9, 0, 0, TimeSpan.Zero),
                   AToken(Id, EMSPId),
                   AuthMethod.WHITELIST,
                   new CDRLocation(
                       Location_Id.     Parse("LOC0001"),
                       "Biberweg 18",
                       "Jena",
                       Country.Germany,
                       GeoCoordinate.   Parse(50.9, 11.6),
                       EVSE_UId.        Parse($"DE*{PartyId.PartyId}*E*LOC0001*1"),
                       EVSE_Id.         Parse($"DE*{PartyId.PartyId}*E*LOC0001*1"),
                       Connector_Id.    Parse("1"),
                       ConnectorType.   IEC_62196_T2,
                       ConnectorFormats.SOCKET,
                       PowerTypes.      AC_3_PHASE
                   ),
                   Currency.EUR,
                   [
                       ChargingPeriod.Create(
                           new DateTimeOffset(2026, 10, 1,  8, 0, 0, TimeSpan.Zero),
                           [ CDRDimension.Create(CDRDimensionType.ENERGY, 10M) ]
                       )
                   ],
                   new Price(5.00m, 5.95m),
                   WattHour.FromKWh(10M),
                   TimeSpan.FromHours(1),
                   LastUpdated: new DateTimeOffset(2026, 10, 1, 9, 0, 0, TimeSpan.Zero)
               );

        /// <summary>
        /// A session filed under the given party, of a token of the given EMSP.
        /// </summary>
        private static Session ASession(String Id, Party_Idv3 PartyId, Party_Idv3 EMSPId)

            => new (
                   PartyId.CountryCode,
                   PartyId.PartyId,
                   Session_Id.Parse(Id),
                   new DateTimeOffset(2026, 10, 1,  8, 0, 0, TimeSpan.Zero),
                   WattHour.FromKWh(1M),
                   AToken(Id, EMSPId),
                   AuthMethod.WHITELIST,
                   Location_Id. Parse("LOC0001"),
                   EVSE_UId.    Parse($"DE*{PartyId.PartyId}*E*LOC0001*1"),
                   Connector_Id.Parse("1"),
                   Currency.EUR,
                   SessionStatusType.ACTIVE,
                   LastUpdated: new DateTimeOffset(2026, 10, 1, 9, 0, 0, TimeSpan.Zero)
               );

        private static CDRToken AToken(String Id, Party_Idv3 EMSPId)

            => new (
                   EMSPId.CountryCode,
                   EMSPId.PartyId,
                   Token_Id.   Parse($"{Id}TOKEN"),
                   TokenType.  RFID,
                   Contract_Id.Parse($"{EMSPId.CountryCode}-{EMSPId.PartyId}-C12345678-X")
               );

        #endregion

        #region (private) ACommandToken(EMSPId) / AReservation(Token, ResponseURL) / ResultOf(Answer)

        /// <summary>
        /// A token of the given EMSP, as a command carries it.
        /// </summary>
        private static Token ACommandToken(Party_Idv3 EMSPId)

            => new (
                   EMSPId.CountryCode,
                   EMSPId.PartyId,
                   Token_Id.   Parse("CMDTOKEN"),
                   TokenType.  APP_USER,
                   Contract_Id.Parse($"{EMSPId.CountryCode}-{EMSPId.PartyId}-C12345678-X"),
                   $"EMSP {EMSPId}",
                   true,
                   WhitelistType.ALWAYS
               );

        private static JObject AReservation(Token Token, URL ResponseURL)

            => new ReserveNowCommand(
                   Token,
                   new DateTimeOffset(2030, 1, 1, 8, 0, 0, TimeSpan.Zero),
                   Reservation_Id.Parse("R1"),
                   Location_Id.   Parse("LOC0001"),
                   ResponseURL
               ).ToJSON();

        /// <summary>
        /// The result of the command response a request was answered.
        /// </summary>
        private static String? ResultOf(Answer Answer)

            => Answer.Text.StartsWith('{')
                   ? JObject.Parse(Answer.Text)["data"]?["result"]?.Value<String>()
                   : null;

        #endregion

        #region (private) IsRefused(Answer) / Status(Answer)

        /// <summary>
        /// Whether a request was refused: no success, and nothing given.
        /// </summary>
        private static Boolean IsRefused(Answer Answer)

            => Answer.StatusCode != 1000 &&
               Answer.Ids.Count  == 0;

        private static Int32 Status(Answer Answer)
            => Answer.Status;

        #endregion

        #region (private) Send(Method, URL, Token, Body = null)

        /// <summary>
        /// A request with the given access token, or none - and what it was answered.
        /// </summary>
        private static async Task<Answer> Send(HttpMethod   Method,
                                               String       URL,
                                               AccessToken? Token,
                                               JObject?     Body   = null)
        {

            using var http     = new HttpClient();
            using var request  = new HttpRequestMessage(Method, URL);

            if (Token is not null)
                request.Headers.TryAddWithoutValidation("Authorization", $"Token {Token}");

            if (Body is not null)
                request.Content = new StringContent(Body.ToString(), Encoding.UTF8, "application/json");

            using var response = await http.SendAsync(request);

            var text = await response.Content.ReadAsStringAsync();
            var json = text.StartsWith('{') ? JObject.Parse(text) : null;

            var data = json?["data"];
            var ids  = data is JArray array
                           ? array.Select(item => item.Value<String>("id") ?? item.Value<String>("uid") ?? "").ToList()
                           : data is JObject single
                                 ? [ single.Value<String>("id") ?? single.Value<String>("uid") ?? "" ]
                                 : new List<String>();

            return new Answer(
                       (Int32) response.StatusCode,
                       json?.Value<Int32?>("status_code") ?? 0,
                       ids,
                       text
                   );

        }

        #endregion

        #region (private) FreePort() / ACommonAPI(Server, Port)

        private static IPPort FreePort()
        {

            var listener = new TcpListener(System.Net.IPAddress.Loopback, 0);

            listener.Start();

            var port = IPPort.Parse(((System.Net.IPEndPoint) listener.LocalEndpoint).Port);

            listener.Stop();

            return port;

        }

        private CommonAPI ACommonAPI(HTTPServer  Server,
                                     IPPort      Port)

            => new (

                   OurPartyData:        [
                                            new PartyData(
                                                hubId,
                                                Role.HUB,
                                                new BusinessDetails("GraphDefined Hub")
                                            )
                                        ],
                   DefaultPartyId:      hubId,

                   BaseAPI:             new CommonHTTPAPI(
                                          HTTPAPI:          new HTTPExtAPI(
                                                                HTTPServer: Server
                                                            ),
                                          OurBaseURL:       URL.Parse($"http://127.0.0.1:{Port}/ocpi"),
                                          OurVersionsURL:   URL.Parse($"http://127.0.0.1:{Port}/ocpi/versions"),
                                          RootPath:         HTTPPath.Parse("/ocpi"),
                                          DisableLogging:   true,
                                          LoggingPath:      directory
                                      ),

                   URLPathPrefix:       HTTPPath.Parse("/ocpi/v2.2.1"),
                   DatabaseFilePath:    directory,
                   DisableLogging:      true,
                   LoggingPath:         directory

               );

        #endregion

        #region (private) Answer

        /// <summary>
        /// What a request was answered: the HTTP status, the OCPI status code,
        /// the identifications of the objects given, and the body.
        /// </summary>
        private sealed record Answer(Int32         Status,
                                     Int32         StatusCode,
                                     List<String>  Ids,
                                     String        Text);

        #endregion

    }

}
