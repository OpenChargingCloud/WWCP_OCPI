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

using System.Diagnostics.CodeAnalysis;

using Newtonsoft.Json.Linq;

using org.GraphDefined.Vanaheimr.Illias;

using cloud.charging.open.protocols.OCPI;
using cloud.charging.open.protocols.OCPI.Transport;
using cloud.charging.open.protocols.WWCP.NetworkingNode;

#endregion

namespace cloud.charging.open.protocols.OCPIv2_2_1
{

    /// <summary>
    /// OCPI real-time authorization over a WebSocket or SSH: what is a POST to
    /// {uid}/authorize of the tokens module of an EMSP over HTTP, as the message
    /// AuthorizeToken - a CPO asks the EMSP a token is of whether it may charge
    /// now, and the EMSP answers with its authorization info.
    /// </summary>
    /// <remarks>
    /// What a request over HTTP says in its URL and its headers - the token, its
    /// type, who asks and who is asked - the message says in its payload:
    /// "token_uid", "type", "from_country_code", "from_party_id",
    /// "to_country_code" and "to_party_id", as the routing headers of OCPI 2.2.1
    /// name them, and "location" for the location reference of the body - with
    /// whatever the CPO sends beside it, see BesideLocationReference.
    /// </remarks>
    public static class TokenAuthorizationMessages
    {

        #region Data

        /// <summary>
        /// A CPO asks an EMSP whether a token of it may charge now.
        /// </summary>
        public const String AuthorizeToken = "AuthorizeToken";

        /// <summary>
        /// The version of OCPI these messages are of.
        /// </summary>
        public static String VersionLabel
            => Version.Id.ToString();

        #endregion


        #region SendAuthorizeToken(Messaging, Destination, TokenId, TokenType = null, LocationReference = null, From = null, To = null, ...)

        /// <summary>
        /// Ask the EMSP at the far end of a line whether a token of it may charge
        /// now: its authorization info, or why there is none - NotFound for a
        /// token it does not know, and for a location or EVSEs it does not know,
        /// with what it allows the token in the details.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Destination">The EMSP, as the line names it.</param>
        /// <param name="TokenId">The token.</param>
        /// <param name="TokenType">The type of the token - RFID where it says nothing.</param>
        /// <param name="LocationReference">Where the CPO wants to charge.</param>
        /// <param name="From">The CPO asking.</param>
        /// <param name="To">The party of the EMSP asked.</param>
        /// <param name="RequestTimeout">How long the EMSP is given to answer.</param>
        /// <param name="EventTrackingId">An event tracking identification.</param>
        /// <param name="CancellationToken">A token to cancel the request.</param>
        /// <param name="Beside">What goes beside the location reference: fields OCPI does not know.</param>
        public static async Task<OCPIMessageResult<AuthorizationInfo>> SendAuthorizeToken(this OCPIMessaging  Messaging,
                                                                                          NetworkingNode_Id   Destination,
                                                                                          Token_Id            TokenId,
                                                                                          TokenType?          TokenType           = null,
                                                                                          LocationReference?  LocationReference   = null,
                                                                                          Party_Idv3?         From                = null,
                                                                                          Party_Idv3?         To                  = null,
                                                                                          TimeSpan?           RequestTimeout      = null,
                                                                                          EventTracking_Id?   EventTrackingId     = null,
                                                                                          CancellationToken   CancellationToken   = default,
                                                                                          JObject?            Beside              = null)

            => OCPIMessageResult<AuthorizationInfo>.Of(
                   await Messaging.SendRequest(
                             Destination,
                             VersionLabel,
                             AuthorizeToken,
                             new AuthorizeTokenRequest(
                                 TokenId,
                                 TokenType ?? OCPI.TokenType.RFID,
                                 LocationReference,
                                 From,
                                 To,
                                 Beside
                             ).ToJSON(),
                             RequestTimeout,
                             EventTrackingId,
                             CancellationToken
                         ).ConfigureAwait(false),
                   (JObject payload, out AuthorizationInfo? authorizationInfo, out String? errorResponse)
                       => AuthorizationInfo.TryParse(payload, out authorizationInfo, out errorResponse)
               );

        #endregion

        #region OnAuthorizeToken  (Messaging, Handler)

        /// <summary>
        /// Answer the real-time authorizations that come over the lines of a
        /// node: asked of an EMSP, by a CPO - a party the line says is no CPO is
        /// refused, and so is a request that cannot be read.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Handler">What is answered: the authorization info, or an error.</param>
        public static void OnAuthorizeToken(this OCPIMessaging                                                                 Messaging,
                                            Func<OCPIIncomingRequest, AuthorizeTokenRequest, CancellationToken, Task<OCPIReply>>  Handler)

            => Messaging.Handle(
                   VersionLabel,
                   AuthorizeToken,
                   (request, cancellationToken) => {

                       if (request.Party is not null &&
                           request.Party.Role != Role.CPO)
                       {
                           return Task.FromResult(OCPIReply.Error(OCPIFrameErrors.SecurityError,
                                                                  $"Only a CPO asks whether a token may charge, and {request.Party} is none!"));
                       }

                       if (!AuthorizeTokenRequest.TryParse(request.Payload, out var authorizeToken, out var errorResponse))
                           return Task.FromResult(OCPIReply.Error(OCPIFrameErrors.FormationViolation,
                                                                  $"The AuthorizeToken could not be read: {errorResponse}"));

                       return Handler(request, authorizeToken, cancellationToken);

                   }
               );

        #endregion

    }


    #region AuthorizeTokenRequest

    /// <summary>
    /// A real-time authorization, as the message AuthorizeToken asks it.
    /// </summary>
    /// <param name="TokenId">The token.</param>
    /// <param name="TokenType">The type of the token.</param>
    /// <param name="LocationReference">Where the CPO wants to charge, where it says so.</param>
    /// <param name="From">The CPO asking, where it says so.</param>
    /// <param name="To">The party of the EMSP asked, where the CPO says so.</param>
    /// <param name="Beside">What the CPO sends beside the location reference, or null. Nothing is beside a location reference that is not there.</param>
    public sealed record AuthorizeTokenRequest(Token_Id            TokenId,
                                               TokenType           TokenType,
                                               LocationReference?  LocationReference,
                                               Party_Idv3?         From,
                                               Party_Idv3?         To,
                                               JObject?            Beside   = null)
    {

        #region ToJSON()

        /// <summary>
        /// The payload of the message AuthorizeToken.
        /// </summary>
        public JObject ToJSON()

            => JSONObject.Create(

                         new JProperty("token_uid",          TokenId.  ToString()),
                         new JProperty("type",               TokenType.ToString()),

                   LocationReference.HasValue
                       ? new JProperty("location",           BesideLocationReference.With(LocationReference.Value.ToJSON(), Beside))
                       : null,

                   From.HasValue
                       ? new JProperty("from_country_code",  From.Value.CountryCode.ToString())
                       : null,

                   From.HasValue
                       ? new JProperty("from_party_id",      From.Value.PartyId.    ToString())
                       : null,

                   To.HasValue
                       ? new JProperty("to_country_code",    To.  Value.CountryCode.ToString())
                       : null,

                   To.HasValue
                       ? new JProperty("to_party_id",        To.  Value.PartyId.    ToString())
                       : null

               );

        #endregion

        #region TryParse(JSON, out AuthorizeTokenRequest, out ErrorResponse)

        /// <summary>
        /// Read the payload of the message AuthorizeToken: a token and its type -
        /// RFID where it says nothing -, and where it says so, the location and
        /// who asks whom.
        /// </summary>
        /// <param name="JSON">The payload.</param>
        /// <param name="AuthorizeTokenRequest">The real-time authorization asked for.</param>
        /// <param name="ErrorResponse">Why it could not be read.</param>
        public static Boolean TryParse(JObject                                         JSON,
                                       [NotNullWhen(true)]  out AuthorizeTokenRequest?  AuthorizeTokenRequest,
                                       [NotNullWhen(false)] out String?                 ErrorResponse)
        {

            AuthorizeTokenRequest = null;

            if (JSON["token_uid"]?.Type != JTokenType.String ||
                !Token_Id.TryParse(JSON.Value<String>("token_uid")!, out var tokenId))
            {
                ErrorResponse = "'token_uid' is missing, or no token identification!";
                return false;
            }

            var tokenType = OCPI.TokenType.RFID;

            if (JSON["type"] is JToken type &&
                (type.Type != JTokenType.String || !OCPI.TokenType.TryParse(type.Value<String>()!, out tokenType)))
            {
                ErrorResponse = "'type' is no token type!";
                return false;
            }

            LocationReference? locationReference = null;

            if (JSON["location"] is JToken location)
            {

                if (location is not JObject locationJSON)
                {
                    ErrorResponse = "'location' is no object!";
                    return false;
                }

                if (!OCPI.LocationReference.TryParse(locationJSON, out var parsedLocationReference, out var locationError))
                {
                    ErrorResponse = $"'location' is no location reference: {locationError}";
                    return false;
                }

                locationReference = parsedLocationReference;

            }

            if (!TryParseParty(JSON, "from", out var from, out ErrorResponse) ||
                !TryParseParty(JSON, "to",   out var to,   out ErrorResponse))
            {
                return false;
            }

            AuthorizeTokenRequest  = new AuthorizeTokenRequest(tokenId, tokenType, locationReference, from, to, BesideLocationReference.Of(JSON["location"] as JObject));
            ErrorResponse          = null;
            return true;

        }

        private static Boolean TryParseParty(JObject                          JSON,
                                             String                           Prefix,
                                             out Party_Idv3?                  Party,
                                             [NotNullWhen(false)] out String? ErrorResponse)
        {

            Party          = null;
            ErrorResponse  = null;

            var countryCodeText  = JSON[$"{Prefix}_country_code"];
            var partyIdText      = JSON[$"{Prefix}_party_id"];

            if (countryCodeText is null && partyIdText is null)
                return true;

            if (countryCodeText?.Type != JTokenType.String ||
                partyIdText?.    Type != JTokenType.String ||
                !CountryCode.TryParse(countryCodeText.Value<String>()!, out var countryCode) ||
                !Party_Id.   TryParse(partyIdText.    Value<String>()!, out var partyId))
            {
                ErrorResponse = $"'{Prefix}_country_code' and '{Prefix}_party_id' say no party!";
                return false;
            }

            Party = Party_Idv3.From(countryCode, partyId);
            return true;

        }

        #endregion

    }

    #endregion

}
