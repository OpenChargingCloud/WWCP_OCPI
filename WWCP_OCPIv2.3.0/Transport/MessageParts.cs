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

using System.Globalization;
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
    /// Read the payload of a message.
    /// </summary>
    /// <typeparam name="T">What the message says.</typeparam>
    /// <param name="JSON">The payload.</param>
    /// <param name="Data">What it says.</param>
    /// <param name="ErrorResponse">Why it could not be read.</param>
    internal delegate Boolean PayloadParser<T>(JObject                          JSON,
                                               [NotNullWhen(true)]  out T?      Data,
                                               [NotNullWhen(false)] out String?  ErrorResponse)
        where T : class;

    /// <summary>
    /// Read an identification.
    /// </summary>
    internal delegate Boolean IdParser<TId>(String Text, out TId Id)
        where TId : struct;


    /// <summary>
    /// What all the messages of OCPI 2.3.0 over a WebSocket or SSH have in
    /// common: who may ask, whose objects are meant, how ids and patches are
    /// in a payload, and how an error says the status code of OCPI.
    /// </summary>
    internal static class MessageParts
    {

        #region Data

        /// <summary>
        /// The version of OCPI these messages are of.
        /// </summary>
        public static String VersionLabel
            => Version.Id.ToString();

        /// <summary>
        /// How far ahead of the clock here a "last_updated" may be: clocks differ
        /// a little, and what is further ahead comes from a wrong one (OCPI over
        /// WebSocket and SSH, section 10.6).
        /// </summary>
        public static readonly TimeSpan MaxAhead = TimeSpan.FromMinutes(5);

        /// <summary>
        /// Where in a payload there are objects that say when they were changed:
        /// what is sent on its own, and what is within a location or an EVSE.
        /// </summary>
        private static readonly String[] objectsWithin = [ "evse", "evses", "connector", "connectors", "patch", "token" ];

        #endregion


        #region Ask (Messaging, Destination, Action, Payload, ...)

        /// <summary>
        /// Send a request that is answered with yes alone.
        /// </summary>
        public static Task<OCPIMessageResult> Ask(this OCPIMessaging  Messaging,
                                                  NetworkingNode_Id   Destination,
                                                  String              Action,
                                                  JObject             Payload,
                                                  TimeSpan?           RequestTimeout,
                                                  EventTracking_Id?   EventTrackingId,
                                                  CancellationToken   CancellationToken)

            => Messaging.SendRequest(
                   Destination,
                   VersionLabel,
                   Action,
                   Payload,
                   RequestTimeout,
                   EventTrackingId,
                   CancellationToken
               );

        /// <summary>
        /// Send a request that is answered with an object.
        /// </summary>
        public static async Task<OCPIMessageResult<T>> Ask<T>(this OCPIMessaging   Messaging,
                                                              NetworkingNode_Id    Destination,
                                                              String               Action,
                                                              JObject              Payload,
                                                              OCPIAnswerParser<T>  Parser,
                                                              TimeSpan?            RequestTimeout,
                                                              EventTracking_Id?    EventTrackingId,
                                                              CancellationToken    CancellationToken)

            => OCPIMessageResult<T>.Of(
                   await Messaging.SendRequest(
                             Destination,
                             VersionLabel,
                             Action,
                             Payload,
                             RequestTimeout,
                             EventTrackingId,
                             CancellationToken
                         ).ConfigureAwait(false),
                   Parser
               );

        #endregion

        #region Take(Messaging, Action, AskedBy, OwnedBy, Parser, OwnerOf, Handler)

        /// <summary>
        /// Take a request: from a party of one of the given roles alone, one
        /// that can be read, and - of a party of the role these objects are
        /// owned by - about its own objects alone. A line that says of no party
        /// is refused: nobody could say whether what it changes is its own. And
        /// so is an object that was changed in the future.
        /// </summary>
        /// <typeparam name="T">What the message says.</typeparam>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Action">The action.</param>
        /// <param name="AskedBy">The roles that may ask.</param>
        /// <param name="OwnedBy">The role such objects are owned by.</param>
        /// <param name="Parser">What reads the payload.</param>
        /// <param name="OwnerOf">Whose object it is about - or null, where it is about none.</param>
        /// <param name="Handler">What is done with it, and answered.</param>
        public static void Take<T>(this OCPIMessaging                                                Messaging,
                                   String                                                            Action,
                                   IReadOnlyCollection<Role>                                         AskedBy,
                                   Role                                                              OwnedBy,
                                   PayloadParser<T>                                                  Parser,
                                   Func<T, Party_Idv3>?                                              OwnerOf,
                                   Func<OCPIIncomingRequest, T, CancellationToken, Task<OCPIReply>>  Handler)

            where T : class

            => Messaging.Handle(
                   VersionLabel,
                   Action,
                   (request, cancellationToken) => {

                       if (request.Party is null)
                           return Task.FromResult(OCPIReply.Error(OCPIFrameErrors.SecurityError,
                                                                  $"The line says of no party, and '{Action}' is answered only to a party that is known!"));

                       if (!AskedBy.Contains(request.Party.Role))
                           return Task.FromResult(OCPIReply.Error(OCPIFrameErrors.SecurityError,
                                                                  $"'{Action}' is only for {String.Join(" or ", AskedBy)}, and {request.Party} is none!"));

                       if (SaysItIsOfAnother(request.Payload, request.Party.Id))
                           return Task.FromResult(OCPIReply.Error(OCPIFrameErrors.SecurityError,
                                                                  $"The line is of '{request.Party.Id}', and the '{Action}' says it is from another party!"));

                       if (!Parser(request.Payload, out var data, out var errorResponse))
                           return Task.FromResult(NotAsItMustBe($"The {Action} could not be read: {errorResponse}"));

                       if (request.Party.Role == OwnedBy &&
                           OwnerOf is not null &&
                           OwnerOf(data) != request.Party.Id)
                       {
                           return Task.FromResult(OCPIReply.Error(OCPIFrameErrors.SecurityError,
                                                                  $"The line is of '{request.Party.Id}', and the '{Action}' about an object of '{OwnerOf(data)}'!"));
                       }

                       if (NewsFromTheFuture(request.Payload) is { } fromTheFuture)
                           return Task.FromResult(fromTheFuture);

                       return Handler(request, data, cancellationToken);

                   }
               );

        #endregion


        #region (private) SaysItIsOfAnother(Payload, Party)

        /// <summary>
        /// Whether a payload says by "from_country_code" and "from_party_id" that
        /// it is of another party than the one the line is of.
        /// </summary>
        private static Boolean SaysItIsOfAnother(JObject     Payload,
                                                 Party_Idv3  Party)

            => (Payload["from_country_code"] is not (null or { Type: JTokenType.Null }) ||
                Payload["from_party_id"]     is not (null or { Type: JTokenType.Null })) &&

               !(CountryCode.TryParse(Payload["from_country_code"]?.ToString() ?? "", out var countryCode) &&
                 Party_Id.   TryParse(Payload["from_party_id"]?.    ToString() ?? "", out var partyId)     &&
                 Party_Idv3.From(countryCode, partyId) == Party);

        #endregion

        #region NotAsItMustBe(Description) / NotKnown(Description, StatusCode)

        /// <summary>
        /// The payload is not as it must be: OCPI's 2001.
        /// </summary>
        public static OCPIReply NotAsItMustBe(String Description)

            => OCPIReply.Error(
                   OCPIFrameErrors.FormationViolation,
                   Description,
                   Details(StatusCode.ClientErrors.InvalidOrMissingParameters)
               );

        /// <summary>
        /// What was asked for or named is not known here.
        /// </summary>
        public static OCPIReply NotKnown(String      Description,
                                         StatusCode  StatusCode)

            => OCPIReply.Error(
                   OCPIFrameErrors.NotFound,
                   Description,
                   Details(StatusCode)
               );

        private static JObject Details(StatusCode StatusCode)

            => new (
                   new JProperty("status_code",  StatusCode.Value)
               );

        #endregion

        #region NewsFromTheFuture(Payload)

        /// <summary>
        /// The refusal of a payload with an object that was changed more than
        /// <see cref="MaxAhead"/> after now, or null, where there is none. Taken,
        /// it would keep back every later change of this object until its time
        /// has come, as older news.
        /// </summary>
        /// <param name="Payload">The payload, as it was sent.</param>
        public static OCPIReply? NewsFromTheFuture(JObject Payload)
        {

            var latest = Timestamp.Now + MaxAhead;

            DateTimeOffset? Ahead(JToken? JSON)
                => JSON switch {
                       JArray  list  => list.Select(Ahead).FirstOrDefault(ahead => ahead.HasValue),
                       JObject json  => json["last_updated"].IsAMoment(out var lastUpdated) && lastUpdated > latest
                                            ? lastUpdated
                                            : objectsWithin.Select(name => Ahead(json[name])).FirstOrDefault(ahead => ahead.HasValue),
                       _             => null
                   };

            return Ahead(Payload) is DateTimeOffset moment
                       ? NotAsItMustBe($"'last_updated' is {moment.ToISO8601()}, more than {MaxAhead.TotalMinutes} minutes ahead of the clock here!")
                       : null;

        }

        #endregion

        #region AnswerToOldNews(AllowDowngrades, LastUpdated, Known, SaysTheSame, What)

        /// <summary>
        /// The answer to a change that brings nothing new, or null, where it
        /// is new: one older than what is known is ignored, and answered as if
        /// it had been taken; one as old that says the same is a repeat, whose
        /// first answer was lost - and one as old that says something else is
        /// refused, as nobody could say which of the two is right.
        /// </summary>
        /// <param name="AllowDowngrades">Whether older objects may replace newer ones here.</param>
        /// <param name="LastUpdated">When the object was changed, as the change says it.</param>
        /// <param name="Known">When the object known here was changed; null where there is none.</param>
        /// <param name="SaysTheSame">Whether the change says what is known already.</param>
        /// <param name="What">What is changed, for people.</param>
        public static OCPIReply? AnswerToOldNews(Boolean          AllowDowngrades,
                                                 DateTimeOffset   LastUpdated,
                                                 DateTimeOffset?  Known,
                                                 Func<Boolean>    SaysTheSame,
                                                 String           What)
        {

            if (AllowDowngrades || !Known.HasValue)
                return null;

            // As they are written, to the millisecond.
            var age = String.CompareOrdinal(LastUpdated.ToISO8601(), Known.Value.ToISO8601());

            return age > 0             ? null
                 : age < 0             ? OCPIReply.Answer()
                 : SaysTheSame()       ? OCPIReply.Answer()
                 : NotAsItMustBe($"{What} is known with the same 'last_updated', and says something else!");

        }

        #endregion

        #region SaysTheSame(JSON1, JSON2)

        /// <summary>
        /// Whether two objects say the same - whenever they were made: that is
        /// no property of OCPI, and a side that does not know it makes it up.
        /// </summary>
        public static Boolean SaysTheSame(JObject JSON1,
                                          JObject JSON2)
        {

            static JObject WithoutCreated(JObject JSON)
            {

                var json = (JObject) JSON.DeepClone();

                foreach (var created in json.Descendants().OfType<JProperty>().Where(property => property.Name == "created").ToArray())
                    created.Remove();

                return json;

            }

            return JToken.DeepEquals(WithoutCreated(JSON1), WithoutCreated(JSON2));

        }

        #endregion


        #region Of(Party, Properties)

        /// <summary>
        /// A payload about an object of the given party.
        /// </summary>
        public static JObject Of(Party_Idv3           Party,
                                 params JProperty?[]  Properties)
        {

            var json = new JObject(
                           new JProperty("country_code",  Party.CountryCode.ToString()),
                           new JProperty("party_id",      Party.PartyId.    ToString())
                       );

            foreach (var property in Properties)
                if (property is not null)
                    json.Add(property);

            return json;

        }

        #endregion

        #region TryReadOwner (JSON, out Party, out ErrorResponse)

        /// <summary>
        /// Read whose object a payload is about.
        /// </summary>
        public static Boolean TryReadOwner(this JObject                      JSON,
                                           out Party_Idv3                    Party,
                                           [NotNullWhen(false)] out String?  ErrorResponse)
        {

            Party          = default;
            ErrorResponse  = null;

            if (JSON["country_code"]?.Type != JTokenType.String ||
                JSON["party_id"]?.    Type != JTokenType.String ||
                !CountryCode.TryParse(JSON.Value<String>("country_code")!, out var countryCode) ||
                !Party_Id.   TryParse(JSON.Value<String>("party_id")!,     out var partyId))
            {
                ErrorResponse = "'country_code' and 'party_id' say no party!";
                return false;
            }

            Party = Party_Idv3.From(countryCode, partyId);
            return true;

        }

        #endregion

        #region TryReadId    (JSON, Name, Parser, out Id, out ErrorResponse)

        /// <summary>
        /// Read an identification.
        /// </summary>
        public static Boolean TryReadId<TId>(this JObject                      JSON,
                                             String                            Name,
                                             IdParser<TId>                     Parser,
                                             out TId                           Id,
                                             [NotNullWhen(false)] out String?  ErrorResponse)

            where TId : struct

        {

            Id             = default;
            ErrorResponse  = null;

            if (JSON[Name]?.Type != JTokenType.String ||
                !Parser(JSON.Value<String>(Name)!, out Id))
            {
                ErrorResponse = $"'{Name}' is missing, or no identification!";
                return false;
            }

            return true;

        }

        #endregion

        #region TryReadObject(JSON, Name, Parser, out Data, out ErrorResponse)

        /// <summary>
        /// Read an object that is a property of the payload.
        /// </summary>
        public static Boolean TryReadObject<T>(this JObject                      JSON,
                                               String                            Name,
                                               PayloadParser<T>                  Parser,
                                               [NotNullWhen(true)]  out T?       Data,
                                               [NotNullWhen(false)] out String?  ErrorResponse)

            where T : class

        {

            Data = null;

            if (JSON[Name] is not JObject json)
            {
                ErrorResponse = $"'{Name}' is missing, or no object!";
                return false;
            }

            if (!Parser(json, out Data, out var error))
            {
                ErrorResponse = $"'{Name}' could not be read: {error}";
                return false;
            }

            ErrorResponse = null;
            return true;

        }

        #endregion

        #region TryReadPatch (JSON, IdName, out Patch, out LastUpdated, out ErrorResponse)

        /// <summary>
        /// Read the "patch" of a payload: an object that says when the change
        /// was, and neither whose object it is nor which one - the payload
        /// beside it does.
        /// </summary>
        /// <remarks>
        /// "last_updated" is handed on as a moment, whether it came as one, as
        /// Newtonsoft reads JSON, or as a text, as it is out of CBOR: the
        /// objects compare only a moment with their own, and a patch out of
        /// CBOR could be as old as it liked.
        /// </remarks>
        /// <param name="JSON">The payload.</param>
        /// <param name="IdName">The name of the id within the object: "id" or "uid".</param>
        /// <param name="Patch">What changed.</param>
        /// <param name="LastUpdated">When it was changed.</param>
        /// <param name="ErrorResponse">Why it could not be read.</param>
        public static Boolean TryReadPatch(this JObject                      JSON,
                                           String                            IdName,
                                           [NotNullWhen(true)]  out JObject?  Patch,
                                           out DateTimeOffset                LastUpdated,
                                           [NotNullWhen(false)] out String?  ErrorResponse)
        {

            Patch          = null;
            LastUpdated    = default;
            ErrorResponse  = null;

            if (JSON["patch"] is not JObject patch)
            {
                ErrorResponse = "'patch' is missing, or no object!";
                return false;
            }

            foreach (var name in new[] { "country_code", "party_id", IdName })
            {
                if (patch.ContainsKey(name))
                {
                    ErrorResponse = $"'patch' must not change '{name}'!";
                    return false;
                }
            }

            if (!patch["last_updated"].IsAMoment(out LastUpdated))
            {
                ErrorResponse = "'last_updated' is missing in 'patch', or no moment in time!";
                return false;
            }

            Patch                  = (JObject) patch.DeepClone();
            Patch["last_updated"]  = new JValue(LastUpdated.UtcDateTime);

            return true;

        }

        #endregion

        #region LastUpdatedOfPatch(Patch)

        /// <summary>
        /// When the change was, of a patch that was read by TryReadPatch.
        /// </summary>
        public static DateTimeOffset LastUpdatedOfPatch(this JObject Patch)

            => Patch["last_updated"].IsAMoment(out var lastUpdated)
                   ? lastUpdated
                   : throw new ArgumentException("The given patch has no 'last_updated'!", nameof(Patch));

        #endregion

        #region IsAMoment    (Token, out Moment)

        /// <summary>
        /// Read a moment in time, which is in UTC where it says nothing else,
        /// as OCPI has it.
        /// </summary>
        public static Boolean IsAMoment(this JToken?        Token,
                                        out DateTimeOffset  Moment)
        {

            Moment = default;

            switch (Token)
            {

                case JValue { Value: DateTimeOffset moment }:
                    Moment = moment.ToUniversalTime();
                    return true;

                case JValue { Value: DateTime moment }:
                    Moment = new DateTimeOffset(moment.Kind == DateTimeKind.Unspecified
                                                    ? DateTime.SpecifyKind(moment, DateTimeKind.Utc)
                                                    : moment.ToUniversalTime());
                    return true;

                case JValue { Value: String text }:
                    return DateTimeOffset.TryParse(text,
                                                   CultureInfo.InvariantCulture,
                                                   DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal,
                                                   out Moment);

                default:
                    return false;

            }

        }

        #endregion

    }

}
