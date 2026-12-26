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
    /// The tariffs module of OCPI over a WebSocket or SSH: what an EMSP or a
    /// payment terminal provider GETs from a CPO, and what a CPO PUTs and DELETEs
    /// there over HTTP, as messages.
    /// </summary>
    /// <remarks>
    /// OCPI 2.3.0 has no partial change of a tariff, and neither has this.
    /// </remarks>
    public static class TariffMessages
    {

        #region Data

        /// <summary>
        /// An EMSP or a payment terminal provider asks a CPO for its tariffs.
        /// </summary>
        public const String GetTariffs    = "GetTariffs";

        /// <summary>
        /// A CPO asks for the copy the far end has of a tariff.
        /// </summary>
        public const String GetTariff     = "GetTariff";

        /// <summary>
        /// A CPO sends a tariff: new, or again.
        /// </summary>
        public const String PutTariff     = "PutTariff";

        /// <summary>
        /// A CPO says that a tariff is no more.
        /// </summary>
        public const String DeleteTariff  = "DeleteTariff";

        /// <summary>
        /// The version of OCPI these messages are of.
        /// </summary>
        public static String VersionLabel
            => Version.Id.ToString();

        #endregion


        #region SendGetTariffs(Messaging, Destination, Query = null, ...)

        /// <summary>
        /// Ask the CPO at the far end of a line for its tariffs. It may send fewer
        /// than asked for: see <see cref="ObjectList{T}"/>.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Destination">The CPO, as the line names it.</param>
        /// <param name="Query">Which of them: changed when, how many to skip, how many at most.</param>
        /// <param name="RequestTimeout">How long the far end is given to answer.</param>
        /// <param name="EventTrackingId">An event tracking identification.</param>
        /// <param name="CancellationToken">A token to cancel the request.</param>
        public static Task<OCPIMessageResult<ObjectList<Tariff>>> SendGetTariffs(this OCPIMessaging  Messaging,
                                                                                 NetworkingNode_Id   Destination,
                                                                                 ObjectsQuery?       Query               = null,
                                                                                 TimeSpan?           RequestTimeout      = null,
                                                                                 EventTracking_Id?   EventTrackingId     = null,
                                                                                 CancellationToken   CancellationToken   = default)

            => Messaging.Ask<ObjectList<Tariff>>(
                   Destination,
                   GetTariffs,
                   (Query ?? new ObjectsQuery()).ToJSON(),
                   ObjectLists.ParserOf<Tariff>("tariffs", Tariff.TryParse),
                   RequestTimeout,
                   EventTrackingId,
                   CancellationToken
               );

        #endregion

        #region SendGetTariff(Messaging, Destination, Party, TariffId, ...)

        /// <summary>
        /// Ask the EMSP or payment terminal provider at the far end of a line for the
        /// copy it has of a tariff of this CPO.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Destination">The far end, as the line names it.</param>
        /// <param name="Party">Whose object it is.</param>
        /// <param name="TariffId">The tariff.</param>
        /// <param name="RequestTimeout">How long the far end is given to answer.</param>
        /// <param name="EventTrackingId">An event tracking identification.</param>
        /// <param name="CancellationToken">A token to cancel the request.</param>
        public static Task<OCPIMessageResult<Tariff>> SendGetTariff(this OCPIMessaging  Messaging,
                                                                    NetworkingNode_Id   Destination,
                                                                    Party_Idv3          Party,
                                                                    Tariff_Id           TariffId,
                                                                    TimeSpan?           RequestTimeout      = null,
                                                                    EventTracking_Id?   EventTrackingId     = null,
                                                                    CancellationToken   CancellationToken   = default)

            => Messaging.Ask<Tariff>(
                   Destination,
                   GetTariff,
                   new TariffRequest(Party, TariffId).ToJSON(),
                   Tariff.TryParse,
                   RequestTimeout,
                   EventTrackingId,
                   CancellationToken
               );

        #endregion

        #region SendPutTariff(Messaging, Destination, Tariff, ...)

        /// <summary>
        /// Send a tariff to the EMSP or payment terminal provider at the far end of a
        /// line.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Destination">The far end, as the line names it.</param>
        /// <param name="Tariff">The tariff.</param>
        /// <param name="RequestTimeout">How long the far end is given to answer.</param>
        /// <param name="EventTrackingId">An event tracking identification.</param>
        /// <param name="CancellationToken">A token to cancel the request.</param>
        public static Task<OCPIMessageResult> SendPutTariff(this OCPIMessaging  Messaging,
                                                            NetworkingNode_Id   Destination,
                                                            Tariff              Tariff,
                                                            TimeSpan?           RequestTimeout      = null,
                                                            EventTracking_Id?   EventTrackingId     = null,
                                                            CancellationToken   CancellationToken   = default)

            => Messaging.Ask(
                   Destination,
                   PutTariff,
                   Tariff.ToJSON(),
                   RequestTimeout,
                   EventTrackingId,
                   CancellationToken
               );

        #endregion

        #region SendDeleteTariff(Messaging, Destination, Party, TariffId, ...)

        /// <summary>
        /// Tell the EMSP or payment terminal provider at the far end of a line that a
        /// tariff is no more.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Destination">The far end, as the line names it.</param>
        /// <param name="Party">Whose object it is.</param>
        /// <param name="TariffId">The tariff.</param>
        /// <param name="RequestTimeout">How long the far end is given to answer.</param>
        /// <param name="EventTrackingId">An event tracking identification.</param>
        /// <param name="CancellationToken">A token to cancel the request.</param>
        public static Task<OCPIMessageResult> SendDeleteTariff(this OCPIMessaging  Messaging,
                                                               NetworkingNode_Id   Destination,
                                                               Party_Idv3          Party,
                                                               Tariff_Id           TariffId,
                                                               TimeSpan?           RequestTimeout      = null,
                                                               EventTracking_Id?   EventTrackingId     = null,
                                                               CancellationToken   CancellationToken   = default)

            => Messaging.Ask(
                   Destination,
                   DeleteTariff,
                   new TariffRequest(Party, TariffId).ToJSON(),
                   RequestTimeout,
                   EventTrackingId,
                   CancellationToken
               );

        #endregion


        #region OnGetTariffs(Messaging, TariffsOf, ToJSON = null)

        /// <summary>
        /// Answer the EMSPs and payment terminal providers that ask a CPO for its
        /// tariffs.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="TariffsOf">All the tariffs the party asking may be given.</param>
        /// <param name="ToJSON">How a tariff is written for the party asking.</param>
        public static void OnGetTariffs(this OCPIMessaging                                                       Messaging,
                                        Func<OCPIIncomingRequest, CancellationToken, Task<IEnumerable<Tariff>>>  TariffsOf,
                                        Func<OCPIIncomingRequest, Tariff, JObject>?                              ToJSON   = null)

            => Messaging.Take<ObjectsQuery>(
                   GetTariffs,
                   [ Role.EMSP, Role.PTP ],
                   OwnedBy:      Role.CPO,
                   MustBeKnown:  true,
                   ObjectsQuery.TryParse,
                   OwnerOf:      null,
                   async (request, query, cancellationToken) => {

                       return ObjectLists.ReplyWith(
                                  "tariffs",
                                  await TariffsOf(request, cancellationToken).ConfigureAwait(false),
                                  query,
                                  tariff => tariff.LastUpdated,
                                  tariff => tariff.Created,
                                  tariff => tariff.Id.ToString(),
                                  tariff => ToJSON?.Invoke(request, tariff) ?? tariff.ToJSON()
                              );

                   }
               );

        #endregion

        #region OnGetTariff(Messaging, Handler)

        /// <summary>
        /// Answer the CPOs that ask for the copy of one of their tariffs here.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Handler">What is answered: the object, or that it is not known.</param>
        public static void OnGetTariff(this OCPIMessaging                                                            Messaging,
                                       Func<OCPIIncomingRequest, TariffRequest, CancellationToken, Task<OCPIReply>>  Handler)

            => Messaging.Take(
                   GetTariff,
                   [ Role.CPO ],
                   OwnedBy:      Role.CPO,
                   MustBeKnown:  true,
                   TariffRequest.TryParse,
                   tariff => tariff.Party,
                   Handler
               );

        #endregion

        #region OnPutTariff(Messaging, Handler)

        /// <summary>
        /// Take the tariffs CPOs send over the lines of a node: their own alone.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Handler">What is done with it, and answered.</param>
        public static void OnPutTariff(this OCPIMessaging                                                     Messaging,
                                       Func<OCPIIncomingRequest, Tariff, CancellationToken, Task<OCPIReply>>  Handler)

            => Messaging.Take(
                   PutTariff,
                   [ Role.CPO ],
                   OwnedBy:      Role.CPO,
                   MustBeKnown:  false,
                   Tariff.TryParse,
                   tariff => Party_Idv3.From(tariff.CountryCode, tariff.PartyId),
                   Handler
               );

        #endregion

        #region OnDeleteTariff(Messaging, Handler)

        /// <summary>
        /// Take which tariffs are no more, as CPOs say it over the lines of a node:
        /// of their own alone.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Handler">What is done with it, and answered.</param>
        public static void OnDeleteTariff(this OCPIMessaging                                                            Messaging,
                                          Func<OCPIIncomingRequest, TariffRequest, CancellationToken, Task<OCPIReply>>  Handler)

            => Messaging.Take(
                   DeleteTariff,
                   [ Role.CPO ],
                   OwnedBy:      Role.CPO,
                   MustBeKnown:  false,
                   TariffRequest.TryParse,
                   tariff => tariff.Party,
                   Handler
               );

        #endregion

    }


    #region TariffRequest

    /// <summary>
    /// Which tariff is asked for, or is no more.
    /// </summary>
    /// <param name="Party">Whose object it is.</param>
    /// <param name="TariffId">The tariff.</param>
    public sealed record TariffRequest(Party_Idv3  Party,
                                       Tariff_Id   TariffId)
    {

        #region ToJSON()

        /// <summary>
        /// The payload of the message.
        /// </summary>
        public JObject ToJSON()

            => MessageParts.Of(
                   Party,
                   new JProperty("tariff_id", TariffId.ToString())
               );

        #endregion

        #region TryParse(JSON, out TariffRequest, out ErrorResponse)

        /// <summary>
        /// Read the payload of the message.
        /// </summary>
        /// <param name="JSON">The payload.</param>
        /// <param name="TariffRequest">What it says.</param>
        /// <param name="ErrorResponse">Why it could not be read.</param>
        public static Boolean TryParse(JObject                                  JSON,
                                       [NotNullWhen(true)]  out TariffRequest?  TariffRequest,
                                       [NotNullWhen(false)] out String?         ErrorResponse)
        {

            TariffRequest = null;

            if (!JSON.TryReadOwner(out var party, out ErrorResponse) ||
                !JSON.TryReadId("tariff_id", Tariff_Id.TryParse, out Tariff_Id tariffId, out ErrorResponse))
            {
                return false;
            }

            TariffRequest = new TariffRequest(party, tariffId);
            return true;

        }

        #endregion

    }

    #endregion

}
