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

using System.Diagnostics;
using System.Collections.Concurrent;
using System.Runtime.CompilerServices;

using Newtonsoft.Json.Linq;

using org.GraphDefined.Vanaheimr.Illias;
using org.GraphDefined.Vanaheimr.Hermod.HTTP;
using Hermod = org.GraphDefined.Vanaheimr.Hermod.HTTP;

using cloud.charging.open.protocols.OCPI;
using cloud.charging.open.protocols.OCPI.Transport;
using cloud.charging.open.protocols.WWCP.NetworkingNode;
using cloud.charging.open.protocols.OCPIv2_3_0.EMSP.HTTP;

#endregion

namespace cloud.charging.open.protocols.OCPIv2_3_0
{

    #region OnPutLocation    (Request|Response)Delegate

    /// <summary>
    /// A delegate called whenever a PUT Location request was received.
    /// </summary>
    public delegate Task OnPutLocationRequestDelegate2 (DateTimeOffset       Timestamp,
                                                        EMSP_HTTPAPI         Sender,
                                                        EventTracking_Id     EventTrackingId,
                                                        CountryCode?         From_CountryCode,
                                                        Party_Id?            From_PartyId,
                                                        CountryCode?         To_CountryCode,
                                                        Party_Id?            To_PartyId,

                                                        Location             Location,

                                                        CancellationToken    CancellationToken);

    /// <summary>
    /// A delegate whenever a response to a PUT Location request had been sent.
    /// </summary>
    public delegate Task OnPutLocationResponseDelegate2(DateTimeOffset       Timestamp,
                                                        EMSP_HTTPAPI         Sender,
                                                        EventTracking_Id     EventTrackingId,
                                                        CountryCode?         From_CountryCode,
                                                        Party_Id?            From_PartyId,
                                                        CountryCode?         To_CountryCode,
                                                        Party_Id?            To_PartyId,

                                                        Location             Location,

                                                        TimeSpan             Runtime,
                                                        CancellationToken    CancellationToken);

    #endregion

    #region OnPatchLocation  (Request|Response)Delegate

    /// <summary>
    /// A delegate called whenever a PATCH Location request was received.
    /// </summary>
    public delegate Task OnPatchLocationRequestDelegate2 (DateTimeOffset       Timestamp,
                                                          EMSP_HTTPAPI         Sender,
                                                          EventTracking_Id     EventTrackingId,
                                                          CountryCode?         From_CountryCode,
                                                          Party_Id?            From_PartyId,
                                                          CountryCode?         To_CountryCode,
                                                          Party_Id?            To_PartyId,

                                                          Location_Id          LocationId,
                                                          JObject              LocationPatch,

                                                          CancellationToken    CancellationToken);

    /// <summary>
    /// A delegate whenever a response to a PATCH Location request had been sent.
    /// </summary>
    public delegate Task OnPatchLocationResponseDelegate2(DateTimeOffset       Timestamp,
                                                          EMSP_HTTPAPI         Sender,
                                                          EventTracking_Id     EventTrackingId,
                                                          CountryCode?         From_CountryCode,
                                                          Party_Id?            From_PartyId,
                                                          CountryCode?         To_CountryCode,
                                                          Party_Id?            To_PartyId,

                                                          Location_Id          LocationId,
                                                          JObject              LocationPatch,

                                                          TimeSpan             Runtime,
                                                          CancellationToken    CancellationToken);

    #endregion

    #region OnPutEVSE        (Request|Response)Delegate

    /// <summary>
    /// A delegate called whenever a PUT EVSE request was received.
    /// </summary>
    public delegate Task OnPutEVSERequestDelegate2 (DateTimeOffset       Timestamp,
                                                    EMSP_HTTPAPI         Sender,
                                                    EventTracking_Id     EventTrackingId,
                                                    CountryCode?         From_CountryCode,
                                                    Party_Id?            From_PartyId,
                                                    CountryCode?         To_CountryCode,
                                                    Party_Id?            To_PartyId,

                                                    EVSE                 EVSE,

                                                    CancellationToken    CancellationToken);

    /// <summary>
    /// A delegate whenever a response to a PUT EVSE request had been sent.
    /// </summary>
    public delegate Task OnPutEVSEResponseDelegate2(DateTimeOffset       Timestamp,
                                                    EMSP_HTTPAPI         Sender,
                                                    EventTracking_Id     EventTrackingId,
                                                    CountryCode?         From_CountryCode,
                                                    Party_Id?            From_PartyId,
                                                    CountryCode?         To_CountryCode,
                                                    Party_Id?            To_PartyId,

                                                    EVSE                 EVSE,

                                                    TimeSpan             Runtime,
                                                    CancellationToken    CancellationToken);

    #endregion

    #region OnPatchEVSE      (Request|Response)Delegate

    /// <summary>
    /// A delegate called whenever a PATCH EVSE request was received.
    /// </summary>
    public delegate Task OnPatchEVSERequestDelegate2 (DateTimeOffset       Timestamp,
                                                      EMSP_HTTPAPI         Sender,
                                                      EventTracking_Id     EventTrackingId,
                                                      CountryCode?         From_CountryCode,
                                                      Party_Id?            From_PartyId,
                                                      CountryCode?         To_CountryCode,
                                                      Party_Id?            To_PartyId,

                                                      EVSE_UId             EVSEUId,
                                                      JObject              EVSEPatch,

                                                      CancellationToken    CancellationToken);

    /// <summary>
    /// A delegate whenever a response to a PATCH EVSE request had been sent.
    /// </summary>
    public delegate Task OnPatchEVSEResponseDelegate2(DateTimeOffset       Timestamp,
                                                      EMSP_HTTPAPI         Sender,
                                                      EventTracking_Id     EventTrackingId,
                                                      CountryCode?         From_CountryCode,
                                                      Party_Id?            From_PartyId,
                                                      CountryCode?         To_CountryCode,
                                                      Party_Id?            To_PartyId,

                                                      EVSE_UId             EVSEUId,
                                                      JObject              EVSEPatch,

                                                      TimeSpan             Runtime,
                                                      CancellationToken    CancellationToken);

    #endregion

    #region OnPutConnector   (Request|Response)Delegate

    /// <summary>
    /// A delegate called whenever a PUT Connector request was received.
    /// </summary>
    public delegate Task OnPutConnectorRequestDelegate2 (DateTimeOffset       Timestamp,
                                                         EMSP_HTTPAPI         Sender,
                                                         EventTracking_Id     EventTrackingId,
                                                         CountryCode?         From_CountryCode,
                                                         Party_Id?            From_PartyId,
                                                         CountryCode?         To_CountryCode,
                                                         Party_Id?            To_PartyId,

                                                         Connector            Connector,

                                                         CancellationToken    CancellationToken);

    /// <summary>
    /// A delegate whenever a response to a PUT Connector request had been sent.
    /// </summary>
    public delegate Task OnPutConnectorResponseDelegate2(DateTimeOffset       Timestamp,
                                                         EMSP_HTTPAPI         Sender,
                                                         EventTracking_Id     EventTrackingId,
                                                         CountryCode?         From_CountryCode,
                                                         Party_Id?            From_PartyId,
                                                         CountryCode?         To_CountryCode,
                                                         Party_Id?            To_PartyId,

                                                         Connector            Connector,

                                                         TimeSpan             Runtime,
                                                         CancellationToken    CancellationToken);

    #endregion

    #region OnPatchConnector (Request|Response)Delegate

    /// <summary>
    /// A delegate called whenever a PATCH Connector request was received.
    /// </summary>
    public delegate Task OnPatchConnectorRequestDelegate2 (DateTimeOffset       Timestamp,
                                                           EMSP_HTTPAPI         Sender,
                                                           EventTracking_Id     EventTrackingId,
                                                           CountryCode?         From_CountryCode,
                                                           Party_Id?            From_PartyId,
                                                           CountryCode?         To_CountryCode,
                                                           Party_Id?            To_PartyId,

                                                           Connector_Id         ConnectorId,
                                                           JObject              ConnectorPatch,

                                                           CancellationToken    CancellationToken);

    /// <summary>
    /// A delegate whenever a response to a PATCH Connector request had been sent.
    /// </summary>
    public delegate Task OnPatchConnectorResponseDelegate2(DateTimeOffset       Timestamp,
                                                           EMSP_HTTPAPI         Sender,
                                                           EventTracking_Id     EventTrackingId,
                                                           CountryCode?         From_CountryCode,
                                                           Party_Id?            From_PartyId,
                                                           CountryCode?         To_CountryCode,
                                                           Party_Id?            To_PartyId,

                                                           Connector_Id         ConnectorId,
                                                           JObject              ConnectorPatch,

                                                           TimeSpan             Runtime,
                                                           CancellationToken    CancellationToken);

    #endregion


    #region OnPutTariff      (Request|Response)Delegate

    /// <summary>
    /// A delegate called whenever a PUT Tariff request was received.
    /// </summary>
    public delegate Task OnPutTariffRequestDelegate2 (DateTimeOffset       Timestamp,
                                                      EMSP_HTTPAPI         Sender,
                                                      EventTracking_Id     EventTrackingId,
                                                      CountryCode?         From_CountryCode,
                                                      Party_Id?            From_PartyId,
                                                      CountryCode?         To_CountryCode,
                                                      Party_Id?            To_PartyId,

                                                      Tariff               Tariff,

                                                      CancellationToken    CancellationToken);

    /// <summary>
    /// A delegate whenever a response to a PUT Tariff request had been sent.
    /// </summary>
    public delegate Task OnPutTariffResponseDelegate2(DateTimeOffset       Timestamp,
                                                      EMSP_HTTPAPI         Sender,
                                                      EventTracking_Id     EventTrackingId,
                                                      CountryCode?         From_CountryCode,
                                                      Party_Id?            From_PartyId,
                                                      CountryCode?         To_CountryCode,
                                                      Party_Id?            To_PartyId,

                                                      Tariff               Tariff,

                                                      TimeSpan             Runtime,
                                                      CancellationToken    CancellationToken);

    #endregion


    #region OnPutSession     (Request|Response)Delegate

    /// <summary>
    /// A delegate called whenever a PUT Session request was received.
    /// </summary>
    public delegate Task OnPutSessionRequestDelegate2 (DateTimeOffset       Timestamp,
                                                       EMSP_HTTPAPI         Sender,
                                                       EventTracking_Id     EventTrackingId,
                                                       CountryCode?         From_CountryCode,
                                                       Party_Id?            From_PartyId,
                                                       CountryCode?         To_CountryCode,
                                                       Party_Id?            To_PartyId,

                                                       Session              Session,

                                                       CancellationToken    CancellationToken);

    /// <summary>
    /// A delegate whenever a response to a PUT Session request had been sent.
    /// </summary>
    public delegate Task OnPutSessionResponseDelegate2(DateTimeOffset       Timestamp,
                                                       EMSP_HTTPAPI         Sender,
                                                       EventTracking_Id     EventTrackingId,
                                                       CountryCode?         From_CountryCode,
                                                       Party_Id?            From_PartyId,
                                                       CountryCode?         To_CountryCode,
                                                       Party_Id?            To_PartyId,

                                                       Session              Session,

                                                       TimeSpan             Runtime,
                                                       CancellationToken    CancellationToken);

    #endregion

    #region OnPatchSession   (Request|Response)Delegate

    /// <summary>
    /// A delegate called whenever a PATCH Session request was received.
    /// </summary>
    public delegate Task OnPatchSessionRequestDelegate2 (DateTimeOffset       Timestamp,
                                                         EMSP_HTTPAPI         Sender,
                                                         EventTracking_Id     EventTrackingId,
                                                         CountryCode?         From_CountryCode,
                                                         Party_Id?            From_PartyId,
                                                         CountryCode?         To_CountryCode,
                                                         Party_Id?            To_PartyId,

                                                         Session_Id           SessionId,
                                                         JObject              SessionPatch,

                                                         CancellationToken    CancellationToken);

    /// <summary>
    /// A delegate whenever a response to a PATCH Session request had been sent.
    /// </summary>
    public delegate Task OnPatchSessionResponseDelegate2(DateTimeOffset       Timestamp,
                                                         EMSP_HTTPAPI         Sender,
                                                         EventTracking_Id     EventTrackingId,
                                                         CountryCode?         From_CountryCode,
                                                         Party_Id?            From_PartyId,
                                                         CountryCode?         To_CountryCode,
                                                         Party_Id?            To_PartyId,

                                                         Session_Id           SessionId,
                                                         JObject              SessionPatch,

                                                         TimeSpan             Runtime,
                                                         CancellationToken    CancellationToken);

    #endregion


    #region OnPostCDR        (Request|Response)Delegate

    /// <summary>
    /// A delegate called whenever a POST CDR request was received.
    /// </summary>
    public delegate Task OnPostCDRRequestDelegate2 (DateTimeOffset       Timestamp,
                                                    EMSP_HTTPAPI         Sender,
                                                    EventTracking_Id     EventTrackingId,
                                                    CountryCode?         From_CountryCode,
                                                    Party_Id?            From_PartyId,
                                                    CountryCode?         To_CountryCode,
                                                    Party_Id?            To_PartyId,

                                                    CDR                  CDR,

                                                    CancellationToken    CancellationToken);

    /// <summary>
    /// A delegate whenever a response to a POST CDR request had been sent.
    /// </summary>
    public delegate Task OnPostCDRResponseDelegate2(DateTimeOffset       Timestamp,
                                                    EMSP_HTTPAPI         Sender,
                                                    EventTracking_Id     EventTrackingId,
                                                    CountryCode?         From_CountryCode,
                                                    Party_Id?            From_PartyId,
                                                    CountryCode?         To_CountryCode,
                                                    Party_Id?            To_PartyId,

                                                    CDR                  CDR,

                                                    Hermod.Location      CDRLocation,
                                                    TimeSpan             Runtime,
                                                    CancellationToken    CancellationToken);

    #endregion


    #region OnPostToken      (Request|Response)Delegate

    /// <summary>
    /// A delegate called whenever a POST Token request was received.
    /// </summary>
    public delegate Task OnPostTokenRequestDelegate2 (DateTimeOffset       Timestamp,
                                                      EMSP_HTTPAPI         Sender,
                                                      EventTracking_Id     EventTrackingId,
                                                      CountryCode?         From_CountryCode,
                                                      Party_Id?            From_PartyId,
                                                      CountryCode?         To_CountryCode,
                                                      Party_Id?            To_PartyId,

                                                      Token_Id             TokenId,
                                                      TokenType?           RequestedTokenType,
                                                      LocationReference?   LocationReference,
                                                      CancellationToken    CancellationToken);

    /// <summary>
    /// A delegate whenever a response to a POST Token request had been sent.
    /// </summary>
    public delegate Task OnPostTokenResponseDelegate2(DateTimeOffset       Timestamp,
                                                      EMSP_HTTPAPI         Sender,
                                                      EventTracking_Id     EventTrackingId,
                                                      CountryCode?         From_CountryCode,
                                                      Party_Id?            From_PartyId,
                                                      CountryCode?         To_CountryCode,
                                                      Party_Id?            To_PartyId,

                                                      Token_Id             TokenId,
                                                      TokenType?           RequestedTokenType,
                                                      LocationReference?   LocationReference,

                                                      AuthorizationInfo    Result,
                                                      TimeSpan             Runtime,
                                                      CancellationToken    CancellationToken);

    #endregion



    /// <summary>
    /// The HTTP API for e-mobility service providers.
    /// CPOs will connect to this API.
    /// </summary>
    public class EMSP_HTTPAPI : AHTTPExtAPIExtension2<CommonAPI, HTTPExtAPI>
    {

        #region (class) APICounters

        public class APICounters(APICounterValues?  PutLocation      = null,
                                 APICounterValues?  PatchLocation    = null,
                                 APICounterValues?  PutEVSE          = null,
                                 APICounterValues?  PatchEVSE        = null,
                                 APICounterValues?  PutConnector     = null,
                                 APICounterValues?  PatchConnector   = null,
                                 APICounterValues?  PutTariff        = null,
                                 APICounterValues?  PutSession       = null,
                                 APICounterValues?  PatchSession     = null,
                                 APICounterValues?  PostCDR          = null,
                                 APICounterValues?  PostToken        = null)
        {

            public APICounterValues PutLocation      { get; } = PutLocation    ?? new APICounterValues();
            public APICounterValues PatchLocation    { get; } = PatchLocation  ?? new APICounterValues();
            public APICounterValues PutEVSE          { get; } = PutEVSE        ?? new APICounterValues();
            public APICounterValues PatchEVSE        { get; } = PatchEVSE      ?? new APICounterValues();
            public APICounterValues PutConnector     { get; } = PutConnector   ?? new APICounterValues();
            public APICounterValues PatchConnector   { get; } = PatchConnector ?? new APICounterValues();
            public APICounterValues PutTariff        { get; } = PutTariff      ?? new APICounterValues();
            public APICounterValues PutSession       { get; } = PutSession     ?? new APICounterValues();
            public APICounterValues PatchSession     { get; } = PatchSession   ?? new APICounterValues();
            public APICounterValues PostCDR          { get; } = PostCDR        ?? new APICounterValues();
            public APICounterValues PostToken        { get; } = PostToken      ?? new APICounterValues();

            public JObject ToJSON()

                => JSONObject.Create(

                       new JProperty("PutLocation",     PutLocation.   ToJSON()),
                       new JProperty("PatchLocation",   PatchLocation. ToJSON()),
                       new JProperty("PutEVSE",         PutEVSE.       ToJSON()),
                       new JProperty("PatchEVSE",       PatchEVSE.     ToJSON()),
                       new JProperty("PutConnector",    PutConnector.  ToJSON()),
                       new JProperty("PatchConnector",  PatchConnector.ToJSON()),
                       new JProperty("PutTariff",       PutTariff.     ToJSON()),
                       new JProperty("PutSession",      PutSession.    ToJSON()),
                       new JProperty("PatchSession",    PatchSession.  ToJSON()),
                       new JProperty("PostCDR",         PostCDR.       ToJSON()),
                       new JProperty("PostToken",       PostToken.     ToJSON())

                   );

        }

        #endregion


        #region Data

        /// <summary>
        /// The default HTTP server name.
        /// </summary>
        public new const           String    DefaultHTTPServiceName   = $"GraphDefined OCPI {Version.String} EMSP HTTP API";

        /// <summary>
        /// The default HTTP URL path prefix.
        /// </summary>
        public     static readonly HTTPPath  DefaultURLPathPrefix     = HTTPPath.Parse($"{Version.String}/emsp/");

        /// <summary>
        /// The default EMSP API logfile name.
        /// </summary>
        public     const           String    DefaultLogfileName       = $"OCPI{Version.String}_EMSPAPI.log";

        #endregion

        #region Properties

        /// <summary>
        /// The OCPI CommonAPI.
        /// </summary>
        public CommonAPI             CommonAPI
            => HTTPBaseAPI;

        /// <summary>
        /// (Dis-)allow PUTting of object having an earlier 'LastUpdated'-timestamp then already existing objects.
        /// OCPI v2.3.x does not define any behaviour for this.
        /// </summary>
        public Boolean?              AllowDowngrades    { get; }

        /// <summary>
        /// API Counters.
        /// </summary>
        public APICounters           Counters           { get; }

        /// <summary>
        /// The EMSP HTTP API logger.
        /// </summary>
        public EMSP_HTTPAPI_Logger?  HTTPLogger         { get; }

        #endregion

        #region Custom JSON parsers

        #endregion

        #region Custom JSON serializers

        public CustomJObjectSerializerDelegate<Location>?                    CustomLocationSerializer                      { get; set; }
        public CustomJObjectSerializerDelegate<PublishToken>?                CustomPublishTokenSerializer                  { get; set; }
        public CustomJObjectSerializerDelegate<AdditionalGeoLocation>?       CustomAdditionalGeoLocationSerializer         { get; set; }
        public CustomJObjectSerializerDelegate<EVSE>?                        CustomEVSESerializer                          { get; set; }
        public CustomJObjectSerializerDelegate<StatusSchedule>?              CustomStatusScheduleSerializer                { get; set; }
        public CustomJObjectSerializerDelegate<Connector>?                   CustomConnectorSerializer                     { get; set; }
        public CustomJObjectSerializerDelegate<EnergyMeter<Location>>?       CustomLocationEnergyMeterSerializer           { get; set; }
        public CustomJObjectSerializerDelegate<EnergyMeter<EVSE>>?           CustomEVSEEnergyMeterSerializer               { get; set; }
        public CustomJObjectSerializerDelegate<TransparencySoftwareStatus>?  CustomTransparencySoftwareStatusSerializer    { get; set; }
        public CustomJObjectSerializerDelegate<TransparencySoftware>?        CustomTransparencySoftwareSerializer          { get; set; }
        public CustomJObjectSerializerDelegate<Parking>?                     CustomParkingSerializer                       { get; set; }
        public CustomJObjectSerializerDelegate<EVSEParking>?                 CustomEVSEParkingSerializer                   { get; set; }
        public CustomJObjectSerializerDelegate<DisplayText>?                 CustomDisplayTextSerializer                   { get; set; }
        public CustomJObjectSerializerDelegate<BusinessDetails>?             CustomBusinessDetailsSerializer               { get; set; }
        public CustomJObjectSerializerDelegate<Hours>?                       CustomHoursSerializer                         { get; set; }
        public CustomJObjectSerializerDelegate<Image>?                       CustomImageSerializer                         { get; set; }
        public CustomJObjectSerializerDelegate<EnergyMix>?                   CustomEnergyMixSerializer                     { get; set; }
        public CustomJObjectSerializerDelegate<EnergySource>?                CustomEnergySourceSerializer                  { get; set; }
        public CustomJObjectSerializerDelegate<EnvironmentalImpact>?         CustomEnvironmentalImpactSerializer           { get; set; }


        public CustomJObjectSerializerDelegate<Tariff>?                      CustomTariffSerializer                        { get; set; }
        public CustomJObjectSerializerDelegate<Price>?                       CustomPriceSerializer                         { get; set; }
        public CustomJObjectSerializerDelegate<TariffElement>?               CustomTariffElementSerializer                 { get; set; }
        public CustomJObjectSerializerDelegate<PriceComponent>?              CustomPriceComponentSerializer                { get; set; }
        public CustomJObjectSerializerDelegate<PriceLimit>?                  CustomPriceLimitSerializer                    { get; set; }
        public CustomJObjectSerializerDelegate<TaxAmount>?                   CustomTaxAmountSerializer                     { get; set; }
        public CustomJObjectSerializerDelegate<TariffRestrictions>?          CustomTariffRestrictionsSerializer            { get; set; }


        public CustomJObjectSerializerDelegate<Session>?                     CustomSessionSerializer                       { get; set; }
        public CustomJObjectSerializerDelegate<CDRToken>?                    CustomCDRTokenSerializer                      { get; set; }
        public CustomJObjectSerializerDelegate<ChargingPeriod>?              CustomChargingPeriodSerializer                { get; set; }
        public CustomJObjectSerializerDelegate<CDRDimension>?                CustomCDRDimensionSerializer                  { get; set; }


        public CustomJObjectSerializerDelegate<CDR>?                         CustomCDRSerializer                           { get; set; }
        public CustomJObjectSerializerDelegate<CDRLocation>?                 CustomCDRLocationSerializer                   { get; set; }
        public CustomJObjectSerializerDelegate<SignedData>?                  CustomSignedDataSerializer                    { get; set; }
        public CustomJObjectSerializerDelegate<SignedValue>?                 CustomSignedValueSerializer                   { get; set; }


        public CustomJObjectSerializerDelegate<Token>?                       CustomTokenSerializer                         { get; set; }
        public CustomJObjectSerializerDelegate<EnergyContract>?              CustomEnergyContractSerializer                { get; set; }

        public CustomJObjectSerializerDelegate<AuthorizationInfo>?           CustomAuthorizationInfoSerializer             { get; set; }
        public CustomJObjectSerializerDelegate<LocationReference>?           CustomLocationReferenceSerializer             { get; set; }

        #endregion

        #region Events

        public HTTP_Events  HTTPEvents    { get; } = new HTTP_Events();

        public class HTTP_Events
        {

            #region Location(s)

            #region (protected internal) GetLocationsHTTPRequest    (Request)

            /// <summary>
            /// An event sent whenever a GET locations HTTP request was received.
            /// </summary>
            public OCPIRequestLogEvent OnGetLocationsHTTPRequest = new();

            /// <summary>
            /// An event sent whenever a GET locations HTTP request was received.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the logging request.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            protected internal Task GetLocationsHTTPRequest(DateTimeOffset     Timestamp,
                                                            HTTPExtAPI         API,
                                                            OCPIRequest        Request,
                                                            CancellationToken  CancellationToken)

                => OnGetLocationsHTTPRequest.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       CancellationToken
                   );

            #endregion

            #region (protected internal) GetLocationsHTTPResponse   (Response)

            /// <summary>
            /// An event sent whenever a GET locations HTTP response was sent.
            /// </summary>
            public OCPIResponseLogEvent OnGetLocationsHTTPResponse = new();

            /// <summary>
            /// An event sent whenever a GET locations HTTP response was sent.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the logging request.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            /// <param name="Response">The OCPI response.</param>
            protected internal Task GetLocationsHTTPResponse(DateTimeOffset     Timestamp,
                                                             HTTPExtAPI         API,
                                                             OCPIRequest        Request,
                                                             OCPIResponse       Response,
                                                             CancellationToken  CancellationToken)

                => OnGetLocationsHTTPResponse.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       Response,
                       CancellationToken
                   );

            #endregion


            #region (protected internal) DeleteLocationsHTTPRequest (Request)

            /// <summary>
            /// An event sent whenever a delete locations HTTP request was received.
            /// </summary>
            public OCPIRequestLogEvent OnDeleteLocationsHTTPRequest = new();

            /// <summary>
            /// An event sent whenever a delete locations HTTP request was received.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the logging request.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            protected internal Task DeleteLocationsHTTPRequest(DateTimeOffset     Timestamp,
                                                               HTTPExtAPI         API,
                                                               OCPIRequest        Request,
                                                               CancellationToken  CancellationToken)

                => OnDeleteLocationsHTTPRequest.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       CancellationToken
                   );

            #endregion

            #region (protected internal) DeleteLocationsResponse(Response)

            /// <summary>
            /// An event sent whenever a delete locations HTTP response was sent.
            /// </summary>
            public OCPIResponseLogEvent OnDeleteLocationsHTTPResponse = new();

            /// <summary>
            /// An event sent whenever a delete locations HTTP response was sent.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the logging request.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            /// <param name="Response">The OCPI response.</param>
            protected internal Task DeleteLocationsHTTPResponse(DateTimeOffset     Timestamp,
                                                                HTTPExtAPI         API,
                                                                OCPIRequest        Request,
                                                                OCPIResponse       Response,
                                                                CancellationToken  CancellationToken)

                => OnDeleteLocationsHTTPResponse.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       Response,
                       CancellationToken
                   );

            #endregion



            #region (protected internal) GetLocationHTTPRequest    (Request)

            /// <summary>
            /// An event sent whenever a GET location HTTP request was received.
            /// </summary>
            public OCPIRequestLogEvent OnGetLocationHTTPRequest = new();

            /// <summary>
            /// An event sent whenever a GET location HTTP request was received.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the logging request.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            protected internal Task GetLocationHTTPRequest(DateTimeOffset     Timestamp,
                                                           HTTPExtAPI         API,
                                                           OCPIRequest        Request,
                                                           CancellationToken  CancellationToken)

                => OnGetLocationHTTPRequest.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       CancellationToken
                   );

            #endregion

            #region (protected internal) GetLocationHTTPResponse   (Response)

            /// <summary>
            /// An event sent whenever a GET location HTTP response was sent.
            /// </summary>
            public OCPIResponseLogEvent OnGetLocationHTTPResponse = new();

            /// <summary>
            /// An event sent whenever a GET location HTTP response was sent.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the logging request.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            /// <param name="Response">The OCPI response.</param>
            protected internal Task GetLocationHTTPResponse(DateTimeOffset     Timestamp,
                                                            HTTPExtAPI         API,
                                                            OCPIRequest        Request,
                                                            OCPIResponse       Response,
                                                            CancellationToken  CancellationToken)

                => OnGetLocationHTTPResponse.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       Response,
                       CancellationToken
                   );

            #endregion


            #region (protected internal) PutLocationHTTPRequest    (Request)

            /// <summary>
            /// An event sent whenever a PUT location HTTP request was received.
            /// </summary>
            public OCPIRequestLogEvent OnPutLocationHTTPRequest = new();

            /// <summary>
            /// An event sent whenever a PUT location HTTP request was received.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the logging request.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            protected internal Task PutLocationHTTPRequest(DateTimeOffset     Timestamp,
                                                           HTTPExtAPI         API,
                                                           OCPIRequest        Request,
                                                           CancellationToken  CancellationToken)

                => OnPutLocationHTTPRequest.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       CancellationToken
                   );

            #endregion

            #region (protected internal) PutLocationHTTPResponse   (Response)

            /// <summary>
            /// An event sent whenever a PUT location HTTP response was sent.
            /// </summary>
            public OCPIResponseLogEvent OnPutLocationHTTPResponse = new();

            /// <summary>
            /// An event sent whenever a PUT location HTTP response was sent.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the logging request.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            /// <param name="Response">The OCPI response.</param>
            protected internal Task PutLocationHTTPResponse(DateTimeOffset     Timestamp,
                                                            HTTPExtAPI         API,
                                                            OCPIRequest        Request,
                                                            OCPIResponse       Response,
                                                            CancellationToken  CancellationToken)

                => OnPutLocationHTTPResponse.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       Response,
                       CancellationToken
                   );

            #endregion


            #region (protected internal) PatchLocationHTTPRequest  (Request)

            /// <summary>
            /// An event sent whenever a PATCH location HTTP request was received.
            /// </summary>
            public OCPIRequestLogEvent OnPatchLocationHTTPRequest = new();

            /// <summary>
            /// An event sent whenever a PATCH location HTTP request was received.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the logging request.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            protected internal Task PatchLocationHTTPRequest(DateTimeOffset     Timestamp,
                                                             HTTPExtAPI         API,
                                                             OCPIRequest        Request,
                                                             CancellationToken  CancellationToken)

                => OnPatchLocationHTTPRequest.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       CancellationToken
                   );

            #endregion

            #region (protected internal) PatchLocationHTTPResponse (Response)

            /// <summary>
            /// An event sent whenever a PATCH location HTTP response was sent.
            /// </summary>
            public OCPIResponseLogEvent OnPatchLocationHTTPResponse = new();

            /// <summary>
            /// An event sent whenever a PATCH location HTTP response was sent.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the logging request.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            /// <param name="Response">The OCPI response.</param>
            protected internal Task PatchLocationHTTPResponse(DateTimeOffset     Timestamp,
                                                              HTTPExtAPI         API,
                                                              OCPIRequest        Request,
                                                              OCPIResponse       Response,
                                                              CancellationToken  CancellationToken)

                => OnPatchLocationHTTPResponse.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       Response,
                       CancellationToken
                   );

            #endregion


            #region (protected internal) DeleteLocationHTTPRequest (Request)

            /// <summary>
            /// An event sent whenever a DELETE location HTTP request was received.
            /// </summary>
            public OCPIRequestLogEvent OnDeleteLocationHTTPRequest = new();

            /// <summary>
            /// An event sent whenever a DELETE location HTTP request was received.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the logging request.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            protected internal Task DeleteLocationHTTPRequest(DateTimeOffset     Timestamp,
                                                              HTTPExtAPI         API,
                                                              OCPIRequest        Request,
                                                              CancellationToken  CancellationToken)

                => OnDeleteLocationHTTPRequest.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       CancellationToken
                   );

            #endregion

            #region (protected internal) DeleteLocationResponse(Response)

            /// <summary>
            /// An event sent whenever a DELETE location HTTP response was sent.
            /// </summary>
            public OCPIResponseLogEvent OnDeleteLocationHTTPResponse = new();

            /// <summary>
            /// An event sent whenever a DELETE location HTTP response was sent.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the logging request.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            /// <param name="Response">The OCPI response.</param>
            protected internal Task DeleteLocationHTTPResponse(DateTimeOffset     Timestamp,
                                                               HTTPExtAPI         API,
                                                               OCPIRequest        Request,
                                                               OCPIResponse       Response,
                                                               CancellationToken  CancellationToken)

                => OnDeleteLocationHTTPResponse.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       Response,
                       CancellationToken
                   );

            #endregion

            #endregion

            #region EVSE/EVSE status

            #region (protected internal) GetEVSEHTTPRequest    (Request)

            /// <summary>
            /// An event sent whenever a GET EVSE HTTP request was received.
            /// </summary>
            public OCPIRequestLogEvent OnGetEVSEHTTPRequest = new();

            /// <summary>
            /// An event sent whenever a GET EVSE HTTP request was received.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the logging request.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            protected internal Task GetEVSEHTTPRequest(DateTimeOffset     Timestamp,
                                                       HTTPExtAPI         API,
                                                       OCPIRequest        Request,
                                                       CancellationToken  CancellationToken)

                => OnGetEVSEHTTPRequest.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       CancellationToken
                   );

            #endregion

            #region (protected internal) GetEVSEHTTPResponse   (Response)

            /// <summary>
            /// An event sent whenever a GET EVSE HTTP response was sent.
            /// </summary>
            public OCPIResponseLogEvent OnGetEVSEHTTPResponse = new();

            /// <summary>
            /// An event sent whenever a GET EVSE HTTP response was sent.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the logging request.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            /// <param name="Response">The OCPI response.</param>
            protected internal Task GetEVSEHTTPResponse(DateTimeOffset     Timestamp,
                                                        HTTPExtAPI         API,
                                                        OCPIRequest        Request,
                                                        OCPIResponse       Response,
                                                        CancellationToken  CancellationToken)

                => OnGetEVSEHTTPResponse.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       Response,
                       CancellationToken
                   );

            #endregion


            #region (protected internal) PutEVSEHTTPRequest    (Request)

            /// <summary>
            /// An event sent whenever a PUT EVSE HTTP request was received.
            /// </summary>
            public OCPIRequestLogEvent OnPutEVSEHTTPRequest = new();

            /// <summary>
            /// An event sent whenever a PUT EVSE HTTP request was received.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the logging request.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            protected internal Task PutEVSEHTTPRequest(DateTimeOffset     Timestamp,
                                                       HTTPExtAPI         API,
                                                       OCPIRequest        Request,
                                                       CancellationToken  CancellationToken)

                => OnPutEVSEHTTPRequest.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       CancellationToken
                   );

            #endregion

            #region (protected internal) PutEVSEHTTPResponse   (Response)

            /// <summary>
            /// An event sent whenever a PUT EVSE HTTP response was sent.
            /// </summary>
            public OCPIResponseLogEvent OnPutEVSEHTTPResponse = new();

            /// <summary>
            /// An event sent whenever a PUT EVSE HTTP response was sent.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the logging request.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            /// <param name="Response">The OCPI response.</param>
            protected internal Task PutEVSEHTTPResponse(DateTimeOffset     Timestamp,
                                                        HTTPExtAPI         API,
                                                        OCPIRequest        Request,
                                                        OCPIResponse       Response,
                                                        CancellationToken  CancellationToken)

                => OnPutEVSEHTTPResponse.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       Response,
                       CancellationToken
                   );

            #endregion


            #region (protected internal) PatchEVSEHTTPRequest  (Request)

            /// <summary>
            /// An event sent whenever a PATCH EVSE HTTP request was received.
            /// </summary>
            public OCPIRequestLogEvent OnPatchEVSEHTTPRequest = new();

            /// <summary>
            /// An event sent whenever a PATCH EVSE HTTP request was received.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the logging request.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            protected internal Task PatchEVSEHTTPRequest(DateTimeOffset     Timestamp,
                                                         HTTPExtAPI         API,
                                                         OCPIRequest        Request,
                                                         CancellationToken  CancellationToken)

                => OnPatchEVSEHTTPRequest.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       CancellationToken
                   );

            #endregion

            #region (protected internal) PatchEVSEHTTPResponse (Response)

            /// <summary>
            /// An event sent whenever a PATCH EVSE HTTP response was sent.
            /// </summary>
            public OCPIResponseLogEvent OnPatchEVSEHTTPResponse = new();

            /// <summary>
            /// An event sent whenever a PATCH EVSE HTTP response was sent.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the logging request.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            /// <param name="Response">The OCPI response.</param>
            protected internal Task PatchEVSEHTTPResponse(DateTimeOffset     Timestamp,
                                                          HTTPExtAPI         API,
                                                          OCPIRequest        Request,
                                                          OCPIResponse       Response,
                                                          CancellationToken  CancellationToken)

                => OnPatchEVSEHTTPResponse.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       Response,
                       CancellationToken
                   );

            #endregion


            #region (protected internal) DeleteEVSEHTTPRequest (Request)

            /// <summary>
            /// An event sent whenever a DELETE EVSE HTTP request was received.
            /// </summary>
            public OCPIRequestLogEvent OnDeleteEVSEHTTPRequest = new();

            /// <summary>
            /// An event sent whenever a DELETE EVSE HTTP request was received.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the logging request.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            protected internal Task DeleteEVSEHTTPRequest(DateTimeOffset     Timestamp,
                                                          HTTPExtAPI         API,
                                                          OCPIRequest        Request,
                                                          CancellationToken  CancellationToken)

                => OnDeleteEVSEHTTPRequest.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       CancellationToken
                   );

            #endregion

            #region (protected internal) DeleteEVSEResponse(Response)

            /// <summary>
            /// An event sent whenever a DELETE EVSE HTTP response was sent.
            /// </summary>
            public OCPIResponseLogEvent OnDeleteEVSEHTTPResponse = new();

            /// <summary>
            /// An event sent whenever a DELETE EVSE HTTP response was sent.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the logging request.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            /// <param name="Response">The OCPI response.</param>
            protected internal Task DeleteEVSEHTTPResponse(DateTimeOffset     Timestamp,
                                                           HTTPExtAPI         API,
                                                           OCPIRequest        Request,
                                                           OCPIResponse       Response,
                                                           CancellationToken  CancellationToken)

                => OnDeleteEVSEHTTPResponse.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       Response,
                       CancellationToken
                   );

            #endregion



            #region (protected internal) OnPostEVSEStatusHTTPRequest    (Request)

            /// <summary>
            /// An event sent whenever a POST EVSE status HTTP request was received.
            /// </summary>
            public OCPIRequestLogEvent OnPostEVSEStatusHTTPRequest = new();

            /// <summary>
            /// An event sent whenever a POST EVSE status HTTP request was received.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the logging request.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            protected internal Task PostEVSEStatusHTTPRequest(DateTimeOffset     Timestamp,
                                                              HTTPExtAPI         API,
                                                              OCPIRequest        Request,
                                                              CancellationToken  CancellationToken)

                => OnPostEVSEStatusHTTPRequest.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       CancellationToken
                   );

            #endregion

            #region (protected internal) PostEVSEStatusHTTPResponse   (Response)

            /// <summary>
            /// An event sent whenever a POST EVSE status HTTP response was sent.
            /// </summary>
            public OCPIResponseLogEvent OnPostEVSEStatusHTTPResponse = new();

            /// <summary>
            /// An event sent whenever a POST EVSE status HTTP response was sent.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the logging request.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            /// <param name="Response">The OCPI response.</param>
            protected internal Task PostEVSEStatusHTTPResponse(DateTimeOffset     Timestamp,
                                                               HTTPExtAPI         API,
                                                               OCPIRequest        Request,
                                                               OCPIResponse       Response,
                                                               CancellationToken  CancellationToken)

                => OnPostEVSEStatusHTTPResponse.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       Response,
                       CancellationToken
                   );

            #endregion

            #endregion

            #region Connector

            #region (protected internal) GetConnectorHTTPRequest    (Request)

            /// <summary>
            /// An event sent whenever a GET connector HTTP request was received.
            /// </summary>
            public OCPIRequestLogEvent OnGetConnectorHTTPRequest = new();

            /// <summary>
            /// An event sent whenever a GET connector HTTP request was received.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the logging request.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            protected internal Task GetConnectorHTTPRequest(DateTimeOffset     Timestamp,
                                                            HTTPExtAPI         API,
                                                            OCPIRequest        Request,
                                                            CancellationToken  CancellationToken)

                => OnGetConnectorHTTPRequest.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       CancellationToken
                   );

            #endregion

            #region (protected internal) GetConnectorHTTPResponse   (Response)

            /// <summary>
            /// An event sent whenever a GET connector HTTP response was sent.
            /// </summary>
            public OCPIResponseLogEvent OnGetConnectorHTTPResponse = new();

            /// <summary>
            /// An event sent whenever a GET connector HTTP response was sent.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the logging request.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            /// <param name="Response">The OCPI response.</param>
            protected internal Task GetConnectorHTTPResponse(DateTimeOffset     Timestamp,
                                                             HTTPExtAPI         API,
                                                             OCPIRequest        Request,
                                                             OCPIResponse       Response,
                                                             CancellationToken  CancellationToken)

                => OnGetConnectorHTTPResponse.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       Response,
                       CancellationToken
                   );

            #endregion


            #region (protected internal) PutConnectorHTTPRequest    (Request)

            /// <summary>
            /// An event sent whenever a PUT connector HTTP request was received.
            /// </summary>
            public OCPIRequestLogEvent OnPutConnectorHTTPRequest = new();

            /// <summary>
            /// An event sent whenever a PUT connector HTTP request was received.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the logging request.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            protected internal Task PutConnectorHTTPRequest(DateTimeOffset     Timestamp,
                                                            HTTPExtAPI         API,
                                                            OCPIRequest        Request,
                                                            CancellationToken  CancellationToken)

                => OnPutConnectorHTTPRequest.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       CancellationToken
                   );

            #endregion

            #region (protected internal) PutConnectorHTTPResponse   (Response)

            /// <summary>
            /// An event sent whenever a PUT connector HTTP response was sent.
            /// </summary>
            public OCPIResponseLogEvent OnPutConnectorHTTPResponse = new();

            /// <summary>
            /// An event sent whenever a PUT connector HTTP response was sent.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the logging request.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            /// <param name="Response">The OCPI response.</param>
            protected internal Task PutConnectorHTTPResponse(DateTimeOffset     Timestamp,
                                                             HTTPExtAPI         API,
                                                             OCPIRequest        Request,
                                                             OCPIResponse       Response,
                                                             CancellationToken  CancellationToken)

                => OnPutConnectorHTTPResponse.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       Response,
                       CancellationToken
                   );

            #endregion


            #region (protected internal) PatchConnectorHTTPRequest  (Request)

            /// <summary>
            /// An event sent whenever a PATCH connector HTTP request was received.
            /// </summary>
            public OCPIRequestLogEvent OnPatchConnectorHTTPRequest = new();

            /// <summary>
            /// An event sent whenever a PATCH connector HTTP request was received.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the logging request.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            protected internal Task PatchConnectorHTTPRequest(DateTimeOffset     Timestamp,
                                                              HTTPExtAPI         API,
                                                              OCPIRequest        Request,
                                                              CancellationToken  CancellationToken)

                => OnPatchConnectorHTTPRequest.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       CancellationToken
                   );

            #endregion

            #region (protected internal) PatchConnectorHTTPResponse (Response)

            /// <summary>
            /// An event sent whenever a PATCH connector HTTP response was sent.
            /// </summary>
            public OCPIResponseLogEvent OnPatchConnectorHTTPResponse = new();

            /// <summary>
            /// An event sent whenever a PATCH connector HTTP response was sent.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the logging request.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            /// <param name="Response">The OCPI response.</param>
            protected internal Task PatchConnectorHTTPResponse(DateTimeOffset     Timestamp,
                                                               HTTPExtAPI         API,
                                                               OCPIRequest        Request,
                                                               OCPIResponse       Response,
                                                               CancellationToken  CancellationToken)

                => OnPatchConnectorHTTPResponse.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       Response,
                       CancellationToken
                   );

            #endregion


            #region (protected internal) DeleteConnectorHTTPRequest (Request)

            /// <summary>
            /// An event sent whenever a DELETE connector HTTP request was received.
            /// </summary>
            public OCPIRequestLogEvent OnDeleteConnectorHTTPRequest = new();

            /// <summary>
            /// An event sent whenever a DELETE connector HTTP request was received.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the logging request.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            protected internal Task DeleteConnectorHTTPRequest(DateTimeOffset     Timestamp,
                                                               HTTPExtAPI         API,
                                                               OCPIRequest        Request,
                                                               CancellationToken  CancellationToken)

                => OnDeleteConnectorHTTPRequest.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       CancellationToken
                   );

            #endregion

            #region (protected internal) DeleteConnectorResponse(Response)

            /// <summary>
            /// An event sent whenever a DELETE connector HTTP response was sent.
            /// </summary>
            public OCPIResponseLogEvent OnDeleteConnectorHTTPResponse = new();

            /// <summary>
            /// An event sent whenever a DELETE connector HTTP response was sent.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the logging request.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            /// <param name="Response">The OCPI response.</param>
            protected internal Task DeleteConnectorHTTPResponse(DateTimeOffset     Timestamp,
                                                                HTTPExtAPI         API,
                                                                OCPIRequest        Request,
                                                                OCPIResponse       Response,
                                                                CancellationToken  CancellationToken)

                => OnDeleteConnectorHTTPResponse.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       Response,
                       CancellationToken
                   );

            #endregion

            #endregion

            #region Tariff(s)

            #region (protected internal) GetTariffsHTTPRequest (Request)

            /// <summary>
            /// An event sent whenever a GET tariffs HTTP request was received.
            /// </summary>
            public OCPIRequestLogEvent OnGetTariffsHTTPRequest = new();

            /// <summary>
            /// An event sent whenever a GET tariffs HTTP request was received.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the logging request.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            protected internal Task GetTariffsHTTPRequest(DateTimeOffset     Timestamp,
                                                          HTTPExtAPI         API,
                                                          OCPIRequest        Request,
                                                          CancellationToken  CancellationToken)

                => OnGetTariffsHTTPRequest.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       CancellationToken
                   );

            #endregion

            #region (protected internal) GetTariffsResponse(Response)

            /// <summary>
            /// An event sent whenever a GET tariffs HTTP response was sent.
            /// </summary>
            public OCPIResponseLogEvent OnGetTariffsHTTPResponse = new();

            /// <summary>
            /// An event sent whenever a GET tariffs HTTP response was sent.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the logging request.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            /// <param name="Response">The OCPI response.</param>
            protected internal Task GetTariffsHTTPResponse(DateTimeOffset     Timestamp,
                                                           HTTPExtAPI         API,
                                                           OCPIRequest        Request,
                                                           OCPIResponse       Response,
                                                           CancellationToken  CancellationToken)

                => OnGetTariffsHTTPResponse.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       Response,
                       CancellationToken
                   );

            #endregion


            #region (protected internal) DeleteTariffsHTTPRequest (Request)

            /// <summary>
            /// An event sent whenever a DELETE tariffs HTTP request was received.
            /// </summary>
            public OCPIRequestLogEvent OnDeleteTariffsHTTPRequest = new();

            /// <summary>
            /// An event sent whenever a DELETE tariffs HTTP request was received.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the logging request.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            protected internal Task DeleteTariffsHTTPRequest(DateTimeOffset     Timestamp,
                                                             HTTPExtAPI         API,
                                                             OCPIRequest        Request,
                                                             CancellationToken  CancellationToken)

                => OnDeleteTariffsHTTPRequest.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       CancellationToken
                   );

            #endregion

            #region (protected internal) DeleteTariffsResponse(Response)

            /// <summary>
            /// An event sent whenever a DELETE tariffs HTTP response was sent.
            /// </summary>
            public OCPIResponseLogEvent OnDeleteTariffsHTTPResponse = new();

            /// <summary>
            /// An event sent whenever a DELETE tariffs HTTP response was sent.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the logging request.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            /// <param name="Response">The OCPI response.</param>
            protected internal Task DeleteTariffsHTTPResponse(DateTimeOffset     Timestamp,
                                                              HTTPExtAPI         API,
                                                              OCPIRequest        Request,
                                                              OCPIResponse       Response,
                                                              CancellationToken  CancellationToken)

                => OnDeleteTariffsHTTPResponse.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       Response,
                       CancellationToken
                   );

            #endregion



            #region (protected internal) GetTariffHTTPRequest    (Request)

            /// <summary>
            /// An event sent whenever a GET tariff HTTP request was received.
            /// </summary>
            public OCPIRequestLogEvent OnGetTariffHTTPRequest = new();

            /// <summary>
            /// An event sent whenever a GET tariff HTTP request was received.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the logging request.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            protected internal Task GetTariffHTTPRequest(DateTimeOffset     Timestamp,
                                                         HTTPExtAPI         API,
                                                         OCPIRequest        Request,
                                                         CancellationToken  CancellationToken)

                => OnGetTariffHTTPRequest.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       CancellationToken
                   );

            #endregion

            #region (protected internal) GetTariffHTTPResponse   (Response)

            /// <summary>
            /// An event sent whenever a GET tariff HTTP response was sent.
            /// </summary>
            public OCPIResponseLogEvent OnGetTariffHTTPResponse = new();

            /// <summary>
            /// An event sent whenever a GET tariff HTTP response was sent.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the logging request.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            /// <param name="Response">The OCPI response.</param>
            protected internal Task GetTariffHTTPResponse(DateTimeOffset     Timestamp,
                                                          HTTPExtAPI         API,
                                                          OCPIRequest        Request,
                                                          OCPIResponse       Response,
                                                          CancellationToken  CancellationToken)

                => OnGetTariffHTTPResponse.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       Response,
                       CancellationToken
                   );

            #endregion


            #region (protected internal) PutTariffHTTPRequest    (Request)

            /// <summary>
            /// An event sent whenever a PUT tariff HTTP request was received.
            /// </summary>
            public OCPIRequestLogEvent OnPutTariffHTTPRequest = new();

            /// <summary>
            /// An event sent whenever a PUT tariff HTTP request was received.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the logging request.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            protected internal Task PutTariffHTTPRequest(DateTimeOffset     Timestamp,
                                                         HTTPExtAPI         API,
                                                         OCPIRequest        Request,
                                                         CancellationToken  CancellationToken)

                => OnPutTariffHTTPRequest.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       CancellationToken
                   );

            #endregion

            #region (protected internal) PutTariffHTTPResponse   (Response)

            /// <summary>
            /// An event sent whenever a PUT tariff HTTP response was sent.
            /// </summary>
            public OCPIResponseLogEvent OnPutTariffHTTPResponse = new();

            /// <summary>
            /// An event sent whenever a PUT tariff HTTP response was sent.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the logging request.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            /// <param name="Response">The OCPI response.</param>
            protected internal Task PutTariffHTTPResponse(DateTimeOffset     Timestamp,
                                                          HTTPExtAPI         API,
                                                          OCPIRequest        Request,
                                                          OCPIResponse       Response,
                                                          CancellationToken  CancellationToken)

                => OnPutTariffHTTPResponse.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       Response,
                       CancellationToken
                   );

            #endregion


            #region (protected internal) PatchTariffHTTPRequest    (Request)

            /// <summary>
            /// An event sent whenever a PATCH tariff HTTP request was received.
            /// </summary>
            public OCPIRequestLogEvent OnPatchTariffHTTPRequest = new();

            /// <summary>
            /// An event sent whenever a PATCH tariff HTTP request was received.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the logging request.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            protected internal Task PatchTariffHTTPRequest(DateTimeOffset     Timestamp,
                                                           HTTPExtAPI         API,
                                                           OCPIRequest        Request,
                                                           CancellationToken  CancellationToken)

                => OnPatchTariffHTTPRequest.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       CancellationToken
                   );

            #endregion

            #region (protected internal) PatchTariffHTTPResponse   (Response)

            /// <summary>
            /// An event sent whenever a PATCH tariff HTTP response was sent.
            /// </summary>
            public OCPIResponseLogEvent OnPatchTariffHTTPResponse = new();

            /// <summary>
            /// An event sent whenever a PATCH tariff HTTP response was sent.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the logging request.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            /// <param name="Response">The OCPI response.</param>
            protected internal Task PatchTariffHTTPResponse(DateTimeOffset     Timestamp,
                                                            HTTPExtAPI         API,
                                                            OCPIRequest        Request,
                                                            OCPIResponse       Response,
                                                            CancellationToken  CancellationToken)

                => OnPatchTariffHTTPResponse.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       Response,
                       CancellationToken
                   );

            #endregion


            #region (protected internal) DeleteTariffHTTPRequest (Request)

            /// <summary>
            /// An event sent whenever a DELETE tariff HTTP request was received.
            /// </summary>
            public OCPIRequestLogEvent OnDeleteTariffHTTPRequest = new();

            /// <summary>
            /// An event sent whenever a DELETE tariff HTTP request was received.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the logging request.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            protected internal Task DeleteTariffHTTPRequest(DateTimeOffset     Timestamp,
                                                            HTTPExtAPI         API,
                                                            OCPIRequest        Request,
                                                            CancellationToken  CancellationToken)

                => OnDeleteTariffHTTPRequest.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       CancellationToken
                   );

            #endregion

            #region (protected internal) DeleteTariffResponse(Response)

            /// <summary>
            /// An event sent whenever a DELETE tariff HTTP response was sent.
            /// </summary>
            public OCPIResponseLogEvent OnDeleteTariffHTTPResponse = new();

            /// <summary>
            /// An event sent whenever a DELETE tariff HTTP response was sent.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the logging request.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            /// <param name="Response">The OCPI response.</param>
            protected internal Task DeleteTariffHTTPResponse(DateTimeOffset     Timestamp,
                                                             HTTPExtAPI         API,
                                                             OCPIRequest        Request,
                                                             OCPIResponse       Response,
                                                             CancellationToken  CancellationToken)

                => OnDeleteTariffHTTPResponse.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       Response,
                       CancellationToken
                   );

            #endregion

            #endregion

            #region Sessions

            #region (protected internal) GetSessionsHTTPRequest (Request)

            /// <summary>
            /// An event sent whenever a GET sessions HTTP request was received.
            /// </summary>
            public OCPIRequestLogEvent OnGetSessionsHTTPRequest = new();

            /// <summary>
            /// An event sent whenever a GET sessions HTTP request was received.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the logging request.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            protected internal Task GetSessionsHTTPRequest(DateTimeOffset     Timestamp,
                                                           HTTPExtAPI         API,
                                                           OCPIRequest        Request,
                                                           CancellationToken  CancellationToken)

                => OnGetSessionsHTTPRequest.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       CancellationToken
                   );

            #endregion

            #region (protected internal) GetSessionsResponse(Response)

            /// <summary>
            /// An event sent whenever a GET sessions HTTP response was sent.
            /// </summary>
            public OCPIResponseLogEvent OnGetSessionsHTTPResponse = new();

            /// <summary>
            /// An event sent whenever a GET sessions HTTP response was sent.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the logging request.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            /// <param name="Response">The OCPI response.</param>
            protected internal Task GetSessionsHTTPResponse(DateTimeOffset     Timestamp,
                                                            HTTPExtAPI         API,
                                                            OCPIRequest        Request,
                                                            OCPIResponse       Response,
                                                            CancellationToken  CancellationToken)

                => OnGetSessionsHTTPResponse.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       Response,
                       CancellationToken
                   );

            #endregion


            #region (protected internal) DeleteSessionsHTTPRequest (Request)

            /// <summary>
            /// An event sent whenever a DELETE sessions HTTP request was received.
            /// </summary>
            public OCPIRequestLogEvent OnDeleteSessionsHTTPRequest = new();

            /// <summary>
            /// An event sent whenever a DELETE sessions HTTP request was received.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the logging request.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            protected internal Task DeleteSessionsHTTPRequest(DateTimeOffset     Timestamp,
                                                              HTTPExtAPI         API,
                                                              OCPIRequest        Request,
                                                              CancellationToken  CancellationToken)

                => OnDeleteSessionsHTTPRequest.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       CancellationToken
                   );

            #endregion

            #region (protected internal) DeleteSessionsResponse(Response)

            /// <summary>
            /// An event sent whenever a DELETE sessions HTTP response was sent.
            /// </summary>
            public OCPIResponseLogEvent OnDeleteSessionsHTTPResponse = new();

            /// <summary>
            /// An event sent whenever a DELETE sessions HTTP response was sent.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the logging request.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            /// <param name="Response">The OCPI response.</param>
            protected internal Task DeleteSessionsHTTPResponse(DateTimeOffset     Timestamp,
                                                               HTTPExtAPI         API,
                                                               OCPIRequest        Request,
                                                               OCPIResponse       Response,
                                                               CancellationToken  CancellationToken)

                => OnDeleteSessionsHTTPResponse.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       Response,
                       CancellationToken
                   );

            #endregion



            #region (protected internal) GetSessionHTTPRequest    (Request)

            /// <summary>
            /// An event sent whenever a GET session HTTP request was received.
            /// </summary>
            public OCPIRequestLogEvent OnGetSessionHTTPRequest = new();

            /// <summary>
            /// An event sent whenever a GET session HTTP request was received.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the logging request.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            protected internal Task GetSessionHTTPRequest(DateTimeOffset     Timestamp,
                                                          HTTPExtAPI         API,
                                                          OCPIRequest        Request,
                                                          CancellationToken  CancellationToken)

                => OnGetSessionHTTPRequest.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       CancellationToken
                   );

            #endregion

            #region (protected internal) GetSessionHTTPResponse   (Response)

            /// <summary>
            /// An event sent whenever a GET session HTTP response was sent.
            /// </summary>
            public OCPIResponseLogEvent OnGetSessionHTTPResponse = new();

            /// <summary>
            /// An event sent whenever a GET session HTTP response was sent.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the logging request.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            /// <param name="Response">The OCPI response.</param>
            protected internal Task GetSessionHTTPResponse(DateTimeOffset     Timestamp,
                                                           HTTPExtAPI         API,
                                                           OCPIRequest        Request,
                                                           OCPIResponse       Response,
                                                           CancellationToken  CancellationToken)

                => OnGetSessionHTTPResponse.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       Response,
                       CancellationToken
                   );

            #endregion


            #region (protected internal) PutSessionHTTPRequest    (Request)

            /// <summary>
            /// An event sent whenever a PUT session HTTP request was received.
            /// </summary>
            public OCPIRequestLogEvent OnPutSessionHTTPRequest = new();

            /// <summary>
            /// An event sent whenever a PUT session HTTP request was received.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the logging request.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            protected internal Task PutSessionHTTPRequest(DateTimeOffset     Timestamp,
                                                          HTTPExtAPI         API,
                                                          OCPIRequest        Request,
                                                          CancellationToken  CancellationToken)

                => OnPutSessionHTTPRequest.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       CancellationToken
                   );

            #endregion

            #region (protected internal) PutSessionHTTPResponse   (Response)

            /// <summary>
            /// An event sent whenever a PUT session HTTP response was sent.
            /// </summary>
            public OCPIResponseLogEvent OnPutSessionHTTPResponse = new();

            /// <summary>
            /// An event sent whenever a PUT session HTTP response was sent.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the logging request.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            /// <param name="Response">The OCPI response.</param>
            protected internal Task PutSessionHTTPResponse(DateTimeOffset     Timestamp,
                                                           HTTPExtAPI         API,
                                                           OCPIRequest        Request,
                                                           OCPIResponse       Response,
                                                           CancellationToken  CancellationToken)

                => OnPutSessionHTTPResponse.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       Response,
                       CancellationToken
                   );

            #endregion


            #region (protected internal) PatchSessionHTTPRequest  (Request)

            /// <summary>
            /// An event sent whenever a PATCH session HTTP request was received.
            /// </summary>
            public OCPIRequestLogEvent OnPatchSessionHTTPRequest = new();

            /// <summary>
            /// An event sent whenever a PATCH session HTTP request was received.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the logging request.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            protected internal Task PatchSessionHTTPRequest(DateTimeOffset     Timestamp,
                                                            HTTPExtAPI         API,
                                                            OCPIRequest        Request,
                                                            CancellationToken  CancellationToken)

                => OnPatchSessionHTTPRequest.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       CancellationToken
                   );

            #endregion

            #region (protected internal) PatchSessionHTTPResponse (Response)

            /// <summary>
            /// An event sent whenever a PATCH session HTTP response was sent.
            /// </summary>
            public OCPIResponseLogEvent OnPatchSessionHTTPResponse = new();

            /// <summary>
            /// An event sent whenever a PATCH session HTTP response was sent.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the logging request.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            /// <param name="Response">The OCPI response.</param>
            protected internal Task PatchSessionHTTPResponse(DateTimeOffset     Timestamp,
                                                             HTTPExtAPI         API,
                                                             OCPIRequest        Request,
                                                             OCPIResponse       Response,
                                                             CancellationToken  CancellationToken)

                => OnPatchSessionHTTPResponse.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       Response,
                       CancellationToken
                   );

            #endregion


            #region (protected internal) DeleteSessionHTTPRequest (Request)

            /// <summary>
            /// An event sent whenever a DELETE session HTTP request was received.
            /// </summary>
            public OCPIRequestLogEvent OnDeleteSessionHTTPRequest = new();

            /// <summary>
            /// An event sent whenever a DELETE session HTTP request was received.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the logging request.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            protected internal Task DeleteSessionHTTPRequest(DateTimeOffset     Timestamp,
                                                             HTTPExtAPI         API,
                                                             OCPIRequest        Request,
                                                             CancellationToken  CancellationToken)

                => OnDeleteSessionHTTPRequest.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       CancellationToken
                   );

            #endregion

            #region (protected internal) DeleteSessionResponse(Response)

            /// <summary>
            /// An event sent whenever a DELETE session HTTP response was sent.
            /// </summary>
            public OCPIResponseLogEvent OnDeleteSessionHTTPResponse = new();

            /// <summary>
            /// An event sent whenever a DELETE session HTTP response was sent.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the logging request.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            /// <param name="Response">The OCPI response.</param>
            protected internal Task DeleteSessionHTTPResponse(DateTimeOffset     Timestamp,
                                                              HTTPExtAPI         API,
                                                              OCPIRequest        Request,
                                                              OCPIResponse       Response,
                                                              CancellationToken  CancellationToken)

                => OnDeleteSessionHTTPResponse.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       Response,
                       CancellationToken
                   );

            #endregion

            #endregion

            #region CDRs

            #region (protected internal) GetCDRsHTTPRequest (Request)

            /// <summary>
            /// An event sent whenever a GET CDRs HTTP request was received.
            /// </summary>
            public OCPIRequestLogEvent OnGetCDRsHTTPRequest = new();

            /// <summary>
            /// An event sent whenever a GET CDRs HTTP request was received.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the logging request.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            protected internal Task GetCDRsHTTPRequest(DateTimeOffset     Timestamp,
                                                       HTTPExtAPI         API,
                                                       OCPIRequest        Request,
                                                       CancellationToken  CancellationToken)

                => OnGetCDRsHTTPRequest.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       CancellationToken
                   );

            #endregion

            #region (protected internal) GetCDRsResponse(Response)

            /// <summary>
            /// An event sent whenever a GET CDRs HTTP response was sent.
            /// </summary>
            public OCPIResponseLogEvent OnGetCDRsHTTPResponse = new();

            /// <summary>
            /// An event sent whenever a GET CDRs HTTP response was sent.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the logging request.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            /// <param name="Response">The OCPI response.</param>
            protected internal Task GetCDRsHTTPResponse(DateTimeOffset     Timestamp,
                                                        HTTPExtAPI         API,
                                                        OCPIRequest        Request,
                                                        OCPIResponse       Response,
                                                        CancellationToken  CancellationToken)

                => OnGetCDRsHTTPResponse.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       Response,
                       CancellationToken
                   );

            #endregion


            #region (protected internal) DeleteCDRsHTTPRequest (Request)

            /// <summary>
            /// An event sent whenever a DELETE CDRs HTTP request was received.
            /// </summary>
            public OCPIRequestLogEvent OnDeleteCDRsHTTPRequest = new();

            /// <summary>
            /// An event sent whenever a DELETE CDRs HTTP request was received.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the logging request.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            protected internal Task DeleteCDRsHTTPRequest(DateTimeOffset     Timestamp,
                                                          HTTPExtAPI         API,
                                                          OCPIRequest        Request,
                                                          CancellationToken  CancellationToken)

                => OnDeleteCDRsHTTPRequest.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       CancellationToken
                   );

            #endregion

            #region (protected internal) DeleteCDRsResponse(Response)

            /// <summary>
            /// An event sent whenever a DELETE CDRs HTTP response was sent.
            /// </summary>
            public OCPIResponseLogEvent OnDeleteCDRsHTTPResponse = new();

            /// <summary>
            /// An event sent whenever a DELETE CDRs HTTP response was sent.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the logging request.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            /// <param name="Response">The OCPI response.</param>
            protected internal Task DeleteCDRsHTTPResponse(DateTimeOffset     Timestamp,
                                                           HTTPExtAPI         API,
                                                           OCPIRequest        Request,
                                                           OCPIResponse       Response,
                                                           CancellationToken  CancellationToken)

                => OnDeleteCDRsHTTPResponse.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       Response,
                       CancellationToken
                   );

            #endregion



            #region (protected internal) GetCDRHTTPRequest (Request)

            /// <summary>
            /// An event sent whenever a GET CDR HTTP request was received.
            /// </summary>
            public OCPIRequestLogEvent OnGetCDRHTTPRequest = new();

            /// <summary>
            /// An event sent whenever a GET CDR HTTP request was received.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the logging request.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            protected internal Task GetCDRHTTPRequest(DateTimeOffset     Timestamp,
                                                      HTTPExtAPI         API,
                                                      OCPIRequest        Request,
                                                      CancellationToken  CancellationToken)

                => OnGetCDRHTTPRequest.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       CancellationToken
                   );

            #endregion

            #region (protected internal) GetCDRResponse(Response)

            /// <summary>
            /// An event sent whenever a GET CDR HTTP response was sent.
            /// </summary>
            public OCPIResponseLogEvent OnGetCDRHTTPResponse = new();

            /// <summary>
            /// An event sent whenever a GET CDR HTTP response was sent.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the logging request.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            /// <param name="Response">The OCPI response.</param>
            protected internal Task GetCDRHTTPResponse(DateTimeOffset     Timestamp,
                                                       HTTPExtAPI         API,
                                                       OCPIRequest        Request,
                                                       OCPIResponse       Response,
                                                       CancellationToken  CancellationToken)

                => OnGetCDRHTTPResponse.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       Response,
                       CancellationToken
                   );

            #endregion


            #region (protected internal) PostCDRHTTPRequest (Request)

            /// <summary>
            /// An event sent whenever a POST CDR HTTP request was received.
            /// </summary>
            public OCPIRequestLogEvent OnPostCDRHTTPRequest = new();

            /// <summary>
            /// An event sent whenever a POST CDR HTTP request was received.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the logging request.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            protected internal Task PostCDRHTTPRequest(DateTimeOffset     Timestamp,
                                                       HTTPExtAPI         API,
                                                       OCPIRequest        Request,
                                                       CancellationToken  CancellationToken)

                => OnPostCDRHTTPRequest.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       CancellationToken
                   );

            #endregion

            #region (protected internal) PostCDRResponse(Response)

            /// <summary>
            /// An event sent whenever a POST CDR HTTP response was sent.
            /// </summary>
            public OCPIResponseLogEvent OnPostCDRHTTPResponse = new();

            /// <summary>
            /// An event sent whenever a POST CDR HTTP response was sent.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the logging request.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            /// <param name="Response">The OCPI response.</param>
            protected internal Task PostCDRHTTPResponse(DateTimeOffset     Timestamp,
                                                        HTTPExtAPI         API,
                                                        OCPIRequest        Request,
                                                        OCPIResponse       Response,
                                                        CancellationToken  CancellationToken)

                => OnPostCDRHTTPResponse.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       Response,
                       CancellationToken
                   );

            #endregion


            #region (protected internal) DeleteCDRHTTPRequest (Request)

            /// <summary>
            /// An event sent whenever a DELETE CDR HTTP request was received.
            /// </summary>
            public OCPIRequestLogEvent OnDeleteCDRHTTPRequest = new();

            /// <summary>
            /// An event sent whenever a DELETE CDR HTTP request was received.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the logging request.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            protected internal Task DeleteCDRHTTPRequest(DateTimeOffset     Timestamp,
                                                         HTTPExtAPI         API,
                                                         OCPIRequest        Request,
                                                         CancellationToken  CancellationToken)

                => OnDeleteCDRHTTPRequest.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       CancellationToken
                   );

            #endregion

            #region (protected internal) DeleteCDRResponse(Response)

            /// <summary>
            /// An event sent whenever a DELETE CDR HTTP response was sent.
            /// </summary>
            public OCPIResponseLogEvent OnDeleteCDRHTTPResponse = new();

            /// <summary>
            /// An event sent whenever a DELETE CDR HTTP response was sent.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the logging request.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            /// <param name="Response">The OCPI response.</param>
            protected internal Task DeleteCDRHTTPResponse(DateTimeOffset     Timestamp,
                                                          HTTPExtAPI         API,
                                                          OCPIRequest        Request,
                                                          OCPIResponse       Response,
                                                          CancellationToken  CancellationToken)

                => OnDeleteCDRHTTPResponse.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       Response,
                       CancellationToken
                   );

            #endregion

            #endregion

            #region Tokens

            #region (protected internal) GetTokensHTTPRequest (Request)

            /// <summary>
            /// An event sent whenever a GET Tokens HTTP request was received.
            /// </summary>
            public OCPIRequestLogEvent OnGetTokensHTTPRequest = new();

            /// <summary>
            /// An event sent whenever a GET Tokens HTTP request was received.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the logging request.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            protected internal Task GetTokensHTTPRequest(DateTimeOffset     Timestamp,
                                                         HTTPExtAPI         API,
                                                         OCPIRequest        Request,
                                                         CancellationToken  CancellationToken)

                => OnGetTokensHTTPRequest.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       CancellationToken
                   );

            #endregion

            #region (protected internal) GetTokensResponse(Response)

            /// <summary>
            /// An event sent whenever a GET Tokens HTTP response was sent.
            /// </summary>
            public OCPIResponseLogEvent OnGetTokensHTTPResponse = new();

            /// <summary>
            /// An event sent whenever a GET Tokens HTTP response was sent.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the logging request.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            /// <param name="Response">The OCPI response.</param>
            protected internal Task GetTokensHTTPResponse(DateTimeOffset     Timestamp,
                                                          HTTPExtAPI         API,
                                                          OCPIRequest        Request,
                                                          OCPIResponse       Response,
                                                          CancellationToken  CancellationToken)

                => OnGetTokensHTTPResponse.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       Response,
                       CancellationToken
                   );

            #endregion


            #region (protected internal) PostTokenHTTPRequest (Request)

            /// <summary>
            /// An event sent whenever a POST token HTTP request was received.
            /// </summary>
            public OCPIRequestLogEvent OnPostTokenHTTPRequest = new();

            /// <summary>
            /// An event sent whenever a POST token HTTP request was received.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the logging request.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            protected internal Task PostTokenHTTPRequest(DateTimeOffset     Timestamp,
                                                         HTTPExtAPI         API,
                                                         OCPIRequest        Request,
                                                         CancellationToken  CancellationToken)

                => OnPostTokenHTTPRequest.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       CancellationToken
                   );

            #endregion

            #region (protected internal) PostTokenResponse(Response)

            /// <summary>
            /// An event sent whenever a POST token HTTP response was sent.
            /// </summary>
            public OCPIResponseLogEvent OnPostTokenHTTPResponse = new();

            /// <summary>
            /// An event sent whenever a POST token HTTP response was sent.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the logging request.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            /// <param name="Response">The OCPI response.</param>
            protected internal Task PostTokenHTTPResponse(DateTimeOffset     Timestamp,
                                                          HTTPExtAPI         API,
                                                          OCPIRequest        Request,
                                                          OCPIResponse       Response,
                                                          CancellationToken  CancellationToken)

                => OnPostTokenHTTPResponse.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       Response,
                       CancellationToken
                   );

            #endregion

            #endregion


            // Command callbacks

            #region (protected internal) ReserveNowCallbackHTTPRequest        (Request)

            /// <summary>
            /// An event sent whenever a reserve now callback was received.
            /// </summary>
            public OCPIRequestLogEvent OnReserveNowCallbackHTTPRequest = new();

            /// <summary>
            /// An event sent whenever a reserve now callback was received.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the callback request.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            protected internal Task ReserveNowCallbackHTTPRequest(DateTimeOffset     Timestamp,
                                                                  HTTPExtAPI         API,
                                                                  OCPIRequest        Request,
                                                                  CancellationToken  CancellationToken)

                => OnReserveNowCallbackHTTPRequest.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       CancellationToken
                   );

            #endregion

            #region (protected internal) ReserveNowCallbackHTTPResponse       (Response)

            /// <summary>
            /// An event sent whenever a reserve now callback HTTP response was sent.
            /// </summary>
            public OCPIResponseLogEvent OnReserveNowCallbackHTTPResponse = new();

            /// <summary>
            /// An event sent whenever a reserve now callback HTTP response was sent.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the callback response.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            /// <param name="Response">The OCPI response.</param>
            protected internal Task ReserveNowCallbackHTTPResponse(DateTimeOffset     Timestamp,
                                                                   HTTPExtAPI         API,
                                                                   OCPIRequest        Request,
                                                                   OCPIResponse       Response,
                                                                   CancellationToken  CancellationToken)

                => OnReserveNowCallbackHTTPResponse.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       Response,
                       CancellationToken
                   );

            #endregion


            #region (protected internal) CancelReservationCallbackHTTPRequest (Request)

            /// <summary>
            /// An event sent whenever a cancel reservation callback was received.
            /// </summary>
            public OCPIRequestLogEvent OnCancelReservationCallbackHTTPRequest = new();

            /// <summary>
            /// An event sent whenever a cancel reservation callback was received.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the callback request.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            protected internal Task CancelReservationCallbackHTTPRequest(DateTimeOffset     Timestamp,
                                                                         HTTPExtAPI         API,
                                                                         OCPIRequest        Request,
                                                                         CancellationToken  CancellationToken)

                => OnCancelReservationCallbackHTTPRequest.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       CancellationToken
                   );

            #endregion

            #region (protected internal) CancelReservationCallbackResponse(Response)

            /// <summary>
            /// An event sent whenever a cancel reservation callback HTTP response was sent.
            /// </summary>
            public OCPIResponseLogEvent OnCancelReservationCallbackHTTPResponse = new();

            /// <summary>
            /// An event sent whenever a cancel reservation callback HTTP response was sent.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the callback response.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            /// <param name="Response">The OCPI response.</param>
            protected internal Task CancelReservationCallbackHTTPResponse(DateTimeOffset     Timestamp,
                                                                          HTTPExtAPI         API,
                                                                          OCPIRequest        Request,
                                                                          OCPIResponse       Response,
                                                                          CancellationToken  CancellationToken)

                => OnCancelReservationCallbackHTTPResponse.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       Response,
                       CancellationToken
                   );

            #endregion


            #region (protected internal) StartSessionCallbackHTTPRequest      (Request)

            /// <summary>
            /// An event sent whenever a start session callback was received.
            /// </summary>
            public OCPIRequestLogEvent OnStartSessionCallbackHTTPRequest = new();

            /// <summary>
            /// An event sent whenever a start session callback was received.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the callback request.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            protected internal Task StartSessionCallbackHTTPRequest(DateTimeOffset     Timestamp,
                                                                    HTTPExtAPI         API,
                                                                    OCPIRequest        Request,
                                                                    CancellationToken  CancellationToken)

                => OnStartSessionCallbackHTTPRequest.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       CancellationToken
                   );

            #endregion

            #region (protected internal) StartSessionCallbackHTTPResponse     (Response)

            /// <summary>
            /// An event sent whenever a start session callback HTTP response was sent.
            /// </summary>
            public OCPIResponseLogEvent OnStartSessionCallbackHTTPResponse = new();

            /// <summary>
            /// An event sent whenever a start session callback HTTP response was sent.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the callback response.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            /// <param name="Response">The OCPI response.</param>
            protected internal Task StartSessionCallbackHTTPResponse(DateTimeOffset     Timestamp,
                                                                     HTTPExtAPI         API,
                                                                     OCPIRequest        Request,
                                                                     OCPIResponse       Response,
                                                                     CancellationToken  CancellationToken)

                => OnStartSessionCallbackHTTPResponse.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       Response,
                       CancellationToken
                   );

            #endregion


            #region (protected internal) StopSessionCallbackHTTPRequest       (Request)

            /// <summary>
            /// An event sent whenever a stop session callback was received.
            /// </summary>
            public OCPIRequestLogEvent OnStopSessionCallbackHTTPRequest = new();

            /// <summary>
            /// An event sent whenever a stop session callback was received.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the callback request.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            protected internal Task StopSessionCallbackHTTPRequest(DateTimeOffset     Timestamp,
                                                                   HTTPExtAPI         API,
                                                                   OCPIRequest        Request,
                                                                   CancellationToken  CancellationToken)

                => OnStopSessionCallbackHTTPRequest.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       CancellationToken
                   );

            #endregion

            #region (protected internal) StopSessionCallbackHTTPResponse      (Response)

            /// <summary>
            /// An event sent whenever a stop session callback HTTP response was sent.
            /// </summary>
            public OCPIResponseLogEvent OnStopSessionCallbackHTTPResponse = new();

            /// <summary>
            /// An event sent whenever a stop session callback HTTP response was sent.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the callback response.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            /// <param name="Response">The OCPI response.</param>
            protected internal Task StopSessionCallbackHTTPResponse(DateTimeOffset     Timestamp,
                                                                    HTTPExtAPI         API,
                                                                    OCPIRequest        Request,
                                                                    OCPIResponse       Response,
                                                                    CancellationToken  CancellationToken)

                => OnStopSessionCallbackHTTPResponse.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       Response,
                       CancellationToken
                   );

            #endregion


            #region (protected internal) UnlockConnectorCallbackHTTPRequest   (Request)

            /// <summary>
            /// An event sent whenever a unlock connector callback was received.
            /// </summary>
            public OCPIRequestLogEvent OnUnlockConnectorCallbackHTTPRequest = new();

            /// <summary>
            /// An event sent whenever a unlock connector callback was received.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the callback request.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            protected internal Task UnlockConnectorCallbackHTTPRequest(DateTimeOffset     Timestamp,
                                                                       HTTPExtAPI         API,
                                                                       OCPIRequest        Request,
                                                                       CancellationToken  CancellationToken)

                => OnUnlockConnectorCallbackHTTPRequest.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       CancellationToken
                   );

            #endregion

            #region (protected internal) UnlockConnectorCallbackHTTPResponse  (Response)

            /// <summary>
            /// An event sent whenever a unlock connector callback HTTP response was sent.
            /// </summary>
            public OCPIResponseLogEvent OnUnlockConnectorCallbackHTTPResponse = new();

            /// <summary>
            /// An event sent whenever a unlock connector callback HTTP response was sent.
            /// </summary>
            /// <param name="Timestamp">The timestamp of the callback response.</param>
            /// <param name="HTTPAPI">The EMSP HTTP API.</param>
            /// <param name="Request">The OCPI request.</param>
            /// <param name="Response">The OCPI response.</param>
            protected internal Task UnlockConnectorCallbackHTTPResponse(DateTimeOffset     Timestamp,
                                                                        HTTPExtAPI         API,
                                                                        OCPIRequest        Request,
                                                                        OCPIResponse       Response,
                                                                        CancellationToken  CancellationToken)

                => OnUnlockConnectorCallbackHTTPResponse.WhenAll(
                       Timestamp,
                       API,
                       Request,
                       Response,
                       CancellationToken
                   );

                #endregion

        }


        public delegate Task<AuthorizationInfo> OnRFIDAuthTokenDelegate(CountryCode         From_CountryCode,
                                                                        Party_Id            From_PartyId,
                                                                        CountryCode         To_CountryCode,
                                                                        Party_Id            To_PartyId,
                                                                        Token_Id            TokenId,
                                                                        TokenType?          TokenType,
                                                                        LocationReference?  LocationReference);

        public event OnRFIDAuthTokenDelegate? OnRFIDAuthToken;


        /// <summary>
        /// A filter on an authorization this EMSP answers from its own tokens:
        /// null to leave it as it is, or what it is to be instead.
        /// </summary>
        /// <param name="From">The CPO asking - the one the request names, or the one CPO its token is of - or null where neither tells.</param>
        /// <param name="To">The party of this EMSP asked.</param>
        /// <param name="TokenStatus">The token, and what this EMSP allows it.</param>
        /// <param name="LocationReference">Where the CPO wants to charge: the location and those of its EVSEs that exist there, or null where it did not say.</param>
        /// <param name="CancellationToken">A token to cancel the filter.</param>
        public delegate Task<AllowedType?> OnLocalTokenAuthorizationDelegate(Party_Idv3?         From,
                                                                             Party_Idv3          To,
                                                                             TokenStatus         TokenStatus,
                                                                             LocationReference?  LocationReference,
                                                                             CancellationToken   CancellationToken);

        /// <summary>
        /// Filters on the authorizations this EMSP answers from its own tokens,
        /// where nobody subscribed to OnRFIDAuthToken answers them instead.
        /// </summary>
        /// <remarks>
        /// Asked after the token, the location and its EVSEs were checked, and
        /// only where those allow it: a filter narrows, and never widens. The
        /// first that answers anything but null or ALLOWED decides - a token
        /// handed out for one charging station, refused at every other - and
        /// one that throws allows nothing.
        /// </remarks>
        public event OnLocalTokenAuthorizationDelegate? OnLocalTokenAuthorization;


        #region TokenAuthorization

        /// <summary>
        /// What this EMSP answers to a real-time authorization: what it allows
        /// the token - or nothing, where it does not know the token -, and
        /// what the CPO asked with that is wrong, where something is.
        /// </summary>
        /// <param name="AuthorizationInfo">What this EMSP allows the token, or null where it does not know it.</param>
        /// <param name="InvalidParameters">What the CPO asked with that is wrong - a location or EVSEs this EMSP does not know -, or null.</param>
        public sealed record TokenAuthorization(AuthorizationInfo?  AuthorizationInfo,
                                                String?             InvalidParameters);

        #endregion

        #region AuthorizeToken(From, To, CPOId, CPOs, TokenId, RequestedTokenType, LocationReference, EventTrackingId, CancellationToken)

        /// <summary>
        /// A real-time authorization, answered as this EMSP answers it, however
        /// it was asked: over HTTP, as a POST to {uid}/authorize of its tokens
        /// module, or as the message AuthorizeToken over a line of OCPI - with
        /// the events OnPostTokenRequest and OnPostTokenResponse, the delegate
        /// OnRFIDAuthToken, or the tokens of this EMSP and the filters
        /// OnLocalTokenAuthorization.
        /// </summary>
        /// <param name="From">The CPO asking, where it says so.</param>
        /// <param name="To">The party of this EMSP asked, where the CPO says so.</param>
        /// <param name="CPOId">The CPO asking, as its access token or its line says it.</param>
        /// <param name="CPOs">The CPOs the one asking is: those of its access token, or the one of its line.</param>
        /// <param name="TokenId">The token.</param>
        /// <param name="RequestedTokenType">The type of the token.</param>
        /// <param name="LocationReference">Where the CPO wants to charge, where it says so.</param>
        /// <param name="EventTrackingId">An event tracking identification.</param>
        /// <param name="CancellationToken">A token to cancel the authorization.</param>
        public async Task<TokenAuthorization> AuthorizeToken(Party_Idv3?              From,
                                                             Party_Idv3?              To,
                                                             Party_Idv3?              CPOId,
                                                             IEnumerable<Party_Idv3>  CPOs,
                                                             Token_Id                 TokenId,
                                                             TokenType                RequestedTokenType,
                                                             LocationReference?       LocationReference,
                                                             EventTracking_Id         EventTrackingId,
                                                             CancellationToken        CancellationToken)
        {

            var cpos               = CPOs.ToArray();
            var locationReference  = LocationReference;

            #region Send OnPostTokenRequest event

            var startTime  = Timestamp.Now;
            var stopwatch  = Stopwatch.StartNew();

            Counters.PostToken.IncRequests_OK();

            await LogEvent(
                      OnPostTokenRequest,
                      loggingDelegate => loggingDelegate.Invoke(
                          startTime,
                          this,
                          EventTrackingId,
                          From?.CountryCode ?? CPOId?.CountryCode,
                          From?.PartyId     ?? CPOId?.PartyId,
                          To?.  CountryCode,
                          To?.  PartyId,
                          TokenId,
                          RequestedTokenType,
                          locationReference,
                          CancellationToken
                      )
                  );

            #endregion


            #region OnRFIDAuthToken...

            AuthorizationInfo? authorizationInfo = null;

            var onRFIDAuthTokenLocal = OnRFIDAuthToken;
            if (onRFIDAuthTokenLocal is not null)
            {

                try
                {

                    var result = await onRFIDAuthTokenLocal(
                                           From?.CountryCode ?? CommonAPI.DefaultPartyId.CountryCode,
                                           From?.PartyId     ?? CommonAPI.DefaultPartyId.PartyId,
                                           To?.  CountryCode ?? CommonAPI.DefaultPartyId.CountryCode,
                                           To?.  PartyId     ?? CommonAPI.DefaultPartyId.PartyId,
                                           TokenId,
                                           RequestedTokenType,
                                           locationReference
                                       );

                    authorizationInfo = result;

                }
                catch (Exception e)
                {

                    Counters.PostToken.IncResponses_Error();

                    authorizationInfo = new AuthorizationInfo(
                                            AllowedType.NOT_ALLOWED,
                                            new Token(
                                                CommonAPI.DefaultPartyId.CountryCode,
                                                CommonAPI.DefaultPartyId.PartyId,
                                                TokenId,
                                                RequestedTokenType,
                                                Contract_Id.Parse($"{CommonAPI.DefaultPartyId.ToString(Role.EMSP)}-{TokenId}"),
                                                $"Could not call {nameof(EMSP_HTTPAPI)}.OnRFIDAuthToken(...): {e.Message}",
                                                false,
                                                WhitelistType.NEVER
                                            )
                                        );

                }

            }

            #endregion

            #region ...or check local

            else
            {

                #region Check existing token

                if (!CommonAPI.TryGetTokenStatus(
                        To ?? CommonAPI.DefaultPartyId,
                        TokenId,
                        out var _tokenStatus) ||
                    (_tokenStatus.Token.Type != RequestedTokenType))
                {

                    return new TokenAuthorization(null, null);

                }

                #endregion

                authorizationInfo = new AuthorizationInfo(
                                        _tokenStatus.Status,
                                        _tokenStatus.Token,
                                        _tokenStatus.LocationReference,
                                        AuthorizationReference.NewRandom()
                                        //new DisplayText(
                                        //    _tokenStatus.Token.UILanguage ?? Languages.en,
                                        //    responseText
                                        //)
                                    );

                #region Parse optional LocationReference JSON

                if (locationReference.HasValue)
                {

                    Location? validLocation = null;

                    if (From.HasValue)
                    {

                        if (!CommonAPI.TryGetLocation(
                            From.Value,
                            locationReference.Value.LocationId,
                            out validLocation))
                        {

                            return new TokenAuthorization(
                                       new AuthorizationInfo(
                                           AllowedType.NOT_ALLOWED,
                                           _tokenStatus.Token,
                                           locationReference.Value,
                                           null,
                                           new DisplayText(Languages.en, "The given location is unknown!")
                                       ),
                                       "The given location is unknown!"
                                   );

                        }

                    }

                    else
                    {

                        if (cpos.Length != 1)
                        {

                            return new TokenAuthorization(
                                new AuthorizationInfo(
                                    AllowedType.NOT_ALLOWED,
                                    _tokenStatus.Token,
                                    locationReference.Value
                                ),
                                "Could not determine the country code and party identification of the given location!"
                            );

                        }


                        if (!CommonAPI.TryGetLocation(
                            cpos[0],
                            locationReference.Value.LocationId,
                            out validLocation))
                        {

                            return new TokenAuthorization(
                                new AuthorizationInfo(
                                    AllowedType.NOT_ALLOWED,
                                    _tokenStatus.Token,
                                    locationReference.Value,
                                    null,
                                    new DisplayText(Languages.en, "The given location is unknown!")
                                ),
                                "The given location is unknown!"
                            );

                        }

                    }


                    if (locationReference.Value.EVSEUIds.SafeAny())
                    {

                        locationReference = new LocationReference(
                                                locationReference.Value.LocationId,
                                                locationReference.Value.EVSEUIds.Where(evseuid => validLocation.EVSEExists(evseuid))
                                            );

                        if (!locationReference.Value.EVSEUIds.SafeAny())
                        {

                            return new TokenAuthorization(
                                new AuthorizationInfo(
                                    AllowedType.NOT_ALLOWED,
                                    _tokenStatus.Token,
                                    locationReference.Value,
                                    null,
                                    new DisplayText(
                                        Languages.en,
                                        locationReference.Value.EVSEUIds.Count() == 1
                                            ? "The EVSE at the given location is unknown!"
                                            : "The EVSEs at the given location are unknown!"
                                    )
                                ),
                                locationReference.Value.EVSEUIds.Count() == 1
                                    ? "The EVSE at the given location is unknown!"
                                    : "The EVSEs at the given location are unknown!"
                            );

                        }

                    }

                }

                #endregion

                #region OnLocalTokenAuthorization: filters that may take it back

                if (authorizationInfo is not null &&
                    authorizationInfo.Allowed == AllowedType.ALLOWED &&
                    OnLocalTokenAuthorization is OnLocalTokenAuthorizationDelegate filters)
                {

                    var from      = From ?? (cpos.Length == 1 ? cpos[0] : null);

                    AllowedType? filtered = null;

                    foreach (var filter in filters.GetInvocationList().Cast<OnLocalTokenAuthorizationDelegate>())
                    {

                        try
                        {
                            filtered = await filter(
                                                 from,
                                                 To ?? CommonAPI.DefaultPartyId,
                                                 _tokenStatus,
                                                 locationReference,
                                                 CancellationToken
                                             );
                        }
                        catch (Exception)
                        {
                            filtered = AllowedType.NOT_ALLOWED;
                        }

                        if (filtered.HasValue && filtered.Value != AllowedType.ALLOWED)
                            break;

                    }

                    if (filtered.HasValue && filtered.Value != AllowedType.ALLOWED)
                        authorizationInfo = new AuthorizationInfo(
                                                filtered.Value,
                                                authorizationInfo.Token,
                                                authorizationInfo.Location,
                                                authorizationInfo.AuthorizationReference
                                            );

                }

                #endregion

            }

            authorizationInfo ??= new AuthorizationInfo(
                                      AllowedType.NOT_ALLOWED,
                                      new Token(
                                          CommonAPI.DefaultPartyId.CountryCode,
                                          CommonAPI.DefaultPartyId.PartyId,
                                          TokenId,
                                          RequestedTokenType,
                                          Contract_Id.Parse($"{CommonAPI.DefaultPartyId.ToString(Role.EMSP)}-{TokenId}"),
                                          "Internal Error!",
                                          false,
                                          WhitelistType.NEVER
                                      )
                                  );

            #endregion

            // too little information like e.g. no LocationReferences provided:
            //   => status_code 2002

            #region Set a user-friendly response message for the ev driver

            var responseText = "An error occurred!";

            if (!authorizationInfo.Info.HasValue)
            {

                #region ALLOWED

                if (authorizationInfo.Allowed == AllowedType.ALLOWED)
                {

                    Counters.PostToken.IncResponses_OK();

                    responseText = "Charging allowed!";

                    if (authorizationInfo.Token?.UILanguage.HasValue == true)
                    {
                        switch (authorizationInfo.Token.UILanguage.Value)
                        {
                            case Languages.de:
                                responseText = "Der Ladevorgang wird gestartet!";
                                break;
                        }
                    }

                }

                #endregion

                #region BLOCKED

                else if (authorizationInfo.Allowed == AllowedType.BLOCKED)
                {

                    Counters.PostToken.IncResponses_OK();

                    responseText = "Sorry, your token is blocked!";

                    if (authorizationInfo.Token?.UILanguage.HasValue == true)
                    {
                        switch (authorizationInfo.Token.UILanguage.Value)
                        {
                            case Languages.de:
                                responseText = "Autorisierung fehlgeschlagen!";
                                break;
                        }
                    }

                }

                #endregion

                #region EXPIRED

                else if (authorizationInfo.Allowed == AllowedType.EXPIRED)
                {

                    Counters.PostToken.IncResponses_OK();

                    responseText = "Sorry, your token has expired!";

                    if (authorizationInfo.Token?.UILanguage.HasValue == true)
                    {
                        switch (authorizationInfo.Token.UILanguage.Value)
                        {
                            case Languages.de:
                                responseText = "Autorisierungstoken ungültig!";
                                break;
                        }
                    }

                }

                #endregion

                #region NO_CREDIT

                else if (authorizationInfo.Allowed == AllowedType.NO_CREDIT)
                {

                    Counters.PostToken.IncResponses_OK();

                    responseText = "Sorry, your have not enough credits for charging!";

                    if (authorizationInfo.Token?.UILanguage.HasValue == true)
                    {
                        switch (authorizationInfo.Token.UILanguage.Value)
                        {
                            case Languages.de:
                                responseText = "Nicht genügend Ladeguthaben!";
                                break;
                        }
                    }

                }

                #endregion

                #region NOT_ALLOWED

                else if (authorizationInfo.Allowed == AllowedType.NOT_ALLOWED)
                {

                    Counters.PostToken.IncResponses_OK();

                    responseText = "Sorry, charging is not allowed!";

                    if (authorizationInfo.Token?.UILanguage.HasValue == true)
                    {
                        switch (authorizationInfo.Token.UILanguage.Value)
                        {
                            case Languages.de:
                                responseText = "Autorisierung abgelehnt!";
                                break;
                        }
                    }

                }

                #endregion

                #region default

                else
                {

                    Counters.PostToken.IncResponses_Error();

                    responseText = "An error occurred!";

                    if (authorizationInfo.Token?.UILanguage.HasValue == true)
                    {
                        switch (authorizationInfo.Token.UILanguage.Value)
                        {
                            case Languages.de:
                                responseText = "Ein Fehler ist aufgetreten!";
                                break;
                        }
                    }

                }

                #endregion

            }

            var authorizationInfo2 = new AuthorizationInfo(
                                         authorizationInfo.Allowed,
                                         authorizationInfo.Token,
                                         authorizationInfo.Location,
                                         authorizationInfo.AuthorizationReference ?? AuthorizationReference.NewRandom(),
                                         authorizationInfo.Info                   ?? new DisplayText(
                                                                                         authorizationInfo.Token?.UILanguage ?? Languages.en,
                                                                                         responseText
                                                                                     ),
                                         authorizationInfo.RemoteParty,
                                         authorizationInfo.Runtime
                                     );

            #endregion


            #region Send OnPostTokenResponse event

            var endTime = Timestamp.Now;
            stopwatch.Stop();

            await LogEvent(
                      OnPostTokenResponse,
                      loggingDelegate => loggingDelegate.Invoke(
                          endTime,
                          this,
                          EventTrackingId,
                          From?.CountryCode ?? CPOId?.CountryCode,
                          From?.PartyId     ?? CPOId?.PartyId,
                          To?.  CountryCode,
                          To?.  PartyId,
                          TokenId,
                          RequestedTokenType,
                          locationReference,
                          authorizationInfo2,
                          stopwatch.Elapsed,
                          CancellationToken
                      )
                  );

            #endregion


            return new TokenAuthorization(authorizationInfo2, null);

        }

        #endregion

        #region AnswerAuthorizationsOverTheLine(Messaging)

        /// <summary>
        /// Answer the real-time authorizations CPOs ask over the lines of a node
        /// - the message AuthorizeToken - as those asked over HTTP are answered,
        /// see AuthorizeToken(...).
        /// </summary>
        /// <remarks>
        /// Who asks is the CPO the line is of, where the node says so, or else
        /// the one the request names - and only a CPO this EMSP is peered with
        /// is answered. A token this EMSP does not know is NotFound, and so is a
        /// location or EVSEs it does not know, with what it allows the token in
        /// the details.
        /// </remarks>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        public void AnswerAuthorizationsOverTheLine(OCPIMessaging Messaging)

            => Messaging.OnAuthorizeToken(async (request, authorizeToken, cancellationToken) => {

                   if (request.Party is not null &&
                       authorizeToken.From.HasValue &&
                       authorizeToken.From.Value != request.Party.Id)
                   {
                       return OCPIReply.Error(OCPIFrameErrors.SecurityError,
                                              $"The line is of '{request.Party.Id}', and the request says it is of '{authorizeToken.From.Value}'!");
                   }

                   var from = request.Party?.Id ?? authorizeToken.From;

                   if (!from.HasValue)
                       return OCPIReply.Error(OCPIFrameErrors.SecurityError,
                                              "Say which CPO asks: 'from_country_code' and 'from_party_id'!");

                   var remoteParty = CommonAPI.GetRemoteParty(RemoteParty_Id.From(from.Value, Role.CPO));

                   if (remoteParty is null)
                       return OCPIReply.Error(OCPIFrameErrors.SecurityError,
                                              $"'{from.Value}' is no CPO this EMSP is peered with!");

                   var authorization = await AuthorizeToken(
                                                 from,
                                                 authorizeToken.To,
                                                 from,
                                                 [ from.Value ],
                                                 authorizeToken.TokenId,
                                                 authorizeToken.TokenType,
                                                 authorizeToken.LocationReference,
                                                 request.EventTrackingId,
                                                 cancellationToken
                                             ).ConfigureAwait(false);

                   if (authorization.AuthorizationInfo is null)
                       return OCPIReply.Error(OCPIFrameErrors.NotFound,
                                              "Unknown token!");

                   var authorizationInfo = authorization.AuthorizationInfo.ToJSON(
                                               CustomAuthorizationInfoSerializer,
                                               CustomTokenSerializer,
                                               CustomLocationReferenceSerializer,
                                               CustomDisplayTextSerializer
                                           );

                   return authorization.InvalidParameters is null
                              ? OCPIReply.Answer(authorizationInfo)
                              : OCPIReply.Error (OCPIFrameErrors.NotFound, authorization.InvalidParameters, authorizationInfo);

               });

        #endregion


        #region AnswerLocationsOverTheLine(Messaging)

        /// <summary>
        /// Take the locations CPOs send over the lines of a node - the messages
        /// PutLocation and PatchEVSE - as those PUT and PATCHed over HTTP: into
        /// the locations of this EMSP, from a CPO it is peered with alone.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        public void AnswerLocationsOverTheLine(OCPIMessaging Messaging)
        {

            Messaging.OnPutLocation(async (request, location, cancellationToken) => {

                if (NotPeeredWith(Party_Idv3.From(location.CountryCode, location.PartyId)) is { } notPeered)
                    return notPeered;

                var result = await CommonAPI.AddOrUpdateLocation(
                                       location,
                                       AllowDowngrades,
                                       EventTrackingId:    request.EventTrackingId,
                                       CancellationToken:  cancellationToken
                                   ).ConfigureAwait(false);

                return result.IsSuccess
                           ? OCPIReply.Answer()
                           : OCPIReply.Error(OCPIFrameErrors.FormationViolation,
                                             result.ErrorResponse ?? $"The location '{location.Id}' was not taken.");

            });

            Messaging.OnPatchEVSE(async (request, patchEVSE, cancellationToken) => {

                if (NotPeeredWith(patchEVSE.Party) is { } notPeered)
                    return notPeered;

                if (!CommonAPI.TryGetLocation(patchEVSE.Party, patchEVSE.LocationId, out var location))
                    return OCPIReply.Error(OCPIFrameErrors.NotFound,
                                           $"Unknown location '{patchEVSE.LocationId}' of '{patchEVSE.Party}'!");

                if (!location.TryGetEVSE(patchEVSE.EVSEUId, out var evse))
                    return OCPIReply.Error(OCPIFrameErrors.NotFound,
                                           $"Unknown EVSE '{patchEVSE.EVSEUId}' at location '{patchEVSE.LocationId}' of '{patchEVSE.Party}'!");

                var result = await CommonAPI.TryPatchEVSE(
                                       location,
                                       evse,
                                       patchEVSE.Patch,
                                       AllowDowngrades,
                                       request.EventTrackingId,
                                       null,
                                       cancellationToken
                                   ).ConfigureAwait(false);

                return result.IsSuccess
                           ? OCPIReply.Answer()
                           : OCPIReply.Error(OCPIFrameErrors.FormationViolation,
                                             result.ErrorResponse ?? $"The EVSE '{patchEVSE.EVSEUId}' was not patched.");

            });

        }

        /// <summary>
        /// Refused, where the given party is no CPO this EMSP is peered with.
        /// </summary>
        private OCPIReply? NotPeeredWith(Party_Idv3 Party)

            => CommonAPI.GetRemoteParty(RemoteParty_Id.From(Party, Role.CPO)) is null

                   ? OCPIReply.Error(OCPIFrameErrors.SecurityError,
                                     $"'{Party}' is no CPO this EMSP is peered with!")

                   : null;

        #endregion

        #region UnlockConnectorOverTheLine(Messaging, Destination, LocationId, EVSEUId, ConnectorId, CommandId = null, ...)

        /// <summary>
        /// Ask the CPO at the far end of a line to unlock a connector - the
        /// message UnlockConnector -, as a POST to its commands/UNLOCK_CONNECTOR
        /// over HTTP would: the command is kept under its id, and so are the
        /// CPO's CommandResponse and, once it sends it, its CommandResult.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Destination">The CPO, as the line names it.</param>
        /// <param name="LocationId">The location.</param>
        /// <param name="EVSEUId">The EVSE.</param>
        /// <param name="ConnectorId">The connector.</param>
        /// <param name="CommandId">The id of the command - a new one where none is given.</param>
        /// <param name="EventTrackingId">An event tracking identification.</param>
        /// <param name="CancellationToken">A token to cancel the request.</param>
        public async Task<OCPIMessageResult<CommandResponse>> UnlockConnectorOverTheLine(OCPIMessaging      Messaging,
                                                                                         NetworkingNode_Id  Destination,
                                                                                         Location_Id        LocationId,
                                                                                         EVSE_UId           EVSEUId,
                                                                                         Connector_Id       ConnectorId,
                                                                                         Command_Id?        CommandId           = null,
                                                                                         EventTracking_Id?  EventTrackingId     = null,
                                                                                         CancellationToken  CancellationToken   = default)
        {

            var commandId  = CommandId ?? Command_Id.NewRandom();

            var command    = new UnlockConnectorCommand(
                                 LocationId,
                                 EVSEUId,
                                 ConnectorId,
                                 CommonAPI.GetModuleURL(
                                     Module_Id.Commands,
                                     $"v{Version.Id}/emsp"
                                 ) + $"UNLOCK_CONNECTOR/{commandId}",
                                 commandId
                             );

            // Its result is taken from the node it is sent to alone.
            CommonAPI.CommandValueStore[commandId] = CommandValues.FromCommandOverTheLine(command, Destination);

            var result = await Messaging.SendUnlockConnector(
                                   Destination,
                                   command,
                                   EventTrackingId:    EventTrackingId,
                                   CancellationToken:  CancellationToken
                               ).ConfigureAwait(false);

            if (result.Data is not null &&
                CommonAPI.CommandValueStore.TryGetValue(commandId, out var commandValues))
            {
                commandValues.Response = result.Data;
            }

            return result;

        }

        #endregion

        #region AnswerCommandResultsOverTheLine(Messaging)

        /// <summary>
        /// Take how the commands of this EMSP went, as CPOs send it over the
        /// lines of a node - the message CommandResult -, as those POSTed to
        /// the response_url of a command over HTTP: kept with the command.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        public void AnswerCommandResultsOverTheLine(OCPIMessaging Messaging)

            => Messaging.OnCommandResult((request, commandResult, cancellationToken) => {

                   // A result is taken from the node the command went to alone:
                   // for any other the command is as unknown as one never sent.
                   if (!CommonAPI.CommandValueStore.TryGetValue(commandResult.CommandId, out var commandValues) ||
                       !commandValues.IsAnsweredOverTheLineBy(request.Line.FarEnd))
                       return Task.FromResult(OCPIReply.Error(OCPIFrameErrors.NotFound,
                                                              $"Unknown command '{commandResult.CommandId}'!"));

                   commandValues.Result = commandResult.Result;

                   return Task.FromResult(OCPIReply.Answer());

               });

        #endregion



        #region Domain Events

        #region OnPutLocation    (Request/-Response)

        /// <summary>
        /// An event fired whenever a PUT Location request was received.
        /// </summary>
        public event OnPutLocationRequestDelegate2?   OnPutLocationRequest;

        /// <summary>
        /// An event fired whenever a response to a PUT Location request had been sent.
        /// </summary>
        public event OnPutLocationResponseDelegate2?  OnPutLocationResponse;

        #endregion

        #region OnPatchLocation  (Request/-Response)

        /// <summary>
        /// An event fired whenever a PATCH Location request was received.
        /// </summary>
        public event OnPatchLocationRequestDelegate2?   OnPatchLocationRequest;

        /// <summary>
        /// An event fired whenever a response to a PATCH Location request had been sent.
        /// </summary>
        public event OnPatchLocationResponseDelegate2?  OnPatchLocationResponse;

        #endregion

        #region OnPutEVSE        (Request/-Response)

        /// <summary>
        /// An event fired whenever a PUT EVSE request was received.
        /// </summary>
        public event OnPutEVSERequestDelegate2?   OnPutEVSERequest;

        /// <summary>
        /// An event fired whenever a response to a PUT EVSE request had been sent.
        /// </summary>
        public event OnPutEVSEResponseDelegate2?  OnPutEVSEResponse;

        #endregion

        #region OnPatchEVSE      (Request/-Response)

        /// <summary>
        /// An event fired whenever a PATCH EVSE request was received.
        /// </summary>
        public event OnPatchEVSERequestDelegate2?   OnPatchEVSERequest;

        /// <summary>
        /// An event fired whenever a response to a PATCH EVSE request had been sent.
        /// </summary>
        public event OnPatchEVSEResponseDelegate2?  OnPatchEVSEResponse;

        #endregion

        #region OnPutConnector   (Request/-Response)

        /// <summary>
        /// An event fired whenever a PUT Connector request was received.
        /// </summary>
        public event OnPutConnectorRequestDelegate2?   OnPutConnectorRequest;

        /// <summary>
        /// An event fired whenever a response to a PUT Connector request had been sent.
        /// </summary>
        public event OnPutConnectorResponseDelegate2?  OnPutConnectorResponse;

        #endregion

        #region OnPatchConnector (Request/-Response)

        /// <summary>
        /// An event fired whenever a PATCH Connector request was received.
        /// </summary>
        public event OnPatchConnectorRequestDelegate2?   OnPatchConnectorRequest;

        /// <summary>
        /// An event fired whenever a response to a PATCH Connector request had been sent.
        /// </summary>
        public event OnPatchConnectorResponseDelegate2?  OnPatchConnectorResponse;

        #endregion


        #region OnPutTariff      (Request/-Response)

        /// <summary>
        /// An event fired whenever a PUT Tariff request was received.
        /// </summary>
        public event OnPutTariffRequestDelegate2?   OnPutTariffRequest;

        /// <summary>
        /// An event fired whenever a response to a PUT Tariff request had been sent.
        /// </summary>
        public event OnPutTariffResponseDelegate2?  OnPutTariffResponse;

        #endregion


        #region OnPutSession     (Request/-Response)

        /// <summary>
        /// An event fired whenever a PUT Session request was received.
        /// </summary>
        public event OnPutSessionRequestDelegate2?   OnPutSessionRequest;

        /// <summary>
        /// An event fired whenever a response to a PUT Session request had been sent.
        /// </summary>
        public event OnPutSessionResponseDelegate2?  OnPutSessionResponse;

        #endregion

        #region OnPatchSession   (Request/-Response)

        /// <summary>
        /// An event fired whenever a PATCH Session request was received.
        /// </summary>
        public event OnPatchSessionRequestDelegate2?   OnPatchSessionRequest;

        /// <summary>
        /// An event fired whenever a response to a PATCH Session request had been sent.
        /// </summary>
        public event OnPatchSessionResponseDelegate2?  OnPatchSessionResponse;

        #endregion


        #region OnPostCDR        (Request/-Response)

        /// <summary>
        /// An event fired whenever a POST CDR request was received.
        /// </summary>
        public event OnPostCDRRequestDelegate2?   OnPostCDRRequest;

        /// <summary>
        /// An event fired whenever a response to a POST CDR request had been sent.
        /// </summary>
        public event OnPostCDRResponseDelegate2?  OnPostCDRResponse;

        #endregion


        #region OnPostToken      (Request/-Response)

        /// <summary>
        /// An event fired whenever a POST Token request was received.
        /// </summary>
        public event OnPostTokenRequestDelegate2?   OnPostTokenRequest;

        /// <summary>
        /// An event fired whenever a response to a POST Token request had been sent.
        /// </summary>
        public event OnPostTokenResponseDelegate2?  OnPostTokenResponse;

        #endregion

        #endregion

        #endregion

        #region Constructor(s)

        /// <summary>
        /// Create an instance of the HTTP API for e-mobility service providers
        /// using the given CommonAPI.
        /// </summary>
        /// <param name="CommonAPI">The OCPI common API.</param>
        /// <param name="AllowDowngrades">(Dis-)allow PUTting of object having an earlier 'LastUpdated'-timestamp then already existing objects.</param>
        /// 
        /// <param name="ExternalDNSName">The official URL/DNS name of this service, e.g. for sending e-mails.</param>
        /// <param name="URLPathPrefix">An optional URL path prefix.</param>
        /// <param name="BasePath">When the API is served from an optional subdirectory path.</param>
        /// <param name="HTTPServiceName">An optional name of the HTTP API service.</param>
        public EMSP_HTTPAPI(CommonAPI                    CommonAPI,
                            I18NString?                  Description          = null,
                            Boolean?                     AllowDowngrades      = null,

                            HTTPPath?                    BasePath             = null,
                            HTTPPath?                    URLPathPrefix        = null,

                            String?                      ExternalDNSName      = null,
                            String?                      HTTPServerName       = DefaultHTTPServerName,
                            String?                      HTTPServiceName      = DefaultHTTPServiceName,
                            String?                      APIVersionHash       = null,
                            JObject?                     APIVersionHashes     = null,

                            Boolean?                     IsDevelopment        = false,
                            IEnumerable<String>?         DevelopmentServers   = null,
                            Boolean?                     DisableLogging       = false,
                            String?                      LoggingContext       = null,
                            String?                      LoggingPath          = null,
                            String?                      LogfileName          = null,
                            OCPILogfileCreatorDelegate?  LogfileCreator       = null)

            : base(CommonAPI,
                   CommonAPI.URLPathPrefix + (URLPathPrefix ?? DefaultURLPathPrefix),
                   BasePath,

                   Description     ?? I18NString.Create($"OCPI{Version.String} EMSP HTTP API"),

                   ExternalDNSName,
                   HTTPServerName  ?? DefaultHTTPServerName,
                   HTTPServiceName ?? DefaultHTTPServiceName,
                   APIVersionHash,
                   APIVersionHashes,

                   IsDevelopment,
                   DevelopmentServers,
                   DisableLogging,
                   LoggingPath,
                   LogfileName     ?? DefaultLogfileName,
                   LogfileCreator is not null
                       ? (loggingPath, context, logfileName) => LogfileCreator(loggingPath, null, context, logfileName)
                       : null)

        {

            this.AllowDowngrades  = AllowDowngrades;

            this.Counters         = new APICounters();

            this.HTTPLogger       = this.DisableLogging == false
                                        ? new EMSP_HTTPAPI_Logger(
                                              this,
                                              LoggingContext,
                                              LoggingPath,
                                              LogfileCreator
                                          )
                                        : null;

            RegisterURLTemplates();

            // Where the version details find the modules served here.
            CommonAPI.EMSPModulesPath = this.URLPathPrefix;

        }

        #endregion


        #region EMSP-2-CPO Clients

        private readonly ConcurrentDictionary<CPO_Id, EMSP2CPO_HTTPClient> emsp2cpoClients = new();

        /// <summary>
        /// Return an enumeration of all EMSP2CPO clients.
        /// </summary>
        public IEnumerable<EMSP2CPO_HTTPClient> EMSP2CPOClients
            => emsp2cpoClients.Values;


        #region GetCPOClient(CountryCode, PartyId, Description = null, AllowCachedClients = true)

        /// <summary>
        /// As a EMSP create a client to access e.g. a remote CPO.
        /// </summary>
        /// <param name="CountryCode">The country code of the remote CPO.</param>
        /// <param name="PartyId">The party identification of the remote CPO.</param>
        /// <param name="Description">A description for the OCPI client.</param>
        /// <param name="AllowCachedClients">Whether to allow to return cached CPO clients.</param>
        public EMSP2CPO_HTTPClient? GetCPOClient(CountryCode  CountryCode,
                                            Party_Id     PartyId,
                                            I18NString?  Description          = null,
                                            Boolean      AllowCachedClients   = true)
        {

            var cpoId          = CPO_Id.        From(CountryCode, PartyId);
            var remotePartyId  = RemoteParty_Id.From(cpoId);

            if (AllowCachedClients &&
                emsp2cpoClients.TryGetValue(cpoId, out var cachedEMSP2CPOClient))
            {
                return cachedEMSP2CPOClient;
            }

            if (CommonAPI.TryGetRemoteParty(remotePartyId, out var remoteParty) &&
                remoteParty?.RemoteAccessInfos?.Any() == true)
            {

                var emspClient = new EMSP2CPO_HTTPClient(
                                     this,
                                     remoteParty,
                                     null,
                                     Description ?? CommonAPI.BaseAPI.ClientConfigurations.Description?.Invoke(remotePartyId),
                                     null,
                                     CommonAPI.BaseAPI.ClientConfigurations.DisableLogging?.Invoke(remotePartyId),
                                     CommonAPI.BaseAPI.ClientConfigurations.LoggingPath?.   Invoke(remotePartyId),
                                     CommonAPI.BaseAPI.ClientConfigurations.LoggingContext?.Invoke(remotePartyId),
                                     CommonAPI.BaseAPI.ClientConfigurations.LogfileCreator,
                                     CommonAPI.HTTPBaseAPI.HTTPServer.DNSClient
                                 );

                emsp2cpoClients.TryAdd(cpoId, emspClient);

                return emspClient;

            }

            return null;

        }

        #endregion

        #region GetCPOClient(RemoteParty,          Description = null, AllowCachedClients = true)

        /// <summary>
        /// As a EMSP create a client to access e.g. a remote EMSP.
        /// </summary>
        /// <param name="RemoteParty">A remote party.</param>
        /// <param name="Description">A description for the OCPI client.</param>
        /// <param name="AllowCachedClients">Whether to allow to return cached EMSP clients.</param>
        public EMSP2CPO_HTTPClient? GetCPOClient(RemoteParty  RemoteParty,
                                            I18NString?  Description          = null,
                                            Boolean      AllowCachedClients   = true)
        {

            var cpoId = CPO_Id.From(RemoteParty.Id);

            if (AllowCachedClients &&
                emsp2cpoClients.TryGetValue(cpoId, out var cachedEMSP2CPOClient))
            {
                return cachedEMSP2CPOClient;
            }

            if (RemoteParty?.RemoteAccessInfos?.Any() == true)
            {

                var emspClient = new EMSP2CPO_HTTPClient(
                                     this,
                                     RemoteParty,
                                     null,
                                     Description ?? CommonAPI.BaseAPI.ClientConfigurations.Description?.Invoke(RemoteParty.Id),
                                     null,
                                     CommonAPI.BaseAPI.ClientConfigurations.DisableLogging?.Invoke(RemoteParty.Id),
                                     CommonAPI.BaseAPI.ClientConfigurations.LoggingPath?.   Invoke(RemoteParty.Id),
                                     CommonAPI.BaseAPI.ClientConfigurations.LoggingContext?.Invoke(RemoteParty.Id),
                                     CommonAPI.BaseAPI.ClientConfigurations.LogfileCreator,
                                     CommonAPI.HTTPBaseAPI.HTTPServer.DNSClient
                                 );

                emsp2cpoClients.TryAdd(cpoId, emspClient);

                return emspClient;

            }

            return null;

        }

        #endregion

        #region GetCPOClient(RemotePartyId,        Description = null, AllowCachedClients = true)

        /// <summary>
        /// As a EMSP create a client to access e.g. a remote EMSP.
        /// </summary>
        /// <param name="RemotePartyId">A remote party identification.</param>
        /// <param name="Description">A description for the OCPI client.</param>
        /// <param name="AllowCachedClients">Whether to allow to return cached EMSP clients.</param>
        public EMSP2CPO_HTTPClient? GetCPOClient(RemoteParty_Id  RemotePartyId,
                                            I18NString?     Description          = null,
                                            Boolean         AllowCachedClients   = true)
        {

            var cpoId = CPO_Id.From(RemotePartyId);

            if (AllowCachedClients &&
                emsp2cpoClients.TryGetValue(cpoId, out var cachedEMSP2CPOClient))
            {
                return cachedEMSP2CPOClient;
            }

            if (CommonAPI.TryGetRemoteParty(RemotePartyId, out var remoteParty) &&
                remoteParty?.RemoteAccessInfos?.Any() == true)
            {

                var emspClient = new EMSP2CPO_HTTPClient(
                                     this,
                                     remoteParty,
                                     null,
                                     Description ?? CommonAPI.BaseAPI.ClientConfigurations.Description?.Invoke(RemotePartyId),
                                     null,
                                     CommonAPI.BaseAPI.ClientConfigurations.DisableLogging?.Invoke(RemotePartyId),
                                     CommonAPI.BaseAPI.ClientConfigurations.LoggingPath?.   Invoke(RemotePartyId),
                                     CommonAPI.BaseAPI.ClientConfigurations.LoggingContext?.Invoke(RemotePartyId),
                                     CommonAPI.BaseAPI.ClientConfigurations.LogfileCreator,
                                     CommonAPI.HTTPBaseAPI.HTTPServer.DNSClient
                                 );

                emsp2cpoClients.TryAdd(cpoId, emspClient);

                return emspClient;

            }

            return null;

        }

        #endregion

        #endregion


        #region (private) RegisterURLTemplates()

        private void RegisterURLTemplates()
        {

            // Receiver Interface for eMSPs and NSPs

            #region ~/locations/{country_code}/{party_id}                                [NonStandard]

            #region OPTIONS  ~/locations/{country_code}/{party_id}      [NonStandard]

            CommonAPI.AddOCPIMethod(

                HTTPMethod.OPTIONS,
                URLPathPrefix + "locations/{country_code}/{party_id}",
                request =>

                    Task.FromResult(
                        new OCPIResponse.Builder(request) {
                               HTTPResponseBuilder = new HTTPResponse.Builder(request.HTTPRequest) {
                                   HTTPStatusCode              = HTTPStatusCode.OK,
                                   Allow                       = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.DELETE ],
                                   AccessControlAllowMethods   = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.DELETE ],
                                   AccessControlAllowHeaders   = [ "Authorization" ],
                                   AccessControlExposeHeaders  = [ HTTPHeaders.X_Request_ID, HTTPHeaders.X_Correlation_ID, "Link", "X-Total-Count", "X-Filtered-Count" ]
                               }
                        })

            );

            #endregion

            #region GET      ~/locations/{country_code}/{party_id}      [NonStandard]

            CommonAPI.AddOCPIMethod(

                HTTPMethod.GET,
                URLPathPrefix + "locations/{country_code}/{party_id}",
                HTTPEvents.GetLocationsHTTPRequest,
                HTTPEvents.GetLocationsHTTPResponse,
                request => {

                    #region Check access token

                    if (request.LocalAccessInfo.IsNot(Role.CPO) ||
                        request.LocalAccessInfo?.Status != AccessStatus.ALLOWED)
                    {

                        return Task.FromResult(
                            new OCPIResponse.Builder(request) {
                                StatusCode           = StatusCode.ClientErrors.GenericClientError,
                                StatusMessage        = "Invalid or blocked access token!",
                                HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                    HTTPStatusCode             = HTTPStatusCode.Forbidden,
                                    AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.DELETE ],
                                    AccessControlAllowHeaders  = [ "Authorization" ]
                                }
                            });

                    }

                    #endregion

                    #region Check party identification

                    if (!request.ParsePartyId(CommonAPI,
                                              out var partyId,
                                              out var ocpiResponseBuilder))
                    {
                        return Task.FromResult(ocpiResponseBuilder);
                    }

                    #endregion


                    var filters            = request.GetDateAndPaginationFilters();

                    var allLocations       = CommonAPI.GetLocations(partyId.Value).ToArray();

                    var filteredLocations  = allLocations.Where(location => !filters.From.HasValue || location.LastUpdated >  filters.From.Value).
                                                          Where(location => !filters.To.  HasValue || location.LastUpdated <= filters.To.  Value).
                                                          ToArray();


                    return Task.FromResult(
                        new OCPIResponse.Builder(request) {
                                StatusCode           = StatusCode.Success,
                                StatusMessage        = "Hello world!",
                                Data                 = new JArray(
                                                           filteredLocations.
                                                               SkipTakeFilter(filters.Offset,
                                                                               filters.Limit).
                                                               Select(location => location.ToJSON(
                                                                                      request.RemoteParty?.Id,
                                                                                      CustomLocationSerializer,
                                                                                      CustomPublishTokenSerializer,
                                                                                      CustomAdditionalGeoLocationSerializer,
                                                                                      CustomEVSESerializer,
                                                                                      CustomStatusScheduleSerializer,
                                                                                      CustomConnectorSerializer,
                                                                                      CustomLocationEnergyMeterSerializer,
                                                                                      CustomEVSEEnergyMeterSerializer,
                                                                                      CustomTransparencySoftwareStatusSerializer,
                                                                                      CustomTransparencySoftwareSerializer,
                                                                                      CustomParkingSerializer,
                                                                                      CustomDisplayTextSerializer,
                                                                                      CustomBusinessDetailsSerializer,
                                                                                      CustomHoursSerializer,
                                                                                      CustomEVSEParkingSerializer,
                                                                                      CustomImageSerializer,
                                                                                      CustomEnergyMixSerializer,
                                                                                      CustomEnergySourceSerializer,
                                                                                      CustomEnvironmentalImpactSerializer
                                                                                  ))
                                                       ),
                                HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                    HTTPStatusCode             = HTTPStatusCode.OK,
                                    AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.DELETE ],
                                    AccessControlAllowHeaders  = [ "Authorization" ]
                                    //LastModified               = ?
                                }.
                                Set("X-Total-Count", allLocations.Length)
                                // X-Limit               The maximum number of objects that the server WILL return.
                                // Link                  Link to the 'next' page should be provided when this is NOT the last page.
                        });

                });

            #endregion

            #region DELETE   ~/locations/{country_code}/{party_id}      [NonStandard]

            CommonAPI.AddOCPIMethod(

                HTTPMethod.DELETE,
                URLPathPrefix + "locations/{country_code}/{party_id}",
                HTTPEvents.DeleteLocationsHTTPRequest,
                HTTPEvents.DeleteLocationsHTTPResponse,
                async request => {

                    #region Check access token

                    if (request.LocalAccessInfo.IsNot(Role.CPO) ||
                        request.LocalAccessInfo?.Status != AccessStatus.ALLOWED)
                    {

                        return new OCPIResponse.Builder(request) {
                                    StatusCode           = StatusCode.ClientErrors.GenericClientError,
                                    StatusMessage        = "Invalid or blocked access token!",
                                    HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                        HTTPStatusCode             = HTTPStatusCode.Forbidden,
                                        AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.DELETE ],
                                        AccessControlAllowHeaders  = [ "Authorization" ]
                                    }
                                };

                    }

                    #endregion

                    #region Check party identification

                    if (!request.ParsePartyId(CommonAPI,
                                              out var partyId,
                                              out var ocpiResponseBuilder))
                    {
                        return ocpiResponseBuilder;
                    }

                    #endregion


                    var result = await CommonAPI.RemoveAllLocations(partyId.Value);


                    return new OCPIResponse.Builder(request) {
                               StatusCode           = StatusCode.Success,
                               StatusMessage        = "Hello world!",
                               HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                   HTTPStatusCode             = HTTPStatusCode.OK,
                                   AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.DELETE ],
                                   AccessControlAllowHeaders  = [ "Authorization" ]
                               }
                           };

                });

            #endregion

            #endregion

            #region ~/locations/{country_code}/{party_id}/{locationId}

            #region OPTIONS  ~/locations/{country_code}/{party_id}/{locationId}      [NonStandard]

            CommonAPI.AddOCPIMethod(

                HTTPMethod.OPTIONS,
                URLPathPrefix + "locations/{country_code}/{party_id}/{locationId}",
                request =>

                    Task.FromResult(
                        new OCPIResponse.Builder(request) {
                            HTTPResponseBuilder = new HTTPResponse.Builder(request.HTTPRequest) {
                                HTTPStatusCode             = HTTPStatusCode.OK,
                                Allow                      = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.PUT, HTTPMethod.PATCH, HTTPMethod.DELETE ],
                                AcceptPatch                = [ HTTPContentType.Application.JSONMergePatch_UTF8 ],
                                AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.PUT, HTTPMethod.PATCH, HTTPMethod.DELETE ],
                                AccessControlAllowHeaders  = [ "Authorization" ]
                            }
                        })

            );

            #endregion

            #region GET      ~/locations/{country_code}/{party_id}/{locationId}

            CommonAPI.AddOCPIMethod(

                HTTPMethod.GET,
                URLPathPrefix + "locations/{country_code}/{party_id}/{locationId}",
                HTTPEvents.GetLocationHTTPRequest,
                HTTPEvents.GetLocationHTTPResponse,
                request => {

                    #region Check access token

                    if (request.LocalAccessInfo.IsNot(Role.CPO) ||
                        request.LocalAccessInfo?.Status != AccessStatus.ALLOWED)
                    {

                        return Task.FromResult(
                            new OCPIResponse.Builder(request) {
                                StatusCode           = StatusCode.ClientErrors.GenericClientError,
                                StatusMessage        = "Invalid or blocked access token!",
                                HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                    HTTPStatusCode             = HTTPStatusCode.Forbidden,
                                    AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET ],
                                    AccessControlAllowHeaders  = [ "Authorization" ]
                                }
                            });

                    }

                    #endregion

                    #region Check location

                    if (!request.ParseMandatoryLocation(CommonAPI,
                                                        out var countryCode,
                                                        out var partyId,
                                                        out var locationId,
                                                        out var location,
                                                        out var ocpiResponseBuilder))
                    {
                        return Task.FromResult(ocpiResponseBuilder);
                    }

                    #endregion


                    return Task.FromResult(
                        new OCPIResponse.Builder(request) {
                                StatusCode           = StatusCode.Success,
                                StatusMessage        = "Hello world!",
                                Data                 = location.ToJSON(
                                                           request.RemoteParty?.Id,
                                                           CustomLocationSerializer,
                                                           CustomPublishTokenSerializer,
                                                           CustomAdditionalGeoLocationSerializer,
                                                           CustomEVSESerializer,
                                                           CustomStatusScheduleSerializer,
                                                           CustomConnectorSerializer,
                                                           CustomLocationEnergyMeterSerializer,
                                                           CustomEVSEEnergyMeterSerializer,
                                                           CustomTransparencySoftwareStatusSerializer,
                                                           CustomTransparencySoftwareSerializer,
                                                           CustomParkingSerializer,
                                                           CustomDisplayTextSerializer,
                                                           CustomBusinessDetailsSerializer,
                                                           CustomHoursSerializer,
                                                           CustomEVSEParkingSerializer,
                                                           CustomImageSerializer,
                                                           CustomEnergyMixSerializer,
                                                           CustomEnergySourceSerializer,
                                                           CustomEnvironmentalImpactSerializer
                                                       ),
                                HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                    HTTPStatusCode             = HTTPStatusCode.OK,
                                    AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.PUT, HTTPMethod.PATCH, HTTPMethod.DELETE ],
                                    AccessControlAllowHeaders  = [ "Authorization" ],
                                    LastModified               = location.LastUpdated,
                                    ETag                       = location.ETag
                                }
                        });

                });

            #endregion

            #region PUT      ~/locations/{country_code}/{party_id}/{locationId}

            CommonAPI.AddOCPIMethod(

                HTTPMethod.PUT,
                URLPathPrefix + "locations/{country_code}/{party_id}/{locationId}",
                HTTPEvents.PutLocationHTTPRequest,
                HTTPEvents.PutLocationHTTPResponse,
                async request => {

                    #region Check access token

                    if (request.LocalAccessInfo.IsNot(Role.CPO) ||
                        request.LocalAccessInfo?.Status != AccessStatus.ALLOWED)
                    {

                        return new OCPIResponse.Builder(request) {
                                    StatusCode           = StatusCode.ClientErrors.GenericClientError,
                                    StatusMessage        = "Invalid or blocked access token!",
                                    HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                        HTTPStatusCode             = HTTPStatusCode.Forbidden,
                                        AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.PUT, HTTPMethod.PATCH, HTTPMethod.DELETE ],
                                        AccessControlAllowHeaders  = [ "Authorization" ]
                                    }
                                };

                    }

                    #endregion

                    #region Check existing location

                    if (!request.ParseOptionalLocation(CommonAPI,
                                                       out var countryCode,
                                                       out var partyId,
                                                       out var locationId,
                                                       out var existingLocation,
                                                       out var ocpiResponseBuilder))
                    {
                        return ocpiResponseBuilder;
                    }

                    #endregion

                    #region Parse new or updated location JSON

                    if (!request.TryParseJObjectRequestBody(out var locationJSON, out ocpiResponseBuilder))
                        return ocpiResponseBuilder;

                    if (!Location.TryParse(locationJSON,
                                           out var newOrUpdatedLocation,
                                           out var errorResponse,
                                           countryCode,
                                           partyId,
                                           locationId))
                    {

                        return new OCPIResponse.Builder(request) {
                                    StatusCode           = StatusCode.ClientErrors.InvalidOrMissingParameters,
                                    StatusMessage        = "Could not parse the given location JSON: " + errorResponse,
                                    HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                        HTTPStatusCode             = HTTPStatusCode.BadRequest,
                                        AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.PUT, HTTPMethod.PATCH, HTTPMethod.DELETE ],
                                        AccessControlAllowHeaders  = [ "Authorization" ]
                                    }
                                };

                    }

                    #endregion


                    #region Send OnPutLocationRequest event

                    var startTime  = Timestamp.Now;
                    var stopwatch  = Stopwatch.StartNew();

                    Counters.PutLocation.IncRequests_OK();

                    await LogEvent(
                              OnPutLocationRequest,
                              loggingDelegate => loggingDelegate.Invoke(
                                  startTime,
                                  this,
                                  request.HTTPRequest.EventTrackingId,
                                  request.CPOId?.CountryCode,
                                  request.CPOId?.PartyId,
                                  request.To?.   CountryCode,
                                  request.To?.   PartyId,

                                  newOrUpdatedLocation,

                                  request.HTTPRequest.CancellationToken
                              )
                          );

                    #endregion


                    var addOrUpdateResult = await CommonAPI.AddOrUpdateLocation(
                                                        newOrUpdatedLocation,
                                                        AllowDowngrades ?? request.QueryString.GetBoolean("forceDowngrade")
                                                    );


                    #region Send OnPutLocationResponse event

                    var endTime = Timestamp.Now;
                    stopwatch.Stop();

                    await LogEvent(
                              OnPutLocationResponse,
                              loggingDelegate => loggingDelegate.Invoke(
                                  endTime,
                                  this,
                                  request.HTTPRequest.EventTrackingId,
                                  request.CPOId?.CountryCode,
                                  request.CPOId?.PartyId,
                                  request.To?.   CountryCode,
                                  request.To?.   PartyId,

                                  newOrUpdatedLocation,

                                  stopwatch.Elapsed,
                                  request.HTTPRequest.CancellationToken
                              )
                          );

                    #endregion


                    if (addOrUpdateResult.IsSuccessAndDataNotNull(out var data))
                    {

                        return new OCPIResponse.Builder(request) {
                                    StatusCode           = StatusCode.Success,
                                    StatusMessage        = "Hello world!",
                                    Data                 = data.ToJSON(
                                                               request.RemoteParty?.Id,
                                                               CustomLocationSerializer,
                                                               CustomPublishTokenSerializer,
                                                               CustomAdditionalGeoLocationSerializer,
                                                               CustomEVSESerializer,
                                                               CustomStatusScheduleSerializer,
                                                               CustomConnectorSerializer,
                                                               CustomLocationEnergyMeterSerializer,
                                                               CustomEVSEEnergyMeterSerializer,
                                                               CustomTransparencySoftwareStatusSerializer,
                                                               CustomTransparencySoftwareSerializer,
                                                               CustomParkingSerializer,
                                                               CustomDisplayTextSerializer,
                                                               CustomBusinessDetailsSerializer,
                                                               CustomHoursSerializer,
                                                               CustomEVSEParkingSerializer,
                                                               CustomImageSerializer,
                                                               CustomEnergyMixSerializer,
                                                               CustomEnergySourceSerializer,
                                                               CustomEnvironmentalImpactSerializer
                                                           ),
                                    HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                        HTTPStatusCode             = addOrUpdateResult.WasCreated == true
                                                                        ? HTTPStatusCode.Created
                                                                        : HTTPStatusCode.OK,
                                        AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.PUT, HTTPMethod.PATCH, HTTPMethod.DELETE ],
                                        AccessControlAllowHeaders  = [ "Authorization" ],
                                        LastModified               = data.LastUpdated,
                                        ETag                       = data.ETag
                                    }
                                };

                    }

                    return new OCPIResponse.Builder(request) {
                                StatusCode           = StatusCode.ClientErrors.GenericClientError,
                                StatusMessage        = addOrUpdateResult.ErrorResponse,
                                Data                 = newOrUpdatedLocation.ToJSON(
                                                           request.RemoteParty?.Id,
                                                           CustomLocationSerializer,
                                                           CustomPublishTokenSerializer,
                                                           CustomAdditionalGeoLocationSerializer,
                                                           CustomEVSESerializer,
                                                           CustomStatusScheduleSerializer,
                                                           CustomConnectorSerializer,
                                                           CustomLocationEnergyMeterSerializer,
                                                           CustomEVSEEnergyMeterSerializer,
                                                           CustomTransparencySoftwareStatusSerializer,
                                                           CustomTransparencySoftwareSerializer,
                                                           CustomParkingSerializer,
                                                           CustomDisplayTextSerializer,
                                                           CustomBusinessDetailsSerializer,
                                                           CustomHoursSerializer,
                                                           CustomEVSEParkingSerializer,
                                                           CustomImageSerializer,
                                                           CustomEnergyMixSerializer,
                                                           CustomEnergySourceSerializer,
                                                           CustomEnvironmentalImpactSerializer
                                                       ),
                                HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                    HTTPStatusCode             = HTTPStatusCode.BadRequest,
                                    AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.PUT, HTTPMethod.PATCH, HTTPMethod.DELETE ],
                                    AccessControlAllowHeaders  = [ "Authorization" ]
                                }
                            };

                });

            #endregion

            #region PATCH    ~/locations/{country_code}/{party_id}/{locationId}

            CommonAPI.AddOCPIMethod(

                HTTPMethod.PATCH,
                URLPathPrefix + "locations/{country_code}/{party_id}/{locationId}",
                HTTPEvents.PatchLocationHTTPRequest,
                HTTPEvents.PatchLocationHTTPResponse,
                async request => {

                    #region Check access token

                    if (request.LocalAccessInfo.IsNot(Role.CPO) ||
                        request.LocalAccessInfo?.Status != AccessStatus.ALLOWED)
                    {

                        return new OCPIResponse.Builder(request) {
                                   StatusCode           = StatusCode.ClientErrors.GenericClientError,
                                   StatusMessage        = "Invalid or blocked access token!",
                                   HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                       HTTPStatusCode             = HTTPStatusCode.Forbidden,
                                       AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.PUT, HTTPMethod.PATCH, HTTPMethod.DELETE ],
                                       AccessControlAllowHeaders  = [ "Authorization" ]
                                   }
                               };

                    }

                    #endregion

                    #region Check location

                    if (!request.ParseMandatoryLocation(CommonAPI,
                                                        out var countryCode,
                                                        out var partyId,
                                                        out var locationId,
                                                        out var existingLocation,
                                                        out var ocpiResponseBuilder))
                    {
                        return ocpiResponseBuilder;
                    }

                    #endregion

                    #region Parse location JSON patch

                    if (!request.TryParseJObjectRequestBody(out var locationPatch, out ocpiResponseBuilder))
                        return ocpiResponseBuilder;

                    #endregion


                    #region Send OnPatchLocationRequest event

                    var startTime  = Timestamp.Now;
                    var stopwatch  = Stopwatch.StartNew();

                    Counters.PatchLocation.IncRequests_OK();

                    await LogEvent(
                              OnPatchLocationRequest,
                              loggingDelegate => loggingDelegate.Invoke(
                                  startTime,
                                  this,
                                  request.HTTPRequest.EventTrackingId,
                                  request.CPOId?.CountryCode,
                                  request.CPOId?.PartyId,
                                  request.To?.   CountryCode,
                                  request.To?.   PartyId,

                                  locationId.Value,
                                  locationPatch,

                                  request.HTTPRequest.CancellationToken
                              )
                          );

                    #endregion

                    // Validation-Checks for PATCHes
                    // (E-Tag, Timestamp, ...)

                    var patchedLocation = await CommonAPI.TryPatchLocation(
                                                    Party_Idv3.From(
                                                        countryCode.Value,
                                                        partyId.    Value
                                                    ),
                                                    locationId.Value,
                                                    locationPatch
                                                );


                    #region Send OnPatchLocationResponse event

                    var endTime = Timestamp.Now;
                    stopwatch.Stop();

                    await LogEvent(
                              OnPatchLocationResponse,
                              loggingDelegate => loggingDelegate.Invoke(
                                  endTime,
                                  this,
                                  request.HTTPRequest.EventTrackingId,
                                  request.CPOId?.CountryCode,
                                  request.CPOId?.PartyId,
                                  request.To?.   CountryCode,
                                  request.To?.   PartyId,

                                  locationId.Value,
                                  locationPatch,

                                  stopwatch.Elapsed,
                                  request.HTTPRequest.CancellationToken
                              )
                          );

                    #endregion


                    //ToDo: Handle update errors!
                    if (patchedLocation.IsSuccessAndDataNotNull(out var data))
                        return new OCPIResponse.Builder(request) {
                                        StatusCode           = StatusCode.Success,
                                        StatusMessage        = "Hello world!",
                                        Data                 = data.ToJSON(
                                                                   request.RemoteParty?.Id,
                                                                   CustomLocationSerializer,
                                                                   CustomPublishTokenSerializer,
                                                                   CustomAdditionalGeoLocationSerializer,
                                                                   CustomEVSESerializer,
                                                                   CustomStatusScheduleSerializer,
                                                                   CustomConnectorSerializer,
                                                                   CustomLocationEnergyMeterSerializer,
                                                                   CustomEVSEEnergyMeterSerializer,
                                                                   CustomTransparencySoftwareStatusSerializer,
                                                                   CustomTransparencySoftwareSerializer,
                                                                   CustomParkingSerializer,
                                                                   CustomDisplayTextSerializer,
                                                                   CustomBusinessDetailsSerializer,
                                                                   CustomHoursSerializer,
                                                                   CustomEVSEParkingSerializer,
                                                                   CustomImageSerializer,
                                                                   CustomEnergyMixSerializer,
                                                                   CustomEnergySourceSerializer,
                                                                   CustomEnvironmentalImpactSerializer
                                                               ),
                                        HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                            HTTPStatusCode             = HTTPStatusCode.OK,
                                            AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.PUT, HTTPMethod.PATCH, HTTPMethod.DELETE ],
                                            AccessControlAllowHeaders  = [ "Authorization" ],
                                            LastModified               = data.LastUpdated,
                                            ETag                       = data.ETag
                                        }
                                    };

                    return new OCPIResponse.Builder(request) {
                                   StatusCode           = StatusCode.ClientErrors.GenericClientError,
                                   StatusMessage        = patchedLocation.ErrorResponse,
                                   HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                       HTTPStatusCode             = HTTPStatusCode.OK,
                                       AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.PUT, HTTPMethod.PATCH, HTTPMethod.DELETE ],
                                       AccessControlAllowHeaders  = [ "Authorization" ]
                                   }
                               };

                });

            #endregion

            #region DELETE   ~/locations/{country_code}/{party_id}/{locationId}      [NonStandard]

            CommonAPI.AddOCPIMethod(

                HTTPMethod.DELETE,
                URLPathPrefix + "locations/{country_code}/{party_id}/{locationId}",
                HTTPEvents.DeleteLocationHTTPRequest,
                HTTPEvents.DeleteLocationHTTPResponse,
                async request => {

                    #region Check access token

                    if (request.LocalAccessInfo.IsNot(Role.CPO) ||
                        request.LocalAccessInfo?.Status != AccessStatus.ALLOWED)
                    {

                        return new OCPIResponse.Builder(request) {
                                   StatusCode           = StatusCode.ClientErrors.GenericClientError,
                                   StatusMessage        = "Invalid or blocked access token!",
                                   HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                       HTTPStatusCode             = HTTPStatusCode.Forbidden,
                                       AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.PUT, HTTPMethod.PATCH, HTTPMethod.DELETE ],
                                       AccessControlAllowHeaders  = [ "Authorization" ]
                                   }
                               };

                    }

                    #endregion

                    #region Check existing location

                    if (!request.ParseMandatoryLocation(CommonAPI,
                                                        out var countryCode,
                                                        out var partyId,
                                                        out var locationId,
                                                        out var location,
                                                        out var ocpiResponseBuilder))
                    {
                        return ocpiResponseBuilder;
                    }

                    #endregion


                    //ToDo: await...
                    await CommonAPI.RemoveLocation(location);


                    return new OCPIResponse.Builder(request) {
                                   StatusCode           = StatusCode.Success,
                                   StatusMessage        = "Hello world!",
                                   Data                 = location.ToJSON(
                                                              request.RemoteParty?.Id,
                                                              CustomLocationSerializer,
                                                              CustomPublishTokenSerializer,
                                                              CustomAdditionalGeoLocationSerializer,
                                                              CustomEVSESerializer,
                                                              CustomStatusScheduleSerializer,
                                                              CustomConnectorSerializer,
                                                              CustomLocationEnergyMeterSerializer,
                                                              CustomEVSEEnergyMeterSerializer,
                                                              CustomTransparencySoftwareStatusSerializer,
                                                              CustomTransparencySoftwareSerializer,
                                                              CustomParkingSerializer,
                                                              CustomDisplayTextSerializer,
                                                              CustomBusinessDetailsSerializer,
                                                              CustomHoursSerializer,
                                                              CustomEVSEParkingSerializer,
                                                              CustomImageSerializer,
                                                              CustomEnergyMixSerializer,
                                                              CustomEnergySourceSerializer,
                                                              CustomEnvironmentalImpactSerializer
                                                          ),
                                   HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                       HTTPStatusCode             = HTTPStatusCode.OK,
                                       AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.PUT, HTTPMethod.PATCH, HTTPMethod.DELETE ],
                                       AccessControlAllowHeaders  = [ "Authorization" ],
                                       LastModified               = location.LastUpdated,
                                       ETag                       = location.ETag
                                   }
                               };

                });

            #endregion

            #endregion

            #region ~/locations/{country_code}/{party_id}/{locationId}/{evseUId}

            #region OPTIONS  ~/locations/{country_code}/{party_id}/{locationId}/{evseUId}      [NonStandard]

            CommonAPI.AddOCPIMethod(

                HTTPMethod.OPTIONS,
                URLPathPrefix + "locations/{country_code}/{party_id}/{locationId}/{evseUId}",
                request =>

                    Task.FromResult(
                        new OCPIResponse.Builder(request) {
                               HTTPResponseBuilder = new HTTPResponse.Builder(request.HTTPRequest) {
                                   HTTPStatusCode             = HTTPStatusCode.OK,
                                   Allow                      = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.PUT, HTTPMethod.PATCH, HTTPMethod.DELETE ],
                                   AcceptPatch                = [ HTTPContentType.Application.JSONMergePatch_UTF8 ],
                                   AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.PUT, HTTPMethod.PATCH, HTTPMethod.DELETE ],
                                   AccessControlAllowHeaders  = [ "Authorization" ]
                               }
                        })

            );

            #endregion

            #region GET      ~/locations/{country_code}/{party_id}/{locationId}/{evseUId}

            CommonAPI.AddOCPIMethod(

                HTTPMethod.GET,
                URLPathPrefix + "locations/{country_code}/{party_id}/{locationId}/{evseUId}",
                HTTPEvents.GetEVSEHTTPRequest,
                HTTPEvents.GetEVSEHTTPResponse,
                request => {

                    #region Check access token

                    if (request.LocalAccessInfo.IsNot(Role.CPO) ||
                        request.LocalAccessInfo?.Status != AccessStatus.ALLOWED)
                    {

                        return Task.FromResult(
                            new OCPIResponse.Builder(request) {
                                StatusCode           = StatusCode.ClientErrors.GenericClientError,
                                StatusMessage        = "Invalid or blocked access token!",
                                HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                    HTTPStatusCode             = HTTPStatusCode.Forbidden,
                                    AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.PUT, HTTPMethod.PATCH, HTTPMethod.DELETE ],
                                    AccessControlAllowHeaders  = [ "Authorization" ]
                                }
                            });

                    }

                    #endregion

                    #region Check EVSE

                    if (!request.ParseMandatoryLocationEVSE(CommonAPI,
                                                            out var countryCode,
                                                            out var partyId,
                                                            out var locationId,
                                                            out var location,
                                                            out var evseUId,
                                                            out var evse,
                                                            out var ocpiResponseBuilder))
                    {
                        return Task.FromResult(ocpiResponseBuilder);
                    }

                    #endregion


                    return Task.FromResult(
                        new OCPIResponse.Builder(request) {
                                StatusCode           = StatusCode.Success,
                                StatusMessage        = "Hello world!",
                                Data                 = evse.ToJSON(
                                                           true,
                                                           true,
                                                           true,
                                                           request.RemoteParty?.Id,
                                                           CustomEVSESerializer,
                                                           CustomStatusScheduleSerializer,
                                                           CustomConnectorSerializer,
                                                           CustomEVSEEnergyMeterSerializer,
                                                           CustomTransparencySoftwareStatusSerializer,
                                                           CustomTransparencySoftwareSerializer,
                                                           CustomDisplayTextSerializer,
                                                           CustomEVSEParkingSerializer,
                                                           CustomImageSerializer
                                                       ),
                                HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                    HTTPStatusCode             = HTTPStatusCode.OK,
                                    AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.PUT, HTTPMethod.PATCH, HTTPMethod.DELETE ],
                                    AccessControlAllowHeaders  = [ "Authorization" ],
                                    LastModified               = evse.LastUpdated,
                                    ETag                       = evse.ETag
                                }
                        });

                });

            #endregion

            #region PUT      ~/locations/{country_code}/{party_id}/{locationId}/{evseUId}

            CommonAPI.AddOCPIMethod(

                HTTPMethod.PUT,
                URLPathPrefix + "locations/{country_code}/{party_id}/{locationId}/{evseUId}",
                HTTPEvents.PutEVSEHTTPRequest,
                HTTPEvents.PutEVSEHTTPResponse,
                async request => {

                    #region Check access token

                    if (request.LocalAccessInfo.IsNot(Role.CPO) ||
                        request.LocalAccessInfo?.Status != AccessStatus.ALLOWED)
                    {

                        return new OCPIResponse.Builder(request) {
                                    StatusCode           = StatusCode.ClientErrors.GenericClientError,
                                    StatusMessage        = "Invalid or blocked access token!",
                                    HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                        HTTPStatusCode             = HTTPStatusCode.Forbidden,
                                        AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.PUT, HTTPMethod.PATCH, HTTPMethod.DELETE ],
                                        AccessControlAllowHeaders  = [ "Authorization" ]
                                    }
                                };

                    }

                    #endregion

                    #region Check existing EVSE

                    if (!request.ParseOptionalLocationEVSE(CommonAPI,
                                                           out var countryCode,
                                                           out var partyId,
                                                           out var locationId,
                                                           out var existingLocation,
                                                           out var evseUId,
                                                           out var existingEVSE,
                                                           out var ocpiResponseBuilder))
                    {
                        return ocpiResponseBuilder;
                    }

                    #endregion

                    #region Parse new or updated EVSE JSON

                    if (!request.TryParseJObjectRequestBody(out var evseJSON, out ocpiResponseBuilder))
                        return ocpiResponseBuilder;

                    if (!EVSE.TryParse(evseJSON,
                                       out var newOrUpdatedEVSE,
                                       out var errorResponse,
                                       evseUId))
                    {

                        return new OCPIResponse.Builder(request) {
                                    StatusCode           = StatusCode.ClientErrors.InvalidOrMissingParameters,
                                    StatusMessage        = "Could not parse the given EVSE JSON: " + errorResponse,
                                    HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                        HTTPStatusCode             = HTTPStatusCode.BadRequest,
                                        AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.PUT, HTTPMethod.PATCH, HTTPMethod.DELETE ],
                                        AccessControlAllowHeaders  = [ "Authorization" ]
                                    }
                                };

                    }

                    #endregion


                    #region Send OnPutEVSERequest event

                    var startTime  = Timestamp.Now;
                    var stopwatch  = Stopwatch.StartNew();

                    Counters.PutEVSE.IncRequests_OK();

                    await LogEvent(
                              OnPutEVSERequest,
                              loggingDelegate => loggingDelegate.Invoke(
                                  startTime,
                                  this,
                                  request.HTTPRequest.EventTrackingId,
                                  request.CPOId?.CountryCode,
                                  request.CPOId?.PartyId,
                                  request.To?.   CountryCode,
                                  request.To?.   PartyId,

                                  newOrUpdatedEVSE,

                                  request.HTTPRequest.CancellationToken
                              )
                          );

                    #endregion


                    var addOrUpdateResult = await CommonAPI.AddOrUpdateEVSE(

                                                      Location:            existingLocation,
                                                      EVSE:                newOrUpdatedEVSE,
                                                      AllowDowngrades:     AllowDowngrades ?? request.QueryString.GetBoolean("forceDowngrade"),

                                                      SkipNotifications:   false,
                                                      EventTrackingId:     request.HTTPRequest.EventTrackingId,
                                                      CurrentUserId:       null,
                                                      CancellationToken:   request.HTTPRequest.CancellationToken

                                                  );

                    #region Send OnPutEVSEResponse event

                    var endTime = Timestamp.Now;
                    stopwatch.Stop();

                    await LogEvent(
                              OnPutEVSEResponse,
                              loggingDelegate => loggingDelegate.Invoke(
                                  endTime,
                                  this,
                                  request.HTTPRequest.EventTrackingId,
                                  request.CPOId?.CountryCode,
                                  request.CPOId?.PartyId,
                                  request.To?.   CountryCode,
                                  request.To?.   PartyId,

                                  newOrUpdatedEVSE,

                                  stopwatch.Elapsed,
                                  request.HTTPRequest.CancellationToken
                              )
                          );

                    #endregion


                    if (addOrUpdateResult.IsSuccessAndDataNotNull(out var data))
                        return new OCPIResponse.Builder(request) {
                                    StatusCode           = StatusCode.Success,
                                    StatusMessage        = "Hello world!",
                                    Data                 = data.ToJSON(
                                                               true,
                                                               true,
                                                               true,
                                                               request.RemoteParty?.Id,
                                                               CustomEVSESerializer,
                                                               CustomStatusScheduleSerializer,
                                                               CustomConnectorSerializer,
                                                               CustomEVSEEnergyMeterSerializer,
                                                               CustomTransparencySoftwareStatusSerializer,
                                                               CustomTransparencySoftwareSerializer,
                                                               CustomDisplayTextSerializer,
                                                               CustomEVSEParkingSerializer,
                                                               CustomImageSerializer
                                                           ),
                                    HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                        HTTPStatusCode             = addOrUpdateResult.WasCreated == true
                                                                         ? HTTPStatusCode.Created
                                                                         : HTTPStatusCode.OK,
                                        AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.PUT, HTTPMethod.PATCH, HTTPMethod.DELETE ],
                                        AccessControlAllowHeaders  = [ "Authorization" ],
                                        LastModified               = data.LastUpdated,
                                        ETag                       = data.ETag
                                    }
                                };

                    return new OCPIResponse.Builder(request) {
                                StatusCode           = StatusCode.ClientErrors.GenericClientError,
                                StatusMessage        = addOrUpdateResult.ErrorResponse,
                                Data                 = newOrUpdatedEVSE.ToJSON(
                                                           true,
                                                           true,
                                                           true,
                                                           request.RemoteParty?.Id,
                                                           CustomEVSESerializer,
                                                           CustomStatusScheduleSerializer,
                                                           CustomConnectorSerializer,
                                                           CustomEVSEEnergyMeterSerializer,
                                                           CustomTransparencySoftwareStatusSerializer,
                                                           CustomTransparencySoftwareSerializer,
                                                           CustomDisplayTextSerializer,
                                                           CustomEVSEParkingSerializer,
                                                           CustomImageSerializer
                                                       ),
                                HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                    HTTPStatusCode             = HTTPStatusCode.BadRequest,
                                    AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.PUT, HTTPMethod.PATCH, HTTPMethod.DELETE ],
                                    AccessControlAllowHeaders  = [ "Authorization" ],
                                    LastModified               = newOrUpdatedEVSE.LastUpdated,
                                    ETag                       = newOrUpdatedEVSE.ETag
                                }
                            };

                });

            #endregion

            #region PATCH    ~/locations/{country_code}/{party_id}/{locationId}/{evseUId}

            CommonAPI.AddOCPIMethod(

                HTTPMethod.PATCH,
                URLPathPrefix + "locations/{country_code}/{party_id}/{locationId}/{evseUId}",
                HTTPEvents.PatchEVSEHTTPRequest,
                HTTPEvents.PatchEVSEHTTPResponse,
                async request => {

                    #region Check access token

                    if (request.LocalAccessInfo.IsNot(Role.CPO) ||
                        request.LocalAccessInfo?.Status != AccessStatus.ALLOWED)
                    {

                        return new OCPIResponse.Builder(request) {
                                    StatusCode           = StatusCode.ClientErrors.GenericClientError,
                                    StatusMessage        = "Invalid or blocked access token!",
                                    HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                        HTTPStatusCode             = HTTPStatusCode.Forbidden,
                                        AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.PUT, HTTPMethod.PATCH, HTTPMethod.DELETE ],
                                        AccessControlAllowHeaders  = [ "Authorization" ]
                                    }
                                };

                    }

                    #endregion

                    #region Check EVSE

                    if (!request.ParseMandatoryLocationEVSE(CommonAPI,
                                                            out var countryCode,
                                                            out var partyId,
                                                            out var locationId,
                                                            out var existingLocation,
                                                            out var evseUId,
                                                            out var existingEVSE,
                                                            out var ocpiResponseBuilder))
                    {
                        return ocpiResponseBuilder;
                    }

                    #endregion

                    #region Parse EVSE JSON patch

                    if (!request.TryParseJObjectRequestBody(out var evsePatch, out ocpiResponseBuilder))
                        return ocpiResponseBuilder;

                    #endregion


                    #region Send OnPatchEVSERequest event

                    var startTime  = Timestamp.Now;
                    var stopwatch  = Stopwatch.StartNew();

                    Counters.PatchEVSE.IncRequests_OK();

                    await LogEvent(
                              OnPatchEVSERequest,
                              loggingDelegate => loggingDelegate.Invoke(
                                  startTime,
                                  this,
                                  request.HTTPRequest.EventTrackingId,
                                  request.CPOId?.CountryCode,
                                  request.CPOId?.PartyId,
                                  request.To?.   CountryCode,
                                  request.To?.   PartyId,

                                  evseUId.Value,
                                  evsePatch,

                                  request.HTTPRequest.CancellationToken
                              )
                          );

                    #endregion


                    var patchedEVSE = await CommonAPI.TryPatchEVSE(
                                                existingLocation,
                                                existingEVSE,
                                                evsePatch
                                            );


                    #region Send OnPatchEVSEResponse event

                    var endTime = Timestamp.Now;
                    stopwatch.Stop();

                    await LogEvent(
                              OnPatchEVSEResponse,
                              loggingDelegate => loggingDelegate.Invoke(
                                  endTime,
                                  this,
                                  request.HTTPRequest.EventTrackingId,
                                  request.CPOId?.CountryCode,
                                  request.CPOId?.PartyId,
                                  request.To?.   CountryCode,
                                  request.To?.   PartyId,

                                  evseUId.Value,
                                  evsePatch,

                                  stopwatch.Elapsed,
                                  request.HTTPRequest.CancellationToken
                              )
                          );

                    #endregion


                    //ToDo: Handle update errors!
                    if (patchedEVSE.IsSuccessAndDataNotNull(out var data))
                        return new OCPIResponse.Builder(request) {
                                        StatusCode           = StatusCode.Success,
                                        StatusMessage        = "Hello world!",
                                        Data                 = data.ToJSON(
                                                                   true,
                                                                   true,
                                                                   true,
                                                                   request.RemoteParty?.Id,
                                                                   CustomEVSESerializer,
                                                                   CustomStatusScheduleSerializer,
                                                                   CustomConnectorSerializer,
                                                                   CustomEVSEEnergyMeterSerializer,
                                                                   CustomTransparencySoftwareStatusSerializer,
                                                                   CustomTransparencySoftwareSerializer,
                                                                   CustomDisplayTextSerializer,
                                                                   CustomEVSEParkingSerializer,
                                                                   CustomImageSerializer
                                                               ),
                                        HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                            HTTPStatusCode             = HTTPStatusCode.OK,
                                            AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.PUT, HTTPMethod.PATCH, HTTPMethod.DELETE ],
                                            AccessControlAllowHeaders  = [ "Authorization" ],
                                            LastModified               = data.LastUpdated,
                                            ETag                       = data.ETag
                                        }
                                    };

                    return new OCPIResponse.Builder(request) {
                                    StatusCode           = StatusCode.ClientErrors.GenericClientError,
                                    StatusMessage        = patchedEVSE.ErrorResponse,
                                    HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                        HTTPStatusCode             = HTTPStatusCode.OK,
                                        AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.PUT, HTTPMethod.PATCH, HTTPMethod.DELETE ],
                                        AccessControlAllowHeaders  = [ "Authorization" ]
                                    }
                                };

                });

            #endregion

            #region DELETE   ~/locations/{country_code}/{party_id}/{locationId}/{evseUId}      [NonStandard]

            CommonAPI.AddOCPIMethod(

                HTTPMethod.DELETE,
                URLPathPrefix + "locations/{country_code}/{party_id}/{locationId}/{evseUId}",
                HTTPEvents.DeleteEVSEHTTPRequest,
                HTTPEvents.DeleteEVSEHTTPResponse,
                async request => {

                    #region Check access token

                    if (request.LocalAccessInfo.IsNot(Role.CPO) ||
                        request.LocalAccessInfo?.Status != AccessStatus.ALLOWED)
                    {

                        return new OCPIResponse.Builder(request) {
                                    StatusCode           = StatusCode.ClientErrors.GenericClientError,
                                    StatusMessage        = "Invalid or blocked access token!",
                                    HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                        HTTPStatusCode             = HTTPStatusCode.Forbidden,
                                        AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.PUT, HTTPMethod.PATCH, HTTPMethod.DELETE ],
                                        AccessControlAllowHeaders  = [ "Authorization" ]
                                    }
                                };

                    }

                    #endregion

                    #region Check existing Location/EVSE(UId URI parameter)

                    if (!request.ParseMandatoryLocationEVSE(CommonAPI,
                                                            out var countryCode,
                                                            out var partyId,
                                                            out var locationId,
                                                            out var existingLocation,
                                                            out var evseUId,
                                                            out var existingEVSE,
                                                            out var ocpiResponseBuilder))
                    {
                        return ocpiResponseBuilder;
                    }

                    #endregion


                    //CommonAPI.Remove(ExistingLocation, ExistingEVSE);


                    return new OCPIResponse.Builder(request) {
                                    StatusCode           = StatusCode.Success,
                                    StatusMessage        = "Hello world!",
                                    Data                 = existingEVSE.ToJSON(
                                                               true,
                                                               true,
                                                               true,
                                                               request.RemoteParty?.Id,
                                                               CustomEVSESerializer,
                                                               CustomStatusScheduleSerializer,
                                                               CustomConnectorSerializer,
                                                               CustomEVSEEnergyMeterSerializer,
                                                               CustomTransparencySoftwareStatusSerializer,
                                                               CustomTransparencySoftwareSerializer,
                                                               CustomDisplayTextSerializer,
                                                               CustomEVSEParkingSerializer,
                                                               CustomImageSerializer
                                                           ),
                                    HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                        HTTPStatusCode             = HTTPStatusCode.OK,
                                        AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.PUT, HTTPMethod.PATCH, HTTPMethod.DELETE ],
                                        AccessControlAllowHeaders  = [ "Authorization" ],
                                        LastModified               = existingEVSE.LastUpdated,
                                        ETag                       = existingEVSE.ETag
                                    }
                                };

                });

            #endregion

            #endregion

            #region ~/locations/{country_code}/{party_id}/{locationId}/{evseUId}/{connectorId}

            #region OPTIONS  ~/locations/{country_code}/{party_id}/{locationId}/{evseUId}/{connectorId}      [NonStandard]

            CommonAPI.AddOCPIMethod(

                HTTPMethod.OPTIONS,
                URLPathPrefix + "locations/{country_code}/{party_id}/{locationId}/{evseUId}/{connectorId}",
                request =>

                    Task.FromResult(
                        new OCPIResponse.Builder(request) {
                               StatusCode           = StatusCode.Success,
                               StatusMessage        = "Hello world!",
                               HTTPResponseBuilder = new HTTPResponse.Builder(request.HTTPRequest) {
                                   HTTPStatusCode             = HTTPStatusCode.OK,
                                   Allow                      = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.PUT, HTTPMethod.PATCH, HTTPMethod.DELETE ],
                                   AcceptPatch                = [ HTTPContentType.Application.JSONMergePatch_UTF8 ],
                                   AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.PUT, HTTPMethod.PATCH, HTTPMethod.DELETE ],
                                   AccessControlAllowHeaders  = [ "Authorization" ]
                               }
                        })

            );

            #endregion

            #region GET      ~/locations/{country_code}/{party_id}/{locationId}/{evseUId}/{connectorId}

            CommonAPI.AddOCPIMethod(

                HTTPMethod.GET,
                URLPathPrefix + "locations/{country_code}/{party_id}/{locationId}/{evseUId}/{connectorId}",
                HTTPEvents.GetConnectorHTTPRequest,
                HTTPEvents.GetConnectorHTTPResponse,
                request => {

                    #region Check access token

                    if (request.LocalAccessInfo.IsNot(Role.CPO) ||
                        request.LocalAccessInfo?.Status != AccessStatus.ALLOWED)
                    {

                        return Task.FromResult(
                            new OCPIResponse.Builder(request) {
                                StatusCode           = StatusCode.ClientErrors.GenericClientError,
                                StatusMessage        = "Invalid or blocked access token!",
                                HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                    HTTPStatusCode             = HTTPStatusCode.Forbidden,
                                    AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.PUT, HTTPMethod.PATCH, HTTPMethod.DELETE ],
                                    AccessControlAllowHeaders  = [ "Authorization" ]
                                }
                            });

                    }

                    #endregion

                    #region Check connector

                    if (!request.ParseMandatoryLocationEVSEConnector(CommonAPI,
                                                                     out var countryCode,
                                                                     out var partyId,
                                                                     out var locationId,
                                                                     out var location,
                                                                     out var evseId,
                                                                     out var evse,
                                                                     out var connectorId,
                                                                     out var connector,
                                                                     out var ocpiResponseBuilder))
                    {
                        return Task.FromResult(ocpiResponseBuilder);
                    }

                    #endregion


                    return Task.FromResult(
                        new OCPIResponse.Builder(request) {
                                StatusCode           = StatusCode.Success,
                                StatusMessage        = "Hello world!",
                                Data                 = connector.ToJSON(
                                                           true,
                                                           true,
                                                           request.RemoteParty?.Id,
                                                           CustomConnectorSerializer
                                                       ),
                                HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                    HTTPStatusCode             = HTTPStatusCode.OK,
                                    AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.PUT, HTTPMethod.PATCH, HTTPMethod.DELETE ],
                                    AccessControlAllowHeaders  = [ "Authorization" ],
                                    LastModified               = connector.LastUpdated,
                                    ETag                       = connector.ETag
                                }
                        });

                });

            #endregion

            #region PUT      ~/locations/{country_code}/{party_id}/{locationId}/{evseUId}/{connectorId}

            CommonAPI.AddOCPIMethod(

                HTTPMethod.PUT,
                URLPathPrefix + "locations/{country_code}/{party_id}/{locationId}/{evseUId}/{connectorId}",
                HTTPEvents.PutConnectorHTTPRequest,
                HTTPEvents.PutConnectorHTTPResponse,
                async request => {

                    #region Check access token

                    if (request.LocalAccessInfo.IsNot(Role.CPO) ||
                        request.LocalAccessInfo?.Status != AccessStatus.ALLOWED)
                    {

                        return new OCPIResponse.Builder(request) {
                                    StatusCode           = StatusCode.ClientErrors.GenericClientError,
                                    StatusMessage        = "Invalid or blocked access token!",
                                    HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                        HTTPStatusCode             = HTTPStatusCode.Forbidden,
                                        AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.PUT, HTTPMethod.PATCH, HTTPMethod.DELETE ],
                                        AccessControlAllowHeaders  = [ "Authorization" ]
                                    }
                                };

                    }

                    #endregion

                    #region Check connector

                    if (!request.ParseOptionalLocationEVSEConnector(CommonAPI,
                                                                    out var countryCode,
                                                                    out var partyId,
                                                                    out var locationId,
                                                                    out var existingLocation,
                                                                    out var evseUId,
                                                                    out var existingEVSE,
                                                                    out var connectorId,
                                                                    out var existingConnector,
                                                                    out var ocpiResponseBuilder))
                    {
                        return ocpiResponseBuilder;
                    }

                    #endregion

                    #region Parse new or updated connector JSON

                    if (!request.TryParseJObjectRequestBody(out var connectorJSON, out ocpiResponseBuilder))
                        return ocpiResponseBuilder;

                    if (!Connector.TryParse(connectorJSON,
                                            out var newOrUpdatedConnector,
                                            out var errorResponse,
                                            connectorId))
                    {

                        return new OCPIResponse.Builder(request) {
                                    StatusCode           = StatusCode.ClientErrors.InvalidOrMissingParameters,
                                    StatusMessage        = "Could not parse the given connector JSON: " + errorResponse,
                                    HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                        HTTPStatusCode             = HTTPStatusCode.BadRequest,
                                        AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.PUT, HTTPMethod.PATCH, HTTPMethod.DELETE ],
                                        AccessControlAllowHeaders  = [ "Authorization" ]
                                    }
                                };

                    }

                    #endregion


                    #region Send OnPutConnectorRequest event

                    var startTime  = Timestamp.Now;
                    var stopwatch  = Stopwatch.StartNew();

                    Counters.PutConnector.IncRequests_OK();

                    await LogEvent(
                              OnPutConnectorRequest,
                              loggingDelegate => loggingDelegate.Invoke(
                                  startTime,
                                  this,
                                  request.HTTPRequest.EventTrackingId,
                                  request.CPOId?.CountryCode,
                                  request.CPOId?.PartyId,
                                  request.To?.   CountryCode,
                                  request.To?.   PartyId,

                                  newOrUpdatedConnector,

                                  request.HTTPRequest.CancellationToken
                              )
                          );

                    #endregion


                    var addOrUpdateResult = await CommonAPI.AddOrUpdateConnector(
                                                      existingLocation,
                                                      existingEVSE,
                                                      newOrUpdatedConnector,
                                                      AllowDowngrades ?? request.QueryString.GetBoolean("forceDowngrade")
                                                  );


                    #region Send OnPutConnectorResponse event

                    var endTime = Timestamp.Now;
                    stopwatch.Stop();

                    await LogEvent(
                              OnPutConnectorResponse,
                              loggingDelegate => loggingDelegate.Invoke(
                                  endTime,
                                  this,
                                  request.HTTPRequest.EventTrackingId,
                                  request.CPOId?.CountryCode,
                                  request.CPOId?.PartyId,
                                  request.To?.   CountryCode,
                                  request.To?.   PartyId,

                                  newOrUpdatedConnector,

                                  stopwatch.Elapsed,
                                  request.HTTPRequest.CancellationToken
                              )
                          );

                    #endregion


                    if (addOrUpdateResult.IsSuccessAndDataNotNull(out var data))
                        return new OCPIResponse.Builder(request) {
                                    StatusCode           = StatusCode.Success,
                                    StatusMessage        = "Hello world!",
                                    Data                 = data.ToJSON(
                                                               true,
                                                               true,
                                                               request.RemoteParty?.Id,
                                                               CustomConnectorSerializer
                                                           ),
                                    HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                        HTTPStatusCode             = addOrUpdateResult.WasCreated == true
                                                                        ? HTTPStatusCode.Created
                                                                        : HTTPStatusCode.OK,
                                        AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.PUT, HTTPMethod.PATCH, HTTPMethod.DELETE ],
                                        AccessControlAllowHeaders  = [ "Authorization" ],
                                        LastModified               = newOrUpdatedConnector.LastUpdated,
                                        ETag                       = newOrUpdatedConnector.ETag
                                    }
                                };

                    return new OCPIResponse.Builder(request) {
                                StatusCode           = StatusCode.ClientErrors.GenericClientError,
                                StatusMessage        = addOrUpdateResult.ErrorResponse,
                                Data                 = newOrUpdatedConnector.ToJSON(
                                                           true,
                                                           true,
                                                           request.RemoteParty?.Id,
                                                           CustomConnectorSerializer
                                                       ),
                                HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                    HTTPStatusCode             = HTTPStatusCode.BadRequest,
                                    AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.PUT, HTTPMethod.PATCH, HTTPMethod.DELETE ],
                                    AccessControlAllowHeaders  = [ "Authorization" ],
                                    LastModified               = newOrUpdatedConnector.LastUpdated,
                                    ETag                       = newOrUpdatedConnector.ETag
                                }
                            };

                });

            #endregion

            #region PATCH    ~/locations/{country_code}/{party_id}/{locationId}/{evseUId}/{connectorId}

            CommonAPI.AddOCPIMethod(

                HTTPMethod.PATCH,
                URLPathPrefix + "locations/{country_code}/{party_id}/{locationId}/{evseUId}/{connectorId}",
                HTTPEvents.PatchConnectorHTTPRequest,
                HTTPEvents.PatchConnectorHTTPResponse,
                async request => {

                    #region Check access token

                    if (request.LocalAccessInfo.IsNot(Role.CPO) ||
                        request.LocalAccessInfo?.Status != AccessStatus.ALLOWED)
                    {

                        return new OCPIResponse.Builder(request) {
                                    StatusCode           = StatusCode.ClientErrors.GenericClientError,
                                    StatusMessage        = "Invalid or blocked access token!",
                                    HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                        HTTPStatusCode             = HTTPStatusCode.Forbidden,
                                        AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET ],
                                        AccessControlAllowHeaders  = [ "Authorization" ]
                                    }
                                };

                    }

                    #endregion

                    #region Check connector

                    if (!request.ParseMandatoryLocationEVSEConnector(CommonAPI,
                                                                     out var countryCode,
                                                                     out var partyId,
                                                                     out var locationId,
                                                                     out var existingLocation,
                                                                     out var evseUId,
                                                                     out var existingEVSE,
                                                                     out var connectorId,
                                                                     out var existingConnector,
                                                                     out var ocpiResponseBuilder))
                    {
                        return ocpiResponseBuilder;
                    }

                    #endregion

                    #region Parse connector JSON patch

                    if (!request.TryParseJObjectRequestBody(out var connectorPatch, out ocpiResponseBuilder))
                        return ocpiResponseBuilder;

                    #endregion


                    #region Send OnPatchConnectorRequest event

                    var startTime  = Timestamp.Now;
                    var stopwatch  = Stopwatch.StartNew();

                    Counters.PatchConnector.IncRequests_OK();

                    await LogEvent(
                              OnPatchConnectorRequest,
                              loggingDelegate => loggingDelegate.Invoke(
                                  startTime,
                                  this,
                                  request.HTTPRequest.EventTrackingId,
                                  request.CPOId?.CountryCode,
                                  request.CPOId?.PartyId,
                                  request.To?.   CountryCode,
                                  request.To?.   PartyId,

                                  connectorId.Value,
                                  connectorPatch,

                                  request.HTTPRequest.CancellationToken
                              )
                          );

                    #endregion


                    var patchedConnector = await CommonAPI.TryPatchConnector(
                                                     existingLocation,
                                                     existingEVSE,
                                                     existingConnector,
                                                     connectorPatch
                                                 );


                    #region Send OnPatchConnectorResponse event

                    var endTime = Timestamp.Now;
                    stopwatch.Stop();

                    await LogEvent(
                              OnPatchConnectorResponse,
                              loggingDelegate => loggingDelegate.Invoke(
                                  endTime,
                                  this,
                                  request.HTTPRequest.EventTrackingId,
                                  request.CPOId?.CountryCode,
                                  request.CPOId?.PartyId,
                                  request.To?.   CountryCode,
                                  request.To?.   PartyId,

                                  connectorId.Value,
                                  connectorPatch,

                                  stopwatch.Elapsed,
                                  request.HTTPRequest.CancellationToken
                              )
                          );

                    #endregion


                    //ToDo: Handle update errors!
                    if (patchedConnector.IsSuccessAndDataNotNull(out var data))
                        return new OCPIResponse.Builder(request) {
                                        StatusCode           = StatusCode.Success,
                                        StatusMessage        = "Hello world!",
                                        Data                 = data.ToJSON(
                                                                   false, //IncludeCreatedTimestamp,
                                                                   false, //IncludeExtensions,
                                                                   request.RemoteParty?.Id,
                                                                   CustomConnectorSerializer
                                                               ),
                                        HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                            HTTPStatusCode             = HTTPStatusCode.OK,
                                            AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.PUT, HTTPMethod.PATCH, HTTPMethod.DELETE ],
                                            AccessControlAllowHeaders  = [ "Authorization" ],
                                            LastModified               = data.LastUpdated,
                                            ETag                       = data.ETag
                                        }
                                    };

                    return new OCPIResponse.Builder(request) {
                                   StatusCode           = StatusCode.ClientErrors.GenericClientError,
                                   StatusMessage        = patchedConnector.ErrorResponse,
                                   HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                       HTTPStatusCode             = HTTPStatusCode.OK,
                                       AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.PUT, HTTPMethod.PATCH, HTTPMethod.DELETE ],
                                       AccessControlAllowHeaders  = [ "Authorization" ]
                                   }
                               };

                });

            #endregion

            #region DELETE   ~/locations/{country_code}/{party_id}/{locationId}/{evseUId}/{connectorId}      [NonStandard]

            CommonAPI.AddOCPIMethod(

                HTTPMethod.DELETE,
                URLPathPrefix + "locations/{country_code}/{party_id}/{locationId}/{evseUId}/{connectorId}",
                HTTPEvents.DeleteConnectorHTTPRequest,
                HTTPEvents.DeleteConnectorHTTPResponse,
                async request => {

                    #region Check access token

                    if (request.LocalAccessInfo.IsNot(Role.CPO) ||
                        request.LocalAccessInfo?.Status != AccessStatus.ALLOWED)
                    {

                        return new OCPIResponse.Builder(request) {
                                    StatusCode           = StatusCode.ClientErrors.GenericClientError,
                                    StatusMessage        = "Invalid or blocked access token!",
                                    HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                        HTTPStatusCode             = HTTPStatusCode.Forbidden,
                                        AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.PUT, HTTPMethod.PATCH, HTTPMethod.DELETE ],
                                        AccessControlAllowHeaders  = [ "Authorization" ]
                                    }
                                };

                    }

                    #endregion

                    #region Check existing Location/EVSE/Connector(UId URI parameter)

                    if (!request.ParseMandatoryLocationEVSEConnector(CommonAPI,
                                                                     out var countryCode,
                                                                     out var partyId,
                                                                     out var locationId,
                                                                     out var existingLocation,
                                                                     out var evseUId,
                                                                     out var existingEVSE,
                                                                     out var connectorId,
                                                                     out var existingConnector,
                                                                     out var ocpiResponseBuilder))
                    {
                        return ocpiResponseBuilder;
                    }

                    #endregion


                    //CommonAPI.Remove(ExistingLocation, ExistingEVSE);


                    return new OCPIResponse.Builder(request) {
                                    StatusCode           = StatusCode.Success,
                                    StatusMessage        = "Hello world!",
                                    Data                 = existingConnector.ToJSON(
                                                               true,
                                                               true,
                                                               request.RemoteParty?.Id,
                                                               CustomConnectorSerializer
                                                           ),
                                    HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                        HTTPStatusCode             = HTTPStatusCode.OK,
                                        AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.PUT, HTTPMethod.PATCH, HTTPMethod.DELETE ],
                                        AccessControlAllowHeaders  = [ "Authorization" ],
                                        LastModified               = existingConnector.LastUpdated,
                                        ETag                       = existingConnector.ETag
                                    }
                                };

                });

            #endregion

            #endregion


            #region ~/locations/{country_code}/{party_id}/{locationId}/{evseUId}/status  [NonStandard]

            #region OPTIONS  ~/locations/{country_code}/{party_id}/{locationId}/{evseUId}/status     [NonStandard]

            CommonAPI.AddOCPIMethod(

                HTTPMethod.OPTIONS,
                URLPathPrefix + "locations/{country_code}/{party_id}/{locationId}/{evseUId}/status",
                request =>

                    Task.FromResult(
                        new OCPIResponse.Builder(request) {
                            HTTPResponseBuilder = new HTTPResponse.Builder(request.HTTPRequest) {
                                HTTPStatusCode             = HTTPStatusCode.OK,
                                AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.POST ],
                                Allow                      = [ HTTPMethod.OPTIONS, HTTPMethod.POST ],
                                AcceptPatch                = [ HTTPContentType.Application.JSONMergePatch_UTF8 ],
                                AccessControlAllowHeaders  = [ "Authorization" ]
                            }
                        })

            );

            #endregion

            #region POST     ~/locations/{country_code}/{party_id}/{locationId}/{evseUId}/status     [NonStandard]

            CommonAPI.AddOCPIMethod(

                HTTPMethod.POST,
                URLPathPrefix + "locations/{country_code}/{party_id}/{locationId}/{evseUId}/status",
                HTTPEvents.PutEVSEHTTPRequest,
                HTTPEvents.PutEVSEHTTPResponse,
                async request => {

                    #region Check access token

                    if (request.LocalAccessInfo.IsNot(Role.CPO) ||
                        request.LocalAccessInfo?.Status != AccessStatus.ALLOWED)
                    {

                        return new OCPIResponse.Builder(request) {
                                    StatusCode           = StatusCode.ClientErrors.GenericClientError,
                                    StatusMessage        = "Invalid or blocked access token!",
                                    HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                        HTTPStatusCode             = HTTPStatusCode.Forbidden,
                                        AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.POST ],
                                        AccessControlAllowHeaders  = [ "Authorization" ]
                                    }
                                };

                    }

                    #endregion

                    #region Check existing EVSE

                    if (!request.ParseMandatoryLocationEVSE(CommonAPI,
                                                            out var countryCode,
                                                            out var partyId,
                                                            out var locationId,
                                                            out var existingLocation,
                                                            out var evseUId,
                                                            out var existingEVSE,
                                                            out var ocpiResponseBuilder))
                    {
                        return ocpiResponseBuilder;
                    }

                    #endregion

                    #region Parse EVSE status JSON

                    if (!request.TryParseJObjectRequestBody(out var evseStatusJSON, out ocpiResponseBuilder))
                        return ocpiResponseBuilder;

                    //if (!EVSE.TryParse(EVSEJSON,
                    //                   out EVSE    newOrUpdatedEVSE,
                    //                   out String  ErrorResponse,
                    //                   EVSEUId))
                    //{

                    //    return new OCPIResponse.Builder(Request) {
                    //               StatusCode           = StatusCode.ClientErrors.InvalidOrMissingParameters,
                    //               StatusMessage        = "Could not parse the given EVSE JSON: " + ErrorResponse,
                    //               HTTPResponseBuilder  = new HTTPResponse.Builder(Request.HTTPRequest) {
                    //                   HTTPStatusCode             = HTTPStatusCode.BadRequest,
                    //                   AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.PUT, HTTPMethod.PATCH, HTTPMethod.DELETE ],
                    //                   AccessControlAllowHeaders  = [ "Authorization" ]
                    //               }
                    //           };

                    //}

                    #endregion


                    //ToDo: Handle AddOrUpdate errors


                    return new OCPIResponse.Builder(request) {
                               StatusCode           = StatusCode.Success,
                               StatusMessage        = "Hello world!",
                               //Data                 = newOrUpdatedEVSE.ToJSON(),
                               HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                   HTTPStatusCode             = HTTPStatusCode.OK,
                                   AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.POST ],
                                   AccessControlAllowHeaders  = [ "Authorization" ]
                               }
                           };

                });

            #endregion

            #endregion



            #region ~/tariffs/{country_code}/{party_id}                                  [NonStandard]

            #region OPTIONS  ~/tariffs/{country_code}/{party_id}            [NonStandard]

            CommonAPI.AddOCPIMethod(

                HTTPMethod.OPTIONS,
                URLPathPrefix + "tariffs/{country_code}/{party_id}",
                request =>

                    Task.FromResult(
                        new OCPIResponse.Builder(request) {
                               HTTPResponseBuilder = new HTTPResponse.Builder(request.HTTPRequest) {
                                   HTTPStatusCode              = HTTPStatusCode.OK,
                                   Allow                       = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.DELETE ],
                                   AccessControlAllowMethods   = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.DELETE ],
                                   AccessControlAllowHeaders   = [ "Authorization" ],
                                   AccessControlExposeHeaders  = [ HTTPHeaders.X_Request_ID, HTTPHeaders.X_Correlation_ID, "Link", "X-Total-Count", "X-Filtered-Count" ]
                               }
                        })

            );

            #endregion

            #region GET      ~/tariffs/{country_code}/{party_id}            [NonStandard]

            CommonAPI.AddOCPIMethod(

                HTTPMethod.GET,
                URLPathPrefix + "tariffs/{country_code}/{party_id}",
                HTTPEvents.GetTariffsHTTPRequest,
                HTTPEvents.GetTariffsHTTPResponse,
                request => {

                    #region Check access token

                    if (request.LocalAccessInfo.IsNot(Role.CPO) ||
                        request.LocalAccessInfo?.Status != AccessStatus.ALLOWED)
                    {

                        return Task.FromResult(
                            new OCPIResponse.Builder(request) {
                                StatusCode           = StatusCode.ClientErrors.GenericClientError,
                                StatusMessage        = "Invalid or blocked access token!",
                                HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                    HTTPStatusCode             = HTTPStatusCode.Forbidden,
                                    AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.DELETE ],
                                    AccessControlAllowHeaders  = [ "Authorization" ]
                                }
                            });

                    }

                    #endregion

                    #region Check party identification

                    if (!request.ParsePartyId(CommonAPI,
                                              out var partyId,
                                              out var ocpiResponseBuilder))
                    {
                        return Task.FromResult(ocpiResponseBuilder);
                    }

                    #endregion


                    var filters               = request.GetDateAndPaginationFilters();

                    var allTariffs            = CommonAPI.GetTariffs(partyId.Value).ToArray();

                    var filteredTariffs       = allTariffs.Where(tariff => !filters.From.HasValue || tariff.LastUpdated >  filters.From.Value).
                                                           Where(tariff => !filters.To.  HasValue || tariff.LastUpdated <= filters.To.  Value).
                                                           ToArray();


                    return Task.FromResult(
                        new OCPIResponse.Builder(request) {
                                StatusCode           = StatusCode.Success,
                                StatusMessage        = "Hello world!",
                                Data                 = new JArray(
                                                           filteredTariffs.
                                                               SkipTakeFilter(filters.Offset,
                                                                               filters.Limit).
                                                               Select(tariff => tariff.ToJSON(
                                                                                    true,
                                                                                    true,
                                                                                    CustomTariffSerializer,
                                                                                    CustomDisplayTextSerializer,
                                                                                    CustomPriceLimitSerializer,
                                                                                    CustomTariffElementSerializer,
                                                                                    CustomPriceComponentSerializer,
                                                                                    CustomTariffRestrictionsSerializer,
                                                                                    CustomEnergyMixSerializer,
                                                                                    CustomEnergySourceSerializer,
                                                                                    CustomEnvironmentalImpactSerializer
                                                                                ))
                                                        ),
                                HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                    HTTPStatusCode             = HTTPStatusCode.OK,
                                    AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.DELETE ],
                                    AccessControlAllowHeaders  = [ "Authorization" ]
                                    //LastModified               = ?
                                }.
                                Set("X-Total-Count", allTariffs.Length)
                                // X-Limit               The maximum number of objects that the server WILL return.
                                // Link                  Link to the 'next' page should be provided when this is NOT the last page.
                        });

                });

            #endregion

            #region DELETE   ~/tariffs/{country_code}/{party_id}            [NonStandard]

            CommonAPI.AddOCPIMethod(

                HTTPMethod.DELETE,
                URLPathPrefix + "tariffs/{country_code}/{party_id}",
                HTTPEvents.DeleteTariffsHTTPRequest,
                HTTPEvents.DeleteTariffsHTTPResponse,
                async request => {

                    #region Check access token

                    if (request.LocalAccessInfo.IsNot(Role.CPO) ||
                        request.LocalAccessInfo?.Status != AccessStatus.ALLOWED)
                    {

                        return new OCPIResponse.Builder(request) {
                                   StatusCode           = StatusCode.ClientErrors.GenericClientError,
                                   StatusMessage        = "Invalid or blocked access token!",
                                   HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                       HTTPStatusCode             = HTTPStatusCode.Forbidden,
                                       AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.DELETE ],
                                       AccessControlAllowHeaders  = [ "Authorization" ]
                                   }
                               };

                    }

                    #endregion

                    #region Check party identification

                    if (!request.ParsePartyId(CommonAPI,
                                              out var partyId,
                                              out var ocpiResponseBuilder))
                    {
                        return ocpiResponseBuilder;
                    }

                    #endregion


                    await CommonAPI.RemoveAllTariffs(partyId.Value);


                    return new OCPIResponse.Builder(request) {
                                StatusCode           = StatusCode.Success,
                                StatusMessage        = "Hello world!",
                                HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                    HTTPStatusCode             = HTTPStatusCode.OK,
                                    AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.DELETE ],
                                    AccessControlAllowHeaders  = [ "Authorization" ]
                                }
                            };

                });

            #endregion

            #endregion

            #region ~/tariffs/{country_code}/{party_id}/{tariffId}

            #region OPTIONS  ~/tariffs/{country_code}/{party_id}/{tariffId}

            CommonAPI.AddOCPIMethod(

                HTTPMethod.OPTIONS,
                URLPathPrefix + "tariffs/{country_code}/{party_id}/{tariffId}",
                request =>

                    Task.FromResult(
                        new OCPIResponse.Builder(request) {
                               HTTPResponseBuilder = new HTTPResponse.Builder(request.HTTPRequest) {
                                   HTTPStatusCode             = HTTPStatusCode.OK,
                                   Allow                      = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.PUT, HTTPMethod.PATCH, HTTPMethod.DELETE ],
                                   AcceptPatch                = [ HTTPContentType.Application.JSONMergePatch_UTF8 ],
                                   AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.PUT, HTTPMethod.PATCH, HTTPMethod.DELETE ],
                                   AccessControlAllowHeaders  = [ "Authorization" ]
                               }
                        })

            );

            #endregion

            #region GET      ~/tariffs/{country_code}/{party_id}/{tariffId}

            CommonAPI.AddOCPIMethod(

                HTTPMethod.GET,
                URLPathPrefix + "tariffs/{country_code}/{party_id}/{tariffId}",
                HTTPEvents.GetTariffHTTPRequest,
                HTTPEvents.GetTariffHTTPResponse,
                request => {

                    #region Check access token

                    if (request.LocalAccessInfo.IsNot(Role.CPO) ||
                        request.LocalAccessInfo?.Status != AccessStatus.ALLOWED)
                    {

                        return Task.FromResult(
                            new OCPIResponse.Builder(request) {
                                StatusCode           = StatusCode.ClientErrors.GenericClientError,
                                StatusMessage        = "Invalid or blocked access token!",
                                HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                    HTTPStatusCode             = HTTPStatusCode.Forbidden,
                                    AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.PUT, HTTPMethod.DELETE ],
                                    AccessControlAllowHeaders  = [ "Authorization" ]
                                }
                            });

                    }

                    #endregion

                    #region Check tariff

                    if (!request.ParseMandatoryTariff(CommonAPI,
                                                      out var countryCode,
                                                      out var partyId,
                                                      out var tariffId,
                                                      out var tariff,
                                                      out var ocpiResponseBuilder))
                    {
                        return Task.FromResult(ocpiResponseBuilder);
                    }

                    #endregion


                    return Task.FromResult(
                        new OCPIResponse.Builder(request) {
                                StatusCode           = StatusCode.Success,
                                StatusMessage        = "Hello world!",
                                Data                 = tariff.ToJSON(
                                                           true,
                                                           true,
                                                           CustomTariffSerializer,
                                                           CustomDisplayTextSerializer,
                                                           CustomPriceLimitSerializer,
                                                           CustomTariffElementSerializer,
                                                           CustomPriceComponentSerializer,
                                                           CustomTariffRestrictionsSerializer,
                                                           CustomEnergyMixSerializer,
                                                           CustomEnergySourceSerializer,
                                                           CustomEnvironmentalImpactSerializer
                                                       ),
                                HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                    HTTPStatusCode             = HTTPStatusCode.OK,
                                    AccessControlAllowMethods  = [HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.PUT, HTTPMethod.PATCH, HTTPMethod.DELETE],
                                    AccessControlAllowHeaders  = [ "Authorization" ],
                                    LastModified               = tariff.LastUpdated,
                                    ETag                       = tariff.ETag
                                }
                        });

                });

            #endregion

            #region PUT      ~/tariffs/{country_code}/{party_id}/{tariffId}

            CommonAPI.AddOCPIMethod(

                HTTPMethod.PUT,
                URLPathPrefix + "tariffs/{country_code}/{party_id}/{tariffId}",
                HTTPEvents.PutTariffHTTPRequest,
                HTTPEvents.PutTariffHTTPResponse,
                async request => {

                    #region Check access token

                    if (request.LocalAccessInfo.IsNot(Role.CPO) ||
                        request.LocalAccessInfo?.Status != AccessStatus.ALLOWED)
                    {

                        return new OCPIResponse.Builder(request) {
                                    StatusCode           = StatusCode.ClientErrors.GenericClientError,
                                    StatusMessage        = "Invalid or blocked access token!",
                                    HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                        HTTPStatusCode             = HTTPStatusCode.Forbidden,
                                        AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.PUT, HTTPMethod.PATCH, HTTPMethod.DELETE ],
                                        AccessControlAllowHeaders  = [ "Authorization" ]
                                    }
                                };

                    }

                    #endregion

                    #region Check existing tariff

                    if (!request.ParseOptionalTariff(CommonAPI,
                                                     out var countryCode,
                                                     out var partyId,
                                                     out var tariffId,
                                                     out var existingTariff,
                                                     out var ocpiResponseBuilder))
                    {
                        return ocpiResponseBuilder;
                    }

                    #endregion

                    #region Parse new or updated tariff

                    if (!request.TryParseJObjectRequestBody(out var tariffJSON, out ocpiResponseBuilder))
                        return ocpiResponseBuilder;

                    if (!Tariff.TryParse(tariffJSON,
                                         out var newOrUpdatedTariff,
                                         out var errorResponse,
                                         countryCode,
                                         partyId,
                                         tariffId))
                    {

                        return new OCPIResponse.Builder(request) {
                                    StatusCode           = StatusCode.ClientErrors.InvalidOrMissingParameters,
                                    StatusMessage        = "Could not parse the given tariff JSON: " + errorResponse,
                                    HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                        HTTPStatusCode             = HTTPStatusCode.BadRequest,
                                        AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.PUT, HTTPMethod.PATCH, HTTPMethod.DELETE ],
                                        AccessControlAllowHeaders  = [ "Authorization" ]
                                    }
                                };

                    }

                    #endregion


                    #region Send OnPutTariffRequest event

                    var startTime  = Timestamp.Now;
                    var stopwatch  = Stopwatch.StartNew();

                    Counters.PutTariff.IncRequests_OK();

                    await LogEvent(
                              OnPutTariffRequest,
                              loggingDelegate => loggingDelegate.Invoke(
                                  startTime,
                                  this,
                                  request.HTTPRequest.EventTrackingId,
                                  request.CPOId?.CountryCode,
                                  request.CPOId?.PartyId,
                                  request.To?.   CountryCode,
                                  request.To?.   PartyId,

                                  newOrUpdatedTariff,

                                  request.HTTPRequest.CancellationToken
                              )
                          );

                    #endregion


                    var addOrUpdateResult = await CommonAPI.AddOrUpdateTariff(
                                                      newOrUpdatedTariff,
                                                      AllowDowngrades ?? request.QueryString.GetBoolean("forceDowngrade")
                                                  );


                    #region Send OnPutTariffResponse event

                    var endTime = Timestamp.Now;
                    stopwatch.Stop();

                    await LogEvent(
                              OnPutTariffResponse,
                              loggingDelegate => loggingDelegate.Invoke(
                                  endTime,
                                  this,
                                  request.HTTPRequest.EventTrackingId,
                                  request.CPOId?.CountryCode,
                                  request.CPOId?.PartyId,
                                  request.To?.   CountryCode,
                                  request.To?.   PartyId,

                                  newOrUpdatedTariff,

                                  stopwatch.Elapsed,
                                  request.HTTPRequest.CancellationToken
                              )
                          );

                    #endregion


                    if (addOrUpdateResult.IsSuccessAndDataNotNull(out var data))
                        return new OCPIResponse.Builder(request) {
                                    StatusCode           = StatusCode.Success,
                                    StatusMessage        = "Hello world!",
                                    Data                 = data.ToJSON(
                                                               true,
                                                               true,
                                                               CustomTariffSerializer,
                                                               CustomDisplayTextSerializer,
                                                               CustomPriceLimitSerializer,
                                                               CustomTariffElementSerializer,
                                                               CustomPriceComponentSerializer,
                                                               CustomTariffRestrictionsSerializer,
                                                               CustomEnergyMixSerializer,
                                                               CustomEnergySourceSerializer,
                                                               CustomEnvironmentalImpactSerializer
                                                           ),
                                    HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                        HTTPStatusCode             = addOrUpdateResult.WasCreated == true
                                                                         ? HTTPStatusCode.Created
                                                                         : HTTPStatusCode.OK,
                                        AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.PUT, HTTPMethod.PATCH, HTTPMethod.DELETE ],
                                        AccessControlAllowHeaders  = [ "Authorization" ],
                                        LastModified               = data.LastUpdated,
                                        ETag                       = data.ETag
                                    }
                                };

                    return new OCPIResponse.Builder(request) {
                                StatusCode           = StatusCode.ClientErrors.GenericClientError,
                                StatusMessage        = addOrUpdateResult.ErrorResponse,
                                Data                 = newOrUpdatedTariff.ToJSON(
                                                           true,
                                                           true,
                                                           CustomTariffSerializer,
                                                           CustomDisplayTextSerializer,
                                                           CustomPriceLimitSerializer,
                                                           CustomTariffElementSerializer,
                                                           CustomPriceComponentSerializer,
                                                           CustomTariffRestrictionsSerializer,
                                                           CustomEnergyMixSerializer,
                                                           CustomEnergySourceSerializer,
                                                           CustomEnvironmentalImpactSerializer
                                                       ),
                                HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                    HTTPStatusCode             = HTTPStatusCode.BadRequest,
                                    AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.PUT, HTTPMethod.PATCH, HTTPMethod.DELETE ],
                                    AccessControlAllowHeaders  = [ "Authorization" ],
                                    LastModified               = newOrUpdatedTariff.LastUpdated,
                                    ETag                       = newOrUpdatedTariff.ETag
                                }
                            };

                });

            #endregion

            #region PATCH    ~/tariffs/{country_code}/{party_id}/{tariffId}      [NonStandard]

            CommonAPI.AddOCPIMethod(

                HTTPMethod.PATCH,
                URLPathPrefix + "tariffs/{country_code}/{party_id}/{tariffId}",
                HTTPEvents.PatchTariffHTTPRequest,
                HTTPEvents.PatchTariffHTTPResponse,
                async request => {

                    #region Check access token

                    if (request.LocalAccessInfo.IsNot(Role.CPO) ||
                        request.LocalAccessInfo?.Status != AccessStatus.ALLOWED)
                    {

                        return new OCPIResponse.Builder(request) {
                                    StatusCode           = StatusCode.ClientErrors.GenericClientError,
                                    StatusMessage        = "Invalid or blocked access token!",
                                    HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                        HTTPStatusCode             = HTTPStatusCode.Forbidden,
                                        AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.PUT, HTTPMethod.PATCH, HTTPMethod.DELETE ],
                                        AccessControlAllowHeaders  = [ "Authorization" ]
                                    }
                                };

                    }

                    #endregion

                    #region Check tariff

                    if (!request.ParseMandatoryTariff(CommonAPI,
                                                      out var countryCode,
                                                      out var partyId,
                                                      out var tariffId,
                                                      out var existingTariff,
                                                      out var ocpiResponseBuilder))
                    {
                        return ocpiResponseBuilder;
                    }

                    #endregion

                    #region Parse and apply Tariff JSON patch

                    if (!request.TryParseJObjectRequestBody(out var tariffPatch, out ocpiResponseBuilder))
                        return ocpiResponseBuilder;

                    #endregion


                    // Validation-Checks for PATCHes
                    // (E-Tag, Timestamp, ...)

                    var patchedTariff = await CommonAPI.TryPatchTariff(
                                                  Party_Idv3.From(
                                                      existingTariff.CountryCode,
                                                      existingTariff.PartyId
                                                  ),
                                                  existingTariff.Id,
                                                  tariffPatch
                                              );

                    //ToDo: Handle update errors!
                    if (patchedTariff.IsSuccessAndDataNotNull(out var patchedData))
                        return new OCPIResponse.Builder(request) {
                                        StatusCode           = StatusCode.Success,
                                        StatusMessage        = "Hello world!",
                                        Data                 = patchedData.ToJSON(
                                                                   true,
                                                                   true,
                                                                   CustomTariffSerializer,
                                                                   CustomDisplayTextSerializer,
                                                                   CustomPriceLimitSerializer,
                                                                   CustomTariffElementSerializer,
                                                                   CustomPriceComponentSerializer,
                                                                   CustomTariffRestrictionsSerializer,
                                                                   CustomEnergyMixSerializer,
                                                                   CustomEnergySourceSerializer,
                                                                   CustomEnvironmentalImpactSerializer
                                                               ),
                                        HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                            HTTPStatusCode             = HTTPStatusCode.OK,
                                            AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.PUT, HTTPMethod.PATCH, HTTPMethod.DELETE ],
                                            AccessControlAllowHeaders  = [ "Authorization" ],
                                            LastModified               = patchedData.LastUpdated,
                                            ETag                       = patchedData.ETag
                                        }
                                    };

                    return new OCPIResponse.Builder(request) {
                                   StatusCode           = StatusCode.ClientErrors.GenericClientError,
                                   StatusMessage        = patchedTariff.ErrorResponse,
                                   HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                       HTTPStatusCode             = HTTPStatusCode.OK,
                                       AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.PUT, HTTPMethod.PATCH, HTTPMethod.DELETE ],
                                       AccessControlAllowHeaders  = [ "Authorization" ]
                                   }
                               };

                });

            #endregion

            #region DELETE   ~/tariffs/{country_code}/{party_id}/{tariffId}

            CommonAPI.AddOCPIMethod(

                HTTPMethod.DELETE,
                URLPathPrefix + "tariffs/{country_code}/{party_id}/{tariffId}",
                HTTPEvents.DeleteTariffHTTPRequest,
                HTTPEvents.DeleteTariffHTTPResponse,
                async request => {

                    #region Check access token

                    if (request.LocalAccessInfo.IsNot(Role.CPO) ||
                        request.LocalAccessInfo?.Status != AccessStatus.ALLOWED)
                    {

                        return new OCPIResponse.Builder(request) {
                                    StatusCode           = StatusCode.ClientErrors.GenericClientError,
                                    StatusMessage        = "Invalid or blocked access token!",
                                    HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                        HTTPStatusCode             = HTTPStatusCode.Forbidden,
                                        AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.PUT, HTTPMethod.PATCH, HTTPMethod.DELETE ],
                                        AccessControlAllowHeaders  = [ "Authorization" ]
                                    }
                                };

                    }

                    #endregion

                    #region Check existing tariff

                    if (!request.ParseMandatoryTariff(CommonAPI,
                                                      out var countryCode,
                                                      out var partyId,
                                                      out var tariffId,
                                                      out var existingTariff,
                                                      out var ocpiResponseBuilder))
                    {
                        return ocpiResponseBuilder;
                    }

                    #endregion


                    var result = await CommonAPI.RemoveTariff(existingTariff);

                    if (result.IsSuccessAndDataNotNull(out var data))
                        return new OCPIResponse.Builder(request) {
                                    StatusCode           = StatusCode.Success,
                                    StatusMessage        = "Hello world!",
                                    Data                 = existingTariff.ToJSON(
                                                               true,
                                                               true,
                                                               CustomTariffSerializer,
                                                               CustomDisplayTextSerializer,
                                                               CustomPriceLimitSerializer,
                                                               CustomTariffElementSerializer,
                                                               CustomPriceComponentSerializer,
                                                               CustomTariffRestrictionsSerializer,
                                                               CustomEnergyMixSerializer,
                                                               CustomEnergySourceSerializer,
                                                               CustomEnvironmentalImpactSerializer
                                                           ),
                                    HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                        HTTPStatusCode             = HTTPStatusCode.OK,
                                        AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.PUT, HTTPMethod.PATCH, HTTPMethod.DELETE ],
                                        AccessControlAllowHeaders  = [ "Authorization" ],
                                        LastModified               = existingTariff.LastUpdated,
                                        ETag                       = existingTariff.ETag
                                    }
                                };

                    return new OCPIResponse.Builder(request) {
                                StatusCode           = StatusCode.ClientErrors.GenericClientError,
                                StatusMessage        = "Failed!",
                                Data                 = existingTariff.ToJSON(
                                                           true,
                                                           true,
                                                           CustomTariffSerializer,
                                                           CustomDisplayTextSerializer,
                                                           CustomPriceLimitSerializer,
                                                           CustomTariffElementSerializer,
                                                           CustomPriceComponentSerializer,
                                                           CustomTariffRestrictionsSerializer,
                                                           CustomEnergyMixSerializer,
                                                           CustomEnergySourceSerializer,
                                                           CustomEnvironmentalImpactSerializer
                                                       ),
                                HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                    HTTPStatusCode             = HTTPStatusCode.OK,
                                    AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.PUT, HTTPMethod.PATCH, HTTPMethod.DELETE ],
                                    AccessControlAllowHeaders  = [ "Authorization" ],
                                    LastModified               = existingTariff.LastUpdated,
                                    ETag                       = existingTariff.ETag
                                }
                            };

                });

            #endregion

            #endregion



            #region ~/sessions/{country_code}/{party_id}                                 [NonStandard]

            #region OPTIONS  ~/sessions/{country_code}/{party_id}                [NonStandard]

            CommonAPI.AddOCPIMethod(

                HTTPMethod.OPTIONS,
                URLPathPrefix + "sessions/{country_code}/{party_id}",
                request =>

                    Task.FromResult(
                        new OCPIResponse.Builder(request) {
                               HTTPResponseBuilder = new HTTPResponse.Builder(request.HTTPRequest) {
                                   HTTPStatusCode              = HTTPStatusCode.OK,
                                   Allow                       = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.DELETE ],
                                   AccessControlAllowMethods   = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.DELETE ],
                                   AccessControlAllowHeaders   = [ "Authorization" ],
                                   AccessControlExposeHeaders  = [ HTTPHeaders.X_Request_ID, HTTPHeaders.X_Correlation_ID, "Link", "X-Total-Count", "X-Filtered-Count" ]
                               }
                        })

            );

            #endregion

            #region GET      ~/sessions                                          [NonStandard]

            // Return all charging session for the given access token roles

            CommonAPI.AddOCPIMethod(

                HTTPMethod.GET,
                URLPathPrefix + "sessions",
                HTTPEvents.GetSessionsHTTPRequest,
                HTTPEvents.GetSessionsHTTPResponse,
                request => {

                    #region Check access token

                    if (request.LocalAccessInfo is null ||
                        request.LocalAccessInfo.IsNot(Role.CPO) ||
                        request.LocalAccessInfo.Status != AccessStatus.ALLOWED)
                    {

                        return Task.FromResult(
                            new OCPIResponse.Builder(request) {
                                StatusCode           = StatusCode.ClientErrors.GenericClientError,
                                StatusMessage        = "Invalid or blocked access token!",
                                HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                    HTTPStatusCode             = HTTPStatusCode.Forbidden,
                                    AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.DELETE ],
                                    AccessControlAllowHeaders  = [ "Authorization" ]
                                }
                            });

                    }

                    #endregion


                    var filters           = request.    GetDateAndPaginationFilters();

                    var allSessions       = CommonAPI.  GetSessions(session => request.LocalAccessInfo.Roles.Any(role => role.PartyId.CountryCode == session.CountryCode &&
                                                                                                                        role.PartyId.PartyId       == session.PartyId)).
                                                        ToArray();

                    var filteredSessions  = allSessions.Where(session => !filters.From.HasValue || session.LastUpdated >  filters.From.Value).
                                                        Where(session => !filters.To.  HasValue || session.LastUpdated <= filters.To.  Value).
                                                        ToArray();


                    return Task.FromResult(
                        new OCPIResponse.Builder(request) {
                                StatusCode           = StatusCode.Success,
                                StatusMessage        = "Hello world!",
                                Data                 = new JArray(
                                                           filteredSessions.
                                                               SkipTakeFilter(
                                                                   filters.Offset,
                                                                   filters.Limit
                                                               ).
                                                               Select(session => session.ToJSON(
                                                                                     CustomSessionSerializer,
                                                                                     CustomCDRTokenSerializer,
                                                                                     CustomChargingPeriodSerializer,
                                                                                     CustomCDRDimensionSerializer,
                                                                                     CustomPriceSerializer
                                                                                 ))
                                                       ),
                                HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                    HTTPStatusCode             = HTTPStatusCode.OK,
                                    AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.DELETE ],
                                    AccessControlAllowHeaders  = [ "Authorization" ]
                                    //LastModified               = ?
                                }.
                                Set("X-Total-Count", allSessions.Length)
                                // X-Limit               The maximum number of objects that the server WILL return.
                                // Link                  Link to the 'next' page should be provided when this is NOT the last page.
                        });

                });

            #endregion

            #region GET      ~/sessions/{country_code}/{party_id}                [NonStandard]

            // Return all charging session for the given country code and party identification

            CommonAPI.AddOCPIMethod(

                HTTPMethod.GET,
                URLPathPrefix + "sessions/{country_code}/{party_id}",
                HTTPEvents.GetSessionsHTTPRequest,
                HTTPEvents.GetSessionsHTTPResponse,
                request => {

                    #region Check access token

                    if (request.LocalAccessInfo.IsNot(Role.CPO) ||
                        request.LocalAccessInfo?.Status != AccessStatus.ALLOWED)
                    {

                        return Task.FromResult(
                            new OCPIResponse.Builder(request) {
                                StatusCode           = StatusCode.ClientErrors.GenericClientError,
                                StatusMessage        = "Invalid or blocked access token!",
                                HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                    HTTPStatusCode             = HTTPStatusCode.Forbidden,
                                    AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.DELETE ],
                                    AccessControlAllowHeaders  = [ "Authorization" ]
                                }
                            });

                    }

                    #endregion

                    #region Check party identification

                    if (!request.ParsePartyId(CommonAPI,
                                              out var partyId,
                                              out var ocpiResponseBuilder))
                    {
                        return Task.FromResult(ocpiResponseBuilder);
                    }

                    #endregion


                    var filters           = request.GetDateAndPaginationFilters();

                    var allSessions       = CommonAPI.GetSessions(partyId.Value).ToArray();

                    var filteredSessions  = allSessions.Where(session => !filters.From.HasValue || session.LastUpdated >  filters.From.Value).
                                                        Where(session => !filters.To.  HasValue || session.LastUpdated <= filters.To.  Value).
                                                        ToArray();


                    return Task.FromResult(
                        new OCPIResponse.Builder(request) {
                                StatusCode           = StatusCode.Success,
                                StatusMessage        = "Hello world!",
                                Data                 = new JArray(
                                                            filteredSessions.
                                                                SkipTakeFilter(
                                                                    filters.Offset,
                                                                    filters.Limit
                                                                ).
                                                                Select(session => session.ToJSON(
                                                                                      CustomSessionSerializer,
                                                                                      CustomCDRTokenSerializer,
                                                                                      CustomChargingPeriodSerializer,
                                                                                      CustomCDRDimensionSerializer,
                                                                                      CustomPriceSerializer
                                                                                  ))
                                                        ),
                                HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                    HTTPStatusCode             = HTTPStatusCode.OK,
                                    AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.DELETE ],
                                    AccessControlAllowHeaders  = [ "Authorization" ]
                                    //LastModified               = ?
                                }.
                                Set("X-Total-Count", allSessions.Length)
                                // X-Limit               The maximum number of objects that the server WILL return.
                                // Link                  Link to the 'next' page should be provided when this is NOT the last page.
                        });

                });

            #endregion

            #region DELETE   ~/sessions                                          [NonStandard]

            CommonAPI.AddOCPIMethod(

                HTTPMethod.DELETE,
                URLPathPrefix + "sessions",
                HTTPEvents.DeleteSessionsHTTPRequest,
                HTTPEvents.DeleteSessionsHTTPResponse,
                async request => {

                    #region Check access token

                    if (request.LocalAccessInfo.IsNot(Role.CPO) ||
                        request.LocalAccessInfo?.Status != AccessStatus.ALLOWED)
                    {

                        return new OCPIResponse.Builder(request) {
                                    StatusCode           = StatusCode.ClientErrors.GenericClientError,
                                    StatusMessage        = "Invalid or blocked access token!",
                                    HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                        HTTPStatusCode             = HTTPStatusCode.Forbidden,
                                        AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.DELETE ],
                                        AccessControlAllowHeaders  = [ "Authorization" ]
                                    }
                                };

                    }

                    #endregion

                    #region Check party identification

                    if (!request.ParsePartyId(CommonAPI,
                                              out var partyId,
                                              out var ocpiResponseBuilder))
                    {
                        return ocpiResponseBuilder;
                    }

                    #endregion


                    foreach (var role in request.LocalAccessInfo.Roles)
                        await CommonAPI.RemoveAllSessions(role.PartyId);


                    return new OCPIResponse.Builder(request) {
                               StatusCode           = StatusCode.Success,
                               StatusMessage        = "Hello world!",
                               HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                   HTTPStatusCode             = HTTPStatusCode.OK,
                                   AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.DELETE ],
                                   AccessControlAllowHeaders  = [ "Authorization" ]
                               }
                           };

                });

            #endregion

            #region DELETE   ~/sessions/{country_code}/{party_id}                [NonStandard]

            CommonAPI.AddOCPIMethod(

                HTTPMethod.DELETE,
                URLPathPrefix + "sessions/{country_code}/{party_id}",
                HTTPEvents.DeleteSessionsHTTPRequest,
                HTTPEvents.DeleteSessionsHTTPResponse,
                async request => {

                    #region Check access token

                    if (request.LocalAccessInfo.IsNot(Role.CPO) ||
                        request.LocalAccessInfo?.Status != AccessStatus.ALLOWED)
                    {

                        return new OCPIResponse.Builder(request) {
                                   StatusCode           = StatusCode.ClientErrors.GenericClientError,
                                   StatusMessage        = "Invalid or blocked access token!",
                                   HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                       HTTPStatusCode             = HTTPStatusCode.Forbidden,
                                       AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.DELETE ],
                                       AccessControlAllowHeaders  = [ "Authorization" ]
                                   }
                               };

                    }

                    #endregion

                    #region Check party identification

                    if (!request.ParsePartyId(CommonAPI,
                                              out var partyId,
                                              out var ocpiResponseBuilder))
                    {
                        return ocpiResponseBuilder;
                    }

                    #endregion


                    await CommonAPI.RemoveAllSessions(partyId.Value);


                    return new OCPIResponse.Builder(request) {
                                StatusCode           = StatusCode.Success,
                                StatusMessage        = "Hello world!",
                                HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                    HTTPStatusCode             = HTTPStatusCode.OK,
                                    AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.DELETE ],
                                    AccessControlAllowHeaders  = [ "Authorization" ]
                                }
                            };

                });

            #endregion

            #endregion

            #region ~/sessions/{country_code}/{party_id}/{sessionId}

            #region OPTIONS  ~/sessions/{country_code}/{party_id}/{sessionId}    [NonStandard]

            CommonAPI.AddOCPIMethod(

                HTTPMethod.OPTIONS,
                URLPathPrefix + "sessions/{country_code}/{party_id}/{sessionId}",
                request =>

                    Task.FromResult(
                        new OCPIResponse.Builder(request) {
                               HTTPResponseBuilder = new HTTPResponse.Builder(request.HTTPRequest) {
                                   HTTPStatusCode             = HTTPStatusCode.OK,
                                   Allow                      = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.PUT, HTTPMethod.PATCH, HTTPMethod.DELETE ],
                                   AcceptPatch                = [ HTTPContentType.Application.JSONMergePatch_UTF8 ],
                                   AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.PUT, HTTPMethod.PATCH, HTTPMethod.DELETE ],
                                   AccessControlAllowHeaders  = [ "Authorization" ]
                               }
                        })

            );

            #endregion

            #region GET      ~/sessions/{country_code}/{party_id}/{sessionId}

            CommonAPI.AddOCPIMethod(

                HTTPMethod.GET,
                URLPathPrefix + "sessions/{country_code}/{party_id}/{sessionId}",
                HTTPEvents.GetSessionHTTPRequest,
                HTTPEvents.GetSessionHTTPResponse,
                request => {

                    #region Check access token

                    if (request.LocalAccessInfo.IsNot(Role.CPO) ||
                        request.LocalAccessInfo?.Status != AccessStatus.ALLOWED)
                    {

                        return Task.FromResult(
                            new OCPIResponse.Builder(request) {
                                StatusCode           = StatusCode.ClientErrors.GenericClientError,
                                StatusMessage        = "Invalid or blocked access token!",
                                HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                    HTTPStatusCode             = HTTPStatusCode.Forbidden,
                                    AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.PUT, HTTPMethod.PATCH, HTTPMethod.DELETE ],
                                    AccessControlAllowHeaders  = [ "Authorization" ]
                                }
                            });

                    }

                    #endregion

                    #region Check session

                    if (!request.ParseMandatorySession(CommonAPI,
                                                       out var countryCode,
                                                       out var partyId,
                                                       out var sessionId,
                                                       out var session,
                                                       out var ocpiResponseBuilder))
                    {
                        return Task.FromResult(ocpiResponseBuilder);
                    }

                    #endregion


                    return Task.FromResult(
                        new OCPIResponse.Builder(request) {
                            StatusCode           = StatusCode.Success,
                            StatusMessage        = "Hello world!",
                            Data                 = session.ToJSON(
                                                       CustomSessionSerializer,
                                                       CustomCDRTokenSerializer,
                                                       CustomChargingPeriodSerializer,
                                                       CustomCDRDimensionSerializer,
                                                       CustomPriceSerializer
                                                   ),
                            HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                HTTPStatusCode             = HTTPStatusCode.OK,
                                AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.PUT, HTTPMethod.PATCH, HTTPMethod.DELETE ],
                                AccessControlAllowHeaders  = [ "Authorization" ],
                                LastModified               = session.LastUpdated,
                                ETag                       = session.ETag
                            }
                        });

                });

            #endregion

            #region PUT      ~/sessions/{country_code}/{party_id}/{sessionId}

            CommonAPI.AddOCPIMethod(

                HTTPMethod.PUT,
                URLPathPrefix + "sessions/{country_code}/{party_id}/{sessionId}",
                HTTPEvents.PutSessionHTTPRequest,
                HTTPEvents.PutSessionHTTPResponse,
                async request => {

                    #region Check access token

                    if (request.LocalAccessInfo.IsNot(Role.CPO) ||
                        request.LocalAccessInfo?.Status != AccessStatus.ALLOWED)
                    {

                        return new OCPIResponse.Builder(request) {
                                    StatusCode           = StatusCode.ClientErrors.GenericClientError,
                                    StatusMessage        = "Invalid or blocked access token!",
                                    HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                        HTTPStatusCode             = HTTPStatusCode.Forbidden,
                                        AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.PUT, HTTPMethod.PATCH, HTTPMethod.DELETE ],
                                        AccessControlAllowHeaders  = [ "Authorization" ]
                                    }
                                };

                    }

                    #endregion

                    #region Check existing session

                    if (!request.ParseOptionalSession(CommonAPI,
                                                      out var countryCode,
                                                      out var partyId,
                                                      out var sessionId,
                                                      out var existingSession,
                                                      out var ocpiResponseBuilder))
                    {
                        return ocpiResponseBuilder;
                    }

                    #endregion

                    #region Parse new or updated session

                    if (!request.TryParseJObjectRequestBody(out var sessionJSON, out ocpiResponseBuilder))
                        return ocpiResponseBuilder;

                    if (!Session.TryParse(sessionJSON,
                                          out var newOrUpdatedSession,
                                          out var errorResponse,
                                          countryCode,
                                          partyId,
                                          sessionId))
                    {

                        return new OCPIResponse.Builder(request) {
                                    StatusCode           = StatusCode.ClientErrors.InvalidOrMissingParameters,
                                    StatusMessage        = "Could not parse the given session JSON: " + errorResponse,
                                    HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                        HTTPStatusCode             = HTTPStatusCode.BadRequest,
                                        AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.PUT, HTTPMethod.PATCH, HTTPMethod.DELETE ],
                                        AccessControlAllowHeaders  = [ "Authorization" ]
                                    }
                                };

                    }

                    #endregion


                    var addOrUpdateResult = await CommonAPI.AddOrUpdateSession(
                                                      newOrUpdatedSession,
                                                      AllowDowngrades ?? request.QueryString.GetBoolean("forceDowngrade")
                                                  );


                    if (addOrUpdateResult.IsSuccessAndDataNotNull(out var data))
                        return new OCPIResponse.Builder(request) {
                                    StatusCode           = StatusCode.Success,
                                    StatusMessage        = "Hello world!",
                                    Data                 = data.ToJSON(
                                                               CustomSessionSerializer,
                                                               CustomCDRTokenSerializer,
                                                               CustomChargingPeriodSerializer,
                                                               CustomCDRDimensionSerializer,
                                                               CustomPriceSerializer
                                                           ),
                                    HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                        HTTPStatusCode             = addOrUpdateResult.WasCreated == true
                                                                         ? HTTPStatusCode.Created
                                                                         : HTTPStatusCode.OK,
                                        AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.PUT, HTTPMethod.PATCH, HTTPMethod.DELETE ],
                                        AccessControlAllowHeaders  = [ "Authorization" ],
                                        LastModified               = data.LastUpdated,
                                        ETag                       = data.ETag
                                    }
                                };

                    return new OCPIResponse.Builder(request) {
                                StatusCode           = StatusCode.ClientErrors.GenericClientError,
                                StatusMessage        = addOrUpdateResult.ErrorResponse,
                                Data                 = newOrUpdatedSession.ToJSON(
                                                           CustomSessionSerializer,
                                                           CustomCDRTokenSerializer,
                                                           CustomChargingPeriodSerializer,
                                                           CustomCDRDimensionSerializer,
                                                           CustomPriceSerializer
                                                       ),
                                HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                    HTTPStatusCode             = HTTPStatusCode.BadRequest,
                                    AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.PUT, HTTPMethod.PATCH, HTTPMethod.DELETE ],
                                    AccessControlAllowHeaders  = [ "Authorization" ],
                                    LastModified               = newOrUpdatedSession.LastUpdated,
                                    ETag                       = newOrUpdatedSession.ETag
                                }
                            };

                });

            #endregion

            #region PATCH    ~/sessions/{country_code}/{party_id}/{sessionId}

            CommonAPI.AddOCPIMethod(

                HTTPMethod.PATCH,
                URLPathPrefix + "sessions/{country_code}/{party_id}/{sessionId}",
                HTTPEvents.PatchSessionHTTPRequest,
                HTTPEvents.PatchSessionHTTPResponse,
                async request => {

                    #region Check access token

                    if (request.LocalAccessInfo.IsNot(Role.CPO) ||
                        request.LocalAccessInfo?.Status != AccessStatus.ALLOWED)
                    {

                        return new OCPIResponse.Builder(request) {
                                   StatusCode           = StatusCode.ClientErrors.GenericClientError,
                                   StatusMessage        = "Invalid or blocked access token!",
                                   HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                       HTTPStatusCode             = HTTPStatusCode.Forbidden,
                                       AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.PUT, HTTPMethod.PATCH, HTTPMethod.DELETE ],
                                       AccessControlAllowHeaders  = [ "Authorization" ]
                                   }
                               };

                    }

                    #endregion

                    #region Check session

                    if (!request.ParseMandatorySession(CommonAPI,
                                                       out var countryCode,
                                                       out var partyId,
                                                       out var sessionId,
                                                       out var existingSession,
                                                       out var ocpiResponseBuilder))
                    {
                        return ocpiResponseBuilder;
                    }

                    #endregion

                    #region Parse and apply Session JSON patch

                    if (!request.TryParseJObjectRequestBody(out var sessionPatch, out ocpiResponseBuilder))
                        return ocpiResponseBuilder;

                    #endregion


                    var patchedSession = await CommonAPI.TryPatchSession(
                                                   Party_Idv3.From(
                                                       countryCode.Value,
                                                       partyId.    Value
                                                   ),
                                                   existingSession.Id,
                                                   sessionPatch
                                               );


                    //ToDo: Handle update errors!
                    if (patchedSession.IsSuccessAndDataNotNull(out var data))
                        return new OCPIResponse.Builder(request) {
                                        StatusCode           = StatusCode.Success,
                                        StatusMessage        = "Hello world!",
                                        Data                 = data.ToJSON(
                                                                   CustomSessionSerializer,
                                                                   CustomCDRTokenSerializer,
                                                                   CustomChargingPeriodSerializer,
                                                                   CustomCDRDimensionSerializer,
                                                                   CustomPriceSerializer
                                                               ),
                                        HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                            HTTPStatusCode             = HTTPStatusCode.OK,
                                            AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.PUT, HTTPMethod.PATCH, HTTPMethod.DELETE ],
                                            AccessControlAllowHeaders  = [ "Authorization" ],
                                            LastModified               = data.LastUpdated,
                                            ETag                       = data.ETag
                                        }
                                    };

                    return new OCPIResponse.Builder(request) {
                                    StatusCode           = StatusCode.ClientErrors.GenericClientError,
                                    StatusMessage        = patchedSession.ErrorResponse,
                                    HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                        HTTPStatusCode             = HTTPStatusCode.OK,
                                        AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.PUT, HTTPMethod.PATCH, HTTPMethod.DELETE ],
                                        AccessControlAllowHeaders  = [ "Authorization" ]
                                    }
                                };

                });

            #endregion

            #region DELETE   ~/sessions/{country_code}/{party_id}/{sessionId}    [NonStandard]

            CommonAPI.AddOCPIMethod(

                HTTPMethod.DELETE,
                URLPathPrefix + "sessions/{country_code}/{party_id}/{sessionId}",
                HTTPEvents.DeleteSessionHTTPRequest,
                HTTPEvents.DeleteSessionHTTPResponse,
                async request => {

                    #region Check access token

                    if (request.LocalAccessInfo.IsNot(Role.CPO) ||
                        request.LocalAccessInfo?.Status != AccessStatus.ALLOWED)
                    {

                        return new OCPIResponse.Builder(request) {
                                    StatusCode           = StatusCode.ClientErrors.GenericClientError,
                                    StatusMessage        = "Invalid or blocked access token!",
                                    HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                        HTTPStatusCode             = HTTPStatusCode.Forbidden,
                                        AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.PUT, HTTPMethod.PATCH, HTTPMethod.DELETE ],
                                        AccessControlAllowHeaders  = [ "Authorization" ]
                                    }
                                };

                    }

                    #endregion

                    #region Check existing session

                    if (!request.ParseMandatorySession(CommonAPI,
                                                       out var countryCode,
                                                       out var partyId,
                                                       out var sessionId,
                                                       out var existingSession,
                                                       out var ocpiResponseBuilder))
                    {
                        return ocpiResponseBuilder;
                    }

                    #endregion


                    //ToDo: await...
                    await CommonAPI.RemoveSession(existingSession);


                    return new OCPIResponse.Builder(request) {
                                    StatusCode           = StatusCode.Success,
                                    StatusMessage        = "Hello world!",
                                    Data                 = existingSession.ToJSON(
                                                               CustomSessionSerializer,
                                                               CustomCDRTokenSerializer,
                                                               CustomChargingPeriodSerializer,
                                                               CustomCDRDimensionSerializer,
                                                               CustomPriceSerializer
                                                           ),
                                    HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                        HTTPStatusCode             = HTTPStatusCode.OK,
                                        AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.PUT, HTTPMethod.PATCH, HTTPMethod.DELETE ],
                                        AccessControlAllowHeaders  = [ "Authorization" ]
                                        //LastModified               = Timestamp.Now.ToISO8601()
                                    }
                                };

                });

            #endregion

            #endregion



            #region ~/cdrs/{country_code}/{party_id}                                     [NonStandard]

            #region OPTIONS  ~/cdrs/{country_code}/{party_id}           [NonStandard]

            CommonAPI.AddOCPIMethod(

                HTTPMethod.OPTIONS,
                URLPathPrefix + "cdrs/{country_code}/{party_id}",
                request =>

                    Task.FromResult(
                        new OCPIResponse.Builder(request) {
                               HTTPResponseBuilder = new HTTPResponse.Builder(request.HTTPRequest) {
                                   HTTPStatusCode              = HTTPStatusCode.OK,
                                   Allow                       = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.POST, HTTPMethod.DELETE ],
                                   AccessControlAllowMethods   = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.POST, HTTPMethod.DELETE],
                                   AccessControlAllowHeaders   = [ "Authorization" ],
                                   AccessControlExposeHeaders  = [ HTTPHeaders.X_Request_ID, HTTPHeaders.X_Correlation_ID, "Link", "X-Total-Count", "X-Filtered-Count" ]
                               }
                        })

            );

            #endregion

            #region GET      ~/cdrs                                     [NonStandard]

            CommonAPI.AddOCPIMethod(

                HTTPMethod.GET,
                URLPathPrefix + "cdrs",
                HTTPEvents.GetCDRsHTTPRequest,
                HTTPEvents.GetCDRsHTTPResponse,
                request => {

                    #region Check access token

                    if (request.LocalAccessInfo.IsNot(Role.CPO) ||
                        request.LocalAccessInfo?.Status != AccessStatus.ALLOWED)
                    {

                        return Task.FromResult(
                            new OCPIResponse.Builder(request) {
                                StatusCode           = StatusCode.ClientErrors.GenericClientError,
                                StatusMessage        = "Invalid or blocked access token!",
                                HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                    HTTPStatusCode             = HTTPStatusCode.Forbidden,
                                    AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET ],
                                    AccessControlAllowHeaders  = [ "Authorization" ]
                                }
                            });

                    }

                    #endregion

                    #region Check party identification

                    if (!request.ParsePartyId(CommonAPI,
                                              out var partyId,
                                              out var ocpiResponseBuilder))
                    {
                        return Task.FromResult(ocpiResponseBuilder);
                    }

                    #endregion


                    var filters       = request.GetDateAndPaginationFilters();

                    var allCDRs       = CommonAPI.GetCDRs(session => request.LocalAccessInfo.Roles.Any(role => role.PartyId.CountryCode == session.CountryCode &&
                                                                                                                role.PartyId.PartyId       == session.PartyId)).
                                                    ToArray();

                    var filteredCDRs  = allCDRs.Where(cdr => !filters.From.HasValue || cdr.LastUpdated >  filters.From.Value).
                                                Where(cdr => !filters.To.  HasValue || cdr.LastUpdated <= filters.To.  Value).
                                                ToArray();


                    return Task.FromResult(
                        new OCPIResponse.Builder(request) {
                                StatusCode           = StatusCode.Success,
                                StatusMessage        = "Hello world!",
                                Data                 = new JArray(
                                                            filteredCDRs.
                                                                SkipTakeFilter(filters.Offset,
                                                                                filters.Limit).
                                                                Select(cdr => cdr.ToJSON(
                                                                                  CustomCDRSerializer,
                                                                                  CustomCDRTokenSerializer,
                                                                                  CustomCDRLocationSerializer,
                                                                                  CustomEVSEEnergyMeterSerializer,
                                                                                  CustomTransparencySoftwareSerializer,
                                                                                  CustomTariffSerializer,
                                                                                  CustomDisplayTextSerializer,
                                                                                  CustomPriceSerializer,
                                                                                  CustomPriceLimitSerializer,
                                                                                  CustomTariffElementSerializer,
                                                                                  CustomPriceComponentSerializer,
                                                                                  CustomTaxAmountSerializer,
                                                                                  CustomTariffRestrictionsSerializer,
                                                                                  CustomEnergyMixSerializer,
                                                                                  CustomEnergySourceSerializer,
                                                                                  CustomEnvironmentalImpactSerializer,
                                                                                  CustomChargingPeriodSerializer,
                                                                                  CustomCDRDimensionSerializer,
                                                                                  CustomSignedDataSerializer,
                                                                                  CustomSignedValueSerializer
                                                                              ))
                                                        ),
                                HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                    HTTPStatusCode             = HTTPStatusCode.OK,
                                    AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.POST, HTTPMethod.DELETE ],
                                    AccessControlAllowHeaders  = [ "Authorization" ]
                                    //LastModified               = ?
                                }.
                                Set("X-Total-Count", allCDRs.Length)
                                // X-Limit               The maximum number of objects that the server WILL return.
                                // Link                  Link to the 'next' page should be provided when this is NOT the last page.
                        });

                });

            #endregion

            #region GET      ~/cdrs/{country_code}/{party_id}           [NonStandard]

            CommonAPI.AddOCPIMethod(

                HTTPMethod.GET,
                URLPathPrefix + "cdrs/{country_code}/{party_id}",
                HTTPEvents.GetCDRsHTTPRequest,
                HTTPEvents.GetCDRsHTTPResponse,
                request => {

                    #region Check access token

                    if (request.LocalAccessInfo.IsNot(Role.CPO) ||
                        request.LocalAccessInfo?.Status != AccessStatus.ALLOWED)
                    {

                        return Task.FromResult(
                            new OCPIResponse.Builder(request) {
                                StatusCode           = StatusCode.ClientErrors.GenericClientError,
                                StatusMessage        = "Invalid or blocked access token!",
                                HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                    HTTPStatusCode             = HTTPStatusCode.Forbidden,
                                    AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET ],
                                    AccessControlAllowHeaders  = [ "Authorization" ]
                                }
                            });

                    }

                    #endregion

                    #region Check party identification

                    if (!request.ParsePartyId(CommonAPI,
                                              out var partyId,
                                              out var ocpiResponseBuilder))
                    {
                        return Task.FromResult(ocpiResponseBuilder);
                    }

                    #endregion


                    var filters       = request.GetDateAndPaginationFilters();

                    var allCDRs       = CommonAPI.GetCDRs(partyId.Value).ToArray();

                    var filteredCDRs  = CommonAPI.GetCDRs().
                                                  Where(cdr => !filters.From.HasValue || cdr.LastUpdated >  filters.From.Value).
                                                  Where(cdr => !filters.To.  HasValue || cdr.LastUpdated <= filters.To.  Value).
                                                  ToArray();


                    return Task.FromResult(
                        new OCPIResponse.Builder(request) {
                                StatusCode           = StatusCode.Success,
                                StatusMessage        = "Hello world!",
                                Data                 = new JArray(
                                                            filteredCDRs.
                                                                SkipTakeFilter(filters.Offset,
                                                                                filters.Limit).
                                                                Select(cdr => cdr.ToJSON(
                                                                                  CustomCDRSerializer,
                                                                                  CustomCDRTokenSerializer,
                                                                                  CustomCDRLocationSerializer,
                                                                                  CustomEVSEEnergyMeterSerializer,
                                                                                  CustomTransparencySoftwareSerializer,
                                                                                  CustomTariffSerializer,
                                                                                  CustomDisplayTextSerializer,
                                                                                  CustomPriceSerializer,
                                                                                  CustomPriceLimitSerializer,
                                                                                  CustomTariffElementSerializer,
                                                                                  CustomPriceComponentSerializer,
                                                                                  CustomTaxAmountSerializer,
                                                                                  CustomTariffRestrictionsSerializer,
                                                                                  CustomEnergyMixSerializer,
                                                                                  CustomEnergySourceSerializer,
                                                                                  CustomEnvironmentalImpactSerializer,
                                                                                  CustomChargingPeriodSerializer,
                                                                                  CustomCDRDimensionSerializer,
                                                                                  CustomSignedDataSerializer,
                                                                                  CustomSignedValueSerializer
                                                                              ))
                                                        ),
                                HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                    HTTPStatusCode             = HTTPStatusCode.OK,
                                    AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.POST, HTTPMethod.DELETE ],
                                    AccessControlAllowHeaders  = [ "Authorization" ]
                                    //LastModified               = ?
                                }.
                                Set("X-Total-Count", allCDRs.Length)
                                // X-Limit               The maximum number of objects that the server WILL return.
                                // Link                  Link to the 'next' page should be provided when this is NOT the last page.
                        });

                });

            #endregion

            #region POST     ~/cdrs                                 <= Unclear if this URL is correct!

            CommonAPI.AddOCPIMethod(

                HTTPMethod.POST,
                URLPathPrefix + "cdrs",
                HTTPEvents.PostCDRHTTPRequest,
                HTTPEvents.PostCDRHTTPResponse,
                async request => {

                    #region Check access token

                    if (request.LocalAccessInfo.IsNot(Role.CPO) ||
                        request.LocalAccessInfo?.Status != AccessStatus.ALLOWED)
                    {

                        return new OCPIResponse.Builder(request) {
                                    StatusCode           = StatusCode.ClientErrors.GenericClientError,
                                    StatusMessage        = "Invalid or blocked access token!",
                                    HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                        HTTPStatusCode             = HTTPStatusCode.Forbidden,
                                        AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.POST, HTTPMethod.DELETE ],
                                        AccessControlAllowHeaders  = [ "Authorization" ]
                                    }
                                };

                    }

                    #endregion

                    #region Check party identification

                    //if (!request.ParsePartyId(CommonAPI,
                    //                          out var partyId,
                    //                          out var ocpiResponseBuilder))
                    //{
                    //    return ocpiResponseBuilder;
                    //}

                    #endregion

                    #region Parse newCDR JSON

                    if (!request.TryParseJObjectRequestBody(out var jsonCDR, out var ocpiResponseBuilder))
                        return ocpiResponseBuilder;

                    if (!CDR.TryParse(jsonCDR,
                                      out var newCDR,
                                      out var errorResponse
                                      //partyId.Value.CountryCode,
                                      //partyId.Value.Party
                                      ))
                    {

                        return new OCPIResponse.Builder(request) {
                                    StatusCode           = StatusCode.ClientErrors.InvalidOrMissingParameters,
                                    StatusMessage        = "Could not parse the given charge detail record JSON: " + errorResponse,
                                    HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                        HTTPStatusCode             = HTTPStatusCode.BadRequest,
                                        AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.POST, HTTPMethod.DELETE ],
                                        AccessControlAllowHeaders  = [ "Authorization" ]
                                    }
                                };

                    }

                    #endregion


                    #region Send OnPostCDRRequest event

                    var startTime  = Timestamp.Now;
                    var stopwatch  = Stopwatch.StartNew();

                    Counters.PostCDR.IncRequests_OK();

                    await LogEvent(
                              OnPostCDRRequest,
                              loggingDelegate => loggingDelegate.Invoke(
                                  startTime,
                                  this,
                                  request.HTTPRequest.EventTrackingId,
                                  request.CPOId?.CountryCode,
                                  request.CPOId?.PartyId,
                                  request.To?.   CountryCode,
                                  request.To?.   PartyId,

                                  newCDR,

                                  request.HTTPRequest.CancellationToken
                              )
                          );

                    #endregion


                    //ToDo: How do we verify, that this CPO does not send CDRs for other CPOs?


                    // ToDo: What kind of error might happen here?
                    var addResult    = await CommonAPI.AddCDR(newCDR);

                                       // ~/cdrs/{country_code}/{party_id}/{cdrId}
                    var cdrLocation  = Hermod.Location.From(
                                           URLPathPrefix + "cdrs" +
                                           newCDR.CountryCode.ToString() +
                                           newCDR.PartyId.    ToString() +
                                           newCDR.Id.         ToString()
                                       );


                    #region Send OnPostCDRResponse event

                    var endTime = Timestamp.Now;
                    stopwatch.Stop();

                    await LogEvent(
                              OnPostCDRResponse,
                              loggingDelegate => loggingDelegate.Invoke(
                                  endTime,
                                  this,
                                  request.HTTPRequest.EventTrackingId,
                                  request.CPOId?.CountryCode,
                                  request.CPOId?.PartyId,
                                  request.To?.   CountryCode,
                                  request.To?.   PartyId,

                                  newCDR,

                                  cdrLocation,
                                  stopwatch.Elapsed,
                                  request.HTTPRequest.CancellationToken
                              )
                          );

                    #endregion


                    // https://github.com/ocpi/ocpi/blob/release-2.3.0-bugfixes/mod_cdrs.asciidoc#mod_cdrs_post_method
                    // The response should contain the URL to the just created CDR object in the eMSP’s system.
                    //
                    // Parameter    Location
                    // Datatype     URL
                    // Required     yes
                    // Description  URL to the newly created CDR in the eMSP’s system, can be used by the CPO system to perform a GET on the same CDR.
                    // Example      https://www.server.com/ocpi/emsp/2.3.0/cdrs/123456

                    if (addResult.IsSuccess)
                        return new OCPIResponse.Builder(request) {
                                   StatusCode           = StatusCode.Success,
                                   StatusMessage        = "Hello world!",
                                   Data                 = newCDR.ToJSON(
                                                              CustomCDRSerializer,
                                                              CustomCDRTokenSerializer,
                                                              CustomCDRLocationSerializer,
                                                              CustomEVSEEnergyMeterSerializer,
                                                              CustomTransparencySoftwareSerializer,
                                                              CustomTariffSerializer,
                                                              CustomDisplayTextSerializer,
                                                              CustomPriceSerializer,
                                                              CustomPriceLimitSerializer,
                                                              CustomTariffElementSerializer,
                                                              CustomPriceComponentSerializer,
                                                              CustomTaxAmountSerializer,
                                                              CustomTariffRestrictionsSerializer,
                                                              CustomEnergyMixSerializer,
                                                              CustomEnergySourceSerializer,
                                                              CustomEnvironmentalImpactSerializer,
                                                              CustomChargingPeriodSerializer,
                                                              CustomCDRDimensionSerializer,
                                                              CustomSignedDataSerializer,
                                                              CustomSignedValueSerializer
                                                          ),
                                   HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                       HTTPStatusCode             = HTTPStatusCode.Created,
                                       Location                   = cdrLocation,
                                       AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.POST, HTTPMethod.DELETE ],
                                       AccessControlAllowHeaders  = [ "Authorization" ],
                                       LastModified               = newCDR.LastUpdated,
                                       ETag                       = newCDR.ETag
                                   }
                               };

                    return new OCPIResponse.Builder(request) {
                               StatusCode           = StatusCode.ClientErrors.GenericClientError,
                               StatusMessage        = addResult.ErrorResponse,
                               Data                 = newCDR.ToJSON(
                                                          CustomCDRSerializer,
                                                          CustomCDRTokenSerializer,
                                                          CustomCDRLocationSerializer,
                                                          CustomEVSEEnergyMeterSerializer,
                                                          CustomTransparencySoftwareSerializer,
                                                          CustomTariffSerializer,
                                                          CustomDisplayTextSerializer,
                                                          CustomPriceSerializer,
                                                          CustomPriceLimitSerializer,
                                                          CustomTariffElementSerializer,
                                                          CustomPriceComponentSerializer,
                                                          CustomTaxAmountSerializer,
                                                          CustomTariffRestrictionsSerializer,
                                                          CustomEnergyMixSerializer,
                                                          CustomEnergySourceSerializer,
                                                          CustomEnvironmentalImpactSerializer,
                                                          CustomChargingPeriodSerializer,
                                                          CustomCDRDimensionSerializer,
                                                          CustomSignedDataSerializer,
                                                          CustomSignedValueSerializer
                                                      ),
                               HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                   HTTPStatusCode             = HTTPStatusCode.BadRequest,
                                   AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.POST, HTTPMethod.DELETE ],
                                   AccessControlAllowHeaders  = [ "Authorization" ]
                               }
                           };

                });

            #endregion

            #region DELETE   ~/cdrs                                     [NonStandard]

            CommonAPI.AddOCPIMethod(

                HTTPMethod.DELETE,
                URLPathPrefix + "cdrs",
                HTTPEvents.DeleteCDRsHTTPRequest,
                HTTPEvents.DeleteCDRsHTTPResponse,
                async request => {

                    #region Check access token

                    if (request.LocalAccessInfo.IsNot(Role.CPO) ||
                        request.LocalAccessInfo?.Status != AccessStatus.ALLOWED)
                    {

                        return new OCPIResponse.Builder(request) {
                                    StatusCode           = StatusCode.ClientErrors.GenericClientError,
                                    StatusMessage        = "Invalid or blocked access token!",
                                    HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                        HTTPStatusCode             = HTTPStatusCode.Forbidden,
                                        AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET ],
                                        AccessControlAllowHeaders  = [ "Authorization" ]
                                    }
                                };

                    }

                    #endregion


                    foreach (var role in request.LocalAccessInfo.Roles)
                        await CommonAPI.RemoveAllCDRs(role.PartyId);


                    return new OCPIResponse.Builder(request) {
                                StatusCode           = StatusCode.Success,
                                StatusMessage        = "Hello world!",
                                HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                    HTTPStatusCode             = HTTPStatusCode.OK,
                                    AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.POST, HTTPMethod.DELETE ],
                                    AccessControlAllowHeaders  = [ "Authorization" ]
                                }
                            };

                });

            #endregion

            #region DELETE   ~/cdrs/{country_code}/{party_id}           [NonStandard]

            CommonAPI.AddOCPIMethod(

                HTTPMethod.DELETE,
                URLPathPrefix + "cdrs/{country_code}/{party_id}",
                HTTPEvents.DeleteCDRsHTTPRequest,
                HTTPEvents.DeleteCDRsHTTPResponse,
                async request => {

                    #region Check access token

                    if (request.LocalAccessInfo.IsNot(Role.CPO) ||
                        request.LocalAccessInfo?.Status != AccessStatus.ALLOWED)
                    {

                        return new OCPIResponse.Builder(request) {
                                    StatusCode           = StatusCode.ClientErrors.GenericClientError,
                                    StatusMessage        = "Invalid or blocked access token!",
                                    HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                        HTTPStatusCode             = HTTPStatusCode.Forbidden,
                                        AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET ],
                                        AccessControlAllowHeaders  = [ "Authorization" ]
                                    }
                                };

                    }

                    #endregion

                    #region Check party identification

                    if (!request.ParsePartyId(CommonAPI,
                                              out var partyId,
                                              out var ocpiResponseBuilder))
                    {
                        return ocpiResponseBuilder;
                    }

                    #endregion


                    await CommonAPI.RemoveAllCDRs(partyId.Value);


                    return new OCPIResponse.Builder(request) {
                                StatusCode           = StatusCode.Success,
                                StatusMessage        = "Hello world!",
                                HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                    HTTPStatusCode             = HTTPStatusCode.OK,
                                    AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.POST, HTTPMethod.DELETE ],
                                    AccessControlAllowHeaders  = [ "Authorization" ]
                                }
                            };

                });

            #endregion

            #endregion

            #region ~/cdrs/{country_code}/{party_id}/{cdrId}

            #region OPTIONS  ~/cdrs/{country_code}/{party_id}/{cdrId}    [NonStandard]

            CommonAPI.AddOCPIMethod(

                HTTPMethod.OPTIONS,
                URLPathPrefix + "cdrs/{country_code}/{party_id}/{cdrId}",
                request =>

                    Task.FromResult(
                        new OCPIResponse.Builder(request) {
                               HTTPResponseBuilder = new HTTPResponse.Builder(request.HTTPRequest) {
                                   HTTPStatusCode             = HTTPStatusCode.OK,
                                   Allow                      = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.DELETE ],
                                   AcceptPatch                = [ HTTPContentType.Application.JSONMergePatch_UTF8 ],
                                   AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.DELETE ],
                                   AccessControlAllowHeaders  = [ "Authorization" ]
                               }
                        })

            );

            #endregion

            #region GET      ~/cdrs/{country_code}/{party_id}/{cdrId}       // The concrete URL is not specified by OCPI! m(

            CommonAPI.AddOCPIMethod(

                HTTPMethod.GET,
                URLPathPrefix + "cdrs/{country_code}/{party_id}/{cdrId}",
                HTTPEvents.GetCDRHTTPRequest,
                HTTPEvents.GetCDRHTTPResponse,
                request => {

                    #region Check access token

                    if (request.LocalAccessInfo.IsNot(Role.CPO) ||
                        request.LocalAccessInfo?.Status != AccessStatus.ALLOWED)
                    {

                        return Task.FromResult(
                            new OCPIResponse.Builder(request) {
                                StatusCode           = StatusCode.ClientErrors.GenericClientError,
                                StatusMessage        = "Invalid or blocked access token!",
                                HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                    HTTPStatusCode             = HTTPStatusCode.Forbidden,
                                    AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.DELETE ],
                                    AccessControlAllowHeaders  = [ "Authorization" ]
                                }
                            });

                    }

                    #endregion

                    #region Check existing CDR

                    if (!request.ParseMandatoryCDR(CommonAPI,
                                                   out var countryCode,
                                                   out var partyId,
                                                   out var cdrId,
                                                   out var cdr,
                                                   out var ocpiResponseBuilder))
                    {
                        return Task.FromResult(ocpiResponseBuilder);
                    }

                    #endregion


                    return Task.FromResult(
                        new OCPIResponse.Builder(request) {
                                StatusCode           = StatusCode.Success,
                                StatusMessage        = "Hello world!",
                                Data                 = cdr.ToJSON(
                                                           CustomCDRSerializer,
                                                           CustomCDRTokenSerializer,
                                                           CustomCDRLocationSerializer,
                                                           CustomEVSEEnergyMeterSerializer,
                                                           CustomTransparencySoftwareSerializer,
                                                           CustomTariffSerializer,
                                                           CustomDisplayTextSerializer,
                                                           CustomPriceSerializer,
                                                           CustomPriceLimitSerializer,
                                                           CustomTariffElementSerializer,
                                                           CustomPriceComponentSerializer,
                                                           CustomTaxAmountSerializer,
                                                           CustomTariffRestrictionsSerializer,
                                                           CustomEnergyMixSerializer,
                                                           CustomEnergySourceSerializer,
                                                           CustomEnvironmentalImpactSerializer,
                                                           CustomChargingPeriodSerializer,
                                                           CustomCDRDimensionSerializer,
                                                           CustomSignedDataSerializer,
                                                           CustomSignedValueSerializer
                                                       ),
                                HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                    HTTPStatusCode             = HTTPStatusCode.OK,
                                    AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.DELETE ],
                                    AccessControlAllowHeaders  = [ "Authorization" ],
                                    LastModified               = cdr.LastUpdated,
                                    ETag                       = cdr.ETag
                                }
                        });

                });

            #endregion

            #region DELETE   ~/cdrs/{country_code}/{party_id}/{cdrId}    [NonStandard]

            CommonAPI.AddOCPIMethod(

                HTTPMethod.DELETE,
                URLPathPrefix + "cdrs/{country_code}/{party_id}/{cdrId}",
                HTTPEvents.DeleteCDRHTTPRequest,
                HTTPEvents.DeleteCDRHTTPResponse,
                async request => {

                    #region Check access token

                    if (request.LocalAccessInfo.IsNot(Role.CPO) ||
                        request.LocalAccessInfo?.Status != AccessStatus.ALLOWED)
                    {

                        return new OCPIResponse.Builder(request) {
                                   StatusCode           = StatusCode.ClientErrors.GenericClientError,
                                   StatusMessage        = "Invalid or blocked access token!",
                                   HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                       HTTPStatusCode             = HTTPStatusCode.Forbidden,
                                       AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.DELETE ],
                                       AccessControlAllowHeaders  = [ "Authorization" ]
                                   }
                               };

                    }

                    #endregion

                    #region Check existing CDR

                    if (!request.ParseMandatoryCDR(CommonAPI,
                                                   out var countryCode,
                                                   out var partyId,
                                                   out var cdrId,
                                                   out var existingCDR,
                                                   out var ocpiResponseBuilder))
                    {
                        return ocpiResponseBuilder;
                    }

                    #endregion


                    //ToDo: await...
                    await CommonAPI.RemoveCDR(existingCDR);


                    return new OCPIResponse.Builder(request) {
                               StatusCode           = StatusCode.Success,
                               StatusMessage        = "Hello world!",
                               Data                 = existingCDR.ToJSON(
                                                          CustomCDRSerializer,
                                                          CustomCDRTokenSerializer,
                                                          CustomCDRLocationSerializer,
                                                          CustomEVSEEnergyMeterSerializer,
                                                          CustomTransparencySoftwareSerializer,
                                                          CustomTariffSerializer,
                                                          CustomDisplayTextSerializer,
                                                          CustomPriceSerializer,
                                                          CustomPriceLimitSerializer,
                                                          CustomTariffElementSerializer,
                                                          CustomPriceComponentSerializer,
                                                          CustomTaxAmountSerializer,
                                                          CustomTariffRestrictionsSerializer,
                                                          CustomEnergyMixSerializer,
                                                          CustomEnergySourceSerializer,
                                                          CustomEnvironmentalImpactSerializer,
                                                          CustomChargingPeriodSerializer,
                                                          CustomCDRDimensionSerializer,
                                                          CustomSignedDataSerializer,
                                                          CustomSignedValueSerializer
                                                      ),
                               HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                   HTTPStatusCode             = HTTPStatusCode.OK,
                                   AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.DELETE ],
                                   AccessControlAllowHeaders  = [ "Authorization" ],
                                   LastModified               = existingCDR.LastUpdated,
                                   ETag                       = existingCDR.ETag
                               }
                           };

                });

            #endregion

            #endregion



            #region ~/tokens

            #region OPTIONS  ~/tokens

            // https://example.com/ocpi/2.2/cpo/tokens/?date_from=2019-01-28T12:00:00&date_to=2019-01-29T12:00:00&offset=50&limit=100
            CommonAPI.AddOCPIMethod(

                HTTPMethod.OPTIONS,
                URLPathPrefix + "tokens",
                request =>

                    Task.FromResult(
                        new OCPIResponse.Builder(request) {
                               HTTPResponseBuilder = new HTTPResponse.Builder(request.HTTPRequest) {
                                   HTTPStatusCode              = HTTPStatusCode.OK,
                                   Allow                       = [ HTTPMethod.OPTIONS, HTTPMethod.GET ],
                                   AccessControlAllowMethods   = [ HTTPMethod.OPTIONS, HTTPMethod.GET ],
                                   AccessControlAllowHeaders   = [ "Authorization" ],
                                   AccessControlExposeHeaders  = [ HTTPHeaders.X_Request_ID, HTTPHeaders.X_Correlation_ID, "Link", "X-Total-Count", "X-Filtered-Count" ]
                               }
                        })

            );

            #endregion

            #region GET      ~/tokens

            // https://example.com/ocpi/2.2/cpo/tokens/?date_from=2019-01-28T12:00:00&date_to=2019-01-29T12:00:00&offset=50&limit=100
            CommonAPI.AddOCPIMethod(

                HTTPMethod.GET,
                URLPathPrefix + "tokens",
                HTTPEvents.GetTokensHTTPRequest,
                HTTPEvents.GetTokensHTTPResponse,
                request => {

                    #region Check access token

                    if (request.LocalAccessInfo.IsNot(Role.CPO) ||
                        request.LocalAccessInfo?.Status != AccessStatus.ALLOWED)
                    {

                        return Task.FromResult(
                            new OCPIResponse.Builder(request) {
                                StatusCode           = StatusCode.ClientErrors.GenericClientError,
                                StatusMessage        = "Invalid or blocked access token!",
                                HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                    HTTPStatusCode             = HTTPStatusCode.Forbidden,
                                    AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET ],
                                    AccessControlAllowHeaders  = [ "Authorization" ]
                                }
                            });

                    }

                    #endregion


                    var filters              = request.GetDateAndPaginationFilters();

                    var allTokenStatus       = CommonAPI.GetTokenStatus().ToArray();

                    var filteredTokenStatus  = allTokenStatus.Where(tokenStatus => !filters.From.HasValue || tokenStatus.Token.LastUpdated >  filters.From.Value).
                                                              Where(tokenStatus => !filters.To.  HasValue || tokenStatus.Token.LastUpdated <= filters.To.  Value).
                                                              ToArray();


                    return Task.FromResult(
                        new OCPIResponse.Builder(request) {
                               StatusCode           = StatusCode.Success,
                               StatusMessage        = "Hello world!",
                               Data                 = new JArray(
                                                          filteredTokenStatus.SkipTakeFilter(filters.Offset,
                                                                                             filters.Limit).
                                                                              Select        (tokenStatus => tokenStatus.Token.ToJSON(
                                                                                                                CustomTokenSerializer,
                                                                                                                CustomEnergyContractSerializer
                                                                                                            ))
                                                      ),
                               HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                   HTTPStatusCode             = HTTPStatusCode.OK,
                                   AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET, HTTPMethod.POST ],
                                   AccessControlAllowHeaders  = [ "Authorization" ]
                                   //LastModified               = ?
                               }.
                               Set("X-Total-Count", allTokenStatus.Length)
                               // X-Limit               The maximum number of objects that the server WILL return.
                               // Link                  Link to the 'next' page should be provided when this is NOT the last page.
                        });

                }
            );

            #endregion

            #endregion

            #region ~/tokens/{token_id}/authorize

            #region OPTIONS  ~/tokens/{token_id}/authorize

            CommonAPI.AddOCPIMethod(

                HTTPMethod.OPTIONS,
                URLPathPrefix + "tokens/{token_id}/authorize",
                request =>

                    Task.FromResult(
                        new OCPIResponse.Builder(request) {
                               HTTPResponseBuilder = new HTTPResponse.Builder(request.HTTPRequest) {
                                   HTTPStatusCode             = HTTPStatusCode.OK,
                                   Allow                      = [ HTTPMethod.OPTIONS, HTTPMethod.POST ],
                                   AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.POST ],
                                   AccessControlAllowHeaders  = [ "Authorization" ]
                               }
                        })

            );

            #endregion

            #region POST     ~/tokens/{token_id}/authorize?type=RFID

            // A real-time authorization request
            // https://example.com/ocpi/2.2/emsp/tokens/012345678/authorize?type=RFID
            // curl -X POST http://127.0.0.1:3000/2.2/emsp/tokens/012345678/authorize?type=RFID
            CommonAPI.AddOCPIMethod(

                HTTPMethod.POST,
                URLPathPrefix + "tokens/{token_id}/authorize",
                HTTPEvents.PostTokenHTTPRequest,
                HTTPEvents.PostTokenHTTPResponse,
                async request => {

                    #region Check access token

                    if (request.LocalAccessInfo.IsNot(Role.CPO) ||
                        request.LocalAccessInfo?.Status != AccessStatus.ALLOWED)
                    {

                        return new OCPIResponse.Builder(request) {
                                   StatusCode           = StatusCode.ClientErrors.GenericClientError,
                                   StatusMessage        = "Invalid or blocked access token!",
                                   HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                       HTTPStatusCode             = HTTPStatusCode.Forbidden,
                                       AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET ],
                                       AccessControlAllowHeaders  = [ "Authorization" ]
                                   }
                               };

                    }

                    #endregion

                    #region Check TokenId URI parameter

                    if (!request.ParseTokenId(out var tokenId,
                                              out var ocpiResponseBuilder))
                    {

                        Counters.PostToken.IncRequests_Error();

                        return ocpiResponseBuilder;

                    }

                    #endregion

                    var requestedTokenType = request.QueryString.Map("type", TokenType.TryParse) ?? TokenType.RFID;  // "Default if omitted: RFID"

                    #region Parse optional LocationReference JSON

                    LocationReference? locationReference = null;

                    if (request.TryParseJObjectRequestBody(out var locationReferenceJSON,
                                                           out ocpiResponseBuilder,
                                                           AllowEmptyHTTPBody: true))
                    {

                        if (!LocationReference.TryParse(locationReferenceJSON,
                                                        out var _locationReference,
                                                        out var errorResponse))
                        {

                            Counters.PostToken.IncRequests_Error();

                            return new OCPIResponse.Builder(request) {
                                   StatusCode           = StatusCode.ClientErrors.InvalidOrMissingParameters,
                                   StatusMessage        = "Could not parse the given location reference JSON: " + errorResponse,
                                   HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                       HTTPStatusCode             = HTTPStatusCode.BadRequest,
                                       AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.POST ],
                                       AccessControlAllowHeaders  = [ "Authorization" ]
                                   }
                               };

                        }

                        locationReference = _locationReference;

                    }

                    #endregion


                    var authorization = await AuthorizeToken(
                                                  request.From,
                                                  request.To,
                                                  request.CPOId.HasValue
                                                      ? Party_Idv3.From(request.CPOId.Value.CountryCode, request.CPOId.Value.PartyId)
                                                      : null,
                                                  request.LocalAccessInfo?.Roles.Where(role => role.Role == Role.CPO).Select(role => role.PartyId) ?? [],
                                                  tokenId.Value,
                                                  requestedTokenType,
                                                  locationReference,
                                                  request.HTTPRequest.EventTrackingId,
                                                  request.HTTPRequest.CancellationToken
                                              );

                    #region An unknown token

                    if (authorization.AuthorizationInfo is null)
                        return new OCPIResponse.Builder(request) {
                                   StatusCode           = StatusCode.ClientErrors.UnknownToken,
                                   StatusMessage        = "Unknown token!",
                                   HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                       HTTPStatusCode             = HTTPStatusCode.NotFound,
                                       AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.POST ],
                                       AccessControlAllowHeaders  = [ "Authorization" ]
                                   }
                               };

                    #endregion

                    #region A location or EVSEs this EMSP does not know

                    if (authorization.InvalidParameters is not null)
                        return new OCPIResponse.Builder(request) {
                                   StatusCode           = StatusCode.ClientErrors.InvalidOrMissingParameters,
                                   StatusMessage        = authorization.InvalidParameters,
                                   Data                 = authorization.AuthorizationInfo.ToJSON(
                                                              CustomAuthorizationInfoSerializer,
                                                              CustomTokenSerializer,
                                                              CustomLocationReferenceSerializer,
                                                              CustomDisplayTextSerializer
                                                          ),
                                   HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                       HTTPStatusCode             = HTTPStatusCode.NotFound,
                                       AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.POST ],
                                       AccessControlAllowHeaders  = [ "Authorization" ]
                                   }
                               };

                    #endregion

                    var authorizationInfo2 = authorization.AuthorizationInfo;


                    return new OCPIResponse.Builder(request) {
                               StatusCode           = StatusCode.Success,
                               StatusMessage        = "Hello world!",
                               Data                 = authorizationInfo2.ToJSON(
                                                          CustomAuthorizationInfoSerializer,
                                                          CustomTokenSerializer,
                                                          CustomLocationReferenceSerializer,
                                                          CustomDisplayTextSerializer
                                                      ),
                               HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                   HTTPStatusCode             = HTTPStatusCode.OK,
                                   AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.POST ],
                                   AccessControlAllowHeaders  = [ "Authorization" ]
                               }
                           };

                }
            );

            #endregion

            #endregion



            // {booking_endpoint_url}/{country_code}/{party_id}/{booking_id}
            // GET, PUT, PATCH

            // {booking_endpoint_url}/{country_code}/{party_id}/booking_locations/{booking_location_id}
            // GET, PUT, PATCH

            // {booking_endpoint_url}/{country_code}/{party_id}/booking_locations/{booking_location_id}/{calendar_id}
            // GET, PUT, PATCH


            // Command result callbacks

            #region ~/commands/RESERVE_NOW/{command_id}

            #region OPTIONS  ~/commands/RESERVE_NOW/{command_id}

            CommonAPI.AddOCPIMethod(

                HTTPMethod.OPTIONS,
                URLPathPrefix + "commands/RESERVE_NOW/{command_id}",
                request =>

                    Task.FromResult(
                        new OCPIResponse.Builder(request) {
                            HTTPResponseBuilder = new HTTPResponse.Builder(request.HTTPRequest) {
                                HTTPStatusCode             = HTTPStatusCode.OK,
                                AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.POST ],
                                AccessControlAllowHeaders  = [ "Authorization" ]
                            }
                        })

                );

            #endregion

            #region POST     ~/commands/RESERVE_NOW/{command_id}

            CommonAPI.AddOCPIMethod(

                HTTPMethod.POST,
                URLPathPrefix + "commands/RESERVE_NOW/{command_id}",
                HTTPEvents.ReserveNowCallbackHTTPRequest,
                HTTPEvents.ReserveNowCallbackHTTPResponse,
                request => {

                    #region Check access token

                    if (request.RemoteParty is null ||
                        request.LocalAccessInfo?.Status != AccessStatus.ALLOWED)
                    {
                        return Task.FromResult(
                                   new OCPIResponse.Builder(request) {
                                       StatusCode           = StatusCode.ClientErrors.GenericClientError,
                                       StatusMessage        = "Invalid or blocked access token!",
                                       HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                           HTTPStatusCode             = HTTPStatusCode.Forbidden,
                                           AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.POST ],
                                           AccessControlAllowHeaders  = [ "Authorization" ]
                                       }
                                   }
                               );
                    }

                    #endregion

                    #region Check command identification

                    if (!request.ParseCommandId(CommonAPI,
                                                out var commandId,
                                                out var ocpiResponseBuilder))
                    {
                        return Task.FromResult(ocpiResponseBuilder);
                    }

                    #endregion

                    #region Parse command result JSON

                    if (!request.TryParseJObjectRequestBody(out var json, out ocpiResponseBuilder))
                        return Task.FromResult(ocpiResponseBuilder);

                    if (!CommandResult.TryParse(json,
                                                out var commandResult,
                                                out var errorResponse))
                    {

                        return Task.FromResult(
                                    new OCPIResponse.Builder(request) {
                                        StatusCode           = StatusCode.ClientErrors.InvalidOrMissingParameters,
                                        StatusMessage        = "Could not parse the given 'RESERVE NOW' command result JSON: " + errorResponse,
                                        HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                            HTTPStatusCode             = HTTPStatusCode.BadRequest,
                                            AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.POST ],
                                            AccessControlAllowHeaders  = [ "Authorization" ]
                                        }
                                    }
                                );

                    }

                    #endregion


                    // A result is taken from the party the command went to alone,
                    // and only for a command of its own kind: for any other the
                    // command is as unknown as one never sent.
                    if (CommonAPI.CommandValueStore.TryGetValue(commandId.Value, out var commandValues) &&
                        commandValues.Command is ReserveNowCommand &&
                        commandValues.IsAnsweredBy(request.RemoteParty.Id))
                    {

                        commandValues.Result = commandResult;

                        return Task.FromResult(
                                    new OCPIResponse.Builder(request) {
                                        StatusCode           = StatusCode.Success,
                                        HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                            HTTPStatusCode             = HTTPStatusCode.Accepted,
                                            AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.POST ],
                                            AccessControlAllowHeaders  = [ "Authorization" ]
                                        }
                                    }
                                );

                    }

                    return Task.FromResult(
                                new OCPIResponse.Builder(request) {
                                    StatusCode           = StatusCode.ClientErrors.GenericClientError,
                                    StatusMessage        = "Unknown 'RESERVE NOW' command identification!",
                                    HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                        HTTPStatusCode             = HTTPStatusCode.OK,
                                        AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.POST ],
                                        AccessControlAllowHeaders  = [ "Authorization" ]
                                    }
                                }
                            );

                });

            #endregion

            #endregion

            #region ~/commands/CANCEL_RESERVATION/{command_id}

            #region OPTIONS  ~/commands/CANCEL_RESERVATION/{command_id}

            CommonAPI.AddOCPIMethod(

                HTTPMethod.OPTIONS,
                URLPathPrefix + "commands/CANCEL_RESERVATION/{command_id}",
                request =>

                    Task.FromResult(
                        new OCPIResponse.Builder(request) {
                            HTTPResponseBuilder = new HTTPResponse.Builder(request.HTTPRequest) {
                                HTTPStatusCode             = HTTPStatusCode.OK,
                                AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.POST ],
                                AccessControlAllowHeaders  = [ "Authorization" ]
                            }
                        })

            );

            #endregion

            #region POST     ~/commands/CANCEL_RESERVATION/{command_id}

            CommonAPI.AddOCPIMethod(

                HTTPMethod.POST,
                URLPathPrefix + "commands/CANCEL_RESERVATION/{command_id}",
                HTTPEvents.CancelReservationCallbackHTTPRequest,
                HTTPEvents.CancelReservationCallbackHTTPResponse,
                request => {

                    #region Check access token

                    if (request.RemoteParty is null ||
                        request.LocalAccessInfo?.Status != AccessStatus.ALLOWED)
                    {
                        return Task.FromResult(
                                   new OCPIResponse.Builder(request) {
                                       StatusCode           = StatusCode.ClientErrors.GenericClientError,
                                       StatusMessage        = "Invalid or blocked access token!",
                                       HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                           HTTPStatusCode             = HTTPStatusCode.Forbidden,
                                           AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.POST ],
                                           AccessControlAllowHeaders  = [ "Authorization" ]
                                       }
                                   }
                               );
                    }

                    #endregion

                    #region Check command identification

                    if (!request.ParseCommandId(CommonAPI,
                                                out var commandId,
                                                out var ocpiResponseBuilder))
                    {
                        return Task.FromResult(ocpiResponseBuilder);
                    }

                    #endregion

                    #region Parse command result JSON

                    if (!request.TryParseJObjectRequestBody(out var json, out ocpiResponseBuilder))
                        return Task.FromResult(ocpiResponseBuilder);

                    if (!CommandResult.TryParse(json,
                                                out var commandResult,
                                                out var errorResponse))
                    {

                        return Task.FromResult(
                                    new OCPIResponse.Builder(request) {
                                        StatusCode           = StatusCode.ClientErrors.InvalidOrMissingParameters,
                                        StatusMessage        = "Could not parse the given 'CANCEL RESERVATION' command result JSON: " + errorResponse,
                                        HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                            HTTPStatusCode             = HTTPStatusCode.BadRequest,
                                            AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.POST ],
                                            AccessControlAllowHeaders  = [ "Authorization" ]
                                        }
                                    }
                                );

                    }

                    #endregion


                    // A result is taken from the party the command went to alone,
                    // and only for a command of its own kind: for any other the
                    // command is as unknown as one never sent.
                    if (CommonAPI.CommandValueStore.TryGetValue(commandId.Value, out var commandValues) &&
                        commandValues.Command is CancelReservationCommand &&
                        commandValues.IsAnsweredBy(request.RemoteParty.Id))
                    {

                        commandValues.Result = commandResult;

                        return Task.FromResult(
                                    new OCPIResponse.Builder(request) {
                                        StatusCode           = StatusCode.Success,
                                        HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                            HTTPStatusCode             = HTTPStatusCode.Accepted,
                                            AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.POST ],
                                            AccessControlAllowHeaders  = [ "Authorization" ]
                                        }
                                    }
                                );

                    }

                    return Task.FromResult(
                                new OCPIResponse.Builder(request) {
                                    StatusCode           = StatusCode.ClientErrors.GenericClientError,
                                    StatusMessage        = "Unknown 'CANCEL RESERVATION' command identification!",
                                    HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                        HTTPStatusCode             = HTTPStatusCode.OK,
                                        AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.POST ],
                                        AccessControlAllowHeaders  = [ "Authorization" ]
                                    }
                                }
                            );

                });

            #endregion

            #endregion

            #region ~/commands/START_SESSION/{command_id}

            #region OPTIONS  ~/commands/START_SESSION/{command_id}

            CommonAPI.AddOCPIMethod(

                HTTPMethod.OPTIONS,
                URLPathPrefix + "commands/START_SESSION/{command_id}",
                request =>

                    Task.FromResult(
                        new OCPIResponse.Builder(request) {
                            HTTPResponseBuilder = new HTTPResponse.Builder(request.HTTPRequest) {
                                HTTPStatusCode             = HTTPStatusCode.OK,
                                AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.POST ],
                                AccessControlAllowHeaders  = [ "Authorization" ]
                            }
                        })

            );

            #endregion

            #region POST     ~/commands/START_SESSION/{command_id}

            CommonAPI.AddOCPIMethod(

                HTTPMethod.POST,
                URLPathPrefix + "commands/START_SESSION/{command_id}",
                HTTPEvents.StartSessionCallbackHTTPRequest,
                HTTPEvents.StartSessionCallbackHTTPResponse,
                request => {

                    #region Check access token

                    if (request.RemoteParty is null ||
                        request.LocalAccessInfo?.Status != AccessStatus.ALLOWED)
                    {
                        return Task.FromResult(
                                   new OCPIResponse.Builder(request) {
                                       StatusCode           = StatusCode.ClientErrors.GenericClientError,
                                       StatusMessage        = "Invalid or blocked access token!",
                                       HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                           HTTPStatusCode             = HTTPStatusCode.Forbidden,
                                           AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.POST ],
                                           AccessControlAllowHeaders  = [ "Authorization" ]
                                       }
                                   }
                               );
                    }

                    #endregion

                    #region Check command identification

                    if (!request.ParseCommandId(CommonAPI,
                                                out var commandId,
                                                out var ocpiResponseBuilder))
                    {
                        return Task.FromResult(ocpiResponseBuilder);
                    }

                    #endregion

                    #region Parse command result JSON

                    if (!request.TryParseJObjectRequestBody(out var json, out ocpiResponseBuilder))
                        return Task.FromResult(ocpiResponseBuilder);

                    if (!CommandResult.TryParse(json,
                                                out var commandResult,
                                                out var errorResponse))
                    {

                        return Task.FromResult(
                                    new OCPIResponse.Builder(request) {
                                        StatusCode           = StatusCode.ClientErrors.InvalidOrMissingParameters,
                                        StatusMessage        = "Could not parse the given 'START SESSION' command result JSON: " + errorResponse,
                                        HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                            HTTPStatusCode             = HTTPStatusCode.BadRequest,
                                            AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.POST ],
                                            AccessControlAllowHeaders  = [ "Authorization" ]
                                        }
                                    }
                                );

                    }

                    #endregion


                    // A result is taken from the party the command went to alone,
                    // and only for a command of its own kind: for any other the
                    // command is as unknown as one never sent.
                    if (CommonAPI.CommandValueStore.TryGetValue(commandId.Value, out var commandValues) &&
                        commandValues.Command is StartSessionCommand &&
                        commandValues.IsAnsweredBy(request.RemoteParty.Id))
                    {

                        commandValues.Result = commandResult;

                        return Task.FromResult(
                                    new OCPIResponse.Builder(request) {
                                        StatusCode           = StatusCode.Success,
                                        HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                            HTTPStatusCode             = HTTPStatusCode.Accepted,
                                            AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.POST ],
                                            AccessControlAllowHeaders  = [ "Authorization" ]
                                        }
                                    }
                                );

                    }

                    return Task.FromResult(
                                new OCPIResponse.Builder(request) {
                                    StatusCode           = StatusCode.ClientErrors.GenericClientError,
                                    StatusMessage        = "Unknown 'START SESSION' command identification!",
                                    HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                        HTTPStatusCode             = HTTPStatusCode.OK,
                                        AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.POST ],
                                        AccessControlAllowHeaders  = [ "Authorization" ]
                                    }
                                }
                            );

                });

            #endregion

            #endregion

            #region ~/commands/STOP_SESSION/{command_id}

            #region OPTIONS  ~/commands/STOP_SESSION/{command_id}

            CommonAPI.AddOCPIMethod(

                HTTPMethod.OPTIONS,
                URLPathPrefix + "commands/STOP_SESSION/{command_id}",
                request =>

                    Task.FromResult(
                        new OCPIResponse.Builder(request) {
                            HTTPResponseBuilder = new HTTPResponse.Builder(request.HTTPRequest) {
                                HTTPStatusCode             = HTTPStatusCode.OK,
                                AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.POST ],
                                AccessControlAllowHeaders  = [ "Authorization" ]
                            }
                        })

            );

            #endregion

            #region POST     ~/commands/STOP_SESSION/{command_id}

            CommonAPI.AddOCPIMethod(

                HTTPMethod.POST,
                URLPathPrefix + "commands/STOP_SESSION/{command_id}",
                HTTPEvents.StopSessionCallbackHTTPRequest,
                HTTPEvents.StopSessionCallbackHTTPResponse,
                request => {

                    #region Check access token

                    if (request.RemoteParty is null ||
                        request.LocalAccessInfo?.Status != AccessStatus.ALLOWED)
                    {
                        return Task.FromResult(
                                   new OCPIResponse.Builder(request) {
                                       StatusCode           = StatusCode.ClientErrors.GenericClientError,
                                       StatusMessage        = "Invalid or blocked access token!",
                                       HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                           HTTPStatusCode             = HTTPStatusCode.Forbidden,
                                           AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.POST ],
                                           AccessControlAllowHeaders  = [ "Authorization" ]
                                       }
                                   }
                               );
                    }

                    #endregion

                    #region Check command identification

                    if (!request.ParseCommandId(CommonAPI,
                                                out var commandId,
                                                out var ocpiResponseBuilder))
                    {
                        return Task.FromResult(ocpiResponseBuilder);
                    }

                    #endregion

                    #region Parse command result JSON

                    if (!request.TryParseJObjectRequestBody(out var json, out ocpiResponseBuilder))
                        return Task.FromResult(ocpiResponseBuilder);

                    if (!CommandResult.TryParse(json,
                                                out var commandResult,
                                                out var errorResponse))
                    {

                        return Task.FromResult(
                                    new OCPIResponse.Builder(request) {
                                        StatusCode           = StatusCode.ClientErrors.InvalidOrMissingParameters,
                                        StatusMessage        = "Could not parse the given 'STOP SESSION' command result JSON: " + errorResponse,
                                        HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                            HTTPStatusCode             = HTTPStatusCode.BadRequest,
                                            AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.POST ],
                                            AccessControlAllowHeaders  = [ "Authorization" ]
                                        }
                                    }
                                );

                    }

                    #endregion


                    // A result is taken from the party the command went to alone,
                    // and only for a command of its own kind: for any other the
                    // command is as unknown as one never sent.
                    if (CommonAPI.CommandValueStore.TryGetValue(commandId.Value, out var commandValues) &&
                        commandValues.Command is StopSessionCommand &&
                        commandValues.IsAnsweredBy(request.RemoteParty.Id))
                    {

                        commandValues.Result = commandResult;

                        return Task.FromResult(
                                    new OCPIResponse.Builder(request) {
                                        StatusCode           = StatusCode.Success,
                                        HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                            HTTPStatusCode             = HTTPStatusCode.Accepted,
                                            AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.POST ],
                                            AccessControlAllowHeaders  = [ "Authorization" ]
                                        }
                                    }
                                );

                    }

                    return Task.FromResult(
                                new OCPIResponse.Builder(request) {
                                    StatusCode           = StatusCode.ClientErrors.GenericClientError,
                                    StatusMessage        = "Unknown 'STOP SESSION' command identification!",
                                    HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                        HTTPStatusCode             = HTTPStatusCode.OK,
                                        AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.POST ],
                                        AccessControlAllowHeaders  = [ "Authorization" ]
                                    }
                                }
                            );

                });

            #endregion

            #endregion

            #region ~/commands/UNLOCK_CONNECTOR/{command_id}

            #region OPTIONS  ~/commands/UNLOCK_CONNECTOR/{command_id}

            CommonAPI.AddOCPIMethod(

                HTTPMethod.OPTIONS,
                URLPathPrefix + "commands/UNLOCK_CONNECTOR/{command_id}",
                request =>

                    Task.FromResult(
                        new OCPIResponse.Builder(request) {
                            HTTPResponseBuilder = new HTTPResponse.Builder(request.HTTPRequest) {
                                HTTPStatusCode             = HTTPStatusCode.OK,
                                AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.POST ],
                                AccessControlAllowHeaders  = [ "Authorization" ]
                            }
                        })

            );

            #endregion

            #region POST     ~/commands/UNLOCK_CONNECTOR/{command_id}

            CommonAPI.AddOCPIMethod(

                HTTPMethod.POST,
                URLPathPrefix + "commands/UNLOCK_CONNECTOR/{command_id}",
                HTTPEvents.UnlockConnectorCallbackHTTPRequest,
                HTTPEvents.UnlockConnectorCallbackHTTPResponse,
                request => {

                    #region Check access token

                    if (request.RemoteParty is null ||
                        request.LocalAccessInfo?.Status != AccessStatus.ALLOWED)
                    {
                        return Task.FromResult(
                                   new OCPIResponse.Builder(request) {
                                       StatusCode           = StatusCode.ClientErrors.GenericClientError,
                                       StatusMessage        = "Invalid or blocked access token!",
                                       HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                           HTTPStatusCode             = HTTPStatusCode.Forbidden,
                                           AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.POST ],
                                           AccessControlAllowHeaders  = [ "Authorization" ]
                                       }
                                   }
                               );
                    }

                    #endregion

                    #region Check command identification

                    if (!request.ParseCommandId(CommonAPI,
                                                out var commandId,
                                                out var ocpiResponseBuilder))
                    {
                        return Task.FromResult(ocpiResponseBuilder);
                    }

                    #endregion

                    #region Parse command result JSON

                    if (!request.TryParseJObjectRequestBody(out var json, out ocpiResponseBuilder))
                        return Task.FromResult(ocpiResponseBuilder);

                    if (!CommandResult.TryParse(json,
                                                out var commandResult,
                                                out var errorResponse))
                    {

                        return Task.FromResult(
                                    new OCPIResponse.Builder(request) {
                                        StatusCode           = StatusCode.ClientErrors.InvalidOrMissingParameters,
                                        StatusMessage        = "Could not parse the given 'UNLOCK CONNECTOR' command result JSON: " + errorResponse,
                                        HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                            HTTPStatusCode             = HTTPStatusCode.BadRequest,
                                            AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.POST ],
                                            AccessControlAllowHeaders  = [ "Authorization" ]
                                        }
                                    }
                                );

                    }

                    #endregion


                    // A result is taken from the party the command went to alone,
                    // and only for a command of its own kind: for any other the
                    // command is as unknown as one never sent.
                    if (CommonAPI.CommandValueStore.TryGetValue(commandId.Value, out var commandValues) &&
                        commandValues.Command is UnlockConnectorCommand &&
                        commandValues.IsAnsweredBy(request.RemoteParty.Id))
                    {

                        commandValues.Result = commandResult;

                        return Task.FromResult(
                                    new OCPIResponse.Builder(request) {
                                        StatusCode           = StatusCode.Success,
                                        HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                            HTTPStatusCode             = HTTPStatusCode.Accepted,
                                            AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.POST ],
                                            AccessControlAllowHeaders  = [ "Authorization" ]
                                        }
                                    }
                                );

                    }

                    return Task.FromResult(
                                new OCPIResponse.Builder(request) {
                                    StatusCode           = StatusCode.ClientErrors.GenericClientError,
                                    StatusMessage        = "Unknown 'UNLOCK CONNECTOR' command identification!",
                                    HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                        HTTPStatusCode             = HTTPStatusCode.OK,
                                        AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.POST ],
                                        AccessControlAllowHeaders  = [ "Authorization" ]
                                    }
                                }
                            );

                });

            #endregion

            #endregion


            // For EMSPs and SCSPs
            #region POST  ~/chargingprofiles/{session_id}

            // https://github.com/ocpi/ocpi/blob/release-2.2.1-bugfixes/mod_charging_profiles.asciidoc


            #region POST  ~/chargingprofiles/{session_id}/activeChargingProfile

            // ActiveChargingProfileResult
            // Result of the GET ActiveChargingProfile request, from the Charge Point.

            #endregion

            #region PUT   ~/chargingprofiles/{session_id}/activeChargingProfile

            // ActiveChargingProfile update

            #endregion


            #region POST  ~/chargingprofiles/{session_id}/chargingProfile

            // ChargingProfileResult
            // Result of the PUT ChargingProfile request, from the Charge Point.

            #endregion

            #region POST  ~/chargingprofiles/{session_id}/clearProfile

            // ClearProfileResult
            // Result of the DELETE ChargingProfile request, from the Charge Point.

            #endregion

            #endregion


        }

        #endregion


        public void LinkEventsToHTTPSSE(HTTPEventSource<JObject> HTTPSSE)
        {
            EventsToJSON(
                //async (txt, json, ct) => await HTTPSSE.SubmitEvent(txt, json, ct)
                HTTPSSE.SubmitEvent
            );
        }


        public void EventsToJSON(Func<String, JObject, CancellationToken, Task> Processor)
        {

            #region OnPutLocationRequest

            OnPutLocationRequest += async (timestamp,
                                           sender,
                                           eventTrackingId,
                                           from_CountryCode,
                                           from_PartyId,
                                           to_CountryCode,
                                           to_PartyId,

                                           location,
                                           cancellationToken) => {

                await Processor(
                    "OnPutLocationRequest",
                    JSONObject.Create(

                        from_CountryCode.HasValue && from_PartyId.HasValue
                            ? new JProperty("from",       $"{from_CountryCode}*{from_PartyId}")
                            : null,

                        to_CountryCode.  HasValue && to_PartyId.  HasValue
                            ? new JProperty("to",         $"{to_CountryCode}*{to_PartyId}")
                            : null,

                              new JProperty("location",   location.ToJSON(
                                                              null, //EMSPId
                                                              CustomLocationSerializer,
                                                              CustomPublishTokenSerializer,
                                                              CustomAdditionalGeoLocationSerializer,
                                                              CustomEVSESerializer,
                                                              CustomStatusScheduleSerializer,
                                                              CustomConnectorSerializer,
                                                              CustomLocationEnergyMeterSerializer,
                                                              CustomEVSEEnergyMeterSerializer,
                                                              CustomTransparencySoftwareStatusSerializer,
                                                              CustomTransparencySoftwareSerializer,
                                                              CustomParkingSerializer,
                                                              CustomDisplayTextSerializer,
                                                              CustomBusinessDetailsSerializer,
                                                              CustomHoursSerializer,
                                                              CustomEVSEParkingSerializer,
                                                              CustomImageSerializer,
                                                              CustomEnergyMixSerializer,
                                                              CustomEnergySourceSerializer,
                                                              CustomEnvironmentalImpactSerializer,
                                                              true //IncludeCreatedTimestamp
                                                          ))

                    ),
                    cancellationToken
                );

            };

            #endregion

            #region OnPutLocationResponse

            OnPutLocationResponse += async (timestamp,
                                            sender,
                                            eventTrackingId,
                                            from_CountryCode,
                                            from_PartyId,
                                            to_CountryCode,
                                            to_PartyId,

                                            location,
                                            runtime,
                                            cancellationToken) => {

                await Processor(
                    "OnPutLocationResponse",
                    JSONObject.Create(

                        from_CountryCode.HasValue && from_PartyId.HasValue
                            ? new JProperty("from",       $"{from_CountryCode}*{from_PartyId}")
                            : null,

                        to_CountryCode.  HasValue && to_PartyId.  HasValue
                            ? new JProperty("to",         $"{to_CountryCode}*{to_PartyId}")
                            : null,

                              new JProperty("location",   location.ToJSON(
                                                              null, //EMSPId
                                                              CustomLocationSerializer,
                                                              CustomPublishTokenSerializer,
                                                              CustomAdditionalGeoLocationSerializer,
                                                              CustomEVSESerializer,
                                                              CustomStatusScheduleSerializer,
                                                              CustomConnectorSerializer,
                                                              CustomLocationEnergyMeterSerializer,
                                                              CustomEVSEEnergyMeterSerializer,
                                                              CustomTransparencySoftwareStatusSerializer,
                                                              CustomTransparencySoftwareSerializer,
                                                              CustomParkingSerializer,
                                                              CustomDisplayTextSerializer,
                                                              CustomBusinessDetailsSerializer,
                                                              CustomHoursSerializer,
                                                              CustomEVSEParkingSerializer,
                                                              CustomImageSerializer,
                                                              CustomEnergyMixSerializer,
                                                              CustomEnergySourceSerializer,
                                                              CustomEnvironmentalImpactSerializer,
                                                              true //IncludeCreatedTimestamp
                                                         )),

                              new JProperty("runtime",   runtime.TotalSeconds)

                    ),
                    cancellationToken
                );

            };

            #endregion

            #region OnPatchLocationRequest

            OnPatchLocationRequest += async (timestamp,
                                             sender,
                                             eventTrackingId,
                                             from_CountryCode,
                                             from_PartyId,
                                             to_CountryCode,
                                             to_PartyId,

                                             locationId,
                                             locationPatch,
                                             cancellationToken) => {

                await Processor(
                    "OnPatchLocationRequest",
                    JSONObject.Create(

                        from_CountryCode.HasValue && from_PartyId.HasValue
                            ? new JProperty("from",            $"{from_CountryCode}*{from_PartyId}")
                            : null,

                        to_CountryCode.  HasValue && to_PartyId.  HasValue
                            ? new JProperty("to",              $"{to_CountryCode}*{to_PartyId}")
                            : null,

                              new JProperty("locationId",      locationId.ToString()),
                              new JProperty("locationPatch",   locationPatch)

                    ),
                    cancellationToken
                );

            };

            #endregion

            #region OnPatchLocationResponse

            OnPatchLocationResponse += async (timestamp,
                                              sender,
                                              eventTrackingId,
                                              from_CountryCode,
                                              from_PartyId,
                                              to_CountryCode,
                                              to_PartyId,

                                              locationId,
                                              locationPatch,
                                              runtime,
                                              cancellationToken) => {

                await Processor(
                    "OnPatchLocationResponse",
                    JSONObject.Create(

                        from_CountryCode.HasValue && from_PartyId.HasValue
                            ? new JProperty("from",            $"{from_CountryCode}*{from_PartyId}")
                            : null,

                        to_CountryCode.  HasValue && to_PartyId.  HasValue
                            ? new JProperty("to",              $"{to_CountryCode}*{to_PartyId}")
                            : null,

                              new JProperty("locationId",      locationId.ToString()),
                              new JProperty("locationPatch",   locationPatch),

                              new JProperty("runtime",         runtime.TotalSeconds)

                    ),
                    cancellationToken
                );

            };

            #endregion


            #region OnPutEVSERequest

            OnPutEVSERequest += async (timestamp,
                                       sender,
                                       eventTrackingId,
                                       from_CountryCode,
                                       from_PartyId,
                                       to_CountryCode,
                                       to_PartyId,

                                       evse,
                                       cancellationToken) => {

                await Processor(
                    "OnPutEVSERequest",
                    JSONObject.Create(

                        from_CountryCode.HasValue && from_PartyId.HasValue
                            ? new JProperty("from",   $"{from_CountryCode}*{from_PartyId}")
                            : null,

                        to_CountryCode.  HasValue && to_PartyId.  HasValue
                            ? new JProperty("to",     $"{to_CountryCode}*{to_PartyId}")
                            : null,

                              new JProperty("evse",   evse.ToJSON(
                                                          true, //IncludeCreatedTimestamp
                                                          true, //IncludeEnergyMeter
                                                          true, //IncludeExtensions
                                                          null, //EMSPId
                                                          CustomEVSESerializer,
                                                          CustomStatusScheduleSerializer,
                                                          CustomConnectorSerializer,
                                                          CustomEVSEEnergyMeterSerializer,
                                                          CustomTransparencySoftwareStatusSerializer,
                                                          CustomTransparencySoftwareSerializer,
                                                          CustomDisplayTextSerializer,
                                                          CustomEVSEParkingSerializer,
                                                          CustomImageSerializer
                                                      ))

                    ),
                    cancellationToken
                );

            };

            #endregion

            #region OnPutEVSEResponse

            OnPutEVSEResponse += async (timestamp,
                                        sender,
                                        eventTrackingId,
                                        from_CountryCode,
                                        from_PartyId,
                                        to_CountryCode,
                                        to_PartyId,

                                        evse,
                                        runtime,
                                        cancellationToken) => {

                await Processor(
                    "OnPutEVSEResponse",
                    JSONObject.Create(

                        from_CountryCode.HasValue && from_PartyId.HasValue
                            ? new JProperty("from",      $"{from_CountryCode}*{from_PartyId}")
                            : null,

                        to_CountryCode.  HasValue && to_PartyId.  HasValue
                            ? new JProperty("to",        $"{to_CountryCode}*{to_PartyId}")
                            : null,

                              new JProperty("evse",      evse.ToJSON(
                                                             true, //IncludeCreatedTimestamp
                                                             true, //IncludeEnergyMeter
                                                             true, //IncludeExtensions
                                                             null, //EMSPId
                                                             CustomEVSESerializer,
                                                             CustomStatusScheduleSerializer,
                                                             CustomConnectorSerializer,
                                                             CustomEVSEEnergyMeterSerializer,
                                                             CustomTransparencySoftwareStatusSerializer,
                                                             CustomTransparencySoftwareSerializer,
                                                             CustomDisplayTextSerializer,
                                                             CustomEVSEParkingSerializer,
                                                             CustomImageSerializer
                                                         )),

                              new JProperty("runtime",   runtime.TotalSeconds)

                    ),
                    cancellationToken
                );

            };

            #endregion

            #region OnPatchEVSERequest

            OnPatchEVSERequest += async (timestamp,
                                         sender,
                                         eventTrackingId,
                                         from_CountryCode,
                                         from_PartyId,
                                         to_CountryCode,
                                         to_PartyId,

                                         evseId,
                                         evsePatch,
                                         cancellationToken) => {

                await Processor(
                    "OnPatchEVSERequest",
                    JSONObject.Create(

                        from_CountryCode.HasValue && from_PartyId.HasValue
                            ? new JProperty("from",        $"{from_CountryCode}*{from_PartyId}")
                            : null,

                        to_CountryCode.  HasValue && to_PartyId.  HasValue
                            ? new JProperty("to",          $"{to_CountryCode}*{to_PartyId}")
                            : null,

                              new JProperty("evseId",      evseId.ToString()),
                              new JProperty("evsePatch",   evsePatch)

                    ),
                    cancellationToken
                );

            };

            #endregion

            #region OnPatchEVSEResponse

            OnPatchEVSEResponse += async (timestamp,
                                          sender,
                                          eventTrackingId,
                                          from_CountryCode,
                                          from_PartyId,
                                          to_CountryCode,
                                          to_PartyId,

                                          evseId,
                                          evsePatch,
                                          runtime,
                                          cancellationToken) => {

                await Processor(
                    "OnPatchEVSEResponse",
                    JSONObject.Create(

                        from_CountryCode.HasValue && from_PartyId.HasValue
                            ? new JProperty("from",        $"{from_CountryCode}*{from_PartyId}")
                            : null,

                        to_CountryCode.  HasValue && to_PartyId.  HasValue
                            ? new JProperty("to",          $"{to_CountryCode}*{to_PartyId}")
                            : null,

                              new JProperty("evseId",      evseId.ToString()),
                              new JProperty("evsePatch",   evsePatch),

                              new JProperty("runtime",     runtime.TotalSeconds)

                    ),
                    cancellationToken
                );

            };

            #endregion


            #region OnPutConnectorRequest

            OnPutConnectorRequest += async (timestamp,
                                            sender,
                                            eventTrackingId,
                                            from_CountryCode,
                                            from_PartyId,
                                            to_CountryCode,
                                            to_PartyId,

                                            connector,
                                            cancellationToken) => {

                await Processor(
                    "OnPutConnectorRequest",
                    JSONObject.Create(

                        from_CountryCode.HasValue && from_PartyId.HasValue
                            ? new JProperty("from",        $"{from_CountryCode}*{from_PartyId}")
                            : null,

                        to_CountryCode.  HasValue && to_PartyId.  HasValue
                            ? new JProperty("to",          $"{to_CountryCode}*{to_PartyId}")
                            : null,

                              new JProperty("connector",   connector.ToJSON(
                                                               true, //IncludeCreatedTimestamp
                                                               true, //IncludeExtensions
                                                               null, //EMSPId
                                                               CustomConnectorSerializer
                                                           ))

                    ),
                    cancellationToken
                );

            };

            #endregion

            #region OnPutConnectorResponse

            OnPutConnectorResponse += async (timestamp,
                                             sender,
                                             eventTrackingId,
                                             from_CountryCode,
                                             from_PartyId,
                                             to_CountryCode,
                                             to_PartyId,

                                             connector,
                                             runtime,
                                             cancellationToken) => {

                await Processor(
                    "OnPutConnectorResponse",
                    JSONObject.Create(

                        from_CountryCode.HasValue && from_PartyId.HasValue
                            ? new JProperty("from",        $"{from_CountryCode}*{from_PartyId}")
                            : null,

                        to_CountryCode.  HasValue && to_PartyId.  HasValue
                            ? new JProperty("to",          $"{to_CountryCode}*{to_PartyId}")
                            : null,

                              new JProperty("connector",   connector.ToJSON(
                                                               true, //IncludeCreatedTimestamp
                                                               true, //IncludeExtensions
                                                               null, //EMSPId
                                                               CustomConnectorSerializer
                                                           )),

                              new JProperty("runtime",     runtime.TotalSeconds)

                    ),
                    cancellationToken
                );

            };

            #endregion

            #region OnPatchConnectorRequest

            OnPatchConnectorRequest += async (timestamp,
                                              sender,
                                              eventTrackingId,
                                              from_CountryCode,
                                              from_PartyId,
                                              to_CountryCode,
                                              to_PartyId,

                                              connectorId,
                                              connectorPatch,
                                              cancellationToken) => {

                await Processor(
                    "OnPatchConnectorRequest",
                    JSONObject.Create(

                        from_CountryCode.HasValue && from_PartyId.HasValue
                            ? new JProperty("from",             $"{from_CountryCode}*{from_PartyId}")
                            : null,

                        to_CountryCode.  HasValue && to_PartyId.  HasValue
                            ? new JProperty("to",               $"{to_CountryCode}*{to_PartyId}")
                            : null,

                              new JProperty("connectorId",      connectorId.ToString()),
                              new JProperty("connectorPatch",   connectorPatch)

                    ),
                    cancellationToken
                );

            };

            #endregion

            #region OnPatchConnectorResponse

            OnPatchConnectorResponse += async (timestamp,
                                               sender,
                                               eventTrackingId,
                                               from_CountryCode,
                                               from_PartyId,
                                               to_CountryCode,
                                               to_PartyId,

                                               connectorId,
                                               connectorPatch,
                                               runtime,
                                               cancellationToken) => {

                await Processor(
                    "OnPatchConnectorResponse",
                    JSONObject.Create(

                        from_CountryCode.HasValue && from_PartyId.HasValue
                            ? new JProperty("from",             $"{from_CountryCode}*{from_PartyId}")
                            : null,

                        to_CountryCode.  HasValue && to_PartyId.  HasValue
                            ? new JProperty("to",               $"{to_CountryCode}*{to_PartyId}")
                            : null,

                              new JProperty("connectorId",      connectorId.ToString()),
                              new JProperty("connectorPatch",   connectorPatch),

                              new JProperty("runtime",          runtime.TotalSeconds)

                    ),
                    cancellationToken
                );

            };

            #endregion


            #region OnPutTariffRequest

            OnPutTariffRequest += async (timestamp,
                                         sender,
                                         eventTrackingId,
                                         from_CountryCode,
                                         from_PartyId,
                                         to_CountryCode,
                                         to_PartyId,

                                         tariff,
                                         cancellationToken) => {

                await Processor(
                    "OnPutTariffRequest",
                    JSONObject.Create(

                        from_CountryCode.HasValue && from_PartyId.HasValue
                            ? new JProperty("from",     $"{from_CountryCode}*{from_PartyId}")
                            : null,

                        to_CountryCode.  HasValue && to_PartyId.  HasValue
                            ? new JProperty("to",       $"{to_CountryCode}*{to_PartyId}")
                            : null,

                              new JProperty("tariff",   tariff.ToJSON(
                                                            true, //IncludeOwnerInformation
                                                            true, //IncludeExtensions
                                                            CustomTariffSerializer,
                                                            CustomDisplayTextSerializer,
                                                            CustomPriceLimitSerializer,
                                                            CustomTariffElementSerializer,
                                                            CustomPriceComponentSerializer,
                                                            CustomTariffRestrictionsSerializer,
                                                            CustomEnergyMixSerializer,
                                                            CustomEnergySourceSerializer,
                                                            CustomEnvironmentalImpactSerializer
                                                        ))

                    ),
                    cancellationToken
                );

            };

            #endregion

            #region OnPutTariffResponse

            OnPutTariffResponse += async (timestamp,
                                          sender,
                                          eventTrackingId,
                                          from_CountryCode,
                                          from_PartyId,
                                          to_CountryCode,
                                          to_PartyId,

                                          tariff,
                                          runtime,
                                          cancellationToken) => {

                await Processor(
                    "OnPutTariffResponse",
                    JSONObject.Create(

                        from_CountryCode.HasValue && from_PartyId.HasValue
                            ? new JProperty("from",      $"{from_CountryCode}*{from_PartyId}")
                            : null,

                        to_CountryCode.  HasValue && to_PartyId.  HasValue
                            ? new JProperty("to",        $"{to_CountryCode}*{to_PartyId}")
                            : null,

                              new JProperty("tariff",    tariff.ToJSON(
                                                             true, //IncludeOwnerInformation
                                                             true, //IncludeExtensions
                                                             CustomTariffSerializer,
                                                             CustomDisplayTextSerializer,
                                                             CustomPriceLimitSerializer,
                                                             CustomTariffElementSerializer,
                                                             CustomPriceComponentSerializer,
                                                             CustomTariffRestrictionsSerializer,
                                                             CustomEnergyMixSerializer,
                                                             CustomEnergySourceSerializer,
                                                             CustomEnvironmentalImpactSerializer
                                                         )),

                              new JProperty("runtime",   runtime.TotalSeconds)

                    ),
                    cancellationToken
                );

            };

            #endregion


            #region OnPutSessionRequest

            OnPutSessionRequest += async (timestamp,
                                          sender,
                                          eventTrackingId,
                                          from_CountryCode,
                                          from_PartyId,
                                          to_CountryCode,
                                          to_PartyId,

                                          session,
                                          cancellationToken) => {

                await Processor(
                    "OnPutSessionRequest",
                    JSONObject.Create(

                        from_CountryCode.HasValue && from_PartyId.HasValue
                            ? new JProperty("from",      $"{from_CountryCode}*{from_PartyId}")
                            : null,

                        to_CountryCode.  HasValue && to_PartyId.  HasValue
                            ? new JProperty("to",        $"{to_CountryCode}*{to_PartyId}")
                            : null,

                              new JProperty("session",   session.ToJSON(
                                                             CustomSessionSerializer,
                                                             CustomCDRTokenSerializer,
                                                             CustomChargingPeriodSerializer,
                                                             CustomCDRDimensionSerializer,
                                                             CustomPriceSerializer
                                                         ))

                    ),
                    cancellationToken
                );

            };

            #endregion

            #region OnPutSessionResponse

            OnPutSessionResponse += async (timestamp,
                                           sender,
                                           eventTrackingId,
                                           from_CountryCode,
                                           from_PartyId,
                                           to_CountryCode,
                                           to_PartyId,

                                           session,
                                           runtime,
                                           cancellationToken) => {

                await Processor(
                    "OnPutSessionResponse",
                    JSONObject.Create(

                        from_CountryCode.HasValue && from_PartyId.HasValue
                            ? new JProperty("from",      $"{from_CountryCode}*{from_PartyId}")
                            : null,

                        to_CountryCode.  HasValue && to_PartyId.  HasValue
                            ? new JProperty("to",        $"{to_CountryCode}*{to_PartyId}")
                            : null,

                              new JProperty("session",   session.ToJSON(
                                                             CustomSessionSerializer,
                                                             CustomCDRTokenSerializer,
                                                             CustomChargingPeriodSerializer,
                                                             CustomCDRDimensionSerializer,
                                                             CustomPriceSerializer
                                                         )),

                              new JProperty("runtime",   runtime.TotalSeconds)

                    ),
                    cancellationToken
                );

            };

            #endregion

            #region OnPatchSessionRequest

            OnPatchSessionRequest += async (timestamp,
                                            sender,
                                            eventTrackingId,
                                            from_CountryCode,
                                            from_PartyId,
                                            to_CountryCode,
                                            to_PartyId,

                                            sessionId,
                                            sessionPatch,
                                            cancellationToken) => {

                await Processor(
                    "OnPatchSessionRequest",
                    JSONObject.Create(

                        from_CountryCode.HasValue && from_PartyId.HasValue
                            ? new JProperty("from",           $"{from_CountryCode}*{from_PartyId}")
                            : null,

                        to_CountryCode.  HasValue && to_PartyId.  HasValue
                            ? new JProperty("to",             $"{to_CountryCode}*{to_PartyId}")
                            : null,

                              new JProperty("sessionId",      sessionId.ToString()),
                              new JProperty("sessionPatch",   sessionPatch)

                    ),
                    cancellationToken
                );

            };

            #endregion

            #region OnPatchSessionResponse

            OnPatchSessionResponse += async (timestamp,
                                             sender,
                                             eventTrackingId,
                                             from_CountryCode,
                                             from_PartyId,
                                             to_CountryCode,
                                             to_PartyId,

                                             sessionId,
                                             sessionPatch,
                                             runtime,
                                             cancellationToken) => {

                await Processor(
                    "OnPatchSessionResponse",
                    JSONObject.Create(

                        from_CountryCode.HasValue && from_PartyId.HasValue
                            ? new JProperty("from",           $"{from_CountryCode}*{from_PartyId}")
                            : null,

                        to_CountryCode.  HasValue && to_PartyId.  HasValue
                            ? new JProperty("to",             $"{to_CountryCode}*{to_PartyId}")
                            : null,

                              new JProperty("sessionId",      sessionId.ToString()),
                              new JProperty("sessionPatch",   sessionPatch),

                              new JProperty("runtime",        runtime.TotalSeconds)

                    ),
                    cancellationToken
                );

            };

            #endregion


            #region OnPostCDRRequest

            OnPostCDRRequest += async (timestamp,
                                       sender,
                                       eventTrackingId,
                                       from_CountryCode,
                                       from_PartyId,
                                       to_CountryCode,
                                       to_PartyId,

                                       cdr,
                                       cancellationToken) => {

                await Processor(
                    "OnPostCDRRequest",
                    JSONObject.Create(

                        from_CountryCode.HasValue && from_PartyId.HasValue
                            ? new JProperty("from",   $"{from_CountryCode}*{from_PartyId}")
                            : null,

                        to_CountryCode.  HasValue && to_PartyId.  HasValue
                            ? new JProperty("to",     $"{to_CountryCode}*{to_PartyId}")
                            : null,

                              new JProperty("cdr",    cdr.ToJSON(
                                                          CustomCDRSerializer,
                                                          CustomCDRTokenSerializer,
                                                          CustomCDRLocationSerializer,
                                                          CustomEVSEEnergyMeterSerializer,
                                                          CustomTransparencySoftwareSerializer,
                                                          CustomTariffSerializer,
                                                          CustomDisplayTextSerializer,
                                                          CustomPriceSerializer,
                                                          CustomPriceLimitSerializer,
                                                          CustomTariffElementSerializer,
                                                          CustomPriceComponentSerializer,
                                                          CustomTaxAmountSerializer,
                                                          CustomTariffRestrictionsSerializer,
                                                          CustomEnergyMixSerializer,
                                                          CustomEnergySourceSerializer,
                                                          CustomEnvironmentalImpactSerializer,
                                                          CustomChargingPeriodSerializer,
                                                          CustomCDRDimensionSerializer,
                                                          CustomSignedDataSerializer,
                                                          CustomSignedValueSerializer
                                                      ))

                    ),
                    cancellationToken
                );

            };

            #endregion

            #region OnPostCDRResponse

            OnPostCDRResponse += async (timestamp,
                                        sender,
                                        eventTrackingId,
                                        from_CountryCode,
                                        from_PartyId,
                                        to_CountryCode,
                                        to_PartyId,

                                        cdr,
                                        cdrLocation,
                                        runtime,
                                        cancellationToken) => {

                await Processor(
                    "OnPostCDRResponse",
                    JSONObject.Create(

                        from_CountryCode.HasValue && from_PartyId.HasValue
                            ? new JProperty("from",          $"{from_CountryCode}*{from_PartyId}")
                            : null,

                        to_CountryCode.  HasValue && to_PartyId.  HasValue
                            ? new JProperty("to",            $"{to_CountryCode}*{to_PartyId}")
                            : null,

                              new JProperty("cdr",           cdr.ToJSON(
                                                                 CustomCDRSerializer,
                                                                 CustomCDRTokenSerializer,
                                                                 CustomCDRLocationSerializer,
                                                                 CustomEVSEEnergyMeterSerializer,
                                                                 CustomTransparencySoftwareSerializer,
                                                                 CustomTariffSerializer,
                                                                 CustomDisplayTextSerializer,
                                                                 CustomPriceSerializer,
                                                                 CustomPriceLimitSerializer,
                                                                 CustomTariffElementSerializer,
                                                                 CustomPriceComponentSerializer,
                                                                 CustomTaxAmountSerializer,
                                                                 CustomTariffRestrictionsSerializer,
                                                                 CustomEnergyMixSerializer,
                                                                 CustomEnergySourceSerializer,
                                                                 CustomEnvironmentalImpactSerializer,
                                                                 CustomChargingPeriodSerializer,
                                                                 CustomCDRDimensionSerializer,
                                                                 CustomSignedDataSerializer,
                                                                 CustomSignedValueSerializer
                                                             )),

                              new JProperty("cdrLocation",   cdrLocation.ToString()),

                              new JProperty("runtime",       runtime.TotalSeconds)

                    ),
                    cancellationToken
                );

            };

            #endregion


            #region OnPostTokenRequest

            OnPostTokenRequest += async (timestamp,
                                         sender,
                                         eventTrackingId,
                                         from_CountryCode,
                                         from_PartyId,
                                         to_CountryCode,
                                         to_PartyId,

                                         tokenId,
                                         requestedTokenType,
                                         locationReference,
                                         cancellationToken) => {

                await Processor(
                    "OnPostTokenRequest",
                    JSONObject.Create(

                        from_CountryCode.HasValue && from_PartyId.HasValue
                            ? new JProperty("from",                 $"{from_CountryCode}*{from_PartyId}")
                            : null,

                        to_CountryCode.  HasValue && to_PartyId.  HasValue
                            ? new JProperty("to",                   $"{to_CountryCode}*{to_PartyId}")
                            : null,

                              new JProperty("tokenId",              tokenId.ToString()),

                        requestedTokenType.HasValue
                            ? new JProperty("requestedTokenType",   requestedTokenType.Value.ToString())
                            : null,

                        locationReference.HasValue
                            ? new JProperty("locationReference",    locationReference.Value.ToJSON(
                                                                        CustomLocationReferenceSerializer
                                                                    ))
                            : null

                    ),
                    cancellationToken
                );

            };

            #endregion

            #region OnPostTokenResponse

            OnPostTokenResponse += async (timestamp,
                                          sender,
                                          eventTrackingId,
                                          from_CountryCode,
                                          from_PartyId,
                                          to_CountryCode,
                                          to_PartyId,

                                          tokenId,
                                          requestedTokenType,
                                          locationReference,
                                          result,
                                          runtime,
                                          cancellationToken) => {

                await Processor(
                    "OnPostTokenResponse",
                    JSONObject.Create(

                        from_CountryCode.HasValue && from_PartyId.HasValue
                            ? new JProperty("from",                 $"{from_CountryCode}*{from_PartyId}")
                            : null,

                        to_CountryCode.  HasValue && to_PartyId.  HasValue
                            ? new JProperty("to",                   $"{to_CountryCode}*{to_PartyId}")
                            : null,

                              new JProperty("tokenId",              tokenId.ToString()),

                        requestedTokenType.HasValue
                            ? new JProperty("requestedTokenType",   requestedTokenType.Value.ToString())
                            : null,

                        locationReference. HasValue
                            ? new JProperty("locationReference",    locationReference.Value.ToJSON(
                                                                        CustomLocationReferenceSerializer
                                                                    ))
                            : null,

                              new JProperty("result",               result.ToJSON(
                                                                        CustomAuthorizationInfoSerializer,
                                                                        CustomTokenSerializer,
                                                                        CustomLocationReferenceSerializer,
                                                                        CustomDisplayTextSerializer
                                                                    )),

                              new JProperty("runtime",              runtime.TotalSeconds)

                    ),
                    cancellationToken
                );

            };

            #endregion

        }




        public void LinkEventsToDebugText()
        {
            EventsToText(
                txt => {
                    DebugX.LogT(txt);
                    return Task.CompletedTask;
                }
            );
        }

        public void EventsToText(Func<String, Task> Processor)
        {

            #region OnPutLocationRequest

            OnPutLocationRequest += (timestamp,
                                     sender,
                                     eventTrackingId,
                                     from_CountryCode,
                                     from_PartyId,
                                     to_CountryCode,
                                     to_PartyId,

                                     location,
                                     cancellationToken) =>

                Processor(
                    $"PutLocation request for '{location.Id}'"
                );

            #endregion

            #region OnPutLocationResponse

            OnPutLocationResponse += (timestamp,
                                      sender,
                                      eventTrackingId,
                                      from_CountryCode,
                                      from_PartyId,
                                      to_CountryCode,
                                      to_PartyId,

                                      location,
                                      runtime,
                                      cancellationToken) =>

                Processor(
                    String.Concat(
                        $"PutLocation response for '{location.Id}'",
                        " => ",
                        $"({(UInt64) runtime.TotalMilliseconds} ms)"
                    )
                );

            #endregion

            #region OnPatchLocationRequest

            OnPatchLocationRequest += (timestamp,
                                       sender,
                                       eventTrackingId,
                                       from_CountryCode,
                                       from_PartyId,
                                       to_CountryCode,
                                       to_PartyId,

                                       locationId,
                                       locationPatch,

                                       cancellationToken) =>

                Processor(
                    String.Concat(
                        $"PatchLocation request for '{locationId}'"
                    )
                );

            #endregion

            #region OnPatchLocationResponse

            OnPatchLocationResponse += (timestamp,
                                        sender,
                                        eventTrackingId,
                                        from_CountryCode,
                                        from_PartyId,
                                        to_CountryCode,
                                        to_PartyId,

                                        locationId,
                                        locationPatch,
                                        runtime,
                                        cancellationToken) =>

                Processor(
                    String.Concat(
                        $"PatchLocation response for '{locationId}'",
                        " => ",
                        $"({(UInt64) runtime.TotalMilliseconds} ms)"
                    )
                );

            #endregion


            #region OnPutEVSERequest

            OnPutEVSERequest += (timestamp,
                                 sender,
                                 eventTrackingId,
                                 from_CountryCode,
                                 from_PartyId,
                                 to_CountryCode,
                                 to_PartyId,

                                 evse,
                                 cancellationToken) =>

                Processor(
                    String.Concat(
                        $"PutEVSE request for '{evse.UId}'"
                    )
                );

            #endregion

            #region OnPutEVSEResponse

            OnPutEVSEResponse += (timestamp,
                                  sender,
                                  eventTrackingId,
                                  from_CountryCode,
                                  from_PartyId,
                                  to_CountryCode,
                                  to_PartyId,

                                  evse,
                                  runtime,
                                  cancellationToken) =>

                Processor(
                    String.Concat(
                        $"PutEVSE response for '{evse.UId}'",
                        " => ",
                        $"({(UInt64) runtime.TotalMilliseconds} ms)"
                    )
                );

            #endregion

            #region OnPatchEVSERequest

            OnPatchEVSERequest += (timestamp,
                                   sender,
                                   eventTrackingId,
                                   from_CountryCode,
                                   from_PartyId,
                                   to_CountryCode,
                                   to_PartyId,

                                   evseUId,
                                   evsePatch,
                                   cancellationToken) =>

                Processor(
                    String.Concat(
                        $"PatchEVSE request for '{evseUId}'"
                    )
                );

            #endregion

            #region OnPatchEVSEResponse

            OnPatchEVSEResponse += (timestamp,
                                    sender,
                                    eventTrackingId,
                                    from_CountryCode,
                                    from_PartyId,
                                    to_CountryCode,
                                    to_PartyId,

                                    evseUId,
                                    evsePatch,
                                    runtime,
                                    cancellationToken) =>

                Processor(
                    String.Concat(
                        $"PatchEVSE response for '{evseUId}'",
                        " => ",
                        $"({(UInt64) runtime.TotalMilliseconds} ms)"
                    )
                );

            #endregion


            #region OnPutConnectorRequest

            OnPutConnectorRequest += (timestamp,
                                      sender,
                                      eventTrackingId,
                                      from_CountryCode,
                                      from_PartyId,
                                      to_CountryCode,
                                      to_PartyId,

                                      connector,
                                      cancellationToken) =>

                Processor(
                    String.Concat(
                        $"PutConnector request for '{connector.Id}'"
                    )
                );

            #endregion

            #region OnPutConnectorResponse

            OnPutConnectorResponse += (timestamp,
                                       sender,
                                       eventTrackingId,
                                       from_CountryCode,
                                       from_PartyId,
                                       to_CountryCode,
                                       to_PartyId,

                                       connector,
                                       runtime,
                                       cancellationToken) =>

                Processor(
                    String.Concat(
                        $"PutConnector response for '{connector}",
                        " => ",
                        $"({(UInt64) runtime.TotalMilliseconds} ms)"
                    )
                );

            #endregion

            #region OnPatchConnectorRequest

            OnPatchConnectorRequest += (timestamp,
                                        sender,
                                        eventTrackingId,
                                        from_CountryCode,
                                        from_PartyId,
                                        to_CountryCode,
                                        to_PartyId,

                                        connectorId,
                                        connectorPatch,
                                        cancellationToken) =>

                Processor(
                    String.Concat(
                        $"PatchConnector request for '{connectorId}'"
                    )
                );

            #endregion

            #region OnPatchConnectorResponse

            OnPatchConnectorResponse += (timestamp,
                                         sender,
                                         eventTrackingId,
                                         from_CountryCode,
                                         from_PartyId,
                                         to_CountryCode,
                                         to_PartyId,

                                         connectorId,
                                         connectorPatch,
                                         runtime,
                                         cancellationToken) =>

                Processor(
                    String.Concat(
                        $"PatchConnector response for '{connectorId}'",
                        " => ",
                        $"({(UInt64) runtime.TotalMilliseconds} ms)"
                    )
                );

            #endregion


            #region OnPutTariffRequest

            OnPutTariffRequest += (timestamp,
                                   sender,
                                   eventTrackingId,
                                   from_CountryCode,
                                   from_PartyId,
                                   to_CountryCode,
                                   to_PartyId,

                                   tariff,
                                   cancellationToken) =>

                Processor(
                    String.Concat(
                        $"PutTariff request for '{tariff.Id}'"
                    )
                );

            #endregion

            #region OnPutTariffResponse

            OnPutTariffResponse += (timestamp,
                                    sender,
                                    eventTrackingId,
                                    from_CountryCode,
                                    from_PartyId,
                                    to_CountryCode,
                                    to_PartyId,

                                    tariff,
                                    runtime,
                                    cancellationToken) =>

                Processor(
                    String.Concat(
                        $"PutTariff response for '{tariff.Id}'",
                        " => ",
                        $"({(UInt64) runtime.TotalMilliseconds} ms)"
                    )
                );

            #endregion


            #region OnPutSessionRequest

            OnPutSessionRequest += (timestamp,
                                    sender,
                                    eventTrackingId,
                                    from_CountryCode,
                                    from_PartyId,
                                    to_CountryCode,
                                    to_PartyId,

                                    session,
                                    cancellationToken) =>

                Processor(
                    String.Concat(
                        $"PutSession request for '{session.Id}'"
                    )
                );

            #endregion

            #region OnPutSessionResponse

            OnPutSessionResponse += (timestamp,
                                     sender,
                                     eventTrackingId,
                                     from_CountryCode,
                                     from_PartyId,
                                     to_CountryCode,
                                     to_PartyId,

                                     session,
                                     runtime,
                                     cancellationToken) =>

                Processor(
                    String.Concat(
                        $"PutSession response for '{session.Id}",
                        " => ",
                        $"({(UInt64) runtime.TotalMilliseconds} ms)"
                    )
                );

            #endregion

            #region OnPatchSessionRequest

            OnPatchSessionRequest += (timestamp,
                                      sender,
                                      eventTrackingId,
                                      from_CountryCode,
                                      from_PartyId,
                                      to_CountryCode,
                                      to_PartyId,

                                      sessionId,
                                      sessionPatch,
                                      cancellationToken) =>

                Processor(
                    String.Concat(
                        $"PatchSession request for '{sessionId}'"
                    )
                );

            #endregion

            #region OnPatchSessionResponse

            OnPatchSessionResponse += (timestamp,
                                       sender,
                                       eventTrackingId,
                                       from_CountryCode,
                                       from_PartyId,
                                       to_CountryCode,
                                       to_PartyId,

                                       sessionId,
                                       sessionPatch,
                                       runtime,
                                       cancellationToken) =>

                Processor(
                    String.Concat(
                        $"PatchSession response for '{sessionId}",
                        " => ",
                        $"({(UInt64) runtime.TotalMilliseconds} ms)"
                    )
                );

            #endregion


            #region OnPostCDRRequest

            OnPostCDRRequest += (timestamp,
                                 sender,
                                 eventTrackingId,
                                 from_CountryCode,
                                 from_PartyId,
                                 to_CountryCode,
                                 to_PartyId,

                                 cdr,
                                 cancellationToken) =>

                Processor(
                    String.Concat(
                        $"PostCDR request '{cdr.Id}' for session '{cdr.SessionId}'"
                    )
                );

            #endregion

            #region OnPostCDRResponse

            OnPostCDRResponse += (timestamp,
                                  sender,
                                  eventTrackingId,
                                  from_CountryCode,
                                  from_PartyId,
                                  to_CountryCode,
                                  to_PartyId,

                                  cdr,
                                  cdrLocation,
                                  runtime,
                                  cancellationToken) =>

                Processor(
                    String.Concat(
                        $"PostCDR response '{cdr.Id}' for session '{cdr.SessionId}' @ {cdrLocation}",
                        " => ",
                        $"({(UInt64) runtime.TotalMilliseconds} ms)"
                    )
                );

            #endregion


            #region OnPostTokenRequest

            OnPostTokenRequest += (timestamp,
                                   sender,
                                   eventTrackingId,
                                   from_CountryCode,
                                   from_PartyId,
                                   to_CountryCode,
                                   to_PartyId,

                                   tokenId,
                                   requestedTokenType,
                                   locationReference,
                                   cancellationToken) =>

                Processor(
                    String.Concat(
                        $"PostToken request '{tokenId}'",
                        requestedTokenType.HasValue
                            ? $" ({requestedTokenType})"
                            : "",
                        locationReference.HasValue
                            ? $" @{locationReference.Value.LocationId}{(locationReference.Value.EVSEUIds.Any() ? $"/{locationReference.Value.EVSEUIds.AggregateWith(", ")}" : "")}"
                            : ""
                    )
                );

            #endregion

            #region OnPostTokenResponse

            OnPostTokenResponse += (timestamp,
                                    sender,
                                    eventTrackingId,
                                    from_CountryCode,
                                    from_PartyId,
                                    to_CountryCode,
                                    to_PartyId,

                                    tokenId,
                                    requestedTokenType,
                                    locationReference,
                                    result,
                                    runtime,
                                    cancellationToken) =>

                Processor(
                    String.Concat(
                        $"PostToken response '{tokenId}'",
                        requestedTokenType.HasValue
                            ? $" ({requestedTokenType})"
                            : "",
                        locationReference.HasValue
                            ? $" @{locationReference.Value.LocationId}{(locationReference.Value.EVSEUIds.Any() ? $"/{locationReference.Value.EVSEUIds.AggregateWith(", ")}" : "")}"
                            : "",
                        " => ",
                        $"{result.Allowed} ({(UInt64) runtime.TotalMilliseconds} ms)"
                    )
                );

            #endregion

        }



        #region (private) LogEvent (Logger, LogHandler, ...)

        private Task LogEvent<TDelegate>(TDelegate?                                         Logger,
                                         Func<TDelegate, Task>                              LogHandler,
                                         [CallerArgumentExpression(nameof(Logger))] String  EventName     = "",
                                         [CallerMemberName()]                       String  OICPCommand   = "")

            where TDelegate : Delegate

            => LogEvent(
                   nameof(EMSP_HTTPAPI),
                   Logger,
                   LogHandler,
                   EventName,
                   OICPCommand
               );

        #endregion


    }

}
