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

using Newtonsoft.Json.Linq;

using cloud.charging.open.protocols.OCPI;

#endregion

namespace cloud.charging.open.protocols.OCPIv2_3_0.UnitTests.EMSPTests
{

    /// <summary>
    /// A CPO asks EMSP #1 to authorize a token of EMSP #1's.
    /// </summary>
    /// <remarks>
    /// OCPI says of the type of the token: "Default if omitted: RFID". The
    /// EMSP compared the type of its token with no type at all where a CPO
    /// left it out, and every token was unknown to it. And what EMSP #1 allows
    /// from its own tokens, a filter of its own may take back.
    /// </remarks>
    [TestFixture]
    public class TokenAuthorizeTests : ANodeTests
    {

        #region Data

        private static readonly Token_Id tokenId = Token_Id.Parse("11223344");

        #endregion


        #region AnRFIDTokenIsAuthorizedWhereItsTypeIsLeftOut()

        [Test]
        public async Task AnRFIDTokenIsAuthorizedWhereItsTypeIsLeftOut()
        {

            var response = await Authorize(null);

            Assert.Multiple(() => {
                Assert.That(response.HTTPResponse?.HTTPStatusCode.Code, Is.EqualTo(200),  response.StatusMessage);
                Assert.That(response.StatusCode.Value,                  Is.EqualTo(1000), response.StatusMessage);
                Assert.That(response.Data?.Allowed,                     Is.EqualTo(AllowedType.ALLOWED));
            });

        }

        #endregion

        #region AnRFIDTokenIsAuthorizedAsAnRFIDToken()

        [Test]
        public async Task AnRFIDTokenIsAuthorizedAsAnRFIDToken()
        {

            var response = await Authorize(TokenType.RFID);

            Assert.Multiple(() => {
                Assert.That(response.HTTPResponse?.HTTPStatusCode.Code, Is.EqualTo(200),  response.StatusMessage);
                Assert.That(response.StatusCode.Value,                  Is.EqualTo(1000), response.StatusMessage);
                Assert.That(response.Data?.Allowed,                     Is.EqualTo(AllowedType.ALLOWED));
            });

        }

        #endregion

        #region AnRFIDTokenIsUnknownAsAnAppUser()

        [Test]
        public async Task AnRFIDTokenIsUnknownAsAnAppUser()
        {

            var response = await Authorize(TokenType.APP_USER);

            Assert.Multiple(() => {
                Assert.That(response.HTTPResponse?.HTTPStatusCode.Code, Is.EqualTo(404));
                Assert.That(response.StatusMessage,                     Is.EqualTo("Unknown token!"));
            });

        }

        #endregion

        #region AFilterTakesAnAuthorizationBack()

        /// <summary>
        /// A filter on the authorizations EMSP #1 answers from its own tokens
        /// takes one back - asked with the token, and with the party asked.
        /// </summary>
        [Test]
        public async Task AFilterTakesAnAuthorizationBack()
        {

            TokenStatus? asked    = null;
            Party_Idv3?  askedTo  = null;

            var response = await Authorize(TokenType.RFID,
                                            Filter: (from, to, tokenStatus, location, cancellationToken) => {
                                                asked    = tokenStatus;
                                                askedTo  = to;
                                                return Task.FromResult<AllowedType?>(AllowedType.NOT_ALLOWED);
                                            });

            Assert.Multiple(() => {
                Assert.That(response.StatusCode.Value,  Is.EqualTo(1000), response.StatusMessage);
                Assert.That(response.Data?.Allowed,     Is.EqualTo(AllowedType.NOT_ALLOWED), "The filter did not take the authorization back.");
                Assert.That(asked?.Token.Id,            Is.EqualTo(tokenId));
                Assert.That(asked?.Status,              Is.EqualTo(AllowedType.ALLOWED));
                Assert.That(askedTo,                    Is.Not.Null);
            });

        }

        #endregion

        #region AFilterThatSaysNothingLeavesItAsItIs()

        /// <summary>
        /// A filter that answers null leaves the authorization as the token
        /// has it.
        /// </summary>
        [Test]
        public async Task AFilterThatSaysNothingLeavesItAsItIs()
        {

            var response = await Authorize(TokenType.RFID,
                                           Filter: (from, to, tokenStatus, location, cancellationToken) => Task.FromResult<AllowedType?>(null));

            Assert.That(response.Data?.Allowed, Is.EqualTo(AllowedType.ALLOWED), response.StatusMessage);

        }

        #endregion

        #region AFilterNeverAllowsWhatTheTokenDoesNot()

        /// <summary>
        /// A blocked token stays blocked whatever a filter says: a filter
        /// narrows, and is not even asked where there is nothing to narrow.
        /// </summary>
        [Test]
        public async Task AFilterNeverAllowsWhatTheTokenDoesNot()
        {

            var asked = false;

            var response = await Authorize(TokenType.RFID,
                                           Status: AllowedType.BLOCKED,
                                           Filter: (from, to, tokenStatus, location, cancellationToken) => {
                                               asked = true;
                                               return Task.FromResult<AllowedType?>(AllowedType.ALLOWED);
                                           });

            Assert.Multiple(() => {
                Assert.That(response.Data?.Allowed,  Is.EqualTo(AllowedType.BLOCKED), "A filter allowed a blocked token.");
                Assert.That(asked,                   Is.False, "A filter was asked of a token that is not allowed anyway.");
            });

        }

        #endregion

        #region OnlyWhatIsAllowedHasAReference(Status)

        /// <summary>
        /// An authorization has a reference, which the CPO names in the session
        /// and the charge detail record. A refusal has none.
        /// </summary>
        [TestCase("ALLOWED")]
        [TestCase("BLOCKED")]
        [TestCase("NOT_ALLOWED")]
        public async Task OnlyWhatIsAllowedHasAReference(String Status)
        {

            var response = await Authorize(TokenType.RFID, Status: AllowedType.Parse(Status));

            Assert.Multiple(() => {
                Assert.That(response.Data?.Allowed,                          Is.EqualTo(AllowedType.Parse(Status)), response.StatusMessage);
                Assert.That(response.Data?.AuthorizationReference.HasValue,  Is.EqualTo(Status == "ALLOWED"));
            });

        }

        #endregion

        #region AFilterThatFailsAllowsNothing()

        /// <summary>
        /// A filter that throws allows nothing.
        /// </summary>
        [Test]
        public async Task AFilterThatFailsAllowsNothing()
        {

            var response = await Authorize(TokenType.RFID,
                                           Filter: (from, to, tokenStatus, location, cancellationToken) => throw new InvalidOperationException("The filter's own store is down."));

            Assert.That(response.Data?.Allowed, Is.EqualTo(AllowedType.NOT_ALLOWED), response.StatusMessage);

        }

        #endregion

        #region ATokenOfNobodyIsAnsweredByWhoKnowsIt()

        /// <summary>
        /// A token that is none of EMSP #1's is asked of whoever may know it,
        /// with who asks, where, and what the CPO sent beside the location -
        /// the location reference itself is not overwritten by it.
        /// </summary>
        [Test]
        public async Task ATokenOfNobodyIsAnsweredByWhoKnowsIt()
        {

            Party_Idv3?         askedBy    = null;
            LocationReference?  askedAt    = null;
            JObject?            askedWith  = null;

            var response = await AuthorizeUnknown(
                                     (from, to, token, type, location, beside, cancellationToken) => {
                                         askedBy    = from;
                                         askedAt    = location;
                                         askedWith  = beside;
                                         return Task.FromResult<EMSP_HTTPAPI.TokenAuthorization?>(
                                                    new EMSP_HTTPAPI.TokenAuthorization(
                                                        new AuthorizationInfo(
                                                            AllowedType.ALLOWED,
                                                            Location:                location,
                                                            AuthorizationReference:  AuthorizationReference.Parse("ref-1")
                                                        ),
                                                        null
                                                    )
                                                );
                                     },
                                     Beside: new JObject(
                                                 new JProperty("charging_ticket",  "dGlja2V0"),
                                                 new JProperty("location_id",      "ANOTHER")
                                             )
                                 );

            Assert.Multiple(() => {
                Assert.That(response.StatusCode.Value,                             Is.EqualTo(1000), response.StatusMessage);
                Assert.That(response.Data?.Allowed,                                Is.EqualTo(AllowedType.ALLOWED));
                Assert.That(response.Data?.AuthorizationReference?.ToString(),     Is.EqualTo("ref-1"));
                Assert.That(askedBy,                                               Is.Not.Null, "Who asks was not told.");
                Assert.That(askedAt?.LocationId.ToString(),                        Is.EqualTo("LOC-1"));
                Assert.That(askedWith?.Properties().Select(field => field.Name),   Is.EqualTo(new[] { "charging_ticket" }));
                Assert.That(askedWith?.Value<String>("charging_ticket"),           Is.EqualTo("dGlja2V0"));
            });

        }

        #endregion

        #region ATokenNobodyKnowsStaysUnknown()

        /// <summary>
        /// Where nobody else knows the token, it is unknown.
        /// </summary>
        [Test]
        public async Task ATokenNobodyKnowsStaysUnknown()
        {

            var response = await AuthorizeUnknown((from, to, token, type, location, beside, cancellationToken)
                                                      => Task.FromResult<EMSP_HTTPAPI.TokenAuthorization?>(null));

            Assert.Multiple(() => {
                Assert.That(response.HTTPResponse?.HTTPStatusCode.Code,  Is.EqualTo(404));
                Assert.That(response.StatusMessage,                      Is.EqualTo("Unknown token!"));
            });

        }

        #endregion

        #region WhoFailsToKnowATokenAllowsNothing()

        /// <summary>
        /// Whoever is asked for a token and throws allows nothing.
        /// </summary>
        [Test]
        public async Task WhoFailsToKnowATokenAllowsNothing()
        {

            var response = await AuthorizeUnknown((from, to, token, type, location, beside, cancellationToken)
                                                      => throw new InvalidOperationException("Its own store is down."));

            Assert.That(response.Data?.Allowed, Is.EqualTo(AllowedType.NOT_ALLOWED), response.StatusMessage);

        }

        #endregion

        #region ATokenOfTheEMSPIsAskedOfNobodyElse()

        /// <summary>
        /// A token EMSP #1 has is answered by EMSP #1: nobody else is asked.
        /// </summary>
        [Test]
        public async Task ATokenOfTheEMSPIsAskedOfNobodyElse()
        {

            var asked = false;

            emsp1EMSPAPI!.OnUnknownTokenAuthorization += (from, to, token, type, location, beside, cancellationToken) => {
                asked = true;
                return Task.FromResult<EMSP_HTTPAPI.TokenAuthorization?>(null);
            };

            var response = await Authorize(TokenType.RFID, Status: AllowedType.BLOCKED);

            Assert.Multiple(() => {
                Assert.That(response.Data?.Allowed,  Is.EqualTo(AllowedType.BLOCKED));
                Assert.That(asked,                   Is.False);
            });

        }

        #endregion

        #region TheMessageOverALineCarriesWhatIsBesideTheLocation()

        /// <summary>
        /// The message AuthorizeToken carries what is beside the location
        /// reference as HTTP does, and nothing where nothing is.
        /// </summary>
        [Test]
        public void TheMessageOverALineCarriesWhatIsBesideTheLocation()
        {

            var location  = new LocationReference(Location_Id.Parse("LOC-1"));
            var with      = new AuthorizeTokenRequest(tokenId, TokenType.APP_USER, location, null, null, new JObject(new JProperty("charging_ticket", "dGlja2V0"))).ToJSON();
            var without   = new AuthorizeTokenRequest(tokenId, TokenType.APP_USER, location, null, null).ToJSON();

            Assert.Multiple(() => {

                Assert.That(AuthorizeTokenRequest.TryParse(with,    out var one, out var error),   Is.True, error);
                Assert.That(one?.LocationReference?.LocationId.ToString(),                         Is.EqualTo("LOC-1"));
                Assert.That(one?.Beside?.ToString(Newtonsoft.Json.Formatting.None),                Is.EqualTo("{\"charging_ticket\":\"dGlja2V0\"}"));

                Assert.That(AuthorizeTokenRequest.TryParse(without, out var two, out error),       Is.True, error);
                Assert.That(two?.Beside,                                                           Is.Null);

            });

        }

        #endregion


        #region (private) Authorize(Type, Status = ALLOWED, Filter = null)

        /// <summary>
        /// EMSP #1 has an RFID token, which the CPO asks it to authorize -
        /// with the given type, or none.
        /// </summary>
        private async Task<OCPIResponse<AuthorizationInfo>> Authorize(TokenType?                                       Type,
                                                                      AllowedType?                                     Status   = null,
                                                                      EMSP_HTTPAPI.OnLocalTokenAuthorizationDelegate?  Filter   = null)
        {

            var added = await emsp1CommonAPI!.AddToken(
                                  new Token(
                                      CountryCode.Parse("DE"),
                                      Party_Id.   Parse("GDF"),
                                      tokenId,
                                      TokenType.RFID,
                                      Contract_Id.Parse("DE-GDF-C12345678-X"),
                                      "GraphDefined CA",
                                      true,
                                      WhitelistType.NEVER
                                  ),
                                  Status ?? AllowedType.ALLOWED
                              );

            Assert.That(added.IsSuccess, Is.True, $"EMSP #1 could not add its token: {added.ErrorResponse}");

            if (Filter is not null)
                emsp1EMSPAPI!.OnLocalTokenAuthorization += Filter;

            var emsp = cpoCPOAPI?.GetEMSPClient(
                           CountryCode: CountryCode.Parse("DE"),
                           PartyId:     Party_Id.   Parse("GDF")
                       );

            Assert.That(emsp, Is.Not.Null);

            return await emsp!.PostToken(tokenId, Type);

        }

        #endregion

        #region (private) AuthorizeUnknown(WhoKnows, Beside = null)

        /// <summary>
        /// The CPO asks for a token EMSP #1 does not have, at a location, and
        /// with something beside it.
        /// </summary>
        private async Task<OCPIResponse<AuthorizationInfo>> AuthorizeUnknown(EMSP_HTTPAPI.OnUnknownTokenAuthorizationDelegate  WhoKnows,
                                                                             JObject?                                          Beside   = null)
        {

            emsp1EMSPAPI!.OnUnknownTokenAuthorization += WhoKnows;

            var emsp = cpoCPOAPI?.GetEMSPClient(
                           CountryCode: CountryCode.Parse("DE"),
                           PartyId:     Party_Id.   Parse("GDF")
                       );

            Assert.That(emsp, Is.Not.Null);

            return await emsp!.PostToken(
                             Token_Id.Parse("0123456789abcdef0123456789abcdef"),
                             TokenType.APP_USER,
                             new LocationReference(Location_Id.Parse("LOC-1")),
                             Beside: Beside
                         );

        }

        #endregion

    }

}
