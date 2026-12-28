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

using Newtonsoft.Json.Linq;

using NUnit.Framework;

using org.GraphDefined.Vanaheimr.Illias;
using org.GraphDefined.Vanaheimr.Hermod;
using org.GraphDefined.Vanaheimr.Hermod.HTTP;
using org.GraphDefined.Vanaheimr.TOTP;
using TOTPGenerator = org.GraphDefined.Vanaheimr.Hermod.TOTPGenerator;

using cloud.charging.open.protocols.OCPI;

#endregion

namespace cloud.charging.open.protocols.OCPIv2_1_1.UnitTests.CommonTests
{

    /// <summary>
    /// Who is given this platform's credentials: a caller its token makes
    /// known, and nobody else - not a caller without a token, not one with a
    /// token of nobody here, and not one that sends the TOTP of a party with
    /// a token that is not that party's.
    /// </summary>
    /// <remarks>
    /// The Common API is made as a platform makes it, with its locations as
    /// open data: an unknown token is let through to the routes then, and
    /// the credentials are the one route that must still say no.
    /// </remarks>
    [TestFixture]
    public class CredentialsAccessTests
    {

        #region Data

        private const           String       totpSecret  = "a-shared-secret-of-ours-and-theirs-long-enough-for-totp";

        private static readonly AccessToken  token       = AccessToken.Parse("their-token-of-ours");
        private static readonly AccessToken  totpToken   = AccessToken.Parse("their-token-that-wants-a-totp");
        private static readonly AccessToken  unknown     = AccessToken.Parse("a-token-of-nobody-here");

        private String       directory  = default!;
        private CommonAPI    api        = default!;
        private HTTPServer?  server;
        private IPPort       port;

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

            var added = await api.AddRemoteParty(CountryCode.Parse("DE"),
                                                Party_Id.   Parse("BBB"),
                                                Role.EMSP,
                                                new BusinessDetails("Their EMSP"),
                                                token,
                                                LocalAccessTokenBase64Encoding: false);

            Assert.That(added.IsSuccess, Is.True, $"The other side could not be added: {added.ErrorResponse}");

            var addedWithTOTP = await api.AddRemoteParty(CountryCode.Parse("DE"),
                                                        Party_Id.   Parse("CCC"),
                                                        Role.EMSP,
                                                        new BusinessDetails("An EMSP that signs in with a TOTP"),
                                                        totpToken,
                                                        LocalAccessTokenBase64Encoding: false,
                                                        LocalTOTPConfig:                new TOTPConfig(totpSecret));

            Assert.That(addedWithTOTP.IsSuccess, Is.True, $"The party with a TOTP could not be added: {addedWithTOTP.ErrorResponse}");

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


        #region TheCredentialsAreGivenToAKnownToken()

        /// <summary>
        /// A caller its token makes known is given the credentials, with that
        /// token in them.
        /// </summary>
        [Test]
        public async Task TheCredentialsAreGivenToAKnownToken()
        {

            var answer = await Send(await CredentialsURL(), $"Token {token}");

            Assert.Multiple(() => {
                Assert.That(answer.Status,                                     Is.EqualTo(200),            answer.Text);
                Assert.That(answer.JSON?.Value<Int32?>("status_code"),         Is.EqualTo(1000),           answer.Text);
                Assert.That(answer.JSON?["data"]?.Value<String>("token"),      Is.EqualTo(token.ToString()),
                            "The credentials do not hold the token they were asked with.");
            });

        }

        #endregion

        #region TheCredentialsAreRefusedWithoutAToken()

        /// <summary>
        /// A caller without a token is answered 401 and told nothing of this
        /// platform: no versions URL, no business details, no token.
        /// </summary>
        [Test]
        public async Task TheCredentialsAreRefusedWithoutAToken()
        {

            var answer = await Send(await CredentialsURL(), Authorization: null);

            IsRefused(answer, "The credentials asked for without a token");

        }

        #endregion

        #region TheCredentialsAreRefusedToAnUnknownToken()

        /// <summary>
        /// A caller with a token of nobody here is answered 401, as without
        /// one - the locations being open data does not make the credentials
        /// open.
        /// </summary>
        [Test]
        public async Task TheCredentialsAreRefusedToAnUnknownToken()
        {

            var answer = await Send(await CredentialsURL(), $"Token {unknown}");

            IsRefused(answer, "The credentials asked for with a token of nobody here");

        }

        #endregion

        #region ATOTPDoesNotMakeAnotherTokenThatOfItsParty()

        /// <summary>
        /// The TOTP of the party that signs in with one, sent with a token
        /// that is not that party's, makes the caller neither that party nor
        /// anybody else: it is refused as the token alone is.
        /// </summary>
        [Test]
        public async Task ATOTPDoesNotMakeAnotherTokenThatOfItsParty()
        {

            var answer = await Send(await CredentialsURL(), $"Token {unknown}", TOTP: CurrentTOTP());

            IsRefused(answer, "The credentials asked for with the TOTP of a party and a token of nobody here");

        }

        #endregion

        #region ATOTPDoesNotMakeTheTokenOfAnotherPartyThatOfItsParty()

        /// <summary>
        /// The TOTP of the party that signs in with one, sent with the token
        /// of another party, makes the caller that other party - the one its
        /// token names - and not the party of the TOTP.
        /// </summary>
        [Test]
        public async Task ATOTPDoesNotMakeTheTokenOfAnotherPartyThatOfItsParty()
        {

            var answer = await Send(await CredentialsURL(), $"Token {token}", TOTP: CurrentTOTP());

            Assert.Multiple(() => {
                Assert.That(answer.Status,                                     Is.EqualTo(200),            answer.Text);
                Assert.That(answer.JSON?["data"]?.Value<String>("token"),      Is.EqualTo(token.ToString()),
                            "The token of one party and the TOTP of another made the caller the party of the TOTP.");
            });

        }

        #endregion

        #region APartyWithATOTPIsLetInWithItsTokenAndItsTOTP()

        /// <summary>
        /// The party that signs in with a TOTP is let in with its token and its
        /// TOTP, and not with its token alone.
        /// </summary>
        [Test]
        public async Task APartyWithATOTPIsLetInWithItsTokenAndItsTOTP()
        {

            var url      = await CredentialsURL();
            var withIt   = await Send(url, $"Token {totpToken}", TOTP: CurrentTOTP());
            var without  = await Send(url, $"Token {totpToken}");

            Assert.Multiple(() => {
                Assert.That(withIt.Status,                                     Is.EqualTo(200),            withIt.Text);
                Assert.That(withIt.JSON?["data"]?.Value<String>("token"),      Is.EqualTo(totpToken.ToString()));
            });

            IsRefused(without, "The credentials asked for with the token of a party that signs in with a TOTP, but without it",
                      "Invalid Time-based One-Time Password (TOTP)!");

        }

        #endregion

        #region TheVersionDetailsAreRefusedToAnUnknownToken()

        /// <summary>
        /// A caller with a token of nobody here is answered 401 at the details
        /// of this version, before the route is asked - not 1000 and the
        /// endpoints, as a request of nobody.
        /// </summary>
        [Test]
        public async Task TheVersionDetailsAreRefusedToAnUnknownToken()
        {

            var answer = await Send(await VersionDetailsURL(), $"Token {unknown}");

            IsRefused(answer, "The details of this version asked for with a token of nobody here");

        }

        #endregion

        #region TheVersionsAreRefusedToAnUnknownTokenThoughTheLocationsAreOpenData()

        /// <summary>
        /// The locations being open data opens the routes of open data to a
        /// token of nobody here, and not the versions.
        /// </summary>
        [Test]
        public async Task TheVersionsAreRefusedToAnUnknownTokenThoughTheLocationsAreOpenData()
        {

            Assert.That(api.BaseAPI.LocationsAsOpenData, Is.True, "This test wants the locations as open data.");

            var answer = await Send($"http://127.0.0.1:{port}/ocpi/versions", $"Token {unknown}");

            IsRefused(answer, "The versions asked for with a token of nobody here");

        }

        #endregion

        #region ARouteOfOpenDataTakesAnUnknownTokenAsNoneAndNoWrongTOTP()

        /// <summary>
        /// A route of open data is asked with a token of nobody here as with no
        /// token - the request is nobody's - where any other route is refused
        /// before it is asked; a wrong TOTP is refused before either.
        /// </summary>
        [Test]
        public async Task ARouteOfOpenDataTakesAnUnknownTokenAsNoneAndNoWrongTOTP()
        {

            static Task<OCPIResponse.Builder> WhoAsked(OCPIRequest Request)

                => Task.FromResult(
                       new OCPIResponse.Builder(Request) {
                           StatusCode           = StatusCode.Success,
                           StatusMessage        = Request.RemoteParty is null ? "nobody" : "somebody",
                           HTTPResponseBuilder  = new HTTPResponse.Builder(Request.HTTPRequest) {
                                                      HTTPStatusCode  = HTTPStatusCode.OK
                                                  }
                       }
                   );

            api.AddOCPIMethod(HTTPMethod.GET, HTTPPath.Parse("/ocpi/v2.1.1/open"),   WhoAsked, OpenData: true);
            api.AddOCPIMethod(HTTPMethod.GET, HTTPPath.Parse("/ocpi/v2.1.1/closed"), WhoAsked);

            var open               = await Send($"http://127.0.0.1:{port}/ocpi/v2.1.1/open",   $"Token {unknown}");
            var openWithoutAToken  = await Send($"http://127.0.0.1:{port}/ocpi/v2.1.1/open",   Authorization: null);
            var openWithWrongTOTP  = await Send($"http://127.0.0.1:{port}/ocpi/v2.1.1/open",   $"Token {totpToken}", TOTP: "000000");
            var closed             = await Send($"http://127.0.0.1:{port}/ocpi/v2.1.1/closed", $"Token {unknown}");

            Assert.Multiple(() => {
                Assert.That(open.Status,                                             Is.EqualTo(200),      open.Text);
                Assert.That(open.JSON?.Value<String>("status_message"),              Is.EqualTo("nobody"), open.Text);
                Assert.That(openWithoutAToken.JSON?.Value<String>("status_message"), Is.EqualTo("nobody"), openWithoutAToken.Text);
            });

            IsRefused(openWithWrongTOTP, "A route of open data asked with a wrong TOTP", "Invalid Time-based One-Time Password (TOTP)!");
            IsRefused(closed,            "A route not of open data asked with a token of nobody here");

        }

        #endregion


        #region ATokenSentBASE64EncodedIsLetInAtTheRoutesOfThisVersion()

        /// <summary>
        /// A party whose access says nothing of how it sends its token - it is
        /// BASE64-encoded then, as our own clients send it - is let in with it
        /// BASE64-encoded at the details of this version and at its credentials,
        /// as at the versions list, and given its token as it is.
        /// </summary>
        /// <remarks>
        /// 2.1.1 read a token only as it was sent: such a party was let in at
        /// the versions list and refused at every route of 2.1.1 with "Unknown
        /// access token!".
        /// </remarks>
        [Test]
        public async Task ATokenSentBASE64EncodedIsLetInAtTheRoutesOfThisVersion()
        {

            var base64Token  = AccessToken.Parse("their-base64-token-of-ours");
            var encoded      = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(base64Token.ToString()));

            var added        = await api.AddRemoteParty(CountryCode.Parse("DE"),
                                                       Party_Id.   Parse("EEE"),
                                                       Role.EMSP,
                                                       new BusinessDetails("An EMSP that sends its token BASE64-encoded"),
                                                       base64Token);

            Assert.That(added.IsSuccess, Is.True, $"The party could not be added: {added.ErrorResponse}");

            var versions     = await Send($"http://127.0.0.1:{port}/ocpi/versions", $"Token {encoded}");
            var details      = await Send(await VersionDetailsURL(),              $"Token {encoded}");
            var credentials  = await Send(await CredentialsURL(),                 $"Token {encoded}");

            Assert.Multiple(() => {

                Assert.That(versions.   Status,                                  Is.EqualTo(200),                      $"The versions list: {versions.Text}");

                Assert.That(details.    Status,                                  Is.EqualTo(200),                      $"The details of this version: {details.Text}");
                Assert.That(details.    JSON?.Value<Int32?>("status_code"),      Is.EqualTo(1000),                     $"The details of this version: {details.Text}");

                Assert.That(credentials.Status,                                  Is.EqualTo(200),                      $"The credentials: {credentials.Text}");
                Assert.That(credentials.JSON?.Value<Int32?>("status_code"),      Is.EqualTo(1000),                     $"The credentials: {credentials.Text}");
                Assert.That(credentials.JSON?["data"]?.Value<String>("token"),   Is.EqualTo(base64Token.ToString()),  "The credentials do not hold the token as it is.");

            });

        }

        #endregion

        #region ATokenSentAsItIsIsLetInWhateverItsAccessSays()

        /// <summary>
        /// A party whose access says nothing of how it sends its token is let in
        /// at the credentials with it as it is, too, as 2.1.1 has a token sent:
        /// reading its token only as its access says would shut it out.
        /// </summary>
        [Test]
        public async Task ATokenSentAsItIsIsLetInWhateverItsAccessSays()
        {

            var rawToken  = AccessToken.Parse("their-other-token-of-ours");

            var added     = await api.AddRemoteParty(CountryCode.Parse("DE"),
                                                    Party_Id.   Parse("FFF"),
                                                    Role.EMSP,
                                                    new BusinessDetails("An EMSP that sends its token as it is"),
                                                    rawToken);

            Assert.That(added.IsSuccess, Is.True, $"The party could not be added: {added.ErrorResponse}");

            var answer    = await Send(await CredentialsURL(), $"Token {rawToken}");

            Assert.Multiple(() => {
                Assert.That(answer.Status,                                  Is.EqualTo(200),                   answer.Text);
                Assert.That(answer.JSON?.Value<Int32?>("status_code"),      Is.EqualTo(1000),                  answer.Text);
                Assert.That(answer.JSON?["data"]?.Value<String>("token"),   Is.EqualTo(rawToken.ToString()),  "The credentials do not hold the token they were asked with.");
            });

        }

        #endregion


        #region TheRequestNamesTheValidityOfTheTokenItCameWith()

        /// <summary>
        /// A party with two tokens of ours, each valid for a time of its own -
        /// as every registration and renewal leaves one pending beside the one
        /// in effect for a while - is let in with the second: the request
        /// names when that one may be used, not when the first may.
        /// </summary>
        [Test]
        public async Task TheRequestNamesTheValidityOfTheTokenItCameWith()
        {

            var first   = AccessToken.Parse("their-first-token-of-ours");
            var second  = AccessToken.Parse("their-second-token-of-ours");

            var added   = await api.AddRemoteParty(CountryCode.Parse("DE"),
                                                  Party_Id.   Parse("DDD"),
                                                  Role.EMSP,
                                                  new BusinessDetails("An EMSP with two tokens of ours"),

                                                  [
                                                      new LocalAccessInfo(first,  NotBefore: new DateTimeOffset(2025, 1, 1, 0, 0, 0, TimeSpan.Zero), NotAfter: new DateTimeOffset(2034, 1, 1, 0, 0, 0, TimeSpan.Zero), AccessTokenIsBase64Encoded: false),
                                                      new LocalAccessInfo(second, NotBefore: new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero), NotAfter: new DateTimeOffset(2035, 1, 1, 0, 0, 0, TimeSpan.Zero), AccessTokenIsBase64Encoded: false)
                                                  ],
                                                  []);

            Assert.That(added.IsSuccess, Is.True, $"The party with two tokens could not be added: {added.ErrorResponse}");

            var url     = await CredentialsURL();

            LocalAccessInfo2? named = null;

            api.OnGetCredentialsRequest += (timestamp, httpAPI, request, cancellationToken) => {
                named = request.LocalAccessInfo;
                return Task.CompletedTask;
            };

            var answer  = await Send(url, $"Token {second}");

            Assert.Multiple(() => {
                Assert.That(answer.JSON?.Value<Int32?>("status_code"),  Is.EqualTo(1000),                                                     answer.Text);
                Assert.That(named?.AccessToken,                         Is.EqualTo(second),                                                   "The request names another token than it came with.");
                Assert.That(named?.NotBefore,                           Is.EqualTo(new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero)),  "The request names when another token of the party may be used from.");
                Assert.That(named?.NotAfter,                            Is.EqualTo(new DateTimeOffset(2035, 1, 1, 0, 0, 0, TimeSpan.Zero)),  "The request names until when another token of the party may be used.");
            });

        }

        #endregion


        #region (private) IsRefused(Answer, What, Why = "Unknown access token!")

        /// <summary>
        /// Answered 401 with OCPI 2000 and the given message, and nothing of
        /// this platform in it.
        /// </summary>
        private void IsRefused(Answer  Answer,
                               String  What,
                               String  Why   = "Unknown access token!")
        {

            Assert.Multiple(() => {
                Assert.That(Answer.Status,                                Is.EqualTo(401),     $"{What} is not answered 401: {Answer.Text}");
                Assert.That(Answer.JSON?.Value<Int32?>("status_code"),    Is.EqualTo(2000),    $"{What} is not answered OCPI 2000: {Answer.Text}");
                Assert.That(Answer.JSON?.Value<String>("status_message"), Is.EqualTo(Why),     $"{What} is not told why.");
                Assert.That(Answer.JSON?["data"],                         Is.Null,             $"{What} is answered with data.");
                Assert.That(Answer.Text,  Does.Not.Contain("GraphDefined CSO"),       $"{What} is told this platform's business details.");
                Assert.That(Answer.Text,  Does.Not.Contain($":{port}/ocpi/versions"), $"{What} is told this platform's versions URL.");
            });

        }

        #endregion

        #region (private) CurrentTOTP()

        /// <summary>
        /// The TOTP of the party that signs in with one, as it is now.
        /// </summary>
        private static String CurrentTOTP()
        {

            var config = new TOTPConfig(totpSecret);

            var (_, current, _, _, _) = TOTPGenerator.GenerateTOTPs(config.SharedSecret,
                                                                     config.ValidityTime,
                                                                     config.Length,
                                                                     config.Alphabet);

            return current;

        }

        #endregion

        #region (private) VersionDetailsURL()

        /// <summary>
        /// Where the details of this version are, as the other side finds them
        /// with its token in the versions.
        /// </summary>
        private async Task<String> VersionDetailsURL()
        {

            var versions  = await Send($"http://127.0.0.1:{port}/ocpi/versions", $"Token {token}");
            var details   = (versions.JSON?["data"] as JArray)?.FirstOrDefault(version => version.Value<String>("version") == "2.1.1")?.Value<String>("url");

            Assert.That(details, Is.Not.Null, $"The versions list does not list 2.1.1: {versions.Text}");

            return details!;

        }

        #endregion

        #region (private) CredentialsURL()

        /// <summary>
        /// Where this version's credentials are, as the other side finds them
        /// with its token: the versions, then the details of this version.
        /// </summary>
        private async Task<String> CredentialsURL()
        {

            var versions     = await Send($"http://127.0.0.1:{port}/ocpi/versions", $"Token {token}");
            var details      = (versions.JSON?["data"] as JArray)?.FirstOrDefault(version => version.Value<String>("version") == "2.1.1")?.Value<String>("url");

            Assert.That(details,      Is.Not.Null, $"The versions list does not list 2.1.1: {versions.Text}");

            var version      = await Send(details!, $"Token {token}");
            var credentials  = (version.JSON?["data"]?["endpoints"] as JArray)?.FirstOrDefault(endpoint => endpoint.Value<String>("identifier") == "credentials")?.Value<String>("url");

            Assert.That(credentials,  Is.Not.Null, $"This version has no credentials endpoint: {version.Text}");

            return credentials!;

        }

        #endregion

        #region (private) Send(URL, Authorization, TOTP = null)

        /// <summary>
        /// A GET with the given Authorization header and TOTP, if any - and what
        /// it was answered.
        /// </summary>
        private static async Task<Answer> Send(String   URL,
                                               String?  Authorization,
                                               String?  TOTP   = null)
        {

            using var http     = new HttpClient();
            using var request  = new HttpRequestMessage(HttpMethod.Get, URL);

            if (Authorization is not null)
                request.Headers.TryAddWithoutValidation("Authorization", Authorization);

            if (TOTP is not null)
                request.Headers.TryAddWithoutValidation("TOTP",          $"{(Byte) TOTPHTTPHeaderType.RAW} {TOTP}");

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

        /// <summary>
        /// A port nobody was listening on a moment ago.
        /// </summary>
        private static IPPort FreePort()
        {

            var listener = new TcpListener(System.Net.IPAddress.Loopback, 0);

            listener.Start();

            var port = IPPort.Parse(((System.Net.IPEndPoint) listener.LocalEndpoint).Port);

            listener.Stop();

            return port;

        }

        /// <summary>
        /// A Common API on this test's directory and the given HTTP server,
        /// which says it is on the given port.
        /// </summary>
        private CommonAPI ACommonAPI(HTTPServer  Server,
                                     IPPort      Port)

            => new (

                   OurBusinessDetails:  new BusinessDetails("GraphDefined CSO"),
                   OurCountryCode:      CountryCode.Parse("DE"),
                   OurPartyId:          Party_Id.   Parse("GEF"),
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

        /// <summary>
        /// What a request was answered: the HTTP status and the body.
        /// </summary>
        private sealed record Answer(Int32     Status,
                                     JObject?  JSON,
                                     String    Text);

        #endregion

    }

}
