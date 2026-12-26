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
    /// The locations module of OCPI over a WebSocket or SSH: what an EMSP GETs
    /// from a CPO, and what a CPO PUTs and PATCHes at an EMSP over HTTP, as
    /// messages.
    /// </summary>
    /// <remarks>
    /// What a request over HTTP says in its URL - whose location it is, which
    /// one, which EVSE of it - the message says in its payload: "country_code",
    /// "party_id", "location_id", "evse_uid", "connector_id", and the "patch"
    /// itself. A CPO sends only its own locations: a payload about those of
    /// another party than the line's is refused. GetLocation, GetEVSE and
    /// GetConnector are one message each for both interfaces of OCPI: an EMSP is
    /// given the original by the CPO, a CPO the copy an EMSP has.
    /// </remarks>
    public static class LocationMessages
    {

        #region Data

        /// <summary>
        /// An EMSP asks a CPO for its locations.
        /// </summary>
        public const String GetLocations    = "GetLocations";

        /// <summary>
        /// Somebody asks for one location: the original, or a copy.
        /// </summary>
        public const String GetLocation     = "GetLocation";

        /// <summary>
        /// Somebody asks for one EVSE of a location.
        /// </summary>
        public const String GetEVSE         = "GetEVSE";

        /// <summary>
        /// Somebody asks for one connector of an EVSE.
        /// </summary>
        public const String GetConnector    = "GetConnector";

        /// <summary>
        /// A CPO sends an EMSP one of its locations, whole: new, or again.
        /// </summary>
        public const String PutLocation     = "PutLocation";

        /// <summary>
        /// A CPO sends an EMSP one EVSE of a location, whole.
        /// </summary>
        public const String PutEVSE         = "PutEVSE";

        /// <summary>
        /// A CPO sends an EMSP one connector of an EVSE, whole.
        /// </summary>
        public const String PutConnector    = "PutConnector";

        /// <summary>
        /// A CPO tells an EMSP what changed at a location.
        /// </summary>
        public const String PatchLocation   = "PatchLocation";

        /// <summary>
        /// A CPO tells an EMSP what changed at one EVSE of a location - its status,
        /// above all.
        /// </summary>
        public const String PatchEVSE       = "PatchEVSE";

        /// <summary>
        /// A CPO tells an EMSP what changed at one connector.
        /// </summary>
        public const String PatchConnector  = "PatchConnector";

        /// <summary>
        /// The version of OCPI these messages are of.
        /// </summary>
        public static String VersionLabel
            => Version.Id.ToString();

        #endregion


        #region SendGetLocations(Messaging, Destination, Query = null, ...)

        /// <summary>
        /// Ask the CPO at the far end of a line for its locations. It may send fewer
        /// than asked for: see <see cref="ObjectList{T}"/>.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Destination">The CPO, as the line names it.</param>
        /// <param name="Query">Which of them: changed when, how many to skip, how many at most.</param>
        /// <param name="RequestTimeout">How long the far end is given to answer.</param>
        /// <param name="EventTrackingId">An event tracking identification.</param>
        /// <param name="CancellationToken">A token to cancel the request.</param>
        public static Task<OCPIMessageResult<ObjectList<Location>>> SendGetLocations(this OCPIMessaging  Messaging,
                                                                                     NetworkingNode_Id   Destination,
                                                                                     ObjectsQuery?       Query               = null,
                                                                                     TimeSpan?           RequestTimeout      = null,
                                                                                     EventTracking_Id?   EventTrackingId     = null,
                                                                                     CancellationToken   CancellationToken   = default)

            => Messaging.Ask<ObjectList<Location>>(
                   Destination,
                   GetLocations,
                   (Query ?? new ObjectsQuery()).ToJSON(),
                   ObjectLists.ParserOf<Location>("locations", Location.TryParse),
                   RequestTimeout,
                   EventTrackingId,
                   CancellationToken
               );

        #endregion

        #region SendGetLocation(Messaging, Destination, Party, LocationId, ...)

        /// <summary>
        /// Ask for one location: a CPO for its own, or an EMSP for the copy it has of
        /// it.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Destination">The far end, as the line names it.</param>
        /// <param name="Party">Whose object it is.</param>
        /// <param name="LocationId">The location.</param>
        /// <param name="RequestTimeout">How long the far end is given to answer.</param>
        /// <param name="EventTrackingId">An event tracking identification.</param>
        /// <param name="CancellationToken">A token to cancel the request.</param>
        public static Task<OCPIMessageResult<Location>> SendGetLocation(this OCPIMessaging  Messaging,
                                                                        NetworkingNode_Id   Destination,
                                                                        Party_Idv3          Party,
                                                                        Location_Id         LocationId,
                                                                        TimeSpan?           RequestTimeout      = null,
                                                                        EventTracking_Id?   EventTrackingId     = null,
                                                                        CancellationToken   CancellationToken   = default)

            => Messaging.Ask<Location>(
                   Destination,
                   GetLocation,
                   new LocationRequest(Party, LocationId).ToJSON(),
                   Location.TryParse,
                   RequestTimeout,
                   EventTrackingId,
                   CancellationToken
               );

        #endregion

        #region SendGetEVSE(Messaging, Destination, Party, LocationId, EVSEUId, ...)

        /// <summary>
        /// Ask for one EVSE of a location: a CPO for its own, or an EMSP for the copy
        /// it has of it.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Destination">The far end, as the line names it.</param>
        /// <param name="Party">Whose object it is.</param>
        /// <param name="LocationId">The location.</param>
        /// <param name="EVSEUId">The EVSE.</param>
        /// <param name="RequestTimeout">How long the far end is given to answer.</param>
        /// <param name="EventTrackingId">An event tracking identification.</param>
        /// <param name="CancellationToken">A token to cancel the request.</param>
        public static Task<OCPIMessageResult<EVSE>> SendGetEVSE(this OCPIMessaging  Messaging,
                                                                NetworkingNode_Id   Destination,
                                                                Party_Idv3          Party,
                                                                Location_Id         LocationId,
                                                                EVSE_UId            EVSEUId,
                                                                TimeSpan?           RequestTimeout      = null,
                                                                EventTracking_Id?   EventTrackingId     = null,
                                                                CancellationToken   CancellationToken   = default)

            => Messaging.Ask<EVSE>(
                   Destination,
                   GetEVSE,
                   new EVSERequest(Party, LocationId, EVSEUId).ToJSON(),
                   EVSE.TryParse,
                   RequestTimeout,
                   EventTrackingId,
                   CancellationToken
               );

        #endregion

        #region SendGetConnector(Messaging, Destination, Party, LocationId, EVSEUId, ConnectorId, ...)

        /// <summary>
        /// Ask for one connector of an EVSE: a CPO for its own, or an EMSP for the
        /// copy it has of it.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Destination">The far end, as the line names it.</param>
        /// <param name="Party">Whose object it is.</param>
        /// <param name="LocationId">The location.</param>
        /// <param name="EVSEUId">The EVSE.</param>
        /// <param name="ConnectorId">The connector.</param>
        /// <param name="RequestTimeout">How long the far end is given to answer.</param>
        /// <param name="EventTrackingId">An event tracking identification.</param>
        /// <param name="CancellationToken">A token to cancel the request.</param>
        public static Task<OCPIMessageResult<Connector>> SendGetConnector(this OCPIMessaging  Messaging,
                                                                          NetworkingNode_Id   Destination,
                                                                          Party_Idv3          Party,
                                                                          Location_Id         LocationId,
                                                                          EVSE_UId            EVSEUId,
                                                                          Connector_Id        ConnectorId,
                                                                          TimeSpan?           RequestTimeout      = null,
                                                                          EventTracking_Id?   EventTrackingId     = null,
                                                                          CancellationToken   CancellationToken   = default)

            => Messaging.Ask<Connector>(
                   Destination,
                   GetConnector,
                   new ConnectorRequest(Party, LocationId, EVSEUId, ConnectorId).ToJSON(),
                   (JObject json, out Connector? connector, out String? errorResponse) => Connector.TryParse(json, out connector, out errorResponse),
                   RequestTimeout,
                   EventTrackingId,
                   CancellationToken
               );

        #endregion


        #region SendPutLocation(Messaging, Destination, Location, ...)

        /// <summary>
        /// Send a location, whole, to the EMSP at the far end of a line.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Destination">The EMSP, as the line names it.</param>
        /// <param name="Location">The location, with its EVSEs.</param>
        /// <param name="RequestTimeout">How long the far end is given to answer.</param>
        /// <param name="EventTrackingId">An event tracking identification.</param>
        /// <param name="CancellationToken">A token to cancel the request.</param>
        public static Task<OCPIMessageResult> SendPutLocation(this OCPIMessaging  Messaging,
                                                              NetworkingNode_Id   Destination,
                                                              Location            Location,
                                                              TimeSpan?           RequestTimeout      = null,
                                                              EventTracking_Id?   EventTrackingId     = null,
                                                              CancellationToken   CancellationToken   = default)

            => Messaging.Ask(
                   Destination,
                   PutLocation,
                   Location.ToJSON(),
                   RequestTimeout,
                   EventTrackingId,
                   CancellationToken
               );

        #endregion

        #region SendPutEVSE(Messaging, Destination, Party, LocationId, EVSE, ...)

        /// <summary>
        /// Send one EVSE of a location, whole, to the EMSP at the far end of a line.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Destination">The EMSP, as the line names it.</param>
        /// <param name="Party">Whose object it is.</param>
        /// <param name="LocationId">The location.</param>
        /// <param name="EVSE">The EVSE, with its connectors.</param>
        /// <param name="RequestTimeout">How long the far end is given to answer.</param>
        /// <param name="EventTrackingId">An event tracking identification.</param>
        /// <param name="CancellationToken">A token to cancel the request.</param>
        public static Task<OCPIMessageResult> SendPutEVSE(this OCPIMessaging  Messaging,
                                                          NetworkingNode_Id   Destination,
                                                          Party_Idv3          Party,
                                                          Location_Id         LocationId,
                                                          EVSE                EVSE,
                                                          TimeSpan?           RequestTimeout      = null,
                                                          EventTracking_Id?   EventTrackingId     = null,
                                                          CancellationToken   CancellationToken   = default)

            => Messaging.Ask(
                   Destination,
                   PutEVSE,
                   new PutEVSERequest(Party, LocationId, EVSE).ToJSON(),
                   RequestTimeout,
                   EventTrackingId,
                   CancellationToken
               );

        #endregion

        #region SendPutConnector(Messaging, Destination, Party, LocationId, EVSEUId, Connector, ...)

        /// <summary>
        /// Send one connector of an EVSE, whole, to the EMSP at the far end of a
        /// line.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Destination">The EMSP, as the line names it.</param>
        /// <param name="Party">Whose object it is.</param>
        /// <param name="LocationId">The location.</param>
        /// <param name="EVSEUId">The EVSE.</param>
        /// <param name="Connector">The connector.</param>
        /// <param name="RequestTimeout">How long the far end is given to answer.</param>
        /// <param name="EventTrackingId">An event tracking identification.</param>
        /// <param name="CancellationToken">A token to cancel the request.</param>
        public static Task<OCPIMessageResult> SendPutConnector(this OCPIMessaging  Messaging,
                                                               NetworkingNode_Id   Destination,
                                                               Party_Idv3          Party,
                                                               Location_Id         LocationId,
                                                               EVSE_UId            EVSEUId,
                                                               Connector           Connector,
                                                               TimeSpan?           RequestTimeout      = null,
                                                               EventTracking_Id?   EventTrackingId     = null,
                                                               CancellationToken   CancellationToken   = default)

            => Messaging.Ask(
                   Destination,
                   PutConnector,
                   new PutConnectorRequest(Party, LocationId, EVSEUId, Connector).ToJSON(),
                   RequestTimeout,
                   EventTrackingId,
                   CancellationToken
               );

        #endregion


        #region SendPatchLocation(Messaging, Destination, Party, LocationId, Patch, ...)

        /// <summary>
        /// Tell the EMSP at the far end of a line what changed at a location.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Destination">The EMSP, as the line names it.</param>
        /// <param name="Party">Whose object it is.</param>
        /// <param name="LocationId">The location.</param>
        /// <param name="Patch">What changed, with its "last_updated".</param>
        /// <param name="RequestTimeout">How long the far end is given to answer.</param>
        /// <param name="EventTrackingId">An event tracking identification.</param>
        /// <param name="CancellationToken">A token to cancel the request.</param>
        public static Task<OCPIMessageResult> SendPatchLocation(this OCPIMessaging  Messaging,
                                                                NetworkingNode_Id   Destination,
                                                                Party_Idv3          Party,
                                                                Location_Id         LocationId,
                                                                JObject             Patch,
                                                                TimeSpan?           RequestTimeout      = null,
                                                                EventTracking_Id?   EventTrackingId     = null,
                                                                CancellationToken   CancellationToken   = default)

            => Messaging.Ask(
                   Destination,
                   PatchLocation,
                   new PatchLocationRequest(Party, LocationId, Patch).ToJSON(),
                   RequestTimeout,
                   EventTrackingId,
                   CancellationToken
               );

        #endregion

        #region SendPatchEVSE(Messaging, Destination, Party, LocationId, EVSEUId, Patch, ...)

        /// <summary>
        /// Tell the EMSP at the far end of a line what changed at one EVSE.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Destination">The EMSP, as the line names it.</param>
        /// <param name="Party">Whose object it is.</param>
        /// <param name="LocationId">The location.</param>
        /// <param name="EVSEUId">The EVSE.</param>
        /// <param name="Patch">What changed: {"status": "CHARGING", "last_updated": ...}, say.</param>
        /// <param name="RequestTimeout">How long the far end is given to answer.</param>
        /// <param name="EventTrackingId">An event tracking identification.</param>
        /// <param name="CancellationToken">A token to cancel the request.</param>
        public static Task<OCPIMessageResult> SendPatchEVSE(this OCPIMessaging  Messaging,
                                                            NetworkingNode_Id   Destination,
                                                            Party_Idv3          Party,
                                                            Location_Id         LocationId,
                                                            EVSE_UId            EVSEUId,
                                                            JObject             Patch,
                                                            TimeSpan?           RequestTimeout      = null,
                                                            EventTracking_Id?   EventTrackingId     = null,
                                                            CancellationToken   CancellationToken   = default)

            => Messaging.Ask(
                   Destination,
                   PatchEVSE,
                   new PatchEVSERequest(Party, LocationId, EVSEUId, Patch).ToJSON(),
                   RequestTimeout,
                   EventTrackingId,
                   CancellationToken
               );

        #endregion

        #region SendPatchConnector(Messaging, Destination, Party, LocationId, EVSEUId, ConnectorId, Patch, ...)

        /// <summary>
        /// Tell the EMSP at the far end of a line what changed at one connector.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Destination">The EMSP, as the line names it.</param>
        /// <param name="Party">Whose object it is.</param>
        /// <param name="LocationId">The location.</param>
        /// <param name="EVSEUId">The EVSE.</param>
        /// <param name="ConnectorId">The connector.</param>
        /// <param name="Patch">What changed, with its "last_updated".</param>
        /// <param name="RequestTimeout">How long the far end is given to answer.</param>
        /// <param name="EventTrackingId">An event tracking identification.</param>
        /// <param name="CancellationToken">A token to cancel the request.</param>
        public static Task<OCPIMessageResult> SendPatchConnector(this OCPIMessaging  Messaging,
                                                                 NetworkingNode_Id   Destination,
                                                                 Party_Idv3          Party,
                                                                 Location_Id         LocationId,
                                                                 EVSE_UId            EVSEUId,
                                                                 Connector_Id        ConnectorId,
                                                                 JObject             Patch,
                                                                 TimeSpan?           RequestTimeout      = null,
                                                                 EventTracking_Id?   EventTrackingId     = null,
                                                                 CancellationToken   CancellationToken   = default)

            => Messaging.Ask(
                   Destination,
                   PatchConnector,
                   new PatchConnectorRequest(Party, LocationId, EVSEUId, ConnectorId, Patch).ToJSON(),
                   RequestTimeout,
                   EventTrackingId,
                   CancellationToken
               );

        #endregion


        #region OnGetLocations(Messaging, LocationsOf, ToJSON = null)

        /// <summary>
        /// Answer the EMSPs that ask a CPO for its locations.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="LocationsOf">All the locations the party asking may be given.</param>
        /// <param name="ToJSON">How a location is written for the party asking.</param>
        public static void OnGetLocations(this OCPIMessaging                                                         Messaging,
                                          Func<OCPIIncomingRequest, CancellationToken, Task<IEnumerable<Location>>>  LocationsOf,
                                          Func<OCPIIncomingRequest, Location, JObject>?                              ToJSON   = null)

            => Messaging.Take<ObjectsQuery>(
                   GetLocations,
                   [ Role.EMSP ],
                   OwnedBy:      Role.CPO,
                   MustBeKnown:  true,
                   ObjectsQuery.TryParse,
                   OwnerOf:      null,
                   async (request, query, cancellationToken) => {

                       return ObjectLists.ReplyWith(
                                  "locations",
                                  await LocationsOf(request, cancellationToken).ConfigureAwait(false),
                                  query,
                                  location => location.LastUpdated,
                                  location => location.Created,
                                  location => location.Id.ToString(),
                                  location => ToJSON?.Invoke(request, location) ?? location.ToJSON()
                              );

                   }
               );

        #endregion

        #region OnGetLocation(Messaging, Handler)

        /// <summary>
        /// Answer who asks for one location: an EMSP, for one of this CPO - or a CPO,
        /// for the copy of its own here.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Handler">What is answered: the object, or that it is not known.</param>
        public static void OnGetLocation(this OCPIMessaging                                                              Messaging,
                                         Func<OCPIIncomingRequest, LocationRequest, CancellationToken, Task<OCPIReply>>  Handler)

            => Messaging.Take(
                   GetLocation,
                   [ Role.CPO, Role.EMSP ],
                   OwnedBy:      Role.CPO,
                   MustBeKnown:  true,
                   LocationRequest.TryParse,
                   location => location.Party,
                   Handler
               );

        #endregion

        #region OnGetEVSE(Messaging, Handler)

        /// <summary>
        /// Answer who asks for one EVSE: an EMSP, for one of this CPO - or a CPO, for
        /// the copy of its own here.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Handler">What is answered: the object, or that it is not known.</param>
        public static void OnGetEVSE(this OCPIMessaging                                                          Messaging,
                                     Func<OCPIIncomingRequest, EVSERequest, CancellationToken, Task<OCPIReply>>  Handler)

            => Messaging.Take(
                   GetEVSE,
                   [ Role.CPO, Role.EMSP ],
                   OwnedBy:      Role.CPO,
                   MustBeKnown:  true,
                   EVSERequest.TryParse,
                   evse => evse.Party,
                   Handler
               );

        #endregion

        #region OnGetConnector(Messaging, Handler)

        /// <summary>
        /// Answer who asks for one connector: an EMSP, for one of this CPO - or a
        /// CPO, for the copy of its own here.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Handler">What is answered: the object, or that it is not known.</param>
        public static void OnGetConnector(this OCPIMessaging                                                               Messaging,
                                          Func<OCPIIncomingRequest, ConnectorRequest, CancellationToken, Task<OCPIReply>>  Handler)

            => Messaging.Take(
                   GetConnector,
                   [ Role.CPO, Role.EMSP ],
                   OwnedBy:      Role.CPO,
                   MustBeKnown:  true,
                   ConnectorRequest.TryParse,
                   connector => connector.Party,
                   Handler
               );

        #endregion


        #region OnPutLocation(Messaging, Handler)

        /// <summary>
        /// Take a location, as CPOs send it over the lines of a node: a party the
        /// line says is no CPO is refused, anything of another party than the line's,
        /// and what cannot be read.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Handler">What is done with it, and answered.</param>
        public static void OnPutLocation(this OCPIMessaging                                                       Messaging,
                                         Func<OCPIIncomingRequest, Location, CancellationToken, Task<OCPIReply>>  Handler)

            => Messaging.Take(
                   PutLocation,
                   [ Role.CPO ],
                   OwnedBy:      Role.CPO,
                   MustBeKnown:  false,
                   Location.TryParse,
                   location => Party_Idv3.From(location.CountryCode, location.PartyId),
                   Handler
               );

        #endregion

        #region OnPutEVSE(Messaging, Handler)

        /// <summary>
        /// Take an EVSE, as CPOs send it over the lines of a node: a party the line
        /// says is no CPO is refused, anything of another party than the line's, and
        /// what cannot be read.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Handler">What is done with it, and answered.</param>
        public static void OnPutEVSE(this OCPIMessaging                                                             Messaging,
                                     Func<OCPIIncomingRequest, PutEVSERequest, CancellationToken, Task<OCPIReply>>  Handler)

            => Messaging.Take(
                   PutEVSE,
                   [ Role.CPO ],
                   OwnedBy:      Role.CPO,
                   MustBeKnown:  false,
                   PutEVSERequest.TryParse,
                   evse => evse.Party,
                   Handler
               );

        #endregion

        #region OnPutConnector(Messaging, Handler)

        /// <summary>
        /// Take a connector, as CPOs send it over the lines of a node: a party the
        /// line says is no CPO is refused, anything of another party than the line's,
        /// and what cannot be read.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Handler">What is done with it, and answered.</param>
        public static void OnPutConnector(this OCPIMessaging                                                                  Messaging,
                                          Func<OCPIIncomingRequest, PutConnectorRequest, CancellationToken, Task<OCPIReply>>  Handler)

            => Messaging.Take(
                   PutConnector,
                   [ Role.CPO ],
                   OwnedBy:      Role.CPO,
                   MustBeKnown:  false,
                   PutConnectorRequest.TryParse,
                   connector => connector.Party,
                   Handler
               );

        #endregion


        #region OnPatchLocation(Messaging, Handler)

        /// <summary>
        /// Take what changed at a location, as CPOs send it over the lines of a node:
        /// a party the line says is no CPO is refused, anything of another party than
        /// the line's, and what cannot be read.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Handler">What is done with it, and answered.</param>
        public static void OnPatchLocation(this OCPIMessaging                                                                   Messaging,
                                           Func<OCPIIncomingRequest, PatchLocationRequest, CancellationToken, Task<OCPIReply>>  Handler)

            => Messaging.Take(
                   PatchLocation,
                   [ Role.CPO ],
                   OwnedBy:      Role.CPO,
                   MustBeKnown:  false,
                   PatchLocationRequest.TryParse,
                   patch => patch.Party,
                   Handler
               );

        #endregion

        #region OnPatchEVSE(Messaging, Handler)

        /// <summary>
        /// Take what changed at an EVSE, as CPOs send it over the lines of a node: a
        /// party the line says is no CPO is refused, anything of another party than
        /// the line's, and what cannot be read.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Handler">What is done with it, and answered.</param>
        public static void OnPatchEVSE(this OCPIMessaging                                                               Messaging,
                                       Func<OCPIIncomingRequest, PatchEVSERequest, CancellationToken, Task<OCPIReply>>  Handler)

            => Messaging.Take(
                   PatchEVSE,
                   [ Role.CPO ],
                   OwnedBy:      Role.CPO,
                   MustBeKnown:  false,
                   PatchEVSERequest.TryParse,
                   patch => patch.Party,
                   Handler
               );

        #endregion

        #region OnPatchConnector(Messaging, Handler)

        /// <summary>
        /// Take what changed at a connector, as CPOs send it over the lines of a
        /// node: a party the line says is no CPO is refused, anything of another
        /// party than the line's, and what cannot be read.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Handler">What is done with it, and answered.</param>
        public static void OnPatchConnector(this OCPIMessaging                                                                    Messaging,
                                            Func<OCPIIncomingRequest, PatchConnectorRequest, CancellationToken, Task<OCPIReply>>  Handler)

            => Messaging.Take(
                   PatchConnector,
                   [ Role.CPO ],
                   OwnedBy:      Role.CPO,
                   MustBeKnown:  false,
                   PatchConnectorRequest.TryParse,
                   patch => patch.Party,
                   Handler
               );

        #endregion

    }


    #region LocationRequest

    /// <summary>
    /// Which location is asked for.
    /// </summary>
    /// <param name="Party">Whose object it is.</param>
    /// <param name="LocationId">The location.</param>
    public sealed record LocationRequest(Party_Idv3   Party,
                                         Location_Id  LocationId)
    {

        #region ToJSON()

        /// <summary>
        /// The payload of the message.
        /// </summary>
        public JObject ToJSON()

            => MessageParts.Of(
                   Party,
                   new JProperty("location_id", LocationId. ToString())
               );

        #endregion

        #region TryParse(JSON, out LocationRequest, out ErrorResponse)

        /// <summary>
        /// Read the payload of the message.
        /// </summary>
        /// <param name="JSON">The payload.</param>
        /// <param name="LocationRequest">What it says.</param>
        /// <param name="ErrorResponse">Why it could not be read.</param>
        public static Boolean TryParse(JObject                                    JSON,
                                       [NotNullWhen(true)]  out LocationRequest?  LocationRequest,
                                       [NotNullWhen(false)] out String?           ErrorResponse)
        {

            LocationRequest = null;

            if (!JSON.TryReadOwner(out var party, out ErrorResponse) ||
                !JSON.TryReadId("location_id", Location_Id.TryParse, out Location_Id locationId, out ErrorResponse))
            {
                return false;
            }

            LocationRequest = new LocationRequest(party, locationId);
            return true;

        }

        #endregion

    }

    #endregion

    #region EVSERequest

    /// <summary>
    /// Which EVSE is asked for.
    /// </summary>
    /// <param name="Party">Whose object it is.</param>
    /// <param name="LocationId">The location.</param>
    /// <param name="EVSEUId">The EVSE.</param>
    public sealed record EVSERequest(Party_Idv3   Party,
                                     Location_Id  LocationId,
                                     EVSE_UId     EVSEUId)
    {

        #region ToJSON()

        /// <summary>
        /// The payload of the message.
        /// </summary>
        public JObject ToJSON()

            => MessageParts.Of(
                   Party,
                   new JProperty("location_id", LocationId. ToString()),
                   new JProperty("evse_uid",    EVSEUId.    ToString())
               );

        #endregion

        #region TryParse(JSON, out EVSERequest, out ErrorResponse)

        /// <summary>
        /// Read the payload of the message.
        /// </summary>
        /// <param name="JSON">The payload.</param>
        /// <param name="EVSERequest">What it says.</param>
        /// <param name="ErrorResponse">Why it could not be read.</param>
        public static Boolean TryParse(JObject                                JSON,
                                       [NotNullWhen(true)]  out EVSERequest?  EVSERequest,
                                       [NotNullWhen(false)] out String?       ErrorResponse)
        {

            EVSERequest = null;

            if (!JSON.TryReadOwner(out var party, out ErrorResponse) ||
                !JSON.TryReadId("location_id", Location_Id.TryParse, out Location_Id locationId, out ErrorResponse) ||
                !JSON.TryReadId("evse_uid", EVSE_UId.TryParse, out EVSE_UId evseUId, out ErrorResponse))
            {
                return false;
            }

            EVSERequest = new EVSERequest(party, locationId, evseUId);
            return true;

        }

        #endregion

    }

    #endregion

    #region ConnectorRequest

    /// <summary>
    /// Which connector is asked for.
    /// </summary>
    /// <param name="Party">Whose object it is.</param>
    /// <param name="LocationId">The location.</param>
    /// <param name="EVSEUId">The EVSE.</param>
    /// <param name="ConnectorId">The connector.</param>
    public sealed record ConnectorRequest(Party_Idv3    Party,
                                          Location_Id   LocationId,
                                          EVSE_UId      EVSEUId,
                                          Connector_Id  ConnectorId)
    {

        #region ToJSON()

        /// <summary>
        /// The payload of the message.
        /// </summary>
        public JObject ToJSON()

            => MessageParts.Of(
                   Party,
                   new JProperty("location_id",  LocationId. ToString()),
                   new JProperty("evse_uid",     EVSEUId.    ToString()),
                   new JProperty("connector_id", ConnectorId.ToString())
               );

        #endregion

        #region TryParse(JSON, out ConnectorRequest, out ErrorResponse)

        /// <summary>
        /// Read the payload of the message.
        /// </summary>
        /// <param name="JSON">The payload.</param>
        /// <param name="ConnectorRequest">What it says.</param>
        /// <param name="ErrorResponse">Why it could not be read.</param>
        public static Boolean TryParse(JObject                                     JSON,
                                       [NotNullWhen(true)]  out ConnectorRequest?  ConnectorRequest,
                                       [NotNullWhen(false)] out String?            ErrorResponse)
        {

            ConnectorRequest = null;

            if (!JSON.TryReadOwner(out var party, out ErrorResponse) ||
                !JSON.TryReadId("location_id", Location_Id.TryParse, out Location_Id locationId, out ErrorResponse) ||
                !JSON.TryReadId("evse_uid", EVSE_UId.TryParse, out EVSE_UId evseUId, out ErrorResponse) ||
                !JSON.TryReadId("connector_id", Connector_Id.TryParse, out Connector_Id connectorId, out ErrorResponse))
            {
                return false;
            }

            ConnectorRequest = new ConnectorRequest(party, locationId, evseUId, connectorId);
            return true;

        }

        #endregion

    }

    #endregion

    #region PutEVSERequest

    /// <summary>
    /// An EVSE, whole, as the message PutEVSE says it: an EVSE does not say
    /// itself of which location it is.
    /// </summary>
    /// <param name="Party">Whose object it is.</param>
    /// <param name="LocationId">The location.</param>
    /// <param name="EVSE">The EVSE.</param>
    public sealed record PutEVSERequest(Party_Idv3   Party,
                                        Location_Id  LocationId,
                                        EVSE         EVSE)
    {

        #region ToJSON()

        /// <summary>
        /// The payload of the message.
        /// </summary>
        public JObject ToJSON()

            => MessageParts.Of(
                   Party,
                   new JProperty("location_id", LocationId. ToString()),
                   new JProperty("evse",        EVSE.ToJSON())
               );

        #endregion

        #region TryParse(JSON, out PutEVSERequest, out ErrorResponse)

        /// <summary>
        /// Read the payload of the message.
        /// </summary>
        /// <param name="JSON">The payload.</param>
        /// <param name="PutEVSERequest">What it says.</param>
        /// <param name="ErrorResponse">Why it could not be read.</param>
        public static Boolean TryParse(JObject                                   JSON,
                                       [NotNullWhen(true)]  out PutEVSERequest?  PutEVSERequest,
                                       [NotNullWhen(false)] out String?          ErrorResponse)
        {

            PutEVSERequest = null;

            if (!JSON.TryReadOwner(out var party, out ErrorResponse) ||
                !JSON.TryReadId("location_id", Location_Id.TryParse, out Location_Id locationId, out ErrorResponse) ||
                !JSON.TryReadObject("evse", EVSE.TryParse, out EVSE? evse, out ErrorResponse))
            {
                return false;
            }

            PutEVSERequest = new PutEVSERequest(party, locationId, evse);
            return true;

        }

        #endregion

    }

    #endregion

    #region PutConnectorRequest

    /// <summary>
    /// A connector, whole, as the message PutConnector says it: a connector does
    /// not say itself of which EVSE it is.
    /// </summary>
    /// <param name="Party">Whose object it is.</param>
    /// <param name="LocationId">The location.</param>
    /// <param name="EVSEUId">The EVSE.</param>
    /// <param name="Connector">The connector.</param>
    public sealed record PutConnectorRequest(Party_Idv3   Party,
                                             Location_Id  LocationId,
                                             EVSE_UId     EVSEUId,
                                             Connector    Connector)
    {

        #region ToJSON()

        /// <summary>
        /// The payload of the message.
        /// </summary>
        public JObject ToJSON()

            => MessageParts.Of(
                   Party,
                   new JProperty("location_id", LocationId. ToString()),
                   new JProperty("evse_uid",    EVSEUId.    ToString()),
                   new JProperty("connector",   Connector.ToJSON())
               );

        #endregion

        #region TryParse(JSON, out PutConnectorRequest, out ErrorResponse)

        /// <summary>
        /// Read the payload of the message.
        /// </summary>
        /// <param name="JSON">The payload.</param>
        /// <param name="PutConnectorRequest">What it says.</param>
        /// <param name="ErrorResponse">Why it could not be read.</param>
        public static Boolean TryParse(JObject                                        JSON,
                                       [NotNullWhen(true)]  out PutConnectorRequest?  PutConnectorRequest,
                                       [NotNullWhen(false)] out String?               ErrorResponse)
        {

            PutConnectorRequest = null;

            if (!JSON.TryReadOwner(out var party, out ErrorResponse) ||
                !JSON.TryReadId("location_id", Location_Id.TryParse, out Location_Id locationId, out ErrorResponse) ||
                !JSON.TryReadId("evse_uid", EVSE_UId.TryParse, out EVSE_UId evseUId, out ErrorResponse) ||
                !JSON.TryReadObject("connector", (JObject json, [NotNullWhen(true)] out Connector? data, [NotNullWhen(false)] out String? error) => Connector.TryParse(json, out data, out error), out Connector? connector, out ErrorResponse))
            {
                return false;
            }

            PutConnectorRequest = new PutConnectorRequest(party, locationId, evseUId, connector);
            return true;

        }

        #endregion

    }

    #endregion

    #region PatchLocationRequest

    /// <summary>
    /// What changed at a location, as the message PatchLocation says it.
    /// </summary>
    /// <param name="Party">Whose object it is.</param>
    /// <param name="LocationId">The location.</param>
    /// <param name="Patch">What changed.</param>
    public sealed record PatchLocationRequest(Party_Idv3   Party,
                                              Location_Id  LocationId,
                                              JObject      Patch)
    {

        #region ToJSON()

        /// <summary>
        /// The payload of the message.
        /// </summary>
        public JObject ToJSON()

            => MessageParts.Of(
                   Party,
                   new JProperty("location_id", LocationId. ToString()),
                   new JProperty("patch",       Patch)
               );

        #endregion

        #region TryParse(JSON, out PatchLocationRequest, out ErrorResponse)

        /// <summary>
        /// Read the payload of the message.
        /// </summary>
        /// <param name="JSON">The payload.</param>
        /// <param name="PatchLocationRequest">What it says.</param>
        /// <param name="ErrorResponse">Why it could not be read.</param>
        public static Boolean TryParse(JObject                                         JSON,
                                       [NotNullWhen(true)]  out PatchLocationRequest?  PatchLocationRequest,
                                       [NotNullWhen(false)] out String?                ErrorResponse)
        {

            PatchLocationRequest = null;

            if (!JSON.TryReadOwner(out var party, out ErrorResponse) ||
                !JSON.TryReadId("location_id", Location_Id.TryParse, out Location_Id locationId, out ErrorResponse) ||
                !JSON.TryReadPatch("id", out var patch, out _, out ErrorResponse))
            {
                return false;
            }

            PatchLocationRequest = new PatchLocationRequest(party, locationId, patch);
            return true;

        }

        #endregion

    }

    #endregion

    #region PatchEVSERequest

    /// <summary>
    /// What changed at one EVSE, as the message PatchEVSE says it.
    /// </summary>
    /// <param name="Party">Whose object it is.</param>
    /// <param name="LocationId">The location.</param>
    /// <param name="EVSEUId">The EVSE.</param>
    /// <param name="Patch">What changed.</param>
    public sealed record PatchEVSERequest(Party_Idv3   Party,
                                          Location_Id  LocationId,
                                          EVSE_UId     EVSEUId,
                                          JObject      Patch)
    {

        #region ToJSON()

        /// <summary>
        /// The payload of the message.
        /// </summary>
        public JObject ToJSON()

            => MessageParts.Of(
                   Party,
                   new JProperty("location_id", LocationId. ToString()),
                   new JProperty("evse_uid",    EVSEUId.    ToString()),
                   new JProperty("patch",       Patch)
               );

        #endregion

        #region TryParse(JSON, out PatchEVSERequest, out ErrorResponse)

        /// <summary>
        /// Read the payload of the message.
        /// </summary>
        /// <param name="JSON">The payload.</param>
        /// <param name="PatchEVSERequest">What it says.</param>
        /// <param name="ErrorResponse">Why it could not be read.</param>
        public static Boolean TryParse(JObject                                     JSON,
                                       [NotNullWhen(true)]  out PatchEVSERequest?  PatchEVSERequest,
                                       [NotNullWhen(false)] out String?            ErrorResponse)
        {

            PatchEVSERequest = null;

            if (!JSON.TryReadOwner(out var party, out ErrorResponse) ||
                !JSON.TryReadId("location_id", Location_Id.TryParse, out Location_Id locationId, out ErrorResponse) ||
                !JSON.TryReadId("evse_uid", EVSE_UId.TryParse, out EVSE_UId evseUId, out ErrorResponse) ||
                !JSON.TryReadPatch("uid", out var patch, out _, out ErrorResponse))
            {
                return false;
            }

            PatchEVSERequest = new PatchEVSERequest(party, locationId, evseUId, patch);
            return true;

        }

        #endregion

    }

    #endregion

    #region PatchConnectorRequest

    /// <summary>
    /// What changed at one connector, as the message PatchConnector says it.
    /// </summary>
    /// <param name="Party">Whose object it is.</param>
    /// <param name="LocationId">The location.</param>
    /// <param name="EVSEUId">The EVSE.</param>
    /// <param name="ConnectorId">The connector.</param>
    /// <param name="Patch">What changed.</param>
    public sealed record PatchConnectorRequest(Party_Idv3    Party,
                                               Location_Id   LocationId,
                                               EVSE_UId      EVSEUId,
                                               Connector_Id  ConnectorId,
                                               JObject       Patch)
    {

        #region ToJSON()

        /// <summary>
        /// The payload of the message.
        /// </summary>
        public JObject ToJSON()

            => MessageParts.Of(
                   Party,
                   new JProperty("location_id",  LocationId. ToString()),
                   new JProperty("evse_uid",     EVSEUId.    ToString()),
                   new JProperty("connector_id", ConnectorId.ToString()),
                   new JProperty("patch",        Patch)
               );

        #endregion

        #region TryParse(JSON, out PatchConnectorRequest, out ErrorResponse)

        /// <summary>
        /// Read the payload of the message.
        /// </summary>
        /// <param name="JSON">The payload.</param>
        /// <param name="PatchConnectorRequest">What it says.</param>
        /// <param name="ErrorResponse">Why it could not be read.</param>
        public static Boolean TryParse(JObject                                          JSON,
                                       [NotNullWhen(true)]  out PatchConnectorRequest?  PatchConnectorRequest,
                                       [NotNullWhen(false)] out String?                 ErrorResponse)
        {

            PatchConnectorRequest = null;

            if (!JSON.TryReadOwner(out var party, out ErrorResponse) ||
                !JSON.TryReadId("location_id", Location_Id.TryParse, out Location_Id locationId, out ErrorResponse) ||
                !JSON.TryReadId("evse_uid", EVSE_UId.TryParse, out EVSE_UId evseUId, out ErrorResponse) ||
                !JSON.TryReadId("connector_id", Connector_Id.TryParse, out Connector_Id connectorId, out ErrorResponse) ||
                !JSON.TryReadPatch("id", out var patch, out _, out ErrorResponse))
            {
                return false;
            }

            PatchConnectorRequest = new PatchConnectorRequest(party, locationId, evseUId, connectorId, patch);
            return true;

        }

        #endregion

    }

    #endregion

}
