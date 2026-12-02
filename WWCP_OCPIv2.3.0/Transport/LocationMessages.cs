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
    /// The locations module of OCPI over a WebSocket or SSH: what a CPO sends
    /// an EMSP as a PUT of a location and a PATCH of an EVSE over HTTP, as the
    /// messages PutLocation and PatchEVSE.
    /// </summary>
    /// <remarks>
    /// What a request over HTTP says in its URL - whose location it is, which
    /// one, which EVSE of it - the message says in its payload:
    /// "country_code", "party_id", and for PatchEVSE "location_id", "evse_uid"
    /// and the "patch" itself. A CPO sends only its own locations: a payload of
    /// another party than the line's is refused.
    /// </remarks>
    public static class LocationMessages
    {

        #region Data

        /// <summary>
        /// A CPO sends an EMSP one of its locations, whole: new, or again.
        /// </summary>
        public const String PutLocation  = "PutLocation";

        /// <summary>
        /// A CPO tells an EMSP what changed at one EVSE of a location - its
        /// status, above all.
        /// </summary>
        public const String PatchEVSE    = "PatchEVSE";

        /// <summary>
        /// The version of OCPI these messages are of.
        /// </summary>
        public static String VersionLabel
            => Version.Id.ToString();

        #endregion


        #region SendPutLocation(Messaging, Destination, Location, ...)

        /// <summary>
        /// Send a location, whole, to the EMSP at the far end of a line.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Destination">The EMSP, as the line names it.</param>
        /// <param name="Location">The location, with its EVSEs.</param>
        /// <param name="RequestTimeout">How long the EMSP is given to answer.</param>
        /// <param name="EventTrackingId">An event tracking identification.</param>
        /// <param name="CancellationToken">A token to cancel the request.</param>
        public static Task<OCPIMessageResult> SendPutLocation(this OCPIMessaging  Messaging,
                                                              NetworkingNode_Id   Destination,
                                                              Location            Location,
                                                              TimeSpan?           RequestTimeout      = null,
                                                              EventTracking_Id?   EventTrackingId     = null,
                                                              CancellationToken   CancellationToken   = default)

            => Messaging.SendRequest(
                   Destination,
                   VersionLabel,
                   PutLocation,
                   Location.ToJSON(),
                   RequestTimeout,
                   EventTrackingId,
                   CancellationToken
               );

        #endregion

        #region SendPatchEVSE  (Messaging, Destination, Party, LocationId, EVSEUId, Patch, ...)

        /// <summary>
        /// Tell the EMSP at the far end of a line what changed at one EVSE.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Destination">The EMSP, as the line names it.</param>
        /// <param name="Party">The CPO whose location it is.</param>
        /// <param name="LocationId">The location.</param>
        /// <param name="EVSEUId">The EVSE.</param>
        /// <param name="Patch">What changed: {"status": "CHARGING", "last_updated": ...}, say.</param>
        /// <param name="RequestTimeout">How long the EMSP is given to answer.</param>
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

            => Messaging.SendRequest(
                   Destination,
                   VersionLabel,
                   PatchEVSE,
                   new PatchEVSERequest(Party, LocationId, EVSEUId, Patch).ToJSON(),
                   RequestTimeout,
                   EventTrackingId,
                   CancellationToken
               );

        #endregion


        #region OnPutLocation  (Messaging, Handler)

        /// <summary>
        /// Take the locations CPOs send over the lines of a node: a party the
        /// line says is no CPO is refused, a location of another party than the
        /// line's, and a location that cannot be read.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Handler">What is done with the location, and answered.</param>
        public static void OnPutLocation(this OCPIMessaging                                                    Messaging,
                                         Func<OCPIIncomingRequest, Location, CancellationToken, Task<OCPIReply>>  Handler)

            => Messaging.Handle(
                   VersionLabel,
                   PutLocation,
                   (request, cancellationToken) => {

                       if (Refused(request) is { } refused)
                           return Task.FromResult(refused);

                       if (!Location.TryParse(request.Payload, out var location, out var errorResponse))
                           return Task.FromResult(OCPIReply.Error(OCPIFrameErrors.FormationViolation,
                                                                  $"The PutLocation could not be read: {errorResponse}"));

                       if (OfAnother(request, Party_Idv3.From(location.CountryCode, location.PartyId)) is { } ofAnother)
                           return Task.FromResult(ofAnother);

                       return Handler(request, location, cancellationToken);

                   }
               );

        #endregion

        #region OnPatchEVSE    (Messaging, Handler)

        /// <summary>
        /// Take what changed at EVSEs, as CPOs send it over the lines of a node:
        /// a party the line says is no CPO is refused, a patch of a location of
        /// another party than the line's, and a patch that cannot be read.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Handler">What is done with the patch, and answered.</param>
        public static void OnPatchEVSE(this OCPIMessaging                                                            Messaging,
                                       Func<OCPIIncomingRequest, PatchEVSERequest, CancellationToken, Task<OCPIReply>>  Handler)

            => Messaging.Handle(
                   VersionLabel,
                   PatchEVSE,
                   (request, cancellationToken) => {

                       if (Refused(request) is { } refused)
                           return Task.FromResult(refused);

                       if (!PatchEVSERequest.TryParse(request.Payload, out var patchEVSE, out var errorResponse))
                           return Task.FromResult(OCPIReply.Error(OCPIFrameErrors.FormationViolation,
                                                                  $"The PatchEVSE could not be read: {errorResponse}"));

                       if (OfAnother(request, patchEVSE.Party) is { } ofAnother)
                           return Task.FromResult(ofAnother);

                       return Handler(request, patchEVSE, cancellationToken);

                   }
               );

        #endregion


        #region (private) Refused(Request) / OfAnother(Request, Party)

        private static OCPIReply? Refused(OCPIIncomingRequest Request)

            => Request.Party is not null &&
               Request.Party.Role != Role.CPO

                   ? OCPIReply.Error(OCPIFrameErrors.SecurityError,
                                     $"Only a CPO sends locations, and {Request.Party} is none!")

                   : null;

        private static OCPIReply? OfAnother(OCPIIncomingRequest  Request,
                                            Party_Idv3           Party)

            => Request.Party is not null &&
               Request.Party.Id != Party

                   ? OCPIReply.Error(OCPIFrameErrors.SecurityError,
                                     $"The line is of '{Request.Party.Id}', and the location of '{Party}'!")

                   : null;

        #endregion

    }


    #region PatchEVSERequest

    /// <summary>
    /// What changed at one EVSE, as the message PatchEVSE says it.
    /// </summary>
    /// <param name="Party">The CPO whose location it is.</param>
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
        /// The payload of the message PatchEVSE.
        /// </summary>
        public JObject ToJSON()

            => new (
                   new JProperty("country_code",  Party.CountryCode.ToString()),
                   new JProperty("party_id",      Party.PartyId.    ToString()),
                   new JProperty("location_id",   LocationId.       ToString()),
                   new JProperty("evse_uid",      EVSEUId.          ToString()),
                   new JProperty("patch",         Patch)
               );

        #endregion

        #region TryParse(JSON, out PatchEVSERequest, out ErrorResponse)

        /// <summary>
        /// Read the payload of the message PatchEVSE.
        /// </summary>
        /// <param name="JSON">The payload.</param>
        /// <param name="PatchEVSERequest">What changed, at which EVSE.</param>
        /// <param name="ErrorResponse">Why it could not be read.</param>
        public static Boolean TryParse(JObject                                    JSON,
                                       [NotNullWhen(true)]  out PatchEVSERequest?  PatchEVSERequest,
                                       [NotNullWhen(false)] out String?            ErrorResponse)
        {

            PatchEVSERequest = null;

            if (JSON["country_code"]?.Type != JTokenType.String ||
                JSON["party_id"]?.    Type != JTokenType.String ||
                !CountryCode.TryParse(JSON.Value<String>("country_code")!, out var countryCode) ||
                !Party_Id.   TryParse(JSON.Value<String>("party_id")!,     out var partyId))
            {
                ErrorResponse = "'country_code' and 'party_id' say no party!";
                return false;
            }

            if (JSON["location_id"]?.Type != JTokenType.String ||
                !Location_Id.TryParse(JSON.Value<String>("location_id")!, out var locationId))
            {
                ErrorResponse = "'location_id' is missing, or no location identification!";
                return false;
            }

            if (JSON["evse_uid"]?.Type != JTokenType.String ||
                !EVSE_UId.TryParse(JSON.Value<String>("evse_uid")!, out var evseUId))
            {
                ErrorResponse = "'evse_uid' is missing, or no EVSE identification!";
                return false;
            }

            if (JSON["patch"] is not JObject patch)
            {
                ErrorResponse = "'patch' is missing, or no object!";
                return false;
            }

            PatchEVSERequest  = new PatchEVSERequest(Party_Idv3.From(countryCode, partyId), locationId, evseUId, patch);
            ErrorResponse     = null;
            return true;

        }

        #endregion

    }

    #endregion

}
