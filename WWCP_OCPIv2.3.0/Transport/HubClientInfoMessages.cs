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

using Newtonsoft.Json.Linq;

using org.GraphDefined.Vanaheimr.Illias;

using cloud.charging.open.protocols.OCPI;
using cloud.charging.open.protocols.OCPI.Transport;
using cloud.charging.open.protocols.WWCP.NetworkingNode;

#endregion

namespace cloud.charging.open.protocols.OCPIv2_3_0
{

    /// <summary>
    /// The HubClientInfo module of OCPI 2.3.0 as messages over a WebSocket or
    /// over SSH: who is on a hub, and whether they can be reached right now.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Two actions, as the module has two interfaces. <b>PutClientInfo</b> - the
    /// hub tells a party about another, as it PUTs to the receiver interface
    /// over HTTP: the payload is the ClientInfo, the answer an empty object.
    /// Only a hub says it: a party that is not one is refused.
    /// <b>GetClientInfos</b> - a party asks the hub for the list, as it GETs
    /// the sender interface over HTTP: the payload says, all of it optional,
    /// "date_from", "date_to", "offset" and "limit"; the answer is
    /// { "client_infos": [ ... ], "total_count": n } - the list in place of the
    /// pages and the X-Total-Count of HTTP.
    /// </para>
    /// <para>
    /// Who asks is the party of the login of the line, not a token: see
    /// <see cref="OCPIMessaging.PartyOf"/>.
    /// </para>
    /// </remarks>
    public static class HubClientInfoMessages
    {

        #region Data

        /// <summary>
        /// The hub tells a party about another: the payload is the ClientInfo.
        /// </summary>
        public const String PutClientInfo   = "PutClientInfo";

        /// <summary>
        /// A party asks the hub for whom it knows.
        /// </summary>
        public const String GetClientInfos  = "GetClientInfos";

        /// <summary>
        /// The version of OCPI these messages are of: "2.3.0".
        /// </summary>
        public static String VersionLabel
            => Version.Id.ToString();

        #endregion


        #region SendPutClientInfo (Messaging, Destination, ClientInfo, ...)

        /// <summary>
        /// Tell the party at the given networking node about another.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of this node.</param>
        /// <param name="Destination">The party, by the name its line has at this node.</param>
        /// <param name="ClientInfo">Who the other is, and whether it can be reached.</param>
        /// <param name="RequestTimeout">How long to wait for the answer.</param>
        /// <param name="EventTrackingId">The event tracking id it is sent under.</param>
        /// <param name="CancellationToken">A cancellation token.</param>
        public static Task<OCPIMessageResult> SendPutClientInfo(this OCPIMessaging  Messaging,
                                                                NetworkingNode_Id   Destination,
                                                                ClientInfo          ClientInfo,
                                                                TimeSpan?           RequestTimeout      = null,
                                                                EventTracking_Id?   EventTrackingId     = null,
                                                                CancellationToken   CancellationToken   = default)

            => Messaging.SendRequest(
                   Destination,
                   VersionLabel,
                   PutClientInfo,
                   ClientInfo.ToJSON(),
                   RequestTimeout,
                   EventTrackingId,
                   CancellationToken
               );

        #endregion

        #region SendGetClientInfos(Messaging, Destination, From = null, To = null, Offset = null, Limit = null, ...)

        /// <summary>
        /// Ask the hub at the given networking node whom it knows.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of this node.</param>
        /// <param name="Destination">The hub, by the name its line has at this node.</param>
        /// <param name="From">Only those whose status changed at or after this moment.</param>
        /// <param name="To">Only those whose status changed before this moment.</param>
        /// <param name="Offset">How many to skip.</param>
        /// <param name="Limit">How many at most.</param>
        /// <param name="RequestTimeout">How long to wait for the answer.</param>
        /// <param name="EventTrackingId">The event tracking id it is sent under.</param>
        /// <param name="CancellationToken">A cancellation token.</param>
        public static async Task<OCPIMessageResult<ClientInfos>> SendGetClientInfos(this OCPIMessaging  Messaging,
                                                                                    NetworkingNode_Id   Destination,
                                                                                    DateTimeOffset?     From                = null,
                                                                                    DateTimeOffset?     To                  = null,
                                                                                    UInt64?             Offset              = null,
                                                                                    UInt64?             Limit               = null,
                                                                                    TimeSpan?           RequestTimeout      = null,
                                                                                    EventTracking_Id?   EventTrackingId     = null,
                                                                                    CancellationToken   CancellationToken   = default)

            => OCPIMessageResult<ClientInfos>.Of(
                   await Messaging.SendRequest(
                             Destination,
                             VersionLabel,
                             GetClientInfos,
                             JSONObject.Create(
                                       From.  HasValue ? new JProperty("date_from",  From. Value.ToISO8601()) : null,
                                       To.    HasValue ? new JProperty("date_to",    To.   Value.ToISO8601()) : null,
                                       Offset.HasValue ? new JProperty("offset",     Offset.Value)             : null,
                                       Limit. HasValue ? new JProperty("limit",      Limit. Value)             : null
                                   ),
                             RequestTimeout,
                             EventTrackingId,
                             CancellationToken
                         ).ConfigureAwait(false),
                   ClientInfos.TryParse
               );

        #endregion


        #region OnPutClientInfo (Messaging, Handler)

        /// <summary>
        /// Take what a hub says about a party over a line, by the given handler.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of this node.</param>
        /// <param name="Handler">What takes it: the request, the ClientInfo, and a cancellation token.</param>
        public static void OnPutClientInfo(this OCPIMessaging                                                    Messaging,
                                           Func<OCPIIncomingRequest, ClientInfo, CancellationToken, Task<OCPIReply>>  Handler)

            => Messaging.Handle(
                   VersionLabel,
                   PutClientInfo,
                   (request, cancellationToken) => {

                       if (request.Party is not null &&
                           request.Party.Role != Role.HUB)
                       {
                           return Task.FromResult(OCPIReply.Error(OCPIFrameErrors.SecurityError,
                                                                  $"Only a hub says who is on it, and {request.Party} is none!"));
                       }

                       if (!ClientInfo.TryParse(request.Payload, out var clientInfo, out var errorResponse))
                           return Task.FromResult(OCPIReply.Error(OCPIFrameErrors.FormationViolation,
                                                                  $"The ClientInfo could not be read: {errorResponse}"));

                       if (MessageParts.NewsFromTheFuture(request.Payload) is { } fromTheFuture)
                           return Task.FromResult(fromTheFuture);

                       return Handler(request, clientInfo, cancellationToken);

                   }
               );

        #endregion

        #region OnGetClientInfos(Messaging, ClientInfosOf)

        /// <summary>
        /// Answer whom this hub knows: everybody the given delegate says, of
        /// whom the request asks for those whose status changed in its window,
        /// skipping its offset and no more than its limit.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of this node.</param>
        /// <param name="ClientInfosOf">Everybody this hub knows, as told to the party asking.</param>
        public static void OnGetClientInfos(this OCPIMessaging                                                         Messaging,
                                            Func<OCPIIncomingRequest, CancellationToken, Task<IEnumerable<ClientInfo>>>  ClientInfosOf)

            => Messaging.Handle(
                   VersionLabel,
                   GetClientInfos,
                   async (request, cancellationToken) => {

                       if (!ClientInfosQuery.TryParse(request.Payload, out var query, out var errorResponse))
                           return OCPIReply.Error(OCPIFrameErrors.FormationViolation, errorResponse!);

                       var matching = (await ClientInfosOf(request, cancellationToken).ConfigureAwait(false)).
                                          Where (clientInfo => (!query.From.HasValue || clientInfo.LastUpdated >= query.From.Value) &&
                                                               (!query.To.  HasValue || clientInfo.LastUpdated <  query.To.  Value)).
                                          OrderBy(clientInfo => clientInfo.LastUpdated).
                                          ToArray();

                       return OCPIReply.Answer(
                                  new ClientInfos(
                                      matching.Skip((Int32) Math.Min(query.Offset ?? 0, Int32.MaxValue)).
                                               Take((Int32) Math.Min(query.Limit  ?? UInt64.MaxValue, Int32.MaxValue)).
                                               ToArray(),
                                      (UInt64) matching.Length
                                  ).ToJSON()
                              );

                   }
               );

        #endregion

    }


    #region ClientInfosQuery

    /// <summary>
    /// What a GetClientInfos asks for, all of it optional.
    /// </summary>
    /// <param name="From">Only those whose status changed at or after this moment.</param>
    /// <param name="To">Only those whose status changed before this moment.</param>
    /// <param name="Offset">How many to skip.</param>
    /// <param name="Limit">How many at most.</param>
    public sealed record ClientInfosQuery(DateTimeOffset?  From,
                                          DateTimeOffset?  To,
                                          UInt64?          Offset,
                                          UInt64?          Limit)
    {

        /// <summary>
        /// Read what a GetClientInfos asks for.
        /// </summary>
        /// <param name="JSON">Its payload.</param>
        /// <param name="Query">What it asks for.</param>
        /// <param name="ErrorResponse">Why it could not be read.</param>
        public static Boolean TryParse(JObject               JSON,
                                       out ClientInfosQuery  Query,
                                       out String?           ErrorResponse)
        {

            Query          = new (null, null, null, null);
            ErrorResponse  = null;

            DateTimeOffset? from = null, to = null;
            UInt64? offset = null, limit = null;

            foreach (var property in JSON.Properties())
            {
                switch (property.Name)
                {

                    case "date_from":
                    case "date_to":
                        if (property.Value.Type is not (JTokenType.String or JTokenType.Date) ||
                            !DateTimeOffset.TryParse(property.Value.Type == JTokenType.Date
                                                         ? property.Value.Value<DateTime>().ToString("o")
                                                         : property.Value.Value<String>(),
                                                     System.Globalization.CultureInfo.InvariantCulture,
                                                     System.Globalization.DateTimeStyles.RoundtripKind,
                                                     out var moment))
                        {
                            ErrorResponse = $"'{property.Name}' is no moment in time!";
                            return false;
                        }
                        if (property.Name == "date_from") from = moment; else to = moment;
                        break;

                    case "offset":
                    case "limit":
                        if (property.Value.Type != JTokenType.Integer ||
                            property.Value.Value<Int64>() < 0)
                        {
                            ErrorResponse = $"'{property.Name}' is no number that is not negative!";
                            return false;
                        }
                        if (property.Name == "offset") offset = property.Value.Value<UInt64>(); else limit = property.Value.Value<UInt64>();
                        break;

                    default:
                        ErrorResponse = $"A GetClientInfos says nothing of '{property.Name}'!";
                        return false;

                }
            }

            Query = new (from, to, offset, limit);
            return true;

        }

    }

    #endregion

    #region ClientInfos

    /// <summary>
    /// The answer to a GetClientInfos: those asked for, and how many there are
    /// in the window asked for, before its offset and limit.
    /// </summary>
    /// <param name="Items">Those asked for.</param>
    /// <param name="TotalCount">How many there are in the window asked for.</param>
    public sealed record ClientInfos(IReadOnlyList<ClientInfo>  Items,
                                     UInt64                     TotalCount)
    {

        /// <summary>
        /// The answer as it goes over the line.
        /// </summary>
        public JObject ToJSON()

            => new (
                   new JProperty("client_infos",  new JArray(Items.Select(clientInfo => clientInfo.ToJSON()))),
                   new JProperty("total_count",   TotalCount)
               );

        /// <summary>
        /// Read the answer to a GetClientInfos.
        /// </summary>
        /// <param name="JSON">Its payload.</param>
        /// <param name="ClientInfos">What it says.</param>
        /// <param name="ErrorResponse">Why it could not be read.</param>
        public static Boolean TryParse(JObject           JSON,
                                       out ClientInfos?  ClientInfos,
                                       out String?       ErrorResponse)
        {

            ClientInfos    = null;
            ErrorResponse  = null;

            if (JSON["client_infos"] is not JArray items)
            {
                ErrorResponse = "'client_infos' is missing, or no array!";
                return false;
            }

            if (JSON["total_count"] is not JValue { Type: JTokenType.Integer } totalCount ||
                totalCount.Value<Int64>() < 0)
            {
                ErrorResponse = "'total_count' is missing, or no number that is not negative!";
                return false;
            }

            var list = new List<ClientInfo>();

            foreach (var item in items)
            {

                if (item is not JObject itemJSON)
                {
                    ErrorResponse = "A ClientInfo is no object!";
                    return false;
                }

                if (!ClientInfo.TryParse(itemJSON, out var clientInfo, out var itemError))
                {
                    ErrorResponse = $"A ClientInfo could not be read: {itemError}";
                    return false;
                }

                list.Add(clientInfo);

            }

            ClientInfos = new ClientInfos(list, totalCount.Value<UInt64>());
            return true;

        }

    }

    #endregion

}
