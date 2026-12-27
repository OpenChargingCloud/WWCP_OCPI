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

using NUnit.Framework;

using org.GraphDefined.Vanaheimr.Illias;
using org.GraphDefined.Vanaheimr.Hermod;
using org.GraphDefined.Vanaheimr.Hermod.HTTP;

using cloud.charging.open.protocols.OCPI;

#endregion

namespace cloud.charging.open.protocols.OCPIv2_3_0.UnitTests.CommonTests
{

    /// <summary>
    /// A roaming partner that was removed is called over HTTP no more, and one
    /// that handed out another token or URL is called with the new one.
    /// </summary>
    /// <remarks>
    /// The clients are kept, one per partner. A kept client was returned
    /// whatever had become of its partner: a removed EMSP was still sent charge
    /// detail records, with a token that was none any more. Nothing here
    /// listens, and nothing is called: what counts is which client there is, and
    /// what it would call with.
    /// </remarks>
    [TestFixture]
    public class ClientsOfPartnersTests
    {

        #region Data

        private static readonly Party_Idv3   partner      = Party_Idv3.From(CountryCode.Parse("DE"), Party_Id.Parse("BBB"));
        private static readonly AccessToken  firstToken   = AccessToken.Parse("the-first-token-of-the-partner");
        private static readonly AccessToken  secondToken  = AccessToken.Parse("the-second-token-of-the-partner");
        private static readonly URL          firstURL     = URL.Parse("https://one.example/ocpi/versions");
        private static readonly URL          secondURL    = URL.Parse("https://two.example/ocpi/versions");

        private String     directory  = default!;
        private CommonAPI  api        = default!;

        #endregion

        #region SetUp / TearDown

        [SetUp]
        public void SetUp()
        {

            directory  = Path.Combine(Path.GetTempPath(), $"WWCP_OCPI_Tests-{Guid.NewGuid():N}");

            Directory.CreateDirectory(directory);

            api        = ACommonAPI();

        }

        [TearDown]
        public void TearDown()
        {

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


        #region (private) ThePartner(Role) / IsAdded(Id, URL, Token) / Clients(Case)

        private static RemoteParty_Id IdAs(Role Role)
            => RemoteParty_Id.From(partner, Role);

        private async Task IsAdded(Role         Role,
                                   URL?         TheirURL,
                                   AccessToken? TheirToken)
        {

            IEnumerable<CredentialsRole> roles = [ new CredentialsRole(partner.CountryCode, partner.PartyId, Role, new BusinessDetails("A partner")) ];

            var added = TheirURL.HasValue && TheirToken.HasValue
                            ? await api.AddRemoteParty(IdAs(Role), roles, AccessToken.NewRandom(), TheirURL.Value, TheirToken.Value)
                            : await api.AddRemoteParty(IdAs(Role), roles, AccessToken.NewRandom());

            Assert.That(added.IsSuccess, Is.True, $"The partner could not be added: {added.ErrorResponse}");

        }

        /// <summary>
        /// How a role finds the client of a partner by its id, by the partner
        /// itself, and among all it has.
        /// </summary>
        private (Role                                    Partner,
                 Func<CommonHTTPClient?>                 ById,
                 Func<RemoteParty, CommonHTTPClient?>    ByParty,
                 Func<IEnumerable<CommonHTTPClient>>     All) Clients(String Case)
        {

            switch (Case)
            {

                case "CPO to EMSP": {
                    var cpo   = new CPO_HTTPAPI (api, DisableLogging: true, LoggingPath: directory);
                    return (Role.EMSP, () => cpo. GetEMSPClient(partner), party => cpo.GetEMSPClient(party), () => cpo.CPO2EMSPClients);
                }

                case "CPO to HUB": {
                    var cpo   = new CPO_HTTPAPI (api, DisableLogging: true, LoggingPath: directory);
                    return (Role.HUB,  () => cpo. GetHUBClient(partner), party => cpo.GetHUBClient(party), () => cpo.CPO2HUBClients);
                }

                case "CPO to PTP": {
                    var cpo   = new CPO_HTTPAPI (api, DisableLogging: true, LoggingPath: directory);
                    return (Role.PTP,  () => cpo. GetPTPClient(partner), party => cpo.GetPTPClient(party), () => cpo.CPO2PTPClients);
                }

                case "EMSP to CPO": {
                    var emsp  = new EMSP_HTTPAPI(api, DisableLogging: true, LoggingPath: directory);
                    return (Role.CPO,  () => emsp.GetCPOClient(partner.CountryCode, partner.PartyId), party => emsp.GetCPOClient(party), () => emsp.EMSP2CPOClients);
                }

                case "HUB to CPO": {
                    var hub   = new HUB_HTTPAPI (api, DisableLogging: true, LoggingPath: directory);
                    return (Role.CPO,  () => hub. GetCPOClient(partner), party => hub.GetCPOClient(party), () => hub.HUB2CPOClients);
                }

                case "HUB to EMSP": {
                    var hub   = new HUB_HTTPAPI (api, DisableLogging: true, LoggingPath: directory);
                    return (Role.EMSP, () => hub. GetEMSPClient(partner), party => hub.GetEMSPClient(party), () => hub.HUB2EMSPClients);
                }

                default:
                    throw new ArgumentException(Case);

            }

        }

        private static readonly String[] Cases = [ "CPO to EMSP", "CPO to HUB", "CPO to PTP", "EMSP to CPO", "HUB to CPO", "HUB to EMSP" ];

        private RemoteParty TheParty(Role Role)
        {
            Assert.That(api.TryGetRemoteParty(IdAs(Role), out var party), Is.True);
            return party!;
        }

        #endregion


        #region ARemovedPartner_IsCalledNoMore(Case)

        [TestCaseSource(nameof(Cases))]
        public async Task ARemovedPartner_IsCalledNoMore(String Case)
        {

            var (role, byId, _, all) = Clients(Case);

            await IsAdded(role, firstURL, firstToken);

            Assert.That(byId(),        Is.Not.Null);
            Assert.That(all().Count(), Is.EqualTo(1));

            Assert.That((await api.TryRemoveRemoteParty(IdAs(role))).IsSuccess, Is.True);

            Assert.Multiple(() => {
                Assert.That(all(),   Is.Empty, "The client of the removed partner is still among those there are.");
                Assert.That(byId(),  Is.Null,  "There still is a client for the removed partner.");
            });

        }

        #endregion

        #region APartnerAddedAgain_IsCalledWithWhatItHandedOutNow(Case)

        [TestCaseSource(nameof(Cases))]
        public async Task APartnerAddedAgain_IsCalledWithWhatItHandedOutNow(String Case)
        {

            var (role, byId, byParty, all) = Clients(Case);

            await IsAdded(role, firstURL, firstToken);
            Assert.That(byId()?.RemoteAccessToken, Is.EqualTo(firstToken));

            await api.TryRemoveRemoteParty(IdAs(role));
            await IsAdded(role, secondURL, secondToken);

            // By the partner first: nobody asked by its id since it was removed.
            var client = byParty(TheParty(role));

            Assert.Multiple(() => {
                Assert.That(client?.RemoteAccessToken,  Is.EqualTo(secondToken), "The partner is called with the token it had before.");
                Assert.That(client?.RemoteVersionsURL,  Is.EqualTo(secondURL),   "The partner is called where it was before.");
                Assert.That(byId(),                     Is.SameAs(client));
                Assert.That(all(),                      Is.EqualTo(new[] { client }));
            });

            // Added again without a token and a URL: there is nowhere to call.
            await api.TryRemoveRemoteParty(IdAs(role));
            await IsAdded(role, null, null);

            Assert.Multiple(() => {
                Assert.That(byParty(TheParty(role)),  Is.Null, "A partner that handed out nothing is called with what it had before.");
                Assert.That(byId(),                   Is.Null);
                Assert.That(all(),                    Is.Empty);
            });

        }

        #endregion

        #region APartnerThatStaysTheSame_KeepsItsClient(Case)

        [TestCaseSource(nameof(Cases))]
        public async Task APartnerThatStaysTheSame_KeepsItsClient(String Case)
        {

            var (role, byId, byParty, all) = Clients(Case);

            await IsAdded(role, firstURL, firstToken);

            var client = byId();

            Assert.Multiple(() => {
                Assert.That(client,                   Is.Not.Null);
                Assert.That(byId(),                   Is.SameAs(client));
                Assert.That(byParty(TheParty(role)),  Is.SameAs(client));
                Assert.That(all(),                    Is.EqualTo(new[] { client }));
            });

        }

        #endregion


        #region (private) ACommonAPI()

        /// <summary>
        /// A Common API on this test's directory. Made anew, it reads back what
        /// the one before it wrote, as the next start of a node does.
        /// </summary>
        private CommonAPI ACommonAPI()

            => new (

                   OurPartyData:      [
                                          new PartyData(
                                              Party_Idv3.From(CountryCode.Parse("DE"), Party_Id.Parse("GEF")),
                                              Role.CPO,
                                              new BusinessDetails("GraphDefined CSO")
                                          )
                                      ],
                   DefaultPartyId:    Party_Idv3.From(CountryCode.Parse("DE"), Party_Id.Parse("GEF")),

                   BaseAPI:           new CommonHTTPAPI(
                                          HTTPAPI:          new HTTPExtAPI(
                                                                HTTPServer: new HTTPServer(TCPPort: IPPort.Parse(3999))
                                                            ),
                                          OurBaseURL:       URL.Parse("http://127.0.0.1:3999/ocpi"),
                                          OurVersionsURL:   URL.Parse("http://127.0.0.1:3999/ocpi/versions"),
                                          RootPath:         HTTPPath.Parse("/ocpi"),
                                          DisableLogging:   true,
                                          LoggingPath:      directory
                                      ),

                   URLPathPrefix:     HTTPPath.Parse("/ocpi/v2.3.0"),
                   DatabaseFilePath:  directory,
                   DisableLogging:    true,
                   LoggingPath:       directory

               );

        #endregion

    }

}
