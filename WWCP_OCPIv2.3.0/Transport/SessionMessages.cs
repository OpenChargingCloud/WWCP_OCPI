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
    /// The sessions module of OCPI over a WebSocket or SSH: what an EMSP GETs
    /// from a CPO, what a CPO PUTs and PATCHes at an EMSP over HTTP, and the
    /// charging preferences of a driver, as messages.
    /// </summary>
    /// <remarks>
    /// A session concerns two parties: the CPO it is of, and the EMSP whose token
    /// it is of. Nobody else is given it, or sends it.
    /// </remarks>
    public static class SessionMessages
    {

        #region Data

        /// <summary>
        /// An EMSP asks a CPO for the sessions of its tokens.
        /// </summary>
        public const String GetSessions             = "GetSessions";

        /// <summary>
        /// A CPO asks an EMSP for the copy it has of a session.
        /// </summary>
        public const String GetSession              = "GetSession";

        /// <summary>
        /// A CPO sends an EMSP a session of one of its tokens, whole.
        /// </summary>
        public const String PutSession              = "PutSession";

        /// <summary>
        /// A CPO tells an EMSP what changed at a session.
        /// </summary>
        public const String PatchSession            = "PatchSession";

        /// <summary>
        /// An EMSP tells a CPO how a driver wants to charge.
        /// </summary>
        public const String SetChargingPreferences  = "SetChargingPreferences";

        /// <summary>
        /// The version of OCPI these messages are of.
        /// </summary>
        public static String VersionLabel
            => Version.Id.ToString();

        #endregion


        #region SendGetSessions(Messaging, Destination, From, To = null, Offset = null, Limit = null, ...)

        /// <summary>
        /// Ask the CPO at the far end of a line for the sessions of the tokens of
        /// this EMSP. It may send fewer than asked for: see <see
        /// cref="ObjectList{T}"/>.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Destination">The CPO, as the line names it.</param>
        /// <param name="From">Only sessions changed at or after this moment: OCPI wants it said.</param>
        /// <param name="To">Only sessions changed before this moment.</param>
        /// <param name="Offset">How many to skip.</param>
        /// <param name="Limit">How many at most.</param>
        /// <param name="RequestTimeout">How long the far end is given to answer.</param>
        /// <param name="EventTrackingId">An event tracking identification.</param>
        /// <param name="CancellationToken">A token to cancel the request.</param>
        public static Task<OCPIMessageResult<ObjectList<Session>>> SendGetSessions(this OCPIMessaging  Messaging,
                                                                                   NetworkingNode_Id   Destination,
                                                                                   DateTimeOffset      From,
                                                                                   DateTimeOffset?     To                  = null,
                                                                                   UInt64?             Offset              = null,
                                                                                   UInt64?             Limit               = null,
                                                                                   TimeSpan?           RequestTimeout      = null,
                                                                                   EventTracking_Id?   EventTrackingId     = null,
                                                                                   CancellationToken   CancellationToken   = default)

            => Messaging.Ask<ObjectList<Session>>(
                   Destination,
                   GetSessions,
                   new ObjectsQuery(From, To, Offset, Limit).ToJSON(),
                   ObjectLists.ParserOf<Session>("sessions", Session.TryParse),
                   RequestTimeout,
                   EventTrackingId,
                   CancellationToken
               );

        #endregion

        #region SendGetSession(Messaging, Destination, Party, SessionId, ...)

        /// <summary>
        /// Ask the EMSP at the far end of a line for the copy it has of a session of
        /// this CPO.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Destination">The EMSP, as the line names it.</param>
        /// <param name="Party">Whose object it is.</param>
        /// <param name="SessionId">The session.</param>
        /// <param name="RequestTimeout">How long the far end is given to answer.</param>
        /// <param name="EventTrackingId">An event tracking identification.</param>
        /// <param name="CancellationToken">A token to cancel the request.</param>
        public static Task<OCPIMessageResult<Session>> SendGetSession(this OCPIMessaging  Messaging,
                                                                      NetworkingNode_Id   Destination,
                                                                      Party_Idv3          Party,
                                                                      Session_Id          SessionId,
                                                                      TimeSpan?           RequestTimeout      = null,
                                                                      EventTracking_Id?   EventTrackingId     = null,
                                                                      CancellationToken   CancellationToken   = default)

            => Messaging.Ask<Session>(
                   Destination,
                   GetSession,
                   new SessionRequest(Party, SessionId).ToJSON(),
                   Session.TryParse,
                   RequestTimeout,
                   EventTrackingId,
                   CancellationToken
               );

        #endregion

        #region SendPutSession(Messaging, Destination, Session, ...)

        /// <summary>
        /// Send a session, whole, to the EMSP whose token it is of.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Destination">The EMSP, as the line names it.</param>
        /// <param name="Session">The session.</param>
        /// <param name="RequestTimeout">How long the far end is given to answer.</param>
        /// <param name="EventTrackingId">An event tracking identification.</param>
        /// <param name="CancellationToken">A token to cancel the request.</param>
        public static Task<OCPIMessageResult> SendPutSession(this OCPIMessaging  Messaging,
                                                             NetworkingNode_Id   Destination,
                                                             Session             Session,
                                                             TimeSpan?           RequestTimeout      = null,
                                                             EventTracking_Id?   EventTrackingId     = null,
                                                             CancellationToken   CancellationToken   = default)

            => Messaging.Ask(
                   Destination,
                   PutSession,
                   Session.ToJSON(),
                   RequestTimeout,
                   EventTrackingId,
                   CancellationToken
               );

        #endregion

        #region SendPatchSession(Messaging, Destination, Party, SessionId, Patch, ...)

        /// <summary>
        /// Tell the EMSP whose token it is of what changed at a session. Its
        /// "charging_periods" are added to those the EMSP has; everything else
        /// replaces what it has.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Destination">The EMSP, as the line names it.</param>
        /// <param name="Party">Whose object it is.</param>
        /// <param name="SessionId">The session.</param>
        /// <param name="Patch">What changed, with its "last_updated".</param>
        /// <param name="RequestTimeout">How long the far end is given to answer.</param>
        /// <param name="EventTrackingId">An event tracking identification.</param>
        /// <param name="CancellationToken">A token to cancel the request.</param>
        public static Task<OCPIMessageResult> SendPatchSession(this OCPIMessaging  Messaging,
                                                               NetworkingNode_Id   Destination,
                                                               Party_Idv3          Party,
                                                               Session_Id          SessionId,
                                                               JObject             Patch,
                                                               TimeSpan?           RequestTimeout      = null,
                                                               EventTracking_Id?   EventTrackingId     = null,
                                                               CancellationToken   CancellationToken   = default)

            => Messaging.Ask(
                   Destination,
                   PatchSession,
                   new PatchSessionRequest(Party, SessionId, Patch).ToJSON(),
                   RequestTimeout,
                   EventTrackingId,
                   CancellationToken
               );

        #endregion

        #region SendSetChargingPreferences(Messaging, Destination, Party, SessionId, ChargingPreferences, ...)

        /// <summary>
        /// Tell the CPO at the far end of a line how a driver wants to charge in a
        /// session.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Destination">The CPO, as the line names it.</param>
        /// <param name="Party">The CPO whose session it is.</param>
        /// <param name="SessionId">The session.</param>
        /// <param name="ChargingPreferences">How the driver wants to charge.</param>
        /// <param name="RequestTimeout">How long the far end is given to answer.</param>
        /// <param name="EventTrackingId">An event tracking identification.</param>
        /// <param name="CancellationToken">A token to cancel the request.</param>
        public static Task<OCPIMessageResult<ChargingPreferencesResult>> SendSetChargingPreferences(this OCPIMessaging   Messaging,
                                                                                                    NetworkingNode_Id    Destination,
                                                                                                    Party_Idv3           Party,
                                                                                                    Session_Id           SessionId,
                                                                                                    ChargingPreferences  ChargingPreferences,
                                                                                                    TimeSpan?            RequestTimeout      = null,
                                                                                                    EventTracking_Id?    EventTrackingId     = null,
                                                                                                    CancellationToken    CancellationToken   = default)

            => Messaging.Ask<ChargingPreferencesResult>(
                   Destination,
                   SetChargingPreferences,
                   new SetChargingPreferencesRequest(Party, SessionId, ChargingPreferences).ToJSON(),
                   ChargingPreferencesResult.TryParse,
                   RequestTimeout,
                   EventTrackingId,
                   CancellationToken
               );

        #endregion


        #region OnGetSessions(Messaging, SessionsOf, ToJSON = null)

        /// <summary>
        /// Answer the EMSPs that ask a CPO for the sessions of their tokens.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="SessionsOf">All the sessions the party asking may be given.</param>
        /// <param name="ToJSON">How a session is written for the party asking.</param>
        public static void OnGetSessions(this OCPIMessaging                                                        Messaging,
                                         Func<OCPIIncomingRequest, CancellationToken, Task<IEnumerable<Session>>>  SessionsOf,
                                         Func<OCPIIncomingRequest, Session, JObject>?                              ToJSON   = null)

            => Messaging.Take<ObjectsQuery>(
                   GetSessions,
                   [ Role.EMSP ],
                   OwnedBy:      Role.CPO,
                   MustBeKnown:  true,
                   ObjectsQuery.TryParse,
                   OwnerOf:      null,
                   async (request, query, cancellationToken) => {

                       if (!query.From.HasValue)
                           return MessageParts.NotAsItMustBe("The GetSessions says no 'date_from', and OCPI wants it said!");

                       return ObjectLists.ReplyWith(
                                  "sessions",
                                  await SessionsOf(request, cancellationToken).ConfigureAwait(false),
                                  query,
                                  session => session.LastUpdated,
                                  session => session.Created,
                                  session => session.Id.ToString(),
                                  session => ToJSON?.Invoke(request, session) ?? session.ToJSON()
                              );

                   }
               );

        #endregion

        #region OnGetSession(Messaging, Handler)

        /// <summary>
        /// Answer the CPOs that ask for the copy of one of their sessions here.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Handler">What is answered: the object, or that it is not known.</param>
        public static void OnGetSession(this OCPIMessaging                                                             Messaging,
                                        Func<OCPIIncomingRequest, SessionRequest, CancellationToken, Task<OCPIReply>>  Handler)

            => Messaging.Take(
                   GetSession,
                   [ Role.CPO ],
                   OwnedBy:      Role.CPO,
                   MustBeKnown:  true,
                   SessionRequest.TryParse,
                   session => session.Party,
                   Handler
               );

        #endregion

        #region OnPutSession(Messaging, Handler)

        /// <summary>
        /// Take the sessions CPOs send over the lines of a node: of their own alone.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Handler">What is done with it, and answered.</param>
        public static void OnPutSession(this OCPIMessaging                                                      Messaging,
                                        Func<OCPIIncomingRequest, Session, CancellationToken, Task<OCPIReply>>  Handler)

            => Messaging.Take(
                   PutSession,
                   [ Role.CPO ],
                   OwnedBy:      Role.CPO,
                   MustBeKnown:  false,
                   Session.TryParse,
                   session => Party_Idv3.From(session.CountryCode, session.PartyId),
                   Handler
               );

        #endregion

        #region OnPatchSession(Messaging, Handler)

        /// <summary>
        /// Take what changed at sessions, as CPOs send it over the lines of a node:
        /// at their own alone.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Handler">What is done with it, and answered.</param>
        public static void OnPatchSession(this OCPIMessaging                                                                  Messaging,
                                          Func<OCPIIncomingRequest, PatchSessionRequest, CancellationToken, Task<OCPIReply>>  Handler)

            => Messaging.Take(
                   PatchSession,
                   [ Role.CPO ],
                   OwnedBy:      Role.CPO,
                   MustBeKnown:  false,
                   PatchSessionRequest.TryParse,
                   patch => patch.Party,
                   Handler
               );

        #endregion

        #region OnSetChargingPreferences(Messaging, Handler)

        /// <summary>
        /// Take how drivers want to charge, as their EMSPs send it over the lines of
        /// a node.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Handler">What is done with it, and answered: a ChargingPreferencesResult.</param>
        public static void OnSetChargingPreferences(this OCPIMessaging                                                                            Messaging,
                                                    Func<OCPIIncomingRequest, SetChargingPreferencesRequest, CancellationToken, Task<OCPIReply>>  Handler)

            => Messaging.Take(
                   SetChargingPreferences,
                   [ Role.EMSP ],
                   OwnedBy:      Role.CPO,
                   MustBeKnown:  true,
                   SetChargingPreferencesRequest.TryParse,
                   preferences => preferences.Party,
                   Handler
               );

        #endregion

    }


    #region SessionRequest

    /// <summary>
    /// Which session is asked for.
    /// </summary>
    /// <param name="Party">Whose object it is.</param>
    /// <param name="SessionId">The session.</param>
    public sealed record SessionRequest(Party_Idv3  Party,
                                        Session_Id  SessionId)
    {

        #region ToJSON()

        /// <summary>
        /// The payload of the message.
        /// </summary>
        public JObject ToJSON()

            => MessageParts.Of(
                   Party,
                   new JProperty("session_id", SessionId.ToString())
               );

        #endregion

        #region TryParse(JSON, out SessionRequest, out ErrorResponse)

        /// <summary>
        /// Read the payload of the message.
        /// </summary>
        /// <param name="JSON">The payload.</param>
        /// <param name="SessionRequest">What it says.</param>
        /// <param name="ErrorResponse">Why it could not be read.</param>
        public static Boolean TryParse(JObject                                   JSON,
                                       [NotNullWhen(true)]  out SessionRequest?  SessionRequest,
                                       [NotNullWhen(false)] out String?          ErrorResponse)
        {

            SessionRequest = null;

            if (!JSON.TryReadOwner(out var party, out ErrorResponse) ||
                !JSON.TryReadId("session_id", Session_Id.TryParse, out Session_Id sessionId, out ErrorResponse))
            {
                return false;
            }

            SessionRequest = new SessionRequest(party, sessionId);
            return true;

        }

        #endregion

    }

    #endregion

    #region PatchSessionRequest

    /// <summary>
    /// What changed at a session, as the message PatchSession says it.
    /// </summary>
    /// <param name="Party">Whose object it is.</param>
    /// <param name="SessionId">The session.</param>
    /// <param name="Patch">What changed.</param>
    public sealed record PatchSessionRequest(Party_Idv3  Party,
                                             Session_Id  SessionId,
                                             JObject     Patch)
    {

        #region ToJSON()

        /// <summary>
        /// The payload of the message.
        /// </summary>
        public JObject ToJSON()

            => MessageParts.Of(
                   Party,
                   new JProperty("session_id", SessionId.ToString()),
                   new JProperty("patch",      Patch)
               );

        #endregion

        #region TryParse(JSON, out PatchSessionRequest, out ErrorResponse)

        /// <summary>
        /// Read the payload of the message.
        /// </summary>
        /// <param name="JSON">The payload.</param>
        /// <param name="PatchSessionRequest">What it says.</param>
        /// <param name="ErrorResponse">Why it could not be read.</param>
        public static Boolean TryParse(JObject                                        JSON,
                                       [NotNullWhen(true)]  out PatchSessionRequest?  PatchSessionRequest,
                                       [NotNullWhen(false)] out String?               ErrorResponse)
        {

            PatchSessionRequest = null;

            if (!JSON.TryReadOwner(out var party, out ErrorResponse) ||
                !JSON.TryReadId("session_id", Session_Id.TryParse, out Session_Id sessionId, out ErrorResponse) ||
                !JSON.TryReadPatch("id", out var patch, out _, out ErrorResponse))
            {
                return false;
            }

            PatchSessionRequest = new PatchSessionRequest(party, sessionId, patch);
            return true;

        }

        #endregion

    }

    #endregion

    #region SetChargingPreferencesRequest

    /// <summary>
    /// How a driver wants to charge in a session, as the message
    /// SetChargingPreferences says it.
    /// </summary>
    /// <param name="Party">The CPO whose session it is.</param>
    /// <param name="SessionId">The session.</param>
    /// <param name="ChargingPreferences">How the driver wants to charge.</param>
    public sealed record SetChargingPreferencesRequest(Party_Idv3           Party,
                                                       Session_Id           SessionId,
                                                       ChargingPreferences  ChargingPreferences)
    {

        #region ToJSON()

        /// <summary>
        /// The payload of the message.
        /// </summary>
        public JObject ToJSON()

            => MessageParts.Of(
                   Party,
                   new JProperty("session_id",           SessionId.ToString()),
                   new JProperty("charging_preferences", ChargingPreferences.ToJSON())
               );

        #endregion

        #region TryParse(JSON, out SetChargingPreferencesRequest, out ErrorResponse)

        /// <summary>
        /// Read the payload of the message.
        /// </summary>
        /// <param name="JSON">The payload.</param>
        /// <param name="SetChargingPreferencesRequest">What it says.</param>
        /// <param name="ErrorResponse">Why it could not be read.</param>
        public static Boolean TryParse(JObject                                                  JSON,
                                       [NotNullWhen(true)]  out SetChargingPreferencesRequest?  SetChargingPreferencesRequest,
                                       [NotNullWhen(false)] out String?                         ErrorResponse)
        {

            SetChargingPreferencesRequest = null;

            if (!JSON.TryReadOwner(out var party, out ErrorResponse) ||
                !JSON.TryReadId("session_id", Session_Id.TryParse, out Session_Id sessionId, out ErrorResponse) ||
                !JSON.TryReadObject("charging_preferences", OCPIv2_3_0.ChargingPreferences.TryParse, out ChargingPreferences? chargingPreferences, out ErrorResponse))
            {
                return false;
            }

            SetChargingPreferencesRequest = new SetChargingPreferencesRequest(party, sessionId, chargingPreferences);
            return true;

        }

        #endregion

    }

    #endregion

    #region ChargingPreferencesResult

    /// <summary>
    /// What a CPO says to how a driver wants to charge: the answer to the
    /// message SetChargingPreferences, OCPI's ChargingPreferencesResponse.
    /// </summary>
    /// <param name="Result">Whether the EVSE will try to do so, or why not.</param>
    public sealed record ChargingPreferencesResult(ChargingPreferencesResponses Result)
    {

        #region ToJSON()

        /// <summary>
        /// The answer as it goes over the line.
        /// </summary>
        public JObject ToJSON()

            => new (
                   new JProperty("result",  Result.ToString())
               );

        #endregion

        #region TryParse(JSON, out ChargingPreferencesResult, out ErrorResponse)

        /// <summary>
        /// Read the answer.
        /// </summary>
        /// <param name="JSON">The answer.</param>
        /// <param name="ChargingPreferencesResult">What it says.</param>
        /// <param name="ErrorResponse">Why it could not be read.</param>
        public static Boolean TryParse(JObject                                             JSON,
                                       [NotNullWhen(true)]  out ChargingPreferencesResult?  ChargingPreferencesResult,
                                       [NotNullWhen(false)] out String?                     ErrorResponse)
        {

            // By its name alone: Enum.TryParse takes a number as well.
            foreach (var result in Enum.GetValues<ChargingPreferencesResponses>())
            {
                if (JSON["result"]?.Type == JTokenType.String &&
                    JSON.Value<String>("result") == result.ToString())
                {
                    ChargingPreferencesResult  = new ChargingPreferencesResult(result);
                    ErrorResponse              = null;
                    return true;
                }
            }

            ChargingPreferencesResult  = null;
            ErrorResponse              = "'result' is missing, or no answer to charging preferences!";
            return false;

        }

        #endregion

    }

    #endregion

}
