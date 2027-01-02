/*
 * Copyright (c) 2015-2027 GraphDefined GmbH <achim.friedland@graphdefined.com>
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

namespace cloud.charging.open.protocols.OCPIv2_1_1.UnitTests.CPOTests
{

    /// <summary>
    /// A CPO with two EMSPs: each EMSP that asks for the CPO's charge detail
    /// records and sessions is given those of its own tokens, and not the
    /// other's; and it reads and writes the tokens of its own party alone.
    /// </summary>
    /// <remarks>
    /// OCPI 2.1.1 names no party of the token of a record, only its auth_id:
    /// an eMAID names its EMSP by its prefix, any other auth_id is the EMSP's
    /// that sent the CPO a token with it.
    /// </remarks>
    [TestFixture]
    public class RecordsByEMSPTests
    {

        #region Data

        private static readonly AccessToken  emsp1Token  = AccessToken.Parse("emsp1-accessing-the-cpo");
        private static readonly AccessToken  emsp2Token  = AccessToken.Parse("emsp2-accessing-the-cpo");

        private static readonly CountryCode  DE          = CountryCode.Parse("DE");
        private static readonly Party_Id     GEF         = Party_Id.   Parse("GEF");
        private static readonly Party_Id     GDF         = Party_Id.   Parse("GDF");
        private static readonly Party_Id     GD2         = Party_Id.   Parse("GD2");

        private String        directory  = default!;
        private CommonAPI     api        = default!;
        private CPO_HTTPAPI   cpoAPI     = default!;
        private HTTPServer?   server;
        private IPPort        port;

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

            cpoAPI = new CPO_HTTPAPI(api, DisableLogging: true, LoggingPath: directory);

            var addedEMSP1 = await api.AddRemoteParty(DE, GDF, Role.EMSP, new BusinessDetails("EMSP #1"), emsp1Token, LocalAccessTokenBase64Encoding: false);
            var addedEMSP2 = await api.AddRemoteParty(DE, GD2, Role.EMSP, new BusinessDetails("EMSP #2"), emsp2Token, LocalAccessTokenBase64Encoding: false);

            Assert.Multiple(() => {
                Assert.That(addedEMSP1.IsSuccess, Is.True, $"EMSP #1 could not be added: {addedEMSP1.ErrorResponse}");
                Assert.That(addedEMSP2.IsSuccess, Is.True, $"EMSP #2 could not be added: {addedEMSP2.ErrorResponse}");
            });

            // The tokens each EMSP sent the CPO.
            await api.AddOrUpdateToken(AToken(GDF, "TOKEN0001", "11111111"));
            await api.AddOrUpdateToken(AToken(GD2, "TOKEN0002", "22222222"));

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

            await AddCDR("CDR0001", "DE-GDF-C12345678-X");  // EMSP #1's by its eMAID
            await AddCDR("CDR0002", "22222222");            // EMSP #2's by its token
            await AddCDR("CDR0003", "33333333");            // nobody's
            await AddCDR("CDR0004", "11111111");            // EMSP #1's by its token
            await AddCDR("CDR0005", "DE*GD2*C87654321");    // EMSP #2's by its eMAID

            var ofEMSP1 = await Send(HttpMethod.Get, "cdrs", emsp1Token);
            var ofEMSP2 = await Send(HttpMethod.Get, "cdrs", emsp2Token);

            Assert.Multiple(() => {

                Assert.That(ofEMSP1.Status, Is.EqualTo(200), ofEMSP1.Text);
                Assert.That(ofEMSP2.Status, Is.EqualTo(200), ofEMSP2.Text);

                Assert.That(Ids(ofEMSP1), Is.EquivalentTo(new[] { "CDR0001", "CDR0004" }), "EMSP #1 is not given the CDRs of its own tokens alone.");
                Assert.That(Ids(ofEMSP2), Is.EquivalentTo(new[] { "CDR0002", "CDR0005" }), "EMSP #2 is not given the CDRs of its own tokens alone.");

            });

        }

        #endregion

        #region AnEMSPGetsNoCDROfTheOthersTokens()

        [Test]
        public async Task AnEMSPGetsNoCDROfTheOthersTokens()
        {

            await AddCDR("CDR0001", "11111111");
            await AddCDR("CDR0002", "22222222");

            var own    = await Send(HttpMethod.Get, "cdrs/CDR0001", emsp1Token);
            var other  = await Send(HttpMethod.Get, "cdrs/CDR0002", emsp1Token);
            var none   = await Send(HttpMethod.Get, "cdrs/CDR9999", emsp1Token);

            Assert.Multiple(() => {

                Assert.That(own.Status,                             Is.EqualTo(200),       own.Text);
                Assert.That(own.JSON?["data"]?["id"]?.ToString(),   Is.EqualTo("CDR0001"), "EMSP #1 is not given the CDR of its own token.");

                Assert.That(other.Status,                           Is.EqualTo(404),       "EMSP #1 is given the CDR of EMSP #2's token.");
                Assert.That(other.JSON?["data"],                    Is.Null,               "EMSP #1 is given the CDR of EMSP #2's token.");

                Assert.That(other.JSON?["status_code"]?.ToString(), Is.EqualTo(none.JSON?["status_code"]?.ToString()),
                            "The CDR of another EMSP is not answered as one that is not known.");
                Assert.That(other.JSON?["status_message"]?.ToString(), Is.EqualTo(none.JSON?["status_message"]?.ToString()),
                            "The CDR of another EMSP is not answered as one that is not known.");

            });

        }

        #endregion

        #region AnAuthIdTwoEMSPsSentIsGivenToNeither()

        [Test]
        public async Task AnAuthIdTwoEMSPsSentIsGivenToNeither()
        {

            // EMSP #2 sends a token of the auth_id of EMSP #1's.
            await api.AddOrUpdateToken(AToken(GD2, "TOKEN0003", "11111111"));

            await AddCDR("CDR0001", "11111111");

            var ofEMSP1 = await Send(HttpMethod.Get, "cdrs", emsp1Token);
            var ofEMSP2 = await Send(HttpMethod.Get, "cdrs", emsp2Token);

            Assert.Multiple(() => {
                Assert.That(Ids(ofEMSP1), Is.Empty, "EMSP #1 is given a CDR whose auth_id another EMSP sent too.");
                Assert.That(Ids(ofEMSP2), Is.Empty, "EMSP #2 is given a CDR whose auth_id another EMSP sent too.");
            });

        }

        #endregion

        #region EachEMSPGetsTheSessionsOfItsOwnTokens()

        [Test]
        public async Task EachEMSPGetsTheSessionsOfItsOwnTokens()
        {

            await AddSession("SESSION0001", "11111111");
            await AddSession("SESSION0002", "DE-GD2-C87654321-Y");
            await AddSession("SESSION0003", "33333333");

            var ofEMSP1  = await Send(HttpMethod.Get, "sessions",             emsp1Token);
            var ofEMSP2  = await Send(HttpMethod.Get, "sessions",             emsp2Token);
            var own      = await Send(HttpMethod.Get, "sessions/SESSION0001", emsp1Token);
            var other    = await Send(HttpMethod.Get, "sessions/SESSION0002", emsp1Token);

            Assert.Multiple(() => {

                Assert.That(Ids(ofEMSP1), Is.EquivalentTo(new[] { "SESSION0001" }), "EMSP #1 is not given the sessions of its own tokens alone.");
                Assert.That(Ids(ofEMSP2), Is.EquivalentTo(new[] { "SESSION0002" }), "EMSP #2 is not given the sessions of its own tokens alone.");

                Assert.That(own.Status,   Is.EqualTo(200), own.Text);
                Assert.That(other.Status, Is.EqualTo(404), "EMSP #1 is given the session of EMSP #2's token.");
                Assert.That(other.JSON?["data"], Is.Null,  "EMSP #1 is given the session of EMSP #2's token.");

            });

        }

        #endregion

        #region AnEMSPReadsAndWritesTheTokensOfItsOwnPartyAlone()

        [Test]
        public async Task AnEMSPReadsAndWritesTheTokensOfItsOwnPartyAlone()
        {

            var tokenJSON  = AToken(GDF, "TOKEN0009", "99999999").ToJSON().ToString();

            var read       = await Send(HttpMethod.Get,    "tokens/DE/GDF/TOKEN0001", emsp2Token);
            var list       = await Send(HttpMethod.Get,    "tokens/DE/GDF",           emsp2Token);
            var put        = await Send(HttpMethod.Put,    "tokens/DE/GDF/TOKEN0009", emsp2Token, tokenJSON);
            var delete     = await Send(HttpMethod.Delete, "tokens/DE/GDF/TOKEN0001", emsp2Token);
            var deleteAll  = await Send(HttpMethod.Delete, "tokens/DE/GDF",           emsp2Token);

            var own        = await Send(HttpMethod.Get,    "tokens/DE/GDF/TOKEN0001", emsp1Token);
            var ownList    = await Send(HttpMethod.Get,    "tokens/DE/GDF",           emsp1Token);

            Assert.Multiple(() => {

                Assert.That(read.     Status, Is.EqualTo(403), $"EMSP #2 reads a token of EMSP #1: {read.Text}");
                Assert.That(list.     Status, Is.EqualTo(403), $"EMSP #2 reads the tokens of EMSP #1: {list.Text}");
                Assert.That(put.      Status, Is.EqualTo(403), $"EMSP #2 writes a token of EMSP #1: {put.Text}");
                Assert.That(delete.   Status, Is.EqualTo(403), $"EMSP #2 removes a token of EMSP #1: {delete.Text}");
                Assert.That(deleteAll.Status, Is.EqualTo(403), $"EMSP #2 removes the tokens of EMSP #1: {deleteAll.Text}");

                Assert.That(api.GetTokenStatus(DE, GDF).Select(tokenStatus => tokenStatus.Token.Id.ToString()),
                            Is.EquivalentTo(new[] { "TOKEN0001" }),
                            "The tokens of EMSP #1 were changed by EMSP #2.");

                Assert.That(own.Status,                           Is.EqualTo(200),         own.Text);
                Assert.That(own.JSON?["data"]?["uid"]?.ToString(), Is.EqualTo("TOKEN0001"), "EMSP #1 does not read its own token.");

                Assert.That(ownList.Status, Is.EqualTo(200), ownList.Text);
                Assert.That((ownList.JSON?["data"] as JArray)?.Select(token => token["uid"]?.ToString()),
                            Is.EquivalentTo(new[] { "TOKEN0001" }),
                            "EMSP #1 is not given the tokens of its own party.");

            });

        }

        #endregion


        #region (private) AToken(PartyId, UID, AuthId)

        private static Token AToken(Party_Id  PartyId,
                                    String    UID,
                                    String    AuthId)

            => new (
                   CountryCode:    DE,
                   PartyId:        PartyId,
                   Id:             Token_Id.Parse(UID),
                   Type:           TokenType.RFID,
                   AuthId:         Auth_Id. Parse(AuthId),
                   Issuer:         "An EMSP",
                   IsValid:        true,
                   WhitelistType:  WhitelistType.NEVER,
                   LastUpdated:    new DateTimeOffset(2026, 10, 1, 8, 0, 0, TimeSpan.Zero)
               );

        #endregion

        #region (private) ALocation()

        private static Location ALocation()

            => new (
                   DE,
                   GEF,
                   Location_Id. Parse("LOC0001"),
                   LocationType.UNDERGROUND_GARAGE,
                   "Biberweg 18",
                   "Jena",
                   "07749",
                   Country.Germany,
                   GeoCoordinate.Parse(50.9, 11.6)
               );

        #endregion

        #region (private) AddCDR(Id, AuthId)

        private async Task AddCDR(String  Id,
                                  String  AuthId)
        {

            var added = await api.AddCDR(
                                  new CDR(
                                      DE,
                                      GEF,
                                      CDR_Id.  Parse(Id),
                                      new DateTimeOffset(2026, 10, 1, 8, 0, 0, TimeSpan.Zero),
                                      new DateTimeOffset(2026, 10, 1, 9, 0, 0, TimeSpan.Zero),
                                      Auth_Id. Parse(AuthId),
                                      AuthMethods.WHITELIST,
                                      ALocation(),
                                      Currency.EUR,
                                      [
                                          ChargingPeriod.Create(
                                              new DateTimeOffset(2026, 10, 1, 8, 0, 0, TimeSpan.Zero),
                                              [ CDRDimension.Create(CDRDimensionType.ENERGY, 10M) ]
                                          )
                                      ],
                                      5.95M,
                                      WattHour.FromKWh(10M),
                                      TimeSpan.FromHours(1),
                                      LastUpdated: new DateTimeOffset(2026, 10, 1, 9, 0, 0, TimeSpan.Zero)
                                  )
                              );

            Assert.That(added.IsSuccess, Is.True, $"The CPO did not keep the CDR {Id}.");

        }

        #endregion

        #region (private) AddSession(Id, AuthId)

        private async Task AddSession(String  Id,
                                      String  AuthId)
        {

            var added = await api.AddSession(
                                  new Session(
                                      DE,
                                      GEF,
                                      Session_Id. Parse(Id),
                                      new DateTimeOffset(2026, 10, 1, 8, 0, 0, TimeSpan.Zero),
                                      WattHour.   FromKWh(1.11M),
                                      Auth_Id.    Parse(AuthId),
                                      AuthMethods.WHITELIST,
                                      ALocation(),
                                      Currency.EUR,
                                      SessionStatusTypes.ACTIVE,
                                      LastUpdated: new DateTimeOffset(2026, 10, 1, 8, 30, 0, TimeSpan.Zero)
                                  )
                              );

            Assert.That(added.IsSuccess, Is.True, $"The CPO did not keep the session {Id}.");

        }

        #endregion

        #region (private) Ids(Answer)

        private static IEnumerable<String?> Ids(Answer Answer)

            => (Answer.JSON?["data"] as JArray)?.Select(record => record["id"]?.ToString()) ?? [];

        #endregion

        #region (private) Send(Method, Path, Token, Body = null)

        private async Task<Answer> Send(HttpMethod   Method,
                                        String       Path,
                                        AccessToken  Token,
                                        String?      Body   = null)
        {

            using var http     = new HttpClient();
            using var request  = new HttpRequestMessage(Method, $"http://127.0.0.1:{port}{cpoAPI.URLPathPrefix}".TrimEnd('/') + "/" + Path);

            request.Headers.TryAddWithoutValidation("Authorization", $"Token {Token}");

            if (Body is not null)
                request.Content = new StringContent(Body, Encoding.UTF8, "application/json");

            using var response = await http.SendAsync(request);

            var text = await response.Content.ReadAsStringAsync();

            return new Answer(
                       (Int32) response.StatusCode,
                       text.StartsWith('{') ? JObject.Parse(text) : null,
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

                   OurBusinessDetails:  new BusinessDetails("GraphDefined CSO"),
                   OurCountryCode:      DE,
                   OurPartyId:          GEF,
                   OurRole:             Role.CPO,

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

                   URLPathPrefix:       HTTPPath.Parse("/ocpi/v2.1.1"),
                   DatabaseFilePath:    directory,
                   DisableLogging:      true,
                   LoggingPath:         directory

               );

        #endregion

        #region (private) Answer

        private sealed record Answer(Int32     Status,
                                     JObject?  JSON,
                                     String    Text);

        #endregion

    }

}
