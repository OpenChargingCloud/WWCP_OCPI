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
using System.Net.Security;
using System.Collections.Concurrent;
using System.Security.Authentication;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;

using Newtonsoft.Json.Linq;

using org.GraphDefined.Vanaheimr.Illias;
using org.GraphDefined.Vanaheimr.Hermod;
using org.GraphDefined.Vanaheimr.Hermod.DNS;
using org.GraphDefined.Vanaheimr.Hermod.HTTP;

using cloud.charging.open.protocols.OCPI;

#endregion

namespace cloud.charging.open.protocols.OCPIv2_2_1
{

    /// <summary>
    /// The OCPI common HTTP client.
    /// </summary>
    public partial class CommonHTTPClient : ACommonHTTPClient
    {

        #region (class) CommonAPICounters

        public class CommonAPICounters(APICounterValues? GetVersions         = null,
                                       APICounterValues? GetVersionDetails   = null,

                                       APICounterValues? GetCredentials      = null,
                                       APICounterValues? PostCredentials     = null,
                                       APICounterValues? PutCredentials      = null,
                                       APICounterValues? DeleteCredentials   = null,

                                       APICounterValues? Register            = null)
        {

            #region Properties

            public APICounterValues GetVersions          { get; } = GetVersions       ?? new APICounterValues();
            public APICounterValues GetVersionDetails    { get; } = GetVersionDetails ?? new APICounterValues();

            public APICounterValues GetCredentials       { get; } = GetCredentials    ?? new APICounterValues();
            public APICounterValues PostCredentials      { get; } = PostCredentials   ?? new APICounterValues();
            public APICounterValues PutCredentials       { get; } = PutCredentials    ?? new APICounterValues();
            public APICounterValues DeleteCredentials    { get; } = DeleteCredentials ?? new APICounterValues();

            public APICounterValues Register             { get; } = Register          ?? new APICounterValues();

            #endregion

            public virtual JObject ToJSON()

                => JSONObject.Create(
                       new JProperty("GetVersions",        GetVersions.      ToJSON()),
                       new JProperty("GetVersionDetails",  GetVersionDetails.ToJSON()),

                       new JProperty("GetCredentials",     GetCredentials.   ToJSON()),
                       new JProperty("PostCredentials",    PostCredentials.  ToJSON()),
                       new JProperty("PutCredentials",     PutCredentials.   ToJSON()),
                       new JProperty("DeleteCredentials",  DeleteCredentials.ToJSON()),

                       new JProperty("Register",           Register.         ToJSON())
                   );

        }

        #endregion


        #region Data

        /// <summary>
        /// The default HTTP user agent.
        /// </summary>
        public new const    String                                           DefaultHTTPUserAgent    = $"GraphDefined OCPI {Version.String} Common Client";

        /// <summary>
        /// The default logging context.
        /// </summary>
        public const        String                                           DefaultLoggingContext   = nameof(CommonHTTPClient);

        protected readonly  ConcurrentDictionary<Version_Id, VersionDetail>  versionDetails          = [];

        #endregion

        #region Properties

        /// <summary>
        /// The CommonAPI.
        /// </summary>
        public CommonAPI              CommonAPI      { get; }

        /// <summary>
        /// The remote party.
        /// </summary>
        public RemoteParty            RemoteParty    { get; }

        /// <summary>
        /// CPO client event counters.
        /// </summary>
        public CommonAPICounters      Counters       { get; }

        /// <summary>
        /// The attached HTTP client logger.
        /// </summary>
        public new HTTPClientLogger?  HTTPLogger
        {
            get
            {
                return base.HTTPLogger as HTTPClientLogger;
            }
            set
            {
                base.HTTPLogger = value;
            }
        }

        #endregion

        #region Events

        #region OnGetVersionsRequest/-Response

        /// <summary>
        /// An event fired whenever a request getting all versions will be send.
        /// </summary>
        public event OnGetVersionsRequestDelegate?     OnGetVersionsRequest;

        /// <summary>
        /// An event fired whenever a HTTP request getting all versions will be send.
        /// </summary>
        public event ClientRequestLogHandler?          OnGetVersionsHTTPRequest;

        /// <summary>
        /// An event fired whenever a response to a getting all versions HTTP request had been received.
        /// </summary>
        public event ClientResponseLogHandler?         OnGetVersionsHTTPResponse;

        /// <summary>
        /// An event fired whenever a response to a getting all versions request had been received.
        /// </summary>
        public event OnGetVersionsResponseDelegate?    OnGetVersionsResponse;

        #endregion

        #region OnGetVersionDetailsRequest/-Response

        /// <summary>
        /// An event fired whenever a request getting version details will be send.
        /// </summary>
        public event OnGetVersionDetailsRequestDelegate?     OnGetVersionDetailsRequest;

        /// <summary>
        /// An event fired whenever a HTTP request getting version details will be send.
        /// </summary>
        public event ClientRequestLogHandler?                OnGetVersionDetailsHTTPRequest;

        /// <summary>
        /// An event fired whenever a response to a getting version details HTTP request had been received.
        /// </summary>
        public event ClientResponseLogHandler?               OnGetVersionDetailsHTTPResponse;

        /// <summary>
        /// An event fired whenever a response to a getting version details request had been received.
        /// </summary>
        public event OnGetVersionDetailsResponseDelegate?    OnGetVersionDetailsResponse;

        #endregion


        #region OnGetCredentialsRequest/-Response

        /// <summary>
        /// An event fired whenever a request getting credentials will be send.
        /// </summary>
        public event OnGetCredentialsRequestDelegate?   OnGetCredentialsRequest;

        /// <summary>
        /// An event fired whenever a HTTP request getting credentials will be send.
        /// </summary>
        public event ClientRequestLogHandler?           OnGetCredentialsHTTPRequest;

        /// <summary>
        /// An event fired whenever a response to a getting credentials HTTP request had been received.
        /// </summary>
        public event ClientResponseLogHandler?          OnGetCredentialsHTTPResponse;

        /// <summary>
        /// An event fired whenever a response to a getting credentials request had been received.
        /// </summary>
        public event OnGetCredentialsResponseDelegate?  OnGetCredentialsResponse;

        #endregion

        #region OnPostCredentialsRequest/-Response

        /// <summary>
        /// An event fired whenever a request posting credentials will be send.
        /// </summary>
        public event OnPostCredentialsRequestDelegate?   OnPostCredentialsRequest;

        /// <summary>
        /// An event fired whenever a HTTP request posting credentials will be send.
        /// </summary>
        public event ClientRequestLogHandler?            OnPostCredentialsHTTPRequest;

        /// <summary>
        /// An event fired whenever a response to a posting credentials HTTP request had been received.
        /// </summary>
        public event ClientResponseLogHandler?           OnPostCredentialsHTTPResponse;

        /// <summary>
        /// An event fired whenever a response to a posting credentials request had been received.
        /// </summary>
        public event OnPostCredentialsResponseDelegate?  OnPostCredentialsResponse;

        #endregion

        #region OnPutCredentialsRequest/-Response

        /// <summary>
        /// An event fired whenever a request putting credentials will be send.
        /// </summary>
        public event OnPutCredentialsRequestDelegate?   OnPutCredentialsRequest;

        /// <summary>
        /// An event fired whenever a HTTP request putting credentials will be send.
        /// </summary>
        public event ClientRequestLogHandler?           OnPutCredentialsHTTPRequest;

        /// <summary>
        /// An event fired whenever a response to a putting credentials HTTP request had been received.
        /// </summary>
        public event ClientResponseLogHandler?          OnPutCredentialsHTTPResponse;

        /// <summary>
        /// An event fired whenever a response to a putting credentials request had been received.
        /// </summary>
        public event OnPutCredentialsResponseDelegate?  OnPutCredentialsResponse;

        #endregion

        #region OnDeleteCredentialsRequest/-Response

        /// <summary>
        /// An event fired whenever a request deleting credentials will be send.
        /// </summary>
        public event OnDeleteCredentialsRequestDelegate?   OnDeleteCredentialsRequest;

        /// <summary>
        /// An event fired whenever a HTTP request deleting credentials will be send.
        /// </summary>
        public event ClientRequestLogHandler?              OnDeleteCredentialsHTTPRequest;

        /// <summary>
        /// An event fired whenever a response to a deleting credentials HTTP request had been received.
        /// </summary>
        public event ClientResponseLogHandler?             OnDeleteCredentialsHTTPResponse;

        /// <summary>
        /// An event fired whenever a response to a deleting credentials request had been received.
        /// </summary>
        public event OnDeleteCredentialsResponseDelegate?  OnDeleteCredentialsResponse;

        #endregion


        #region OnRegisterRequest/-Response

        /// <summary>
        /// An event fired whenever a registration request will be send.
        /// </summary>
        public event OnRegisterRequestDelegate?   OnRegisterRequest;

        /// <summary>
        /// An event fired whenever a HTTP registration request will be send.
        /// </summary>
        public event ClientRequestLogHandler?     OnRegisterHTTPRequest;

        /// <summary>
        /// An event fired whenever a response to a HTTP registration request had been received.
        /// </summary>
        public event ClientResponseLogHandler?    OnRegisterHTTPResponse;

        /// <summary>
        /// An event fired whenever a response to a registration request had been received.
        /// </summary>
        public event OnRegisterResponseDelegate?  OnRegisterResponse;

        #endregion

        #endregion

        #region Custom JSON parsers

        public CustomJObjectParserDelegate<VersionInformation>?   CustomVersionInformationParser     { get; set; }
        public CustomJObjectParserDelegate<VersionDetail>?        CustomVersionDetailParser          { get; set; }
        public CustomJObjectParserDelegate<Credentials>?          CustomCredentialsParser            { get; set; }

        #endregion

        #region Custom JSON serializers

        public CustomJObjectSerializerDelegate<Credentials>?      CustomCredentialsSerializer        { get; set; }
        public CustomJObjectSerializerDelegate<CredentialsRole>?  CustomCredentialsRoleSerializer    { get; set; }
        public CustomJObjectSerializerDelegate<BusinessDetails>?  CustomBusinessDetailsSerializer    { get; set; }


        public CustomJObjectSerializerDelegate<VersionDetail>?    CustomVersionDetailSerializer      { get; set; }
        public CustomJObjectSerializerDelegate<VersionEndpoint>?  CustomVersionEndpointSerializer    { get; set; }

        #endregion

        #region Constructor(s)

        #region CommonHTTPClient(CommonAPI, RemoteParty, ...)

        /// <summary>
        /// Create a new OCPI Common HTTP client.
        /// </summary>
        /// <param name="CommonAPI">The CommonAPI.</param>
        /// 
        /// <param name="RemoteParty">The remote party.</param>
        /// <param name="VirtualHostname">An optional HTTP virtual hostname.</param>
        /// <param name="Description">An optional description of this CPO client.</param>
        /// <param name="HTTPLogger"></param>
        /// 
        /// <param name="DisableLogging">Disable all logging.</param>
        /// <param name="LoggingPath"></param>
        /// <param name="LoggingContext">An optional context for logging.</param>
        /// <param name="LogfileCreator">A delegate to create a log file from the given context and log file name.</param>
        /// <param name="DNSClient">The DNS client to use.</param>
        public CommonHTTPClient(CommonAPI                                                 CommonAPI,

                                RemoteParty                                               RemoteParty,
                                HTTPHostname?                                             VirtualHostname   = null,
                                I18NString?                                               Description       = null,
                                org.GraphDefined.Vanaheimr.Hermod.HTTP.HTTPClientLogger?  HTTPLogger        = null,

                                Boolean?                                                  DisableLogging    = false,
                                String?                                                   LoggingPath       = null,
                                String?                                                   LoggingContext    = null,
                                OCPILogfileCreatorDelegate?                               LogfileCreator    = null,
                                IDNSClient?                                               DNSClient         = null)

            : base(RemoteParty.RemoteAccessInfos.First().VersionsURL ?? throw new ArgumentException(
                                                                                  "The given remote party must have at least one remote access info with a remote versions URL defined! Maybe it did not yet complete the registration process!",
                                                                                  nameof(RemoteParty)
                                                                              ),
                   Version.Id,
                   RemoteParty.RemoteAccessInfos.First().AccessToken,
                   RemoteParty.RemoteAccessInfos.First().AccessTokenIsBase64Encoded,

                   //VirtualHostname,
                   Description,
                   RemoteParty.RemoteAccessInfos.First().HTTPUserAgent ?? DefaultHTTPUserAgent,
                   RemoteParty.RemoteAccessInfos.First().Accept,
                   RemoteParty.RemoteAccessInfos.First().ContentType,
                   RemoteParty.RemoteAccessInfos.First().ConnectionType,
                   null,  // DefaultRequestBuilder

                   // Its own, or the API's for every party given none: see CommonHTTPAPI.RemoteCertificateValidator.
                   CommonAPI.BaseAPI.RemoteCertificateValidatorFor(RemoteParty.RemoteAccessInfos.First().RemoteCertificateValidator),
                   RemoteParty.RemoteAccessInfos.First().LocalCertificateSelector,
                   RemoteParty.RemoteAccessInfos.First().ClientCertificates,
                   RemoteParty.RemoteAccessInfos.First().ClientCertificateContext,
                   RemoteParty.RemoteAccessInfos.First().ClientCertificateChain,
                   RemoteParty.RemoteAccessInfos.First().TLSProtocols,
                   null,  // CipherSuitesPolicy
                   null,  // CertificateChainPolicy
                   null,  // CertificateRevocationCheckMode
                   null,  // ApplicationProtocols
                   null,  // AllowRenegotiation
                   null,  // AllowTLSResume
                   RemoteParty.RemoteAccessInfos.First().TOTPConfig,

                   RemoteParty.RemoteAccessInfos.First().MaxNumberOfPooledClients,

                   RemoteParty.RemoteAccessInfos.First().PreferIPv4,
                   null,  // ConnectTimeout
                   RemoteParty.RemoteAccessInfos.First().RequestTimeout,
                   null,  // SendTimeout
                   RemoteParty.RemoteAccessInfos.First().TransmissionRetryDelay,
                   RemoteParty.RemoteAccessInfos.First().MaxNumberOfRetries,
                   RemoteParty.RemoteAccessInfos.First().InternalBufferSize,

                   null,  // ConsumeRequestChunkedTEImmediately 
                   null,  // ConsumeResponseChunkedTEImmediately

                   //HTTPLogger,

                   DisableLogging,
                   DNSClient)

        {

            this.CommonAPI    = CommonAPI;

            // A URL a peer handed in is connected to only where the API allows: see CommonHTTPAPI.RemoteNetworkAcl.
            this.RemoteNetworkAcl           = CommonAPI.BaseAPI.RemoteNetworkAcl;
            this.NewHTTPClient.RemoteNetworkAcl  = CommonAPI.BaseAPI.RemoteNetworkAcl;
            this.RemoteParty  = RemoteParty;

            if (!RemoteParty.RemoteAccessInfos.Any())
                throw new ArgumentException(
                          "The given remote party must have at least one remote access info defined!",
                          nameof(RemoteParty)
                      );

            this.Counters     = new CommonAPICounters();

            base.HTTPLogger   = this.DisableLogging == false
                                    ? new HTTPClientLogger(
                                          this,
                                          LoggingPath,
                                          LoggingContext,
                                          LogfileCreator
                                      )
                                    : null;

        }

        #endregion

        #region CommonHTTPClient(CommonAPI, RemotePartyId, RemoteVersionsURL, RemoteAccessToken, ...)

        /// <summary>
        /// Create a new OCPI Common HTTP client.
        /// We will start the OCPI registration process afterwards.
        /// </summary>
        /// <param name="CommonAPI">The CommonAPI.</param>
        /// <param name="RemotePartyId">The identification of the remote party.</param>
        /// 
        /// <param name="RemoteVersionsURL">The remote URL of the "OCPI Versions" endpoint to connect to.</param>
        /// <param name="RemoteAccessToken">An optional remote access token to use.</param>
        /// <param name="RemoteAccessTokenBase64Encoding">Whether the optional remote access token is Base64 encoded.</param>
        /// <param name="RemoteTOTPConfig">An optional Time-Based One-Time Password (TOTP) configuration as 2nd factor authentication.</param>
        /// 
        /// <param name="VirtualHostname">An optional HTTP virtual hostname.</param>
        /// <param name="Description">An optional description of this OCPI Common client.</param>
        /// <param name="PreferIPv4">Whether IPv4 should be preferred over IPv6.</param>
        /// <param name="RemoteCertificateValidator">The remote TLS certificate validator.</param>
        /// <param name="LocalCertificateSelector">An optional local TLS certificate selector.</param>
        /// <param name="ClientCertificates">An optional TLS client certificate to use for HTTP authentication.</param>
        /// <param name="ClientCertificateContext">An optional TLS client certificate context.</param>
        /// <param name="ClientCertificateChain">An optional TLS client certificate chain.</param>
        /// <param name="TLSProtocols">Optional list of allowed TLS protocols.</param>
        /// <param name="ContentType">The optional HTTP content type to use.</param>
        /// <param name="Accept">The optional HTTP accept header to use.</param>
        /// <param name="HTTPUserAgent">The HTTP user agent identification.</param>
        /// <param name="RequestTimeout">An optional request timeout.</param>
        /// <param name="TransmissionRetryDelay">The delay between transmission retries.</param>
        /// <param name="MaxNumberOfRetries">The maximum number of transmission retries for HTTP request.</param>
        /// <param name="InternalBufferSize"></param>
        /// <param name="UseHTTPPipelining"></param>
        /// <param name="HTTPLogger"></param>
        /// 
        /// <param name="DisableLogging">Disable all logging.</param>
        /// <param name="LoggingPath"></param>
        /// <param name="LoggingContext">An optional context for logging.</param>
        /// <param name="LogfileCreator">A delegate to create a log file from the given context and log file name.</param>
        /// <param name="DNSClient">The DNS client to use.</param>
        public CommonHTTPClient(CommonAPI                                                  CommonAPI,
                                RemoteParty_Id                                             RemotePartyId,

                                URL                                                        RemoteVersionsURL,
                                AccessToken?                                               RemoteAccessToken                 = null,
                                Boolean?                                                   RemoteAccessTokenBase64Encoding   = null,
                                TOTPConfig?                                                RemoteTOTPConfig                  = null,

                                HTTPHostname?                                              VirtualHostname                   = null,
                                I18NString?                                                Description                       = null,
                                IPVersionPreference?                                       PreferIPv4                        = null,
                                RemoteTLSServerCertificateValidationHandler<IHTTPClient>?  RemoteCertificateValidator        = null,
                                LocalCertificateSelectionHandler?                          LocalCertificateSelector          = null,
                                IEnumerable<X509Certificate2>?                             ClientCertificates                = null,
                                SslStreamCertificateContext?                               ClientCertificateContext          = null,
                                IEnumerable<X509Certificate2>?                             ClientCertificateChain            = null,
                                SslProtocols?                                              TLSProtocols                      = null,
                                HTTPContentType?                                           ContentType                       = null,
                                AcceptTypes?                                               Accept                            = null,
                                String?                                                    HTTPUserAgent                     = null,
                                TimeSpan?                                                  RequestTimeout                    = null,
                                TransmissionRetryDelayDelegate?                            TransmissionRetryDelay            = null,
                                UInt16?                                                    MaxNumberOfRetries                = null,
                                UInt32?                                                    InternalBufferSize                = null,
                                Boolean?                                                   UseHTTPPipelining                 = null,
                                HTTPModifiers?                                             OUT                               = null,
                                org.GraphDefined.Vanaheimr.Hermod.HTTP.HTTPClientLogger?   HTTPLogger                        = null,

                                Boolean?                                                   DisableLogging                    = false,
                                String?                                                    LoggingPath                       = null,
                                String?                                                    LoggingContext                    = null,
                                OCPILogfileCreatorDelegate?                                LogfileCreator                    = null,
                                IDNSClient?                                                DNSClient                         = null)

            : this(CommonAPI,
                   new RemoteParty(

                       RemotePartyId,
                       [],

                       RemoteVersionsURL,
                       RemoteAccessToken,
                       RemoteAccessTokenBase64Encoding,
                       RemoteTOTPConfig,

                       PreferIPv4,
                       RemoteCertificateValidator,
                       LocalCertificateSelector,
                       ClientCertificates,
                       ClientCertificateContext,
                       ClientCertificateChain,
                       TLSProtocols,
                       ContentType,
                       Accept,
                       HTTPUserAgent,
                       RequestTimeout,
                       TransmissionRetryDelay,
                       MaxNumberOfRetries,
                       InternalBufferSize,
                       UseHTTPPipelining,
                       OUT,

                       null,  // RemoteStatus
                       null,  // RemoteVersionIds
                       null,  // SelectedVersionId
                       null,  // RemoteAccessNotBefore
                       null,  // RemoteAccessNotAfter
                       null,  // RemoteAllowDowngrades

                       PartyStatus.PRE_REMOTE_REGISTRATION,

                       null,  // Created
                       null   // LastUpdated

                   ),
                   VirtualHostname,
                   Description,
                   HTTPLogger,

                   DisableLogging,
                   LoggingPath,
                   LoggingContext,
                   LogfileCreator,
                   DNSClient)

        { }

        #endregion

        #endregion


        #region GetVersions         (...)

        /// <summary>
        /// Get versions.
        /// </summary>
        /// <param name="RequestTimestamp">The optional timestamp of the request.</param>
        /// <param name="EventTrackingId">An optional event tracking identification for correlating this request with other events.</param>
        /// <param name="RequestTimeout">An optional timeout for this request.</param>
        /// <param name="CancellationToken">A cancellation token to cancel the operation.</param>
        public async Task<OCPIResponse<IEnumerable<VersionInformation>>>

            GetVersions(Request_Id?        RequestId           = null,
                        Correlation_Id?    CorrelationId       = null,

                        DateTimeOffset?    RequestTimestamp    = null,
                        EventTracking_Id?  EventTrackingId     = null,
                        TimeSpan?          RequestTimeout      = null,
                        CancellationToken  CancellationToken   = default)

        {

            #region Init

            var requestId         = RequestId        ?? Request_Id.    NewRandom();
            var correlationId     = CorrelationId    ?? Correlation_Id.NewRandom();

            var requestTimestamp  = RequestTimestamp ?? Timestamp.Now;
            var eventTrackingId   = EventTrackingId  ?? EventTracking_Id.New;
            var requestTimeout    = RequestTimeout   ?? base.RequestTimeout;

            var startTime         = Timestamp.Now;
            var stopwatch         = Stopwatch.StartNew();

            Counters.GetVersions.IncRequests_OK();

            #endregion

            #region Send OnGetVersionsRequest event

            await LogEvent(
                      OnGetVersionsRequest,
                      loggingDelegate => loggingDelegate.Invoke(
                          startTime,
                          requestTimestamp,
                          this,
                          $"{nameof(CommonHTTPClient)} {RemoteParty?.Id}",
                          eventTrackingId,

                          requestId,
                          correlationId,

                          requestTimeout
                      )
                  );

            #endregion


            Byte                                           transmissionRetry = 0;
            OCPIResponse<IEnumerable<VersionInformation>>  response;

            do
            {

                try
                {

                    #region Upstream HTTP request...

                    var httpResponse = await NewHTTPClient.GET(
                                                 Path:                  RemoteURL.Path,
                                                 Accept:                ocpiAcceptTypes,
                                                 Authentication:        TokenAuth,
                                                 RequestBuilder:        requestBuilder => {
                                                                            requestBuilder.Set(HTTPHeaders.X_Request_ID,     requestId);
                                                                            requestBuilder.Set(HTTPHeaders.X_Correlation_ID, correlationId);
                                                                        },
                                                 RequestLogDelegate:    OnGetVersionsHTTPRequest,
                                                 ResponseLogDelegate:   OnGetVersionsHTTPResponse,
                                                 EventTrackingId:       eventTrackingId,
                                                 NumberOfRetry:         transmissionRetry,
                                                 RequestTimeout:        RequestTimeout ?? this.RequestTimeout,
                                                 CancellationToken:     CancellationToken).

                                             ConfigureAwait(false);

                    #endregion

                    #region Documentation

                    // {
                    //   "data": [
                    //     {
                    //       "version": "2.2",
                    //       "url":     "https://example.com/ocpi/versions/2.2/"
                    //     }
                    //   ],
                    //   "status_code": 1000,
                    //   "timestamp":  "2020-10-05T21:15:30.134Z"
                    // }

                    #endregion

                    response = OCPIResponse<VersionInformation>.ParseJArray(
                                   httpResponse,
                                   requestId,
                                   correlationId,
                                   json => VersionInformation.Parse(
                                               json,
                                               CustomVersionInformationParser
                                           )
                               );

                    switch (response.StatusCode.Value)
                    {

                        case 1000:

                            if (response.Data is not null)
                            {

                                versions.Clear();

                                foreach (var versionInformation in response.Data)
                                {
                                    versions.TryAdd(
                                        versionInformation.Id,
                                        versionInformation.URL
                                    );
                                }

                            }

                            break;

                    }

                }
                catch (Exception e)
                {
                    response = OCPIResponse<IEnumerable<VersionInformation>>.Exception(e);
                }

            }
            while (transmissionRetry++ < MaxNumberOfRetries &&
                   response.HTTPResponse?.HTTPStatusCode.IsReasonForRetransmission == true);


            #region Update counters

            if (response.HTTPResponse?.HTTPStatusCode == HTTPStatusCode.OK)
                Counters.GetVersions.IncResponses_OK();
            else
                Counters.GetVersions.IncResponses_Error();

            #endregion

            #region Send OnGetVersionsResponse event

            stopwatch.Stop();
            var endTime = Timestamp.Now;

            await LogEvent(
                      OnGetVersionsResponse,
                      loggingDelegate => loggingDelegate.Invoke(
                          endTime,
                          requestTimestamp,
                          this,
                          $"{nameof(CommonHTTPClient)} {RemoteParty?.Id}",
                          eventTrackingId,

                          RequestId,
                          CorrelationId,

                          requestTimeout,
                          response.Data ?? [],
                          stopwatch.Elapsed
                      )
                  );

            #endregion

            return response;

        }

        #endregion

        #region GetVersionDetails   (VersionId, ...)

        /// <summary>
        /// Get versions.
        /// </summary>
        /// <param name="VersionId">The requested version.</param>
        /// 
        /// <param name="RequestTimestamp">The optional timestamp of the request.</param>
        /// <param name="EventTrackingId">An optional event tracking identification for correlating this request with other events.</param>
        /// <param name="RequestTimeout">An optional timeout for this request.</param>
        /// <param name="CancellationToken">A cancellation token to cancel the operation.</param>
        public async Task<OCPIResponse<Version_Id, VersionDetail>>

            GetVersionDetails(Version_Id?        VersionId             = null,
                              Boolean            SetAsDefaultVersion   = true,
                              Request_Id?        RequestId             = null,
                              Correlation_Id?    CorrelationId         = null,

                              DateTimeOffset?    RequestTimestamp      = null,
                              EventTracking_Id?  EventTrackingId       = null,
                              TimeSpan?          RequestTimeout        = null,
                              CancellationToken  CancellationToken     = default)

        {

            #region Init

            var versionId         = VersionId        ?? SelectedOCPIVersionId;
            var requestId         = RequestId        ?? Request_Id.    NewRandom();
            var correlationId     = CorrelationId    ?? Correlation_Id.NewRandom();

            var requestTimestamp  = RequestTimestamp ?? Timestamp.Now;
            var eventTrackingId   = EventTrackingId  ?? EventTracking_Id.New;
            var requestTimeout    = RequestTimeout   ?? base.RequestTimeout;

            var startTime         = Timestamp.Now;
            var stopwatch         = Stopwatch.StartNew();

            Counters.GetVersionDetails.IncRequests_OK();

            #endregion

            #region Send OnGetVersionDetailsRequest event

            await LogEvent(
                      OnGetVersionDetailsRequest,
                      loggingDelegate => loggingDelegate.Invoke(
                          startTime,
                          requestTimestamp,
                          this,
                          $"{nameof(CommonHTTPClient)} {RemoteParty?.Id}",
                          eventTrackingId,

                          versionId,
                          SetAsDefaultVersion,
                          requestId,
                          correlationId,

                          requestTimeout
                      )
                  );

            #endregion


            OCPIResponse<Version_Id, VersionDetail>? response = null;

            if (!versionId.HasValue)
                response = OCPIResponse<Version_Id, VersionDetail>.Error("No version identification available!");

            else
            {

                if (!versions.ContainsKey(versionId.Value))
                {

                    var getVersionsResponse = await GetVersions(
                                                        EventTrackingId:    eventTrackingId,
                                                        CancellationToken:  CancellationToken
                                                    ).ConfigureAwait(false);

                    if (getVersionsResponse.StatusCode != StatusCode.Success)
                        response = OCPIResponse<Version_Id, VersionDetail>.Error(
                                       getVersionsResponse.StatusCode,
                                       getVersionsResponse.StatusMessage,
                                       getVersionsResponse.AdditionalInformation,
                                       getVersionsResponse.Timestamp,
                                       getVersionsResponse.HTTPResponse,
                                       getVersionsResponse.RequestId,
                                       getVersionsResponse.CorrelationId
                                   );

                }

                if (response is null)
                {

                    if (!versions.TryGetValue(versionId.Value, out var versionURL))
                        response = OCPIResponse<Version_Id, VersionDetail>.Error("Unknown version identification!");

                    else
                    {

                        Byte transmissionRetry = 0;

                        do
                        {

                            try
                            {

                                #region Upstream HTTP request...

                                var httpResponse = await NewHTTPClient.GET(
                                                             Path:                  versionURL.Path,
                                                             Accept:                ocpiAcceptTypes,
                                                             Authentication:        TokenAuth,
                                                             Connection:            ConnectionType.KeepAlive,
                                                             RequestBuilder:        requestBuilder => {
                                                                                        requestBuilder.Set(HTTPHeaders.X_Request_ID,     requestId);
                                                                                        requestBuilder.Set(HTTPHeaders.X_Correlation_ID, correlationId);
                                                                                    },
                                                             RequestLogDelegate:    OnGetVersionDetailsHTTPRequest,
                                                             ResponseLogDelegate:   OnGetVersionDetailsHTTPResponse,
                                                             EventTrackingId:       eventTrackingId,
                                                             NumberOfRetry:         transmissionRetry,
                                                             RequestTimeout:        RequestTimeout ?? this.RequestTimeout,
                                                             CancellationToken:     CancellationToken).

                                                         ConfigureAwait(false);

                                #endregion

                                #region Documentation

                                // {
                                //   "data": {
                                //     "version": "2.2",
                                //     "endpoints": [
                                //       {
                                //         "identifier": "sessions",
                                //         "role":       "SENDER",
                                //         "url":        "https://example.com/ocpi/cpo/2.2/sessions/"
                                //       },
                                //       {
                                //         "identifier": "tariffs",
                                //         "role":       "SENDER",
                                //         "url":        "https://example.com/ocpi/cpo/2.2/tariffs/"
                                //       },
                                //       {
                                //         "identifier": "hubclientinfo",
                                //         "role":       "RECEIVER",
                                //         "url":        "https://example.com/ocpi/cpo/2.2/hubclientinfo/"
                                //       },
                                //       {
                                //         "identifier": "locations",
                                //         "role":       "SENDER",
                                //         "url":        "https://example.com/ocpi/cpo/2.2/locations/"
                                //       },
                                //       {
                                //         "identifier": "tokens",
                                //         "role":       "RECEIVER",
                                //         "url":        "https://example.com/ocpi/cpo/2.2/tokens/"
                                //       },
                                //       {
                                //         "identifier": "commands",
                                //         "role":       "RECEIVER",
                                //         "url":        "https://example.com/ocpi/cpo/2.2/commands/"
                                //       },
                                //       {
                                //         "identifier": "credentials",
                                //         "role":       "RECEIVER",
                                //         "url":        "https://example.com/ocpi/2.2/credentials/"
                                //       },
                                //       {
                                //         "identifier": "credentials",
                                //         "role":       "SENDER",
                                //         "url":        "https://example.com/ocpi/2.2/credentials/"
                                //       }
                                //     ]
                                //   },
                                //   "status_code": 1000
                                // }

                                #endregion

                                response = OCPIResponse<Version_Id, VersionDetail>.ParseJObject(
                                               versionId.Value,
                                               httpResponse,
                                               requestId,
                                               correlationId,
                                               json => VersionDetail.Parse(
                                                           json,
                                                           CustomVersionDetailParser
                                                       )
                                           );

                                switch (response.StatusCode.Value)
                                {

                                    case 1000:

                                        if (response.Data is not null)
                                        {

                                            versionDetails.TryRemove(versionId.Value, out _);

                                            versionDetails.TryAdd(
                                                versionId.Value,
                                                response.Data
                                            );

                                            if (SetAsDefaultVersion)
                                                SelectedOCPIVersionId = VersionId;

                                        }

                                        break;

                                }

                            }

                            catch (Exception e)
                            {
                                response = OCPIResponse<Version_Id, VersionDetail>.Exception(e);
                            }

                        }
                        while (transmissionRetry++ < MaxNumberOfRetries &&
                               response.HTTPResponse?.HTTPStatusCode.IsReasonForRetransmission == true);

                    }

                }

            }


            #region Update counters

            if (response.HTTPResponse?.HTTPStatusCode == HTTPStatusCode.OK)
                Counters.GetVersionDetails.IncResponses_OK();
            else
                Counters.GetVersionDetails.IncResponses_Error();

            #endregion

            #region Send OnGetVersionDetailsResponse event

            stopwatch.Stop();
            var endTime = Timestamp.Now;

            await LogEvent(
                      OnGetVersionDetailsResponse,
                      loggingDelegate => loggingDelegate.Invoke(
                          endTime,
                          requestTimestamp,
                          this,
                          $"{nameof(CommonHTTPClient)} {RemoteParty?.Id}",
                          eventTrackingId,

                          versionId,
                          SetAsDefaultVersion,
                          requestId,
                          correlationId,

                          requestTimeout,
                          response.Data,
                          stopwatch.Elapsed
                      )
                  );

            #endregion

            return response;

        }

        #endregion


        #region GetModuleRemoteURL  (ModuleId, InterfaceRole, VersionId = null, ...)

        public async Task<URL?> GetModuleRemoteURL(Module_Id          ModuleId,
                                                   InterfaceRoles     InterfaceRole,
                                                   Version_Id?        VersionId           = null,

                                                   EventTracking_Id?  EventTrackingId     = null,
                                                   CancellationToken  CancellationToken   = default)
        {

            var versionId        = VersionId       ?? SelectedOCPIVersionId;
            var eventTrackingId  = EventTrackingId ?? EventTracking_Id.New;

            if (!versionId.HasValue)
            {

                if (!versionDetails.IsEmpty)
                    SelectedOCPIVersionId = versionId = versionDetails.Keys.OrderByDescending(id => id).First();
                else
                {

                    await GetVersions(
                              EventTrackingId:    eventTrackingId,
                              CancellationToken:  CancellationToken
                          );

                    if (!versions.IsEmpty)
                    {

                        SelectedOCPIVersionId = versionId = versions.Keys.OrderByDescending(id => id).First();

                        await GetVersionDetails(
                                  versionId.Value,
                                  EventTrackingId:    eventTrackingId,
                                  CancellationToken:  CancellationToken
                              );

                    }

                }

            }

            if (versionId.     HasValue)
            {

                if (!versionDetails.ContainsKey(versionId.Value))
                    await GetVersionDetails(
                              versionId.Value,
                              EventTrackingId:    eventTrackingId,
                              CancellationToken:  CancellationToken
                          );

                if (versionDetails.TryGetValue(versionId.Value, out var currentVersionDetails))
                {
                    foreach (var endpoint in currentVersionDetails.Endpoints)
                    {
                        if (endpoint.Identifier == ModuleId &&
                            endpoint.Role       == InterfaceRole)
                        {
                            return endpoint.URL;
                        }
                    }
                }

            }

            return new URL?();

        }

        #endregion

        #region GetModuleHTTPClient (ModuleId, InterfaceRole, VersionId = null, ...)

        /// <summary>
        /// OCPI allows every OCPI module to be hosted on a different server.
        /// </summary>
        /// <param name="ModuleId">The OCPI module identification.</param>
        /// <param name="VersionId">An optional OCPI version identification.</param>
        /// <param name="EventTrackingId">An optional event tracking identification for correlating this request with other events.</param>
        /// <param name="CancellationToken">A cancellation token to cancel the operation.</param>
        public async Task<HTTPClient?>

            GetModuleHTTPClient(Module_Id          ModuleId,
                                InterfaceRoles     InterfaceRole,
                                Version_Id?        VersionId           = null,

                                EventTracking_Id?  EventTrackingId     = null,
                                CancellationToken  CancellationToken   = default)

        {

            var remoteURL = await GetModuleRemoteURL(
                                      ModuleId,
                                      InterfaceRole,
                                      VersionId,
                                      EventTrackingId,
                                      CancellationToken
                                  );

            if (remoteURL.HasValue)
            {

                HTTPClient? httpClient = null;

                if (remoteURL.Value.Host.ToString() == NewHTTPClient.DomainName?.ToString())
                {
                    httpClient = NewHTTPClient;
                }

                else
                {

                    httpClient = new HTTPClient(

                                     remoteURL.Value,
                                     Description:                           NewHTTPClient.Description,
                                     HTTPUserAgent:                         NewHTTPClient.HTTPUserAgent,
                                     Accept:                                NewHTTPClient.Accept,
                                     ContentType:                           NewHTTPClient.ContentType,
                                     Connection:                            NewHTTPClient.Connection,
                                     DefaultRequestBuilder:                 NewHTTPClient.DefaultRequestBuilder,

                                     RemoteCertificateValidator:            (sender, certificate, chain, httpTestClient, policyErrors) => {
                                                                                var x = NewHTTPClient.RemoteCertificateValidator?.Invoke(sender, certificate, chain, httpTestClient, policyErrors);
                                                                                return x ?? TLSValidationResult.GeneralError();
                                                                            },
                                     LocalCertificateSelector:              NewHTTPClient.LocalCertificateSelector,
                                     ClientCertificates:                    NewHTTPClient.ClientCertificates,
                                     ClientCertificateContext:              NewHTTPClient.ClientCertificateContext,
                                     ClientCertificateChain:                NewHTTPClient.ClientCertificateChain,
                                     TLSProtocols:                          NewHTTPClient.TLSProtocols,
                                     CipherSuitesPolicy:                    NewHTTPClient.CipherSuitesPolicy,
                                     CertificateChainPolicy:                NewHTTPClient.CertificateChainPolicy,
                                     CertificateRevocationCheckMode:        NewHTTPClient.CertificateRevocationCheckMode,
                                     ApplicationProtocols:                  NewHTTPClient.ApplicationProtocols,
                                     AllowRenegotiation:                    NewHTTPClient.AllowRenegotiation,
                                     AllowTLSResume:                        NewHTTPClient.AllowTLSResume,

                                     IPVersionPreference:                   NewHTTPClient.IPVersionPreference,
                                     ConnectTimeout:                        NewHTTPClient.ConnectTimeout,
                                     ReceiveTimeout:                        NewHTTPClient.ReceiveTimeout,
                                     SendTimeout:                           NewHTTPClient.SendTimeout,
                                     TransmissionRetryDelay:                NewHTTPClient.TransmissionRetryDelay,
                                     MaxNumberOfRetries:                    NewHTTPClient.MaxNumberOfRetries,
                                     InternalBufferSize:                    NewHTTPClient.InternalBufferSize,

                                     ConsumeRequestChunkedTEImmediately:    NewHTTPClient.ConsumeRequestChunkedTEImmediately,
                                     ConsumeResponseChunkedTEImmediately:   NewHTTPClient.ConsumeResponseChunkedTEImmediately,

                                     DNSClient:                             NewHTTPClient.DNSClient

                                 ) {
                                     RemoteNetworkAcl                       = NewHTTPClient.RemoteNetworkAcl
                                 };

                }

                return httpClient;

            }

            return null;

        }

        #endregion


        #region GetCredentials      (...)

        /// <summary>
        /// Get our credentials from the remote API.
        /// </summary>
        /// <param name="VersionId">An optional OCPI version identification.</param>
        /// <param name="RequestId">An optional request identification.</param>
        /// <param name="CorrelationId">An optional request correlation identification.</param>
        /// 
        /// <param name="RequestTimestamp">The optional timestamp of the request.</param>
        /// <param name="EventTrackingId">An optional event tracking identification for correlating this request with other events.</param>
        /// <param name="RequestTimeout">An optional timeout for this request.</param>
        /// <param name="CancellationToken">A cancellation token to cancel the operation.</param>
        public async Task<OCPIResponse<Credentials>>

            GetCredentials(Version_Id?        VersionId           = null,
                           Request_Id?        RequestId           = null,
                           Correlation_Id?    CorrelationId       = null,

                           DateTimeOffset?    RequestTimestamp    = null,
                           EventTracking_Id?  EventTrackingId     = null,
                           TimeSpan?          RequestTimeout      = null,
                           CancellationToken  CancellationToken   = default)

        {

            #region Init

            var versionId         = VersionId        ?? SelectedOCPIVersionId;
            var requestId         = RequestId        ?? Request_Id.    NewRandom();
            var correlationId     = CorrelationId    ?? Correlation_Id.NewRandom();

            var requestTimestamp  = RequestTimestamp ?? Timestamp.Now;
            var eventTrackingId   = EventTrackingId  ?? EventTracking_Id.New;
            var requestTimeout    = RequestTimeout   ?? base.RequestTimeout;

            var startTime         = Timestamp.Now;
            var stopwatch         = Stopwatch.StartNew();

            Counters.GetCredentials.IncRequests_OK();

            #endregion

            #region Send OnGetCredentialsHTTPRequest event

            await LogEvent(
                      OnGetCredentialsRequest,
                      loggingDelegate => loggingDelegate.Invoke(
                          startTime,
                          requestTimestamp,
                          this,
                          $"{nameof(CommonHTTPClient)} {RemoteParty?.Id}",
                          eventTrackingId,

                          requestId,
                          correlationId,

                          versionId,

                          requestTimeout
                      )
                  );

            #endregion


            Byte                       transmissionRetry = 0;
            OCPIResponse<Credentials>  response;

            do
            {

                try
                {

                    var remoteURL = await GetModuleRemoteURL(
                                              Module_Id.Credentials,
                                              InterfaceRoles.RECEIVER,
                                              versionId,
                                              eventTrackingId,
                                              CancellationToken
                                          );

                    // Might be updated!
                    versionId ??= SelectedOCPIVersionId;

                    if      (!versionId.HasValue)
                        response = OCPIResponse<Credentials>.Error("No versionId available!");

                    else if (!remoteURL.HasValue)
                        response = OCPIResponse<Credentials>.Error("No remote URL available!");

                    else
                    {

                        #region Upstream HTTP request...

                        var httpResponse = await NewHTTPClient.GET(
                                                     Path:                  remoteURL.Value.Path,
                                                     Authentication:        TokenAuth,
                                                     RequestBuilder:        requestBuilder => {
                                                                                requestBuilder.Set(HTTPHeaders.X_Request_ID,     requestId);
                                                                                requestBuilder.Set(HTTPHeaders.X_Correlation_ID, correlationId);
                                                                            },
                                                     RequestLogDelegate:    OnGetCredentialsHTTPRequest,
                                                     ResponseLogDelegate:   OnGetCredentialsHTTPResponse,
                                                     EventTrackingId:       eventTrackingId,
                                                     NumberOfRetry:         transmissionRetry,
                                                     RequestTimeout:        RequestTimeout ?? this.RequestTimeout,
                                                     CancellationToken:     CancellationToken).

                                                 ConfigureAwait(false);

                        #endregion

                        response = OCPIResponse<Credentials>.ParseJObject(
                                       httpResponse,
                                       requestId,
                                       correlationId,
                                       json => OCPIv2_2_1.Credentials.Parse(
                                                   json,
                                                   CustomCredentialsParser
                                               )
                                   );

                    }

                }
                catch (Exception e)
                {
                    response = OCPIResponse<String, Credentials>.Exception(e);
                }

            }
            while (transmissionRetry++ < MaxNumberOfRetries &&
                   response.HTTPResponse?.HTTPStatusCode.IsReasonForRetransmission == true);


            #region Update counters

            if (response.HTTPResponse?.HTTPStatusCode == HTTPStatusCode.OK)
                Counters.GetCredentials.IncResponses_OK();
            else
                Counters.GetCredentials.IncResponses_Error();

            #endregion

            #region Send OnGetCredentialsHTTPResponse event

            stopwatch.Stop();
            var endTime = Timestamp.Now;

            await LogEvent(
                      OnGetCredentialsResponse,
                      loggingDelegate => loggingDelegate.Invoke(
                          endTime,
                          requestTimestamp,
                          this,
                          $"{nameof(CommonHTTPClient)} {RemoteParty?.Id}",
                          eventTrackingId,

                          requestId,
                          correlationId,

                          versionId,

                          requestTimeout,
                          response.Data,
                          stopwatch.Elapsed
                      )
                  );

            #endregion

            return response;

        }

        #endregion

        #region PostCredentials     (Credentials, ...)

        /// <summary>
        /// Post our credentials onto the remote API.
        /// </summary>
        /// <param name="Credentials">The credentials to store/post at/onto the remote API.</param>
        /// 
        /// <param name="VersionId">An optional OCPI version identification.</param>
        /// <param name="RequestId">An optional request identification.</param>
        /// <param name="CorrelationId">An optional request correlation identification.</param>
        /// 
        /// <param name="RequestTimestamp">The optional timestamp of the request.</param>
        /// <param name="EventTrackingId">An optional event tracking identification for correlating this request with other events.</param>
        /// <param name="RequestTimeout">An optional timeout for this request.</param>
        /// <param name="CancellationToken">A cancellation token to cancel the operation.</param>
        public async Task<OCPIResponse<Credentials>>

            PostCredentials(Credentials        Credentials,

                            Version_Id?        VersionId           = null,
                            Request_Id?        RequestId           = null,
                            Correlation_Id?    CorrelationId       = null,

                            DateTimeOffset?    RequestTimestamp    = null,
                            EventTracking_Id?  EventTrackingId     = null,
                            TimeSpan?          RequestTimeout      = null,
                            CancellationToken  CancellationToken   = default)

        {

            #region Init

            var versionId         = VersionId        ?? SelectedOCPIVersionId;
            var requestId         = RequestId        ?? Request_Id.    NewRandom();
            var correlationId     = CorrelationId    ?? Correlation_Id.NewRandom();

            var requestTimestamp  = RequestTimestamp ?? Timestamp.Now;
            var eventTrackingId   = EventTrackingId  ?? EventTracking_Id.New;
            var requestTimeout    = RequestTimeout   ?? base.RequestTimeout;

            var startTime         = Timestamp.Now;
            var stopwatch         = Stopwatch.StartNew();

            Counters.PostCredentials.IncRequests_OK();

            #endregion

            #region Send OnPostCredentialsHTTPRequest event

            await LogEvent(
                      OnPostCredentialsRequest,
                      loggingDelegate => loggingDelegate.Invoke(
                          startTime,
                          requestTimestamp,
                          this,
                          $"{nameof(CommonHTTPClient)} {RemoteParty?.Id}",
                          eventTrackingId,

                          requestId,
                          correlationId,

                          versionId,
                          Credentials,

                          requestTimeout
                      )
                  );

            #endregion


            Byte                       transmissionRetry = 0;
            OCPIResponse<Credentials>  response;

            do
            {

                try
                {

                    var remoteURL = await GetModuleRemoteURL(
                                              Module_Id.Credentials,
                                              InterfaceRoles.RECEIVER,
                                              VersionId,
                                              eventTrackingId,
                                              CancellationToken
                                          );

                    // Might have been updated!
                    versionId ??= SelectedOCPIVersionId;

                    if (!versionId.HasValue)
                        response = OCPIResponse<Credentials>.Error("No versionId available!");

                    else if (!remoteURL.HasValue)
                        response = OCPIResponse<Credentials>.Error("No remote URL available!");

                    else
                    {

                        #region Upstream HTTP request...

                        var httpResponse = await NewHTTPClient.POST(
                                                     Path:                  remoteURL.Value.Path,
                                                     Content:               Credentials.ToJSON(
                                                                                CustomCredentialsSerializer,
                                                                                CustomCredentialsRoleSerializer,
                                                                                CustomBusinessDetailsSerializer
                                                                            ).ToUTF8Bytes(JSONFormatting),
                                                     Authentication:        TokenAuth,
                                                     Connection:            ConnectionType.Close,
                                                     RequestBuilder:        requestBuilder => {
                                                                                requestBuilder.Set(HTTPHeaders.X_Request_ID,     requestId);
                                                                                requestBuilder.Set(HTTPHeaders.X_Correlation_ID, correlationId);
                                                                            },
                                                     RequestLogDelegate:    OnPostCredentialsHTTPRequest,
                                                     ResponseLogDelegate:   OnPostCredentialsHTTPResponse,
                                                     EventTrackingId:       eventTrackingId,
                                                     NumberOfRetry:         transmissionRetry,
                                                     RequestTimeout:        RequestTimeout ?? this.RequestTimeout,
                                                     CancellationToken:     CancellationToken).

                                                 ConfigureAwait(false);

                        #endregion

                        response = OCPIResponse<Credentials>.ParseJObject(
                                       httpResponse,
                                       requestId,
                                       correlationId,
                                       json => Credentials.Parse(
                                                   json,
                                                   CustomCredentialsParser
                                               )
                                   );

                    }

                }
                catch (Exception e)
                {
                    response = OCPIResponse<String, Credentials>.Exception(e);
                }

            }
            while (transmissionRetry++ < MaxNumberOfRetries &&
                   response.HTTPResponse?.HTTPStatusCode.IsReasonForRetransmission == true);


            #region Update counters

            if (response.HTTPResponse?.HTTPStatusCode == HTTPStatusCode.OK)
                Counters.PostCredentials.IncResponses_OK();
            else
                Counters.PostCredentials.IncResponses_Error();

            #endregion

            #region Send OnPostCredentialsHTTPResponse event

            stopwatch.Stop();
            var endTime = Timestamp.Now;

            await LogEvent(
                      OnPostCredentialsResponse,
                      loggingDelegate => loggingDelegate.Invoke(
                          endTime,
                          requestTimestamp,
                          this,
                          $"{nameof(CommonHTTPClient)} {RemoteParty?.Id}",
                          eventTrackingId,

                          RequestId,
                          CorrelationId,

                          versionId,
                          Credentials,

                          requestTimeout,
                          response.Data,
                          stopwatch.Elapsed
                      )
                  );

            #endregion

            return response;

        }

        #endregion

        #region TryPutCredentials   (Credentials, ...)

        /// <summary>
        /// Put our credentials onto the remote API, take its own from the
        /// answer - and say whether the file of the remote parties took what
        /// that changed.
        /// </summary>
        /// <remarks>
        /// <para>
        /// The token of the credentials, the one the other side is to call
        /// back with, is stored before anything is sent, beside the one it
        /// holds until it answers. Where the file refuses it, nothing is sent,
        /// and nothing has changed: NotSaved, and the response says why.
        /// </para>
        /// <para>
        /// Where the other side accepted and the file refuses what its answer
        /// changed, the change is kept, because both sides use the new tokens
        /// already: in effect, and written down with the next line the file
        /// takes, or when the base API is disposed. NotSaved, and the response
        /// is the other side's.
        /// </para>
        /// <para>
        /// Where the other side accepted with other roles than it holds here,
        /// its new tokens are taken and stored all the same, because it uses
        /// them already, and its roles stay as they were: the warning of the
        /// result says so.
        /// </para>
        /// </remarks>
        /// <param name="Credentials">The credentials to store/put at/onto the remote API.</param>
        /// 
        /// <param name="VersionId">An optional OCPI version identification.</param>
        /// <param name="RequestId">An optional request identification.</param>
        /// <param name="CorrelationId">An optional request correlation identification.</param>
        /// 
        /// <param name="RequestTimestamp">The optional timestamp of the request.</param>
        /// <param name="EventTrackingId">An optional event tracking identification for correlating this request with other events.</param>
        /// <param name="RequestTimeout">An optional timeout for this request.</param>
        /// <param name="CancellationToken">A cancellation token to cancel the operation.</param>
        public async Task<CredentialsResult>

            TryPutCredentials(Credentials        Credentials,

                              Version_Id?        VersionId           = null,
                              Request_Id?        RequestId           = null,
                              Correlation_Id?    CorrelationId       = null,

                              DateTimeOffset?    RequestTimestamp    = null,
                              EventTracking_Id?  EventTrackingId     = null,
                              TimeSpan?          RequestTimeout      = null,
                              CancellationToken  CancellationToken   = default)

        {

            #region Init

            var versionId         = VersionId        ?? SelectedOCPIVersionId;
            var requestId         = RequestId        ?? Request_Id.    NewRandom();
            var correlationId     = CorrelationId    ?? Correlation_Id.NewRandom();

            var requestTimestamp  = RequestTimestamp ?? Timestamp.Now;
            var eventTrackingId   = EventTrackingId  ?? EventTracking_Id.New;
            var requestTimeout    = RequestTimeout   ?? base.RequestTimeout;

            var startTime         = Timestamp.Now;
            var stopwatch         = Stopwatch.StartNew();

            Counters.PutCredentials.IncRequests_OK();

            #endregion

            #region Send OnPutCredentialsHTTPRequest event

            await LogEvent(
                      OnPutCredentialsRequest,
                      loggingDelegate => loggingDelegate.Invoke(
                          startTime,
                          requestTimestamp,
                          this,
                          $"{nameof(CommonHTTPClient)} {RemoteParty?.Id}",
                          eventTrackingId,

                          requestId,
                          correlationId,

                          versionId,
                          Credentials,

                          requestTimeout
                      )
                  );

            #endregion


            Byte                       transmissionRetry = 0;
            OCPIResponse<Credentials>  response;
            String?                    notSaved          = null;
            String?                    warning           = null;
            var                        sent              = false;
            var                        storedHere        = !HasLocalToken(Credentials.Token);

            do
            {

                try
                {

                    var remoteURL = await GetModuleRemoteURL(
                                              Module_Id.Credentials,
                                              InterfaceRoles.RECEIVER,
                                              VersionId,
                                              eventTrackingId,
                                              CancellationToken
                                          );

                    // Might have been updated!
                    versionId ??= SelectedOCPIVersionId;

                    if (!versionId.HasValue)
                        response = OCPIResponse<Credentials>.Error("No versionId available!");

                    else if (!remoteURL.HasValue)
                        response = OCPIResponse<Credentials>.Error("No remote URL available!");

                    // The new token opens our door before it leaves the house, as
                    // CREDENTIALS_TOKEN_B does for TryRegister - and where the file
                    // refuses it, nothing leaves the house.
                    else if ((notSaved = await StoreCredentialTokenB(Credentials.Token, eventTrackingId)) is not null)
                        response = OCPIResponse<Credentials>.Error($"Nothing was sent: the token the other side would call back with could not be stored - {notSaved}");

                    else
                    {

                        #region Upstream HTTP request...

                        sent = true;

                        var httpResponse = await NewHTTPClient.PUT(
                                                     Path:                  remoteURL.Value.Path,
                                                     Content:               Credentials.ToJSON(
                                                                                CustomCredentialsSerializer,
                                                                                CustomCredentialsRoleSerializer,
                                                                                CustomBusinessDetailsSerializer
                                                                            ).ToUTF8Bytes(JSONFormatting),
                                                     Authentication:        TokenAuth,
                                                     RequestBuilder:        requestBuilder => {
                                                                                requestBuilder.Set(HTTPHeaders.X_Request_ID,     requestId);
                                                                                requestBuilder.Set(HTTPHeaders.X_Correlation_ID, correlationId);
                                                                            },
                                                     RequestLogDelegate:    OnPutCredentialsHTTPRequest,
                                                     ResponseLogDelegate:   OnPutCredentialsHTTPResponse,
                                                     EventTrackingId:       eventTrackingId,
                                                     NumberOfRetry:         transmissionRetry,
                                                     RequestTimeout:        RequestTimeout ?? this.RequestTimeout,
                                                     CancellationToken:     CancellationToken).

                                                 ConfigureAwait(false);

                        #endregion

                        response = OCPIResponse<Credentials>.ParseJObject(
                                       httpResponse,
                                       requestId,
                                       correlationId,
                                       json => Credentials.Parse(
                                                   json,
                                                   CustomCredentialsParser
                                               )
                                   );

                        if (response.Data is not null)
                        {

                            // The other side uses the new tokens from its answer on - also where
                            // it answers with other roles than it holds here: it has switched
                            // already. So they are taken and stored, its roles stay as they were,
                            // and the result says what was not taken.
                            TokenAuth = TokenAuthFor(response.Data.Token);

                            var oldRemoteParty = this.RemoteParty;

                            if (oldRemoteParty is null)
                                warning = "This client knows no remote party: the new tokens are in effect for it alone, and nothing was stored.";

                            else
                            {

                                // Validate, that the credentials roles had not been changed!
                                var sameRoles = SameRoles(oldRemoteParty.Roles, response.Data.Roles);

                                if (!sameRoles)
                                    warning = $"The other side answered with other roles than it holds here - {Described(response.Data.Roles)} instead of {Described(oldRemoteParty.Roles)}: its new token is in effect and stored, its roles stay as they were.";

                                // How the other side is reached stays as it is - its client
                                // certificates above all, without which a peer that asks for
                                // them would shut us out after the renewal - and so does the
                                // rest of the party, when it was added and the versions it sees:
                                // only the tokens and the versions it speaks are new.
                                var party   = CommonAPI.GetRemoteParty(oldRemoteParty.Id) ?? oldRemoteParty;
                                var remote  = party.RemoteAccessInfos.FirstOrDefault();
                                var local   = party.LocalAccessInfos.ReplacedBy(Credentials.Token);

                                // Only the access token and the business details are allowed to be changed!
                                var result = await CommonAPI.AddOrUpdateRemoteParty(

                                                       Id:                  oldRemoteParty.Id,
                                                       CredentialsRoles:    oldRemoteParty.Roles,// response.Data.Roles,

                                                       Status:              PartyStatus.ENABLED,

                                                       LocalAccessToken:    Credentials.Token,
                                                       RemoteVersionsURL:   response.Data.URL,
                                                       RemoteAccessToken:   response.Data.Token,
                                                       RemoteStatus:        RemoteAccessStatus.ONLINE,
                                                       RemoteVersionIds:    [ Version.Id ],
                                                       SelectedVersionId:   Version.Id,

                                                       RemoteAccessTokenBase64Encoding:  remote?.AccessTokenIsBase64Encoded,
                                                       RemoteTOTPConfig:                 remote?.TOTPConfig,
                                                       PreferIPv4:                       remote?.PreferIPv4,
                                                       RemoteCertificateValidator:       remote?.RemoteCertificateValidator,
                                                       LocalCertificateSelector:         remote?.LocalCertificateSelector,
                                                       ClientCertificates:               remote?.ClientCertificates,
                                                       ClientCertificateContext:         remote?.ClientCertificateContext,
                                                       ClientCertificateChain:           remote?.ClientCertificateChain,
                                                       TLSProtocols:                     remote?.TLSProtocols,
                                                       ContentType:                      remote?.ContentType,
                                                       Accept:                           remote?.Accept,
                                                       HTTPUserAgent:                    remote?.HTTPUserAgent,
                                                       RequestTimeout:                   remote?.RequestTimeout,
                                                       TransmissionRetryDelay:           remote?.TransmissionRetryDelay,
                                                       MaxNumberOfRetries:               remote?.MaxNumberOfRetries,
                                                       InternalBufferSize:               remote?.InternalBufferSize,
                                                       UseHTTPPipelining:                remote?.UseHTTPPipelining,
                                                       OUT:                              remote?.OUT,
                                                       RemoteAccessNotBefore:            remote?.NotBefore,
                                                       RemoteAccessNotAfter:             remote?.NotAfter,
                                                       RemoteAllowDowngrades:            remote?.AllowDowngrades,
                                                       VisibleVersionIds:                party.VisibleVersionIds,
                                                       Created:                          party.Created,
                                                       LocalAccessTokenBase64Encoding:   local?.AccessTokenIsBase64Encoded,
                                                       LocalTOTPConfig:                  local?.TOTPConfig,
                                                       IN:                               local?.IN,
                                                       LocalAccessNotBefore:             local?.NotBefore,
                                                       LocalAccessNotAfter:              local?.NotAfter,
                                                       LocalAllowDowngrades:             local?.AllowDowngrades,

                                                       LocalAccessStatus:   AccessStatus.ALLOWED,
                                                       KeepWhereNotSaved:   true

                                                   );

                                if (result.NotSaved)
                                    notSaved = result.ErrorResponse;

                                if (!result.IsSuccess)
                                    DebugX.Log("Illegal AddOrUpdateRemoteParty(...) after PutCredentials(...)!");

                            }

                        }

                    }

                }
                catch (Exception e)
                {
                    response = OCPIResponse<String, Credentials>.Exception(e);
                }

            }
            while (transmissionRetry++ < MaxNumberOfRetries &&
                   response.HTTPResponse?.HTTPStatusCode.IsReasonForRetransmission == true);


            // A renewal that definitely failed takes back the token it stored: nothing
            // was sent, or the other side answered without credentials. Where it was
            // sent and no answer came - a timeout, a connection that broke, a gateway
            // that gave up waiting - the other side may hold it: it stays, pending,
            // and the next registration with this party sends it again.
            if (response.Data is null && ((!sent && storedHere) || Answered(response.HTTPResponse)))
                notSaved ??= await WithdrawCredentialTokenB(Credentials.Token, eventTrackingId);

            #region Update counters

            if (response.HTTPResponse?.HTTPStatusCode == HTTPStatusCode.OK)
                Counters.PutCredentials.IncResponses_OK();
            else
                Counters.PutCredentials.IncResponses_Error();

            #endregion

            #region Send OnPutCredentialsHTTPResponse event

            stopwatch.Stop();
            var endTime = Timestamp.Now;

            await LogEvent(
                      OnPutCredentialsResponse,
                      loggingDelegate => loggingDelegate.Invoke(
                          endTime,
                          requestTimestamp,
                          this,
                          $"{nameof(CommonHTTPClient)} {RemoteParty?.Id}",
                          eventTrackingId,

                          requestId,
                          correlationId,

                          versionId,
                          Credentials,

                          requestTimeout,
                          response.Data,
                          stopwatch.Elapsed
                      )
                  );

            #endregion

            return new CredentialsResult(
                       response,
                       notSaved is not null,
                       notSaved,
                       warning
                   );

        }

        #endregion

        #region (private static) SameRoles(Held, Answered) / Described(Roles)

        /// <summary>
        /// Whether the roles the other side answered with are those it holds
        /// here: as many, and each of them by its party and role.
        /// </summary>
        private static Boolean SameRoles(IEnumerable<CredentialsRole>  Held,
                                         IEnumerable<CredentialsRole>  Answered)

            => Held.Count() == Answered.Count() &&
               Answered.All(answered => Held.Any(held => held.PartyId == answered.PartyId &&
                                                         held.Role    == answered.Role));

        private static String Described(IEnumerable<CredentialsRole> Roles)

            => String.Join(", ", Roles.Select(role => $"{role.PartyId} {role.Role}"));

        #endregion

        #region PutCredentials      (Credentials, ...)

        /// <summary>
        /// Put our credentials onto the remote API - see TryPutCredentials,
        /// which also says whether the file of the remote parties took what
        /// that changed.
        /// </summary>
        public async Task<OCPIResponse<Credentials>>

            PutCredentials(Credentials        Credentials,

                           Version_Id?        VersionId           = null,
                           Request_Id?        RequestId           = null,
                           Correlation_Id?    CorrelationId       = null,

                           DateTimeOffset?    RequestTimestamp    = null,
                           EventTracking_Id?  EventTrackingId     = null,
                           TimeSpan?          RequestTimeout      = null,
                           CancellationToken  CancellationToken   = default)

            => (await TryPutCredentials(
                          Credentials,
                          VersionId,
                          RequestId,
                          CorrelationId,
                          RequestTimestamp,
                          EventTrackingId,
                          RequestTimeout,
                          CancellationToken
                      )).Response;

        #endregion

        #region DeleteCredentials   (...)

        /// <summary>
        /// Remove our credentials from the remote API.
        /// </summary>
        /// <param name="VersionId">An optional OCPI version identification.</param>
        /// <param name="RequestId">An optional request identification.</param>
        /// <param name="CorrelationId">An optional request correlation identification.</param>
        /// 
        /// <param name="RequestTimestamp">The optional timestamp of the request.</param>
        /// <param name="EventTrackingId">An optional event tracking identification for correlating this request with other events.</param>
        /// <param name="RequestTimeout">An optional timeout for this request.</param>
        /// <param name="CancellationToken">A cancellation token to cancel the operation.</param>
        public async Task<OCPIResponse>

            DeleteCredentials(Version_Id?        VersionId           = null,
                              Request_Id?        RequestId           = null,
                              Correlation_Id?    CorrelationId       = null,

                              DateTimeOffset?    RequestTimestamp    = null,
                              EventTracking_Id?  EventTrackingId     = null,
                              TimeSpan?          RequestTimeout      = null,
                              CancellationToken  CancellationToken   = default)

        {

            #region Init

            var versionId         = VersionId        ?? SelectedOCPIVersionId;
            var requestId         = RequestId        ?? Request_Id.    NewRandom();
            var correlationId     = CorrelationId    ?? Correlation_Id.NewRandom();

            var requestTimestamp  = RequestTimestamp ?? Timestamp.Now;
            var eventTrackingId   = EventTrackingId  ?? EventTracking_Id.New;
            var requestTimeout    = RequestTimeout   ?? base.RequestTimeout;

            var startTime         = Timestamp.Now;
            var stopwatch         = Stopwatch.StartNew();

            Counters.DeleteCredentials.IncRequests_OK();

            #endregion

            #region Send OnDeleteCredentialsHTTPRequest event

            await LogEvent(
                      OnDeleteCredentialsRequest,
                      loggingDelegate => loggingDelegate.Invoke(
                          startTime,
                          requestTimestamp,
                          this,
                          $"{nameof(CommonHTTPClient)} {RemoteParty?.Id}",
                          eventTrackingId,

                          requestId,
                          correlationId,

                          versionId,

                          requestTimeout
                      )
                  );

            #endregion


            Byte          transmissionRetry = 0;
            OCPIResponse  response;

            do
            {

                try
                {

                    var remoteURL = await GetModuleRemoteURL(
                                              Module_Id.Credentials,
                                              InterfaceRoles.RECEIVER,
                                              VersionId,
                                              eventTrackingId,
                                              CancellationToken
                                          );

                    // Might have been updated!
                    versionId ??= SelectedOCPIVersionId;

                    if (!versionId.HasValue)
                        response = OCPIResponse<Credentials>.Error("No versionId available!");

                    else if (!remoteURL.HasValue)
                        response = OCPIResponse<Credentials>.Error("No remote URL available!");

                    else
                    {

                        #region Upstream HTTP request...

                        var httpResponse = await NewHTTPClient.DELETE(
                                                     Path:                  remoteURL.Value.Path,
                                                     Authentication:        TokenAuth,
                                                     RequestBuilder:        requestBuilder => {
                                                                                requestBuilder.Set(HTTPHeaders.X_Request_ID,     requestId);
                                                                                requestBuilder.Set(HTTPHeaders.X_Correlation_ID, correlationId);
                                                                            },
                                                     RequestLogDelegate:    OnDeleteCredentialsHTTPRequest,
                                                     ResponseLogDelegate:   OnDeleteCredentialsHTTPResponse,
                                                     EventTrackingId:       eventTrackingId,
                                                     NumberOfRetry:         transmissionRetry,
                                                     RequestTimeout:        RequestTimeout ?? this.RequestTimeout,
                                                     CancellationToken:     CancellationToken).

                                                 ConfigureAwait(false);

                        #endregion

                        response = OCPIResponse.Parse(
                                       httpResponse,
                                       requestId,
                                       correlationId
                                   );

                    }

                }
                catch (Exception e)
                {
                    response = OCPIResponse.Exception(e);
                }

            }
            while (transmissionRetry++ < MaxNumberOfRetries &&
                   response.HTTPResponse?.HTTPStatusCode.IsReasonForRetransmission == true);


            #region Update counters

            if (response.HTTPResponse?.HTTPStatusCode == HTTPStatusCode.OK)
                Counters.DeleteCredentials.IncResponses_OK();
            else
                Counters.DeleteCredentials.IncResponses_Error();

            #endregion

            #region Send OnDeleteCredentialsHTTPResponse event

            stopwatch.Stop();
            var endTime = Timestamp.Now;

            await LogEvent(
                      OnDeleteCredentialsResponse,
                      loggingDelegate => loggingDelegate.Invoke(
                          endTime,
                          requestTimestamp,
                          this,
                          $"{nameof(CommonHTTPClient)} {RemoteParty?.Id}",
                          eventTrackingId,

                          requestId,
                          correlationId,

                          versionId,

                          requestTimeout,
                          stopwatch.Elapsed
                      )
                  );

            #endregion

            return response;

        }

        #endregion


        #region TryRegister         (VersionId = null, ...)

        //  1. We create <CREDENTIALS_TOKEN_A> and associate it with <CountryCode> + <PartyId>.
        //  2. We send <CREDENTIALS_TOKEN_A> and <VERSIONS endpoint> to the other party... e.g. via e-mail.
        //
        //    waiting...
        //
        //  3. Other party fetches <VERSIONS endpoint> using <CREDENTIALS_TOKEN_A> and stores all versions endpoint information.
        //  4. Other party chooses a common version, fetches version details from the found <VERSION DETAIL endpoint> using <CREDENTIALS_TOKEN_A> and stores all version endpoint information.
        //  5. Other party generates <CREDENTIALS_TOKEN_B> and POSTs its chosen version (as part of the request URL), its <VERSIONS endpoint> and this <CREDENTIALS_TOKEN_B>.
        //
        // >>> Here we are in a synchronous HTTP POST request! >>>
        //    6. We verify that the version the other side has chosen is at least valid.
        //    7. We fetch <VERSIONS> from the given <VERSIONS endpoint> using <CREDENTIALS_TOKEN_B> and store all versions endpoint information.
        //    8. We verify that the version the other side has chosen can be used.
        //    9. We fetch <VERSION DETAIL> from the given <VERSION DETAIL endpoint> for the common version using <CREDENTIALS_TOKEN_B> and store all versions endpoint information.
        //   10. We generate <CREDENTIALS_TOKEN_C> and return this as response to the POST request in 5.
        //
        //   In case the Receiver platform that cannot find the endpoints it expects, then it is expected to respond to the request with the status code 3003.
        //   On any error: Reply with HTTP Status Code 3001
        //
        // 11. Other party will replace <CREDENTIALS_TOKEN_A> with <CREDENTIALS_TOKEN_C>.


        /// <summary>
        /// Register at the remote party: send it our credentials, take its own
        /// from the answer - and say whether the file of the remote parties
        /// took what that changed.
        /// </summary>
        /// <remarks>
        /// <para>
        /// The token the other side is to call back with is stored before
        /// anything is sent. Where the file refuses it, nothing is sent, and
        /// nothing has changed: NotSaved, and the response says why.
        /// </para>
        /// <para>
        /// Where the other side accepted and the file refuses what its answer
        /// changed, the change is kept, because both sides use the new tokens
        /// already: in effect, and written down with the next line the file
        /// takes, or when the base API is disposed. NotSaved, and the response
        /// is the other side's.
        /// </para>
        /// </remarks>
        /// <param name="RequestTimestamp">The optional timestamp of the request.</param>
        /// <param name="EventTrackingId">An optional event tracking identification for correlating this request with other events.</param>
        /// <param name="RequestTimeout">An optional timeout for this request.</param>
        /// <param name="CancellationToken">A cancellation token to cancel the operation.</param>
        public async Task<CredentialsResult>

            TryRegister(Version_Id?        VersionId             = null,
                        Boolean            SetAsDefaultVersion   = true,
                        AccessToken?       CredentialTokenB      = null,

                        Request_Id?        RequestId             = null,
                        Correlation_Id?    CorrelationId         = null,

                        DateTimeOffset?    RequestTimestamp      = null,
                        EventTracking_Id?  EventTrackingId       = null,
                        TimeSpan?          RequestTimeout        = null,
                        CancellationToken  CancellationToken     = default)

        {

            #region Init

            var versionId         = VersionId        ?? SelectedOCPIVersionId;
            var requestId         = RequestId        ?? Request_Id.    NewRandom();
            var correlationId     = CorrelationId    ?? Correlation_Id.NewRandom();

            var requestTimestamp  = RequestTimestamp ?? Timestamp.Now;
            var eventTrackingId   = EventTrackingId  ?? EventTracking_Id.New;
            var requestTimeout    = RequestTimeout   ?? base.RequestTimeout;

            var startTime         = Timestamp.Now;
            var stopwatch         = Stopwatch.StartNew();

            Counters.Register.IncRequests_OK();

            #endregion

            #region Send OnRegisterRequest event

            await LogEvent(
                      OnRegisterRequest,
                      loggingDelegate => loggingDelegate.Invoke(
                          startTime,
                          requestTimestamp,
                          this,
                          $"{nameof(CommonHTTPClient)} {RemoteParty?.Id}",
                          eventTrackingId,

                          requestId,
                          correlationId,

                          versionId,

                          requestTimeout
                      )
                  );

            #endregion


            Byte                       transmissionRetry = 0;
            OCPIResponse<Credentials>  response;
            String?                    notSaved          = null;

            var sent             = false;

            // A token an earlier registration sent without seeing the answer is sent again.
            var credentialTokenB = CredentialTokenB ?? PendingCredentialTokenB() ?? AccessToken.NewRandom();
            var storedHere       = !HasLocalToken(credentialTokenB);

            do
            {

                try
                {

                    var remoteURL  = await GetModuleRemoteURL(
                                               Module_Id.Credentials,
                                               InterfaceRoles.RECEIVER,
                                               null,//versionId,
                                               eventTrackingId,
                                               CancellationToken
                                           );

                    remoteURL      = await GetModuleRemoteURL(
                                               Module_Id.Credentials,
                                               InterfaceRoles.RECEIVER,
                                               versionId,
                                               eventTrackingId,
                                               CancellationToken
                                           );

                    // Might be updated!
                    versionId ??= SelectedOCPIVersionId;

                    if      (!versionId.HasValue)
                        response = OCPIResponse<String, Credentials>.Error("No version identification available!");

                    else if (!remoteURL.HasValue)
                        response = OCPIResponse<String, Credentials>.Error("No remote URL available!");

                    // CREDENTIALS_TOKEN_B opens our door before it leaves the house -
                    // and where the file refuses it, nothing leaves the house.
                    else if ((notSaved = await StoreCredentialTokenB(credentialTokenB, eventTrackingId)) is not null)
                        response = OCPIResponse<String, Credentials>.Error($"Nothing was sent: the token the other side would call back with could not be stored - {notSaved}");

                    else
                    {

                        var credentials = new Credentials(
                                              credentialTokenB,
                                              CommonAPI.BaseAPI.OurVersionsURL,
                                              CommonAPI.Parties.Select(partyData => partyData.ToCredentialsRole())
                                          );

                        #region Upstream HTTP request...

                        sent = true;

                        var httpResponse = await NewHTTPClient.POST(
                                                     Path:                  remoteURL.Value.Path,
                                                     Content:               credentials.ToJSON(
                                                                                CustomCredentialsSerializer,
                                                                                CustomCredentialsRoleSerializer,
                                                                                CustomBusinessDetailsSerializer
                                                                            ).ToUTF8Bytes(JSONFormatting),
                                                     ContentType:           HTTPContentType.Application.JSON_UTF8,
                                                     Accept:                ocpiAcceptTypes,
                                                     Authentication:        TokenAuth,
                                                     Connection:            ConnectionType.Close,
                                                     RequestBuilder:        requestBuilder => {
                                                                                requestBuilder.Set(HTTPHeaders.X_Request_ID,     requestId);
                                                                                requestBuilder.Set(HTTPHeaders.X_Correlation_ID, correlationId);
                                                                            },
                                                     RequestLogDelegate:    OnRegisterHTTPRequest,
                                                     ResponseLogDelegate:   OnRegisterHTTPResponse,
                                                     EventTrackingId:       eventTrackingId,
                                                     NumberOfRetry:         transmissionRetry,
                                                     RequestTimeout:        RequestTimeout ?? this.RequestTimeout,
                                                     CancellationToken:     CancellationToken).

                                                 ConfigureAwait(false);

                        #endregion


                        #region Documentation

                        // {
                        //     "data": {
                        //         "token":                     "e~!Kgf457pApk5b&vG93K-<MQ#T&Q)io!S)HfQxSGyb#*b6beZP#36kF55~zhuq]",
                        //         "url":                       "https://example.com/ocpi/versions",
                        //         "roles": [{
                        //             "role":                  "CPO",
                        //             "business_details": {
                        //                 "name":              "Example Corp."
                        //             },
                        //             "party_id":              "EXP",
                        //             "country_code":          "DE"
                        //         }]
                        //     },
                        //     "status_code": 1000,
                        //     "timestamp": "2020-11-07T15:33:49.481Z"
                        // }

                        #endregion

                        response = OCPIResponse<Credentials>.ParseJObject(
                                       httpResponse,
                                       requestId,
                                       correlationId,
                                       json => OCPIv2_2_1.Credentials.Parse(json)
                                   );

                        if (response.Data is not null)
                        {

                            SelectedOCPIVersionId  = versionId;
                            RemoteAccessToken      = response.Data.Token;
                            TokenAuth              = TokenAuthFor(response.Data.Token);

                            //var oldRemoteParty     = this.RemoteParty;

                            //if (oldRemoteParty is not null)
                            //{

                                // Validate, that the number of credentials roles had not been changed!
                                //if (oldRemoteParty.Id.CountryCode.ToString() == "XX" ||
                                //    oldRemoteParty.Roles.Count() == response.Data.Roles.Count())
                                //{

                                    #region Validate, that neither the credentials roles had not been changed!

                                    //var failed = false;

                                    //if (oldRemoteParty.Id.CountryCode.ToString() != "XX")
                                    //{
                                    //    foreach (var receivedCredentialsRole in response.Data.Roles)
                                    //    {

                                    //        CredentialsRole? existingCredentialsRole = null;

                                    //        foreach (var oldCredentialsRole in oldRemoteParty.Roles)
                                    //        {
                                    //            if (oldCredentialsRole.PartyId == receivedCredentialsRole.PartyId &&
                                    //                oldCredentialsRole.Role    == receivedCredentialsRole.Role)
                                    //            {
                                    //                existingCredentialsRole = receivedCredentialsRole;
                                    //                break;
                                    //            }
                                    //        }

                                    //        if (existingCredentialsRole is null)
                                    //            failed = true;

                                    //    }
                                    //}

                                    #endregion

                                    //if (!failed)
                                    //{

                                        // How the other side is reached stays as it is - its client
                                        // certificates above all, without which a peer that asks for
                                        // them would shut us out after the registration - and so does
                                        // the rest of the party, when it was added and the versions it
                                        // sees: only the tokens and the versions it speaks are new.
                                        var party   = CommonAPI.GetRemoteParty(this.RemoteParty.Id) ?? this.RemoteParty;
                                        var remote  = party.RemoteAccessInfos.FirstOrDefault();
                                        var local   = party.LocalAccessInfos.ReplacedBy(credentialTokenB);

                                        // Only the access token and the business details are allowed to be changed!
                                        var addOrUpdateResult = await CommonAPI.AddOrUpdateRemoteParty(

                                                                          this.RemoteParty.Id,                 // Id
                                                                          response.Data.Roles,                 // CredentialsRoles

                                                                          credentialTokenB,                    // LocalAccessToken
                                                                          response.Data.URL,                   // RemoteVersionsURL
                                                                          response.Data.Token,                 // RemoteAccessToken
                                                                          remote?.AccessTokenIsBase64Encoded,  // RemoteAccessTokenBase64Encoding
                                                                          remote?.TOTPConfig,                  // RemoteTOTPConfig

                                                                          remote?.PreferIPv4,                  // PreferIPv4
                                                                          remote?.RemoteCertificateValidator,  // RemoteCertificateValidator
                                                                          remote?.LocalCertificateSelector,    // LocalCertificateSelector
                                                                          remote?.ClientCertificates,          // ClientCertificates
                                                                          remote?.ClientCertificateContext,    // ClientCertificateContext
                                                                          remote?.ClientCertificateChain,      // ClientCertificateChain
                                                                          remote?.TLSProtocols,                // TLSProtocols
                                                                          remote?.ContentType,                 // ContentType
                                                                          remote?.Accept,                      // Accept
                                                                          remote?.HTTPUserAgent,               // HTTPUserAgent
                                                                          remote?.RequestTimeout,              // RequestTimeout
                                                                          remote?.TransmissionRetryDelay,      // TransmissionRetryDelay
                                                                          remote?.MaxNumberOfRetries,          // MaxNumberOfRetries
                                                                          remote?.InternalBufferSize,          // InternalBufferSize
                                                                          remote?.UseHTTPPipelining,           // UseHTTPPipelining
                                                                          remote?.OUT,                         // HTTP Modifiers
                                                                          RemoteAccessStatus.ONLINE,           // RemoteStatus
                                                                          [ versionId.Value ],                 // RemoteVersionIds
                                                                          versionId.Value,                     // SelectedVersionId
                                                                          remote?.NotBefore,                   // RemoteAccessNotBefore
                                                                          remote?.NotAfter,                    // RemoteAccessNotAfter
                                                                          remote?.AllowDowngrades,             // RemoteAllowDowngrades

                                                                          local?.AccessTokenIsBase64Encoded,   // LocalAccessTokenBase64Encoding
                                                                          local?.TOTPConfig,                   // LocalTOTPConfig
                                                                          local?.IN,                           // HTTP Modifiers
                                                                          local?.NotBefore,                    // LocalAccessNotBefore
                                                                          local?.NotAfter,                     // LocalAccessNotAfter
                                                                          local?.AllowDowngrades,              // LocalAllowDowngrades
                                                                          AccessStatus.ALLOWED,                // LocalAccessStatus

                                                                          PartyStatus.ENABLED,                 // PartyStatus
                                                                          party.VisibleVersionIds,             // VisibleVersionIds

                                                                          party.Created,                       // Created
                                                                          Timestamp.Now,                       // LastUpdated
                                                                          eventTrackingId,                     // EventTrackingId
                                                                          null,                                // CurrentUserId
                                                                          KeepWhereNotSaved: true

                                                                      );

                                        if (addOrUpdateResult.NotSaved)
                                            notSaved = addOrUpdateResult.ErrorResponse;

                                        if (!addOrUpdateResult.IsSuccess)
                                            DebugX.Log("Illegal AddOrUpdateRemoteParty(...) after Register(...)!");

                                    //}

                                //}
                                //else
                                //    DebugX.Log("The number of credentials roles has been changed!");

                            //}

                            //else
                            //{



                            //}


                        }

                    }

                }
                catch (Exception e)
                {
                    response = OCPIResponse<String, Credentials>.Exception(e);
                }

            }
            while (transmissionRetry++ < MaxNumberOfRetries &&
                   response.HTTPResponse?.HTTPStatusCode.IsReasonForRetransmission == true);


            // A registration that definitely failed takes back the token it stored: nothing
            // was sent, or the other side answered without credentials. Where it was
            // sent and no answer came - a timeout, a connection that broke, a gateway
            // that gave up waiting - the other side may hold it: it stays, pending,
            // and the next registration with this party sends it again.
            if (response.Data is null && ((!sent && storedHere) || Answered(response.HTTPResponse)))
                notSaved ??= await WithdrawCredentialTokenB(credentialTokenB, eventTrackingId);

            #region Update counters

            if (response.HTTPResponse?.HTTPStatusCode == HTTPStatusCode.OK)
                Counters.Register.IncResponses_OK();
            else
                Counters.Register.IncResponses_Error();

            #endregion

            #region Send OnRegisterResponse event

            stopwatch.Stop();
            var endTime = Timestamp.Now;

            await LogEvent(
                      OnRegisterResponse,
                      loggingDelegate => loggingDelegate.Invoke(
                          endTime,
                          requestTimestamp,
                          this,
                          $"{nameof(CommonHTTPClient)} {RemoteParty?.Id}",
                          eventTrackingId,

                          requestId,
                          correlationId,

                          versionId,

                          requestTimeout,
                          response.Data,
                          stopwatch.Elapsed
                      )
                  );

            #endregion

            return new CredentialsResult(
                       response,
                       notSaved is not null,
                       notSaved
                   );

        }

        #endregion

        #region Register            (VersionId = null, ...)

        /// <summary>
        /// Register at the remote party - see TryRegister, which also says
        /// whether the file of the remote parties took what that changed.
        /// </summary>
        public async Task<OCPIResponse<Credentials>>

            Register(Version_Id?        VersionId             = null,
                     Boolean            SetAsDefaultVersion   = true,
                     AccessToken?       CredentialTokenB      = null,

                     Request_Id?        RequestId             = null,
                     Correlation_Id?    CorrelationId         = null,

                     DateTimeOffset?    RequestTimestamp      = null,
                     EventTracking_Id?  EventTrackingId       = null,
                     TimeSpan?          RequestTimeout        = null,
                     CancellationToken  CancellationToken     = default)

            => (await TryRegister(
                          VersionId,
                          SetAsDefaultVersion,
                          CredentialTokenB,
                          RequestId,
                          CorrelationId,
                          RequestTimestamp,
                          EventTrackingId,
                          RequestTimeout,
                          CancellationToken
                      )).Response;

        #endregion

        #region (private) TokenAuthFor(Token)

        /// <summary>
        /// The given token of the other side as this client sends it: encoded
        /// as its party says - Base64 where it says nothing - by the rule the
        /// client is made with, so that it is sent the same way now and after
        /// the next start.
        /// </summary>
        private HTTPTokenAuthentication TokenAuthFor(AccessToken Token)
        {

            var party = CommonAPI.GetRemoteParty(RemoteParty.Id) ?? RemoteParty;

            return party.RemoteAccessInfos.FirstOrDefault()?.AccessTokenIsBase64Encoded ?? true
                       ? HTTPTokenAuthentication.Parse(Token.ToString().ToBase64())
                       : HTTPTokenAuthentication.Parse(Token.ToString());

        }

        #endregion

        #region (private) StoreCredentialTokenB(CredentialTokenB, EventTrackingId)

        /// <summary>
        /// CREDENTIALS_TOKEN_B - or the new token of a renewal - opens our
        /// door before it leaves the house.
        /// </summary>
        /// <returns>Null where the file of the remote parties took it; otherwise why it did not.</returns>
        private async Task<String?> StoreCredentialTokenB(AccessToken       CredentialTokenB,
                                                          EventTracking_Id  EventTrackingId)
        {

            // The receiver of these credentials is expected to turn
            // around and fetch our versions with the token we are
            // about to send it - that is how it finds out which
            // versions we have in common - and this library's own
            // receiver does exactly that, before it answers. So the
            // token has to be one we already accept: storing it only
            // once the answer arrives would make it a token that was
            // not valid while the answer was being written, and the
            // registration - or its renewal by TryPutCredentials -
            // would fail on our own doorstep.
            //
            // Added beside whatever local access this party already
            // had rather than replacing it, because the old token is
            // what the partner is still holding until it answers;
            // the AddOrUpdate after its answer then settles both
            // sides on the new one.
            //
            // The party as it is now, not as this client found it
            // when it was made: a cached client outlives a renewal,
            // and the tokens that renewal put in effect are the ones
            // both sides hold until the next one is answered.
            var party   = CommonAPI.GetRemoteParty(RemoteParty.Id) ?? RemoteParty;

            // The settings of the token it takes the place of, as the
            // AddOrUpdate after the answer keeps them: the other side may
            // call back with it before it answers.
            var local   = party.LocalAccessInfos.ReplacedBy(CredentialTokenB);

            // Already there where the same request is sent once more.
            if (party.LocalAccessInfos.Any(localAccessInfo => localAccessInfo.AccessToken == CredentialTokenB))
                return null;

            var stored  = await CommonAPI.AddOrUpdateRemoteParty(
                                    party.Id,
                                    party.Roles,
                                    [
                                        .. party.LocalAccessInfos,
                                        new LocalAccessInfo(
                                            CredentialTokenB,
                                            AccessStatus.ALLOWED,
                                            TOTPConfig:                  local?.TOTPConfig,
                                            IN:                          local?.IN,
                                            NotBefore:                   local?.NotBefore,
                                            NotAfter:                    local?.NotAfter,
                                            AccessTokenIsBase64Encoded:  local?.AccessTokenIsBase64Encoded ?? true,
                                            AllowDowngrades:             local?.AllowDowngrades,
                                            Pending:                     true
                                        )
                                    ],
                                    party.RemoteAccessInfos,
                                    party.Status,
                                    party.VisibleVersionIds,
                                    party.Created,
                                    EventTrackingId: EventTrackingId
                                );

            return stored.NotSaved
                       ? stored.ErrorResponse ?? "The file of the remote parties refused the token."
                       : null;

        }

        #endregion

        #region (private) PendingCredentialTokenB() / HasLocalToken(Token) / WithdrawCredentialTokenB(CredentialTokenB, EventTrackingId) / Answered(HTTPResponse)

        /// <summary>
        /// The token a registration with this party sent last without seeing
        /// the answer - which the next one sends again rather than a new one,
        /// so that attempts left open do not leave one more valid token each -
        /// or null where there is none.
        /// </summary>
        private AccessToken? PendingCredentialTokenB()

            => (CommonAPI.GetRemoteParty(RemoteParty.Id) ?? RemoteParty).
                   LocalAccessInfos.LastOrDefault(localAccessInfo => localAccessInfo.Pending)?.AccessToken;

        /// <summary>
        /// Whether this party already has the given token of ours, pending or
        /// in effect: one that was there before is not a registration's to take
        /// back where nothing was sent.
        /// </summary>
        private Boolean HasLocalToken(AccessToken Token)

            => (CommonAPI.GetRemoteParty(RemoteParty.Id) ?? RemoteParty).
                   LocalAccessInfos.Any(localAccessInfo => localAccessInfo.AccessToken == Token);

        /// <summary>
        /// Take back the token a registration or a renewal stored before it was
        /// sent, where that definitely failed. A pending token only: one in
        /// effect is what the other side calls with, and not this to take.
        /// </summary>
        /// <returns>Null where the file took it, or where there was nothing to take back; otherwise why it did not.</returns>
        private async Task<String?> WithdrawCredentialTokenB(AccessToken       CredentialTokenB,
                                                             EventTracking_Id  EventTrackingId)
        {

            var party = CommonAPI.GetRemoteParty(RemoteParty.Id) ?? RemoteParty;

            if (!party.LocalAccessInfos.Any(localAccessInfo => localAccessInfo.AccessToken == CredentialTokenB && localAccessInfo.Pending))
                return null;

            var stored = await CommonAPI.AddOrUpdateRemoteParty(
                                    party.Id,
                                    party.Roles,
                                    [ .. party.LocalAccessInfos.Where(localAccessInfo => localAccessInfo.AccessToken != CredentialTokenB) ],
                                    party.RemoteAccessInfos,
                                    party.Status,
                                    party.VisibleVersionIds,
                                    party.Created,
                                    EventTrackingId: EventTrackingId
                                );

            return stored.NotSaved
                       ? $"The token that was not taken could not be taken back - {stored.ErrorResponse ?? "the file of the remote parties refused."}"
                       : null;

        }

        /// <summary>
        /// Whether the other side answered - and so decided - rather than
        /// leaving the outcome open: no answer at all, a connection that failed
        /// (Hermod's ClientError, code 0) or a gateway that gave up waiting
        /// (408, 502, 504) may each have reached it.
        /// </summary>
        private static Boolean Answered(HTTPResponse? HTTPResponse)

            => HTTPResponse is not null &&
               HTTPResponse.HTTPStatusCode != HTTPStatusCode.ClientError &&
               !HTTPResponse.HTTPStatusCode.IsReasonForRetransmission;

        #endregion


        #region (private)   LogEvent     (Logger, LogHandler, ...)

        private Task LogEvent<TDelegate>(TDelegate?                                         Logger,
                                         Func<TDelegate, Task>                              LogHandler,
                                         [CallerArgumentExpression(nameof(Logger))] String  EventName     = "",
                                         [CallerMemberName()]                       String  OCPICommand   = "")

            where TDelegate : Delegate

            => LogEvent(
                   nameof(CommonHTTPClient),
                   Logger,
                   LogHandler,
                   EventName,
                   OCPICommand
               );

        #endregion

        #region (protected) LogEvent     (OCPIIO, Logger, LogHandler, ...)

        protected async Task LogEvent<TDelegate>(String                                             OCPIIO,
                                                 TDelegate?                                         Logger,
                                                 Func<TDelegate, Task>                              LogHandler,
                                                 [CallerArgumentExpression(nameof(Logger))] String  EventName     = "",
                                                 [CallerMemberName()]                       String  OCPICommand   = "")

            where TDelegate : Delegate

        {
            if (Logger is not null)
            {
                try
                {

                    await Task.WhenAll(
                              Logger.GetInvocationList().
                                     OfType<TDelegate>().
                                     Select(LogHandler)
                          );

                }
                catch (Exception e)
                {
                    await HandleErrors(OCPIIO, $"{OCPICommand}.{EventName}", e);
                }
            }
        }

        #endregion

        #region (virtual)   HandleErrors (Module, Caller, ErrorResponse)

        public virtual Task HandleErrors(String  Module,
                                         String  Caller,
                                         String  ErrorResponse)
        {

            DebugX.Log($"{Module}.{Caller}: {ErrorResponse}");

            return Task.CompletedTask;

        }

        #endregion

        #region (virtual)   HandleErrors (Module, Caller, ExceptionOccurred)

        public virtual Task HandleErrors(String     Module,
                                         String     Caller,
                                         Exception  ExceptionOccurred)
        {

            DebugX.LogException(ExceptionOccurred, $"{Module}.{Caller}");

            return Task.CompletedTask;

        }

        #endregion


        #region ToJSON()

        public virtual JObject ToJSON()
            => ToJSON(nameof(CommonHTTPClient));

        protected JObject ToJSON(String ClientType)
        {

            return JSONObject.Create(

                             //new JProperty("countryCode",          CountryCode.ToString()),
                             //new JProperty("partyId",              PartyId.    ToString()),
                             //new JProperty("role",                 Role.       ToString()),

                             new JProperty("type",                 ClientType),

                       Description.IsNotNullOrEmpty()
                           ? new JProperty("description",          Description)
                           : null,

                             new JProperty("remoteVersionsURL",    RemoteVersionsURL.    ToString()),
                             new JProperty("accessToken",          RemoteAccessToken.    ToString()),

                       VirtualHostname.HasValue
                           ? new JProperty("virtualHostname",      VirtualHostname.Value.ToString())
                           : null,

                             new JProperty("requestTimeout",       RequestTimeout.TotalSeconds),

                             new JProperty("maxNumberOfRetries",   MaxNumberOfRetries),

                       versions.SafeAny()
                           ? new JProperty("versions",             new JObject(
                                                                       versions.Select(version => new JProperty(
                                                                                                      version.Key.  ToString(),
                                                                                                      version.Value.ToString()
                                                                                                  ))
                                                                   ))
                           : null,

                       SelectedOCPIVersionId.HasValue
                           ? new JProperty("selectedVersionId",    SelectedOCPIVersionId.ToString())
                           : null,

                       versionDetails.SafeAny()
                           ? new JProperty("versionDetails",       new JArray(
                                                                       versionDetails.Values.Select(versionDetail => versionDetail.ToJSON(
                                                                                                                         CustomVersionDetailSerializer,
                                                                                                                         CustomVersionEndpointSerializer
                                                                                                                     ))
                                                                   ))
                           : null

                   );

        }

        #endregion

        #region Dispose()

        /// <summary>
        /// Dispose this object.
        /// </summary>
        public override void Dispose()
        {
            base.Dispose();
        }

        #endregion


    }

}
