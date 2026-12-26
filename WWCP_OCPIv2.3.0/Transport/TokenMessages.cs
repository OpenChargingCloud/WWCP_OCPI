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

namespace cloud.charging.open.protocols.OCPIv2_3_0
{

    /// <summary>
    /// The tokens module of OCPI over a WebSocket or SSH: what a CPO GETs from an
    /// EMSP, and what an EMSP PUTs and PATCHes at a CPO over HTTP, as messages.
    /// </summary>
    /// <remarks>
    /// Whether a token may charge right now is asked by the message
    /// AuthorizeToken: see <see cref="TokenAuthorizationMessages"/>.
    /// </remarks>
    public static class TokenMessages
    {

        #region Data

        /// <summary>
        /// A CPO asks an EMSP for its tokens.
        /// </summary>
        public const String GetTokens   = "GetTokens";

        /// <summary>
        /// An EMSP asks a CPO for the copy it has of a token.
        /// </summary>
        public const String GetToken    = "GetToken";

        /// <summary>
        /// An EMSP sends a CPO a token: new, or again.
        /// </summary>
        public const String PutToken    = "PutToken";

        /// <summary>
        /// An EMSP tells a CPO what changed at a token.
        /// </summary>
        public const String PatchToken  = "PatchToken";

        /// <summary>
        /// The version of OCPI these messages are of.
        /// </summary>
        public static String VersionLabel
            => Version.Id.ToString();

        #endregion


        #region SendGetTokens(Messaging, Destination, Query = null, ...)

        /// <summary>
        /// Ask the EMSP at the far end of a line for its tokens. It may send fewer
        /// than asked for: see <see cref="ObjectList{T}"/>.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Destination">The EMSP, as the line names it.</param>
        /// <param name="Query">Which of them: changed when, how many to skip, how many at most.</param>
        /// <param name="RequestTimeout">How long the far end is given to answer.</param>
        /// <param name="EventTrackingId">An event tracking identification.</param>
        /// <param name="CancellationToken">A token to cancel the request.</param>
        public static Task<OCPIMessageResult<ObjectList<Token>>> SendGetTokens(this OCPIMessaging  Messaging,
                                                                               NetworkingNode_Id   Destination,
                                                                               ObjectsQuery?       Query               = null,
                                                                               TimeSpan?           RequestTimeout      = null,
                                                                               EventTracking_Id?   EventTrackingId     = null,
                                                                               CancellationToken   CancellationToken   = default)

            => Messaging.Ask<ObjectList<Token>>(
                   Destination,
                   GetTokens,
                   (Query ?? new ObjectsQuery()).ToJSON(),
                   ObjectLists.ParserOf<Token>("tokens", Token.TryParse),
                   RequestTimeout,
                   EventTrackingId,
                   CancellationToken
               );

        #endregion

        #region SendGetToken(Messaging, Destination, Party, TokenId, TokenType = null, ...)

        /// <summary>
        /// Ask the CPO at the far end of a line for the copy it has of a token of
        /// this EMSP.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Destination">The CPO, as the line names it.</param>
        /// <param name="Party">Whose object it is.</param>
        /// <param name="TokenId">The token.</param>
        /// <param name="TokenType">Its type - an RFID card where none is given.</param>
        /// <param name="RequestTimeout">How long the far end is given to answer.</param>
        /// <param name="EventTrackingId">An event tracking identification.</param>
        /// <param name="CancellationToken">A token to cancel the request.</param>
        public static Task<OCPIMessageResult<Token>> SendGetToken(this OCPIMessaging  Messaging,
                                                                  NetworkingNode_Id   Destination,
                                                                  Party_Idv3          Party,
                                                                  Token_Id            TokenId,
                                                                  TokenType?          TokenType           = null,
                                                                  TimeSpan?           RequestTimeout      = null,
                                                                  EventTracking_Id?   EventTrackingId     = null,
                                                                  CancellationToken   CancellationToken   = default)

            => Messaging.Ask<Token>(
                   Destination,
                   GetToken,
                   new TokenRequest(Party, TokenId, TokenType ?? OCPI.TokenType.RFID).ToJSON(),
                   Token.TryParse,
                   RequestTimeout,
                   EventTrackingId,
                   CancellationToken
               );

        #endregion

        #region SendPutToken(Messaging, Destination, Token, ...)

        /// <summary>
        /// Send a token to the CPO at the far end of a line.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Destination">The CPO, as the line names it.</param>
        /// <param name="Token">The token.</param>
        /// <param name="RequestTimeout">How long the far end is given to answer.</param>
        /// <param name="EventTrackingId">An event tracking identification.</param>
        /// <param name="CancellationToken">A token to cancel the request.</param>
        public static Task<OCPIMessageResult> SendPutToken(this OCPIMessaging  Messaging,
                                                           NetworkingNode_Id   Destination,
                                                           Token               Token,
                                                           TimeSpan?           RequestTimeout      = null,
                                                           EventTracking_Id?   EventTrackingId     = null,
                                                           CancellationToken   CancellationToken   = default)

            => Messaging.Ask(
                   Destination,
                   PutToken,
                   Token.ToJSON(),
                   RequestTimeout,
                   EventTrackingId,
                   CancellationToken
               );

        #endregion

        #region SendPatchToken(Messaging, Destination, Party, TokenId, Patch, TokenType = null, ...)

        /// <summary>
        /// Tell the CPO at the far end of a line what changed at a token: {"valid":
        /// false, "last_updated": ...}, say.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Destination">The CPO, as the line names it.</param>
        /// <param name="Party">Whose object it is.</param>
        /// <param name="TokenId">The token.</param>
        /// <param name="Patch">What changed, with its "last_updated".</param>
        /// <param name="TokenType">Its type - an RFID card where none is given.</param>
        /// <param name="RequestTimeout">How long the far end is given to answer.</param>
        /// <param name="EventTrackingId">An event tracking identification.</param>
        /// <param name="CancellationToken">A token to cancel the request.</param>
        public static Task<OCPIMessageResult> SendPatchToken(this OCPIMessaging  Messaging,
                                                             NetworkingNode_Id   Destination,
                                                             Party_Idv3          Party,
                                                             Token_Id            TokenId,
                                                             JObject             Patch,
                                                             TokenType?          TokenType           = null,
                                                             TimeSpan?           RequestTimeout      = null,
                                                             EventTracking_Id?   EventTrackingId     = null,
                                                             CancellationToken   CancellationToken   = default)

            => Messaging.Ask(
                   Destination,
                   PatchToken,
                   new PatchTokenRequest(Party, TokenId, TokenType ?? OCPI.TokenType.RFID, Patch).ToJSON(),
                   RequestTimeout,
                   EventTrackingId,
                   CancellationToken
               );

        #endregion


        #region OnGetTokens(Messaging, TokensOf, ToJSON = null)

        /// <summary>
        /// Answer the CPOs that ask an EMSP for its tokens.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="TokensOf">All the tokens the party asking may be given.</param>
        /// <param name="ToJSON">How a token is written for the party asking.</param>
        public static void OnGetTokens(this OCPIMessaging                                                      Messaging,
                                       Func<OCPIIncomingRequest, CancellationToken, Task<IEnumerable<Token>>>  TokensOf,
                                       Func<OCPIIncomingRequest, Token, JObject>?                              ToJSON   = null)

            => Messaging.Take<ObjectsQuery>(
                   GetTokens,
                   [ Role.CPO ],
                   OwnedBy:      Role.EMSP,
                   MustBeKnown:  true,
                   ObjectsQuery.TryParse,
                   OwnerOf:      null,
                   async (request, query, cancellationToken) => {

                       return ObjectLists.ReplyWith(
                                  "tokens",
                                  await TokensOf(request, cancellationToken).ConfigureAwait(false),
                                  query,
                                  token => token.LastUpdated,
                                  token => token.Created,
                                  token => token.Id.ToString(),
                                  token => ToJSON?.Invoke(request, token) ?? token.ToJSON()
                              );

                   }
               );

        #endregion

        #region OnGetToken(Messaging, Handler)

        /// <summary>
        /// Answer the EMSPs that ask for the copy of one of their tokens here.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Handler">What is answered: the object, or that it is not known.</param>
        public static void OnGetToken(this OCPIMessaging                                                           Messaging,
                                      Func<OCPIIncomingRequest, TokenRequest, CancellationToken, Task<OCPIReply>>  Handler)

            => Messaging.Take(
                   GetToken,
                   [ Role.EMSP ],
                   OwnedBy:      Role.EMSP,
                   MustBeKnown:  true,
                   TokenRequest.TryParse,
                   token => token.Party,
                   Handler
               );

        #endregion

        #region OnPutToken(Messaging, Handler)

        /// <summary>
        /// Take the tokens EMSPs send over the lines of a node: their own alone.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Handler">What is done with it, and answered.</param>
        public static void OnPutToken(this OCPIMessaging                                                    Messaging,
                                      Func<OCPIIncomingRequest, Token, CancellationToken, Task<OCPIReply>>  Handler)

            => Messaging.Take(
                   PutToken,
                   [ Role.EMSP ],
                   OwnedBy:      Role.EMSP,
                   MustBeKnown:  true,
                   Token.TryParse,
                   token => Party_Idv3.From(token.CountryCode, token.PartyId),
                   Handler
               );

        #endregion

        #region OnPatchToken(Messaging, Handler)

        /// <summary>
        /// Take what changed at tokens, as EMSPs send it over the lines of a node: at
        /// their own alone.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Handler">What is done with it, and answered.</param>
        public static void OnPatchToken(this OCPIMessaging                                                                Messaging,
                                        Func<OCPIIncomingRequest, PatchTokenRequest, CancellationToken, Task<OCPIReply>>  Handler)

            => Messaging.Take(
                   PatchToken,
                   [ Role.EMSP ],
                   OwnedBy:      Role.EMSP,
                   MustBeKnown:  true,
                   PatchTokenRequest.TryParse,
                   patch => patch.Party,
                   Handler
               );

        #endregion

    }


    #region TokenRequest

    /// <summary>
    /// Which token is asked for.
    /// </summary>
    /// <param name="Party">Whose object it is.</param>
    /// <param name="TokenId">The token.</param>
    /// <param name="TokenType">Its type.</param>
    public sealed record TokenRequest(Party_Idv3  Party,
                                      Token_Id    TokenId,
                                      TokenType   TokenType)
    {

        #region ToJSON()

        /// <summary>
        /// The payload of the message.
        /// </summary>
        public JObject ToJSON()

            => MessageParts.Of(
                   Party,
                   new JProperty("token_uid", TokenId.  ToString()),
                   new JProperty("type",      TokenType.ToString())
               );

        #endregion

        #region TryParse(JSON, out TokenRequest, out ErrorResponse)

        /// <summary>
        /// Read the payload of the message.
        /// </summary>
        /// <param name="JSON">The payload.</param>
        /// <param name="TokenRequest">What it says.</param>
        /// <param name="ErrorResponse">Why it could not be read.</param>
        public static Boolean TryParse(JObject                                 JSON,
                                       [NotNullWhen(true)]  out TokenRequest?  TokenRequest,
                                       [NotNullWhen(false)] out String?        ErrorResponse)
        {

            TokenRequest = null;

            if (!JSON.TryReadOwner(out var party, out ErrorResponse) ||
                !JSON.TryReadId("token_uid", Token_Id.TryParse, out Token_Id tokenId, out ErrorResponse) ||
                !TryReadType(JSON, out var tokenType, out ErrorResponse))
            {
                return false;
            }

            TokenRequest = new TokenRequest(party, tokenId, tokenType);
            return true;

        }

        #endregion

        #region (internal) TryReadType(JSON, out TokenType, out ErrorResponse)

        /// <summary>
        /// The type of a token: RFID where the payload says none, as in OCPI.
        /// </summary>
        internal static Boolean TryReadType(JObject                           JSON,
                                            out TokenType                     TokenType,
                                            [NotNullWhen(false)] out String?  ErrorResponse)
        {

            TokenType      = OCPI.TokenType.RFID;
            ErrorResponse  = null;

            return JSON["type"] is null or { Type: JTokenType.Null } ||
                   JSON.TryReadId("type", OCPI.TokenType.TryParse, out TokenType, out ErrorResponse);

        }

        #endregion

    }

    #endregion

    #region PatchTokenRequest

    /// <summary>
    /// What changed at a token, as the message PatchToken says it.
    /// </summary>
    /// <param name="Party">Whose object it is.</param>
    /// <param name="TokenId">The token.</param>
    /// <param name="TokenType">Its type.</param>
    /// <param name="Patch">What changed.</param>
    public sealed record PatchTokenRequest(Party_Idv3  Party,
                                           Token_Id    TokenId,
                                           TokenType   TokenType,
                                           JObject     Patch)
    {

        #region ToJSON()

        /// <summary>
        /// The payload of the message.
        /// </summary>
        public JObject ToJSON()

            => MessageParts.Of(
                   Party,
                   new JProperty("token_uid", TokenId.  ToString()),
                   new JProperty("type",      TokenType.ToString()),
                   new JProperty("patch",     Patch)
               );

        #endregion

        #region TryParse(JSON, out PatchTokenRequest, out ErrorResponse)

        /// <summary>
        /// Read the payload of the message.
        /// </summary>
        /// <param name="JSON">The payload.</param>
        /// <param name="PatchTokenRequest">What it says.</param>
        /// <param name="ErrorResponse">Why it could not be read.</param>
        public static Boolean TryParse(JObject                                      JSON,
                                       [NotNullWhen(true)]  out PatchTokenRequest?  PatchTokenRequest,
                                       [NotNullWhen(false)] out String?             ErrorResponse)
        {

            PatchTokenRequest = null;

            if (!JSON.TryReadOwner(out var party, out ErrorResponse) ||
                !JSON.TryReadId("token_uid", Token_Id.TryParse, out Token_Id tokenId, out ErrorResponse) ||
                !TokenRequest.TryReadType(JSON, out var tokenType, out ErrorResponse) ||
                !JSON.TryReadPatch("uid", out var patch, out _, out ErrorResponse))
            {
                return false;
            }

            PatchTokenRequest = new PatchTokenRequest(party, tokenId, tokenType, patch);
            return true;

        }

        #endregion

    }

    #endregion

}
