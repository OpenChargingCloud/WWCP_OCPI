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
    /// The charge detail records module of OCPI over a WebSocket or SSH: what an
    /// EMSP GETs from a CPO, and what a CPO POSTs to an EMSP over HTTP, as
    /// messages.
    /// </summary>
    /// <remarks>
    /// A charge detail record is named by its CPO and its id, and by no URL. It
    /// is final: it is not changed and not deleted, but credited by another one.
    /// </remarks>
    public static class CDRMessages
    {

        #region Data

        /// <summary>
        /// An EMSP asks a CPO for the charge detail records of its tokens.
        /// </summary>
        public const String GetCDRs  = "GetCDRs";

        /// <summary>
        /// A CPO asks an EMSP for a charge detail record it sent.
        /// </summary>
        public const String GetCDR   = "GetCDR";

        /// <summary>
        /// A CPO sends an EMSP a charge detail record of one of its tokens.
        /// </summary>
        public const String PostCDR  = "PostCDR";

        /// <summary>
        /// The version of OCPI these messages are of.
        /// </summary>
        public static String VersionLabel
            => Version.Id.ToString();

        #endregion


        #region SendGetCDRs(Messaging, Destination, Query = null, ...)

        /// <summary>
        /// Ask the CPO at the far end of a line for the charge detail records of the
        /// tokens of this EMSP. It may send fewer than asked for: see <see
        /// cref="ObjectList{T}"/>.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Destination">The CPO, as the line names it.</param>
        /// <param name="Query">Which of them: changed when, how many to skip, how many at most.</param>
        /// <param name="RequestTimeout">How long the far end is given to answer.</param>
        /// <param name="EventTrackingId">An event tracking identification.</param>
        /// <param name="CancellationToken">A token to cancel the request.</param>
        public static Task<OCPIMessageResult<ObjectList<CDR>>> SendGetCDRs(this OCPIMessaging  Messaging,
                                                                           NetworkingNode_Id   Destination,
                                                                           ObjectsQuery?       Query               = null,
                                                                           TimeSpan?           RequestTimeout      = null,
                                                                           EventTracking_Id?   EventTrackingId     = null,
                                                                           CancellationToken   CancellationToken   = default)

            => Messaging.Ask<ObjectList<CDR>>(
                   Destination,
                   GetCDRs,
                   (Query ?? new ObjectsQuery()).ToJSON(),
                   ObjectLists.ParserOf<CDR>("cdrs", CDR.TryParse),
                   RequestTimeout,
                   EventTrackingId,
                   CancellationToken
               );

        #endregion

        #region SendGetCDR(Messaging, Destination, Party, CDRId, ...)

        /// <summary>
        /// Ask the EMSP at the far end of a line for the charge detail record it has
        /// of this CPO: what over HTTP a URL of the EMSP's choice names.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Destination">The EMSP, as the line names it.</param>
        /// <param name="Party">Whose object it is.</param>
        /// <param name="CDRId">The charge detail record.</param>
        /// <param name="RequestTimeout">How long the far end is given to answer.</param>
        /// <param name="EventTrackingId">An event tracking identification.</param>
        /// <param name="CancellationToken">A token to cancel the request.</param>
        public static Task<OCPIMessageResult<CDR>> SendGetCDR(this OCPIMessaging  Messaging,
                                                              NetworkingNode_Id   Destination,
                                                              Party_Idv3          Party,
                                                              CDR_Id              CDRId,
                                                              TimeSpan?           RequestTimeout      = null,
                                                              EventTracking_Id?   EventTrackingId     = null,
                                                              CancellationToken   CancellationToken   = default)

            => Messaging.Ask<CDR>(
                   Destination,
                   GetCDR,
                   new CDRRequest(Party, CDRId).ToJSON(),
                   CDR.TryParse,
                   RequestTimeout,
                   EventTrackingId,
                   CancellationToken
               );

        #endregion

        #region SendPostCDR(Messaging, Destination, CDR, ...)

        /// <summary>
        /// Send a charge detail record to the EMSP whose token it is of. It is safe
        /// to send again where no answer came: the EMSP takes it once.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Destination">The EMSP, as the line names it.</param>
        /// <param name="CDR">The charge detail record.</param>
        /// <param name="RequestTimeout">How long the far end is given to answer.</param>
        /// <param name="EventTrackingId">An event tracking identification.</param>
        /// <param name="CancellationToken">A token to cancel the request.</param>
        public static Task<OCPIMessageResult> SendPostCDR(this OCPIMessaging  Messaging,
                                                          NetworkingNode_Id   Destination,
                                                          CDR                 CDR,
                                                          TimeSpan?           RequestTimeout      = null,
                                                          EventTracking_Id?   EventTrackingId     = null,
                                                          CancellationToken   CancellationToken   = default)

            => Messaging.Ask(
                   Destination,
                   PostCDR,
                   CDR.ToJSON(),
                   RequestTimeout,
                   EventTrackingId,
                   CancellationToken
               );

        #endregion


        #region OnGetCDRs(Messaging, CDRsOf, ToJSON = null)

        /// <summary>
        /// Answer the EMSPs that ask a CPO for the charge detail records of their
        /// tokens.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="CDRsOf">All the cdrs the party asking may be given.</param>
        /// <param name="ToJSON">How a cdr is written for the party asking.</param>
        public static void OnGetCDRs(this OCPIMessaging                                                    Messaging,
                                     Func<OCPIIncomingRequest, CancellationToken, Task<IEnumerable<CDR>>>  CDRsOf,
                                     Func<OCPIIncomingRequest, CDR, JObject>?                              ToJSON   = null)

            => Messaging.Take<ObjectsQuery>(
                   GetCDRs,
                   [ Role.EMSP ],
                   OwnedBy:      Role.CPO,
                   MustBeKnown:  true,
                   ObjectsQuery.TryParse,
                   OwnerOf:      null,
                   async (request, query, cancellationToken) => {

                       return ObjectLists.ReplyWith(
                                  "cdrs",
                                  await CDRsOf(request, cancellationToken).ConfigureAwait(false),
                                  query,
                                  cdr => cdr.LastUpdated,
                                  cdr => cdr.Created,
                                  cdr => cdr.Id.ToString(),
                                  cdr => ToJSON?.Invoke(request, cdr) ?? cdr.ToJSON()
                              );

                   }
               );

        #endregion

        #region OnGetCDR(Messaging, Handler)

        /// <summary>
        /// Answer the CPOs that ask for one of their charge detail records here.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Handler">What is answered: the object, or that it is not known.</param>
        public static void OnGetCDR(this OCPIMessaging                                                         Messaging,
                                    Func<OCPIIncomingRequest, CDRRequest, CancellationToken, Task<OCPIReply>>  Handler)

            => Messaging.Take(
                   GetCDR,
                   [ Role.CPO ],
                   OwnedBy:      Role.CPO,
                   MustBeKnown:  true,
                   CDRRequest.TryParse,
                   cdr => cdr.Party,
                   Handler
               );

        #endregion

        #region OnPostCDR(Messaging, Handler)

        /// <summary>
        /// Take the charge detail records CPOs send over the lines of a node: their
        /// own alone.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Handler">What is done with it, and answered.</param>
        public static void OnPostCDR(this OCPIMessaging                                                  Messaging,
                                     Func<OCPIIncomingRequest, CDR, CancellationToken, Task<OCPIReply>>  Handler)

            => Messaging.Take(
                   PostCDR,
                   [ Role.CPO ],
                   OwnedBy:      Role.CPO,
                   MustBeKnown:  false,
                   CDR.TryParse,
                   cdr => Party_Idv3.From(cdr.CountryCode, cdr.PartyId),
                   Handler
               );

        #endregion

    }


    #region CDRRequest

    /// <summary>
    /// Which charge detail record is asked for.
    /// </summary>
    /// <param name="Party">Whose object it is.</param>
    /// <param name="CDRId">The charge detail record.</param>
    public sealed record CDRRequest(Party_Idv3  Party,
                                    CDR_Id      CDRId)
    {

        #region ToJSON()

        /// <summary>
        /// The payload of the message.
        /// </summary>
        public JObject ToJSON()

            => MessageParts.Of(
                   Party,
                   new JProperty("cdr_id", CDRId.ToString())
               );

        #endregion

        #region TryParse(JSON, out CDRRequest, out ErrorResponse)

        /// <summary>
        /// Read the payload of the message.
        /// </summary>
        /// <param name="JSON">The payload.</param>
        /// <param name="CDRRequest">What it says.</param>
        /// <param name="ErrorResponse">Why it could not be read.</param>
        public static Boolean TryParse(JObject                               JSON,
                                       [NotNullWhen(true)]  out CDRRequest?  CDRRequest,
                                       [NotNullWhen(false)] out String?      ErrorResponse)
        {

            CDRRequest = null;

            if (!JSON.TryReadOwner(out var party, out ErrorResponse) ||
                !JSON.TryReadId("cdr_id", CDR_Id.TryParse, out CDR_Id cdrId, out ErrorResponse))
            {
                return false;
            }

            CDRRequest = new CDRRequest(party, cdrId);
            return true;

        }

        #endregion

    }

    #endregion

}
