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
using System.Text;
using System.Net.Security;
using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using System.Diagnostics.CodeAnalysis;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;

using Newtonsoft.Json.Linq;

using org.GraphDefined.Vanaheimr.Hermod;
using org.GraphDefined.Vanaheimr.Illias;
using org.GraphDefined.Vanaheimr.Illias.Logging;
using org.GraphDefined.Vanaheimr.Hermod.Mail;
using org.GraphDefined.Vanaheimr.Hermod.SMTP;
using org.GraphDefined.Vanaheimr.Hermod.HTTP;
using org.GraphDefined.Vanaheimr.TOTP;
using TOTPGenerator = org.GraphDefined.Vanaheimr.Hermod.TOTPGenerator;

#endregion

namespace cloud.charging.open.protocols.OCPI
{

    public delegate String OCPILogfileCreatorDelegate(String         LoggingPath,
                                                      IRemoteParty?  RemoteParty,
                                                      String         Context,
                                                      String         LogfileName);


    /// <summary>
    /// A line of a database file that was not read at the start: what it said,
    /// the API does not know.
    /// </summary>
    /// <param name="Timestamp">When the line was not read.</param>
    /// <param name="Sender">The Common HTTP API whose files are read.</param>
    /// <param name="FileName">The database file.</param>
    /// <param name="Line">The line, or - for a command that was not read - the command as JSON.</param>
    /// <param name="Reason">Why it was not read.</param>
    public delegate void OnDatabaseLineNotReadDelegate(DateTimeOffset  Timestamp,
                                                       CommonHTTPAPI   Sender,
                                                       String          FileName,
                                                       String          Line,
                                                       String          Reason);


    /// <summary>
    /// The OCPI Common HTTP API.
    /// </summary>
    public class CommonHTTPAPI : AHTTPExtAPIExtension1<HTTPExtAPI>,
                                 IAsyncDisposable
    {

        #region Data

        /// <summary>
        /// The default HTTP server name.
        /// </summary>
        public new const           String         DefaultHTTPServerName           = "GraphDefined OCPI Common HTTP API";

        /// <summary>
        /// The default HTTP server name.
        /// </summary>
        public new const           String         DefaultHTTPServiceName          = "GraphDefined OCPI Common HTTP API";

        ///// <summary>
        ///// The default HTTP server TCP port.  
        ///// </summary>
        //public new static readonly IPPort         DefaultHTTPServerPort           = IPPort.Parse(8080);

        ///// <summary>
        ///// The default HTTP URL path prefix.  
        ///// </summary>
        //public new static readonly HTTPPath       DefaultURLPathPrefix            = HTTPPath.Parse("io/OCPI/");

        /// <summary>
        /// The default database file name for all remote party configuration.
        /// </summary>
        public const               String         DefaultRemotePartyDBFileName    = "RemoteParties.db";

        /// <summary>
        /// The default database file name for all OCPI assets.
        /// </summary>
        public const               String         DefaultAssetsDBFileName         = "Assets.db";

        /// <summary>
        /// The queue WriteToDatabase hands its lines to - written out by
        /// DisposeAsync.
        /// </summary>
        private readonly           LogFileWriter  logFileWriter                   = new (10000);

        /// <summary>
        /// One lock per database file that lines are appended to directly - see
        /// AppendToDatabase. For every API of this process: two of them on one
        /// directory must not write to one file at the same moment either.
        /// </summary>
        private static readonly    ConcurrentDictionary<String, SemaphoreSlim>  databaseFileLocks  = new();

        #region Commands

        public const String addRemoteParty                     = "addRemoteParty";
        public const String addRemotePartyIfNotExists          = "addRemotePartyIfNotExists";
        public const String addOrUpdateRemoteParty             = "addOrUpdateRemoteParty";
        public const String updateRemoteParty                  = "updateRemoteParty";
        public const String removeRemoteParty                  = "removeRemoteParty";
        public const String removeAllRemoteParties             = "removeAllRemoteParties";

        public const String addParty                           = "addParty";
        public const String addRemoteCPO                       = "addRemoteCPO";

        public const String addLocation                        = "addLocation";
        public const String addLocationIfNotExists             = "addLocationIfNotExists";
        public const String addOrUpdateLocation                = "addOrUpdateLocation";
        public const String updateLocation                     = "updateLocation";
        public const String removeLocation                     = "removeLocation";
        public const String removeAllLocations                 = "removeAllLocations";

        public const String addEVSE                            = "addEVSE";
        public const String addEVSEIfNotExists                 = "addEVSEIfNotExists";
        public const String addOrUpdateEVSE                    = "addOrUpdateEVSE";
        public const String updateEVSE                         = "updateEVSE";
        public const String removeEVSE                         = "removeEVSE";
        public const String removeAllEVSEs                     = "removeAllEVSEs";

        public const String addTariff                          = "addTariff";
        public const String addTariffIfNotExists               = "addTariffIfNotExists";
        public const String addOrUpdateTariff                  = "addOrUpdateTariff";
        public const String updateTariff                       = "updateTariff";
        public const String removeTariff                       = "removeTariff";
        public const String removeAllTariffs                   = "removeAllTariffs";

        public const String addSession                         = "addSession";
        public const String addSessionIfNotExists              = "addSessionIfNotExists";
        public const String addOrUpdateSession                 = "addOrUpdateSession";
        public const String updateSession                      = "updateSession";
        public const String removeSession                      = "removeSession";
        public const String removeAllSessions                  = "removeAllSessions";

        public const String addToken                           = "addToken";
        public const String addTokenIfNotExists                = "addTokenIfNotExists";
        public const String addOrUpdateToken                   = "addOrUpdateToken";
        public const String updateToken                        = "updateToken";
        public const String removeToken                        = "removeToken";
        public const String removeAllTokens                    = "removeAllTokens";

        public const String addTokenStatus                     = "addTokenStatus";
        public const String addTokenStatusIfNotExists          = "addTokenStatusIfNotExists";
        public const String addOrUpdateTokenStatus             = "addOrUpdateTokenStatus";
        public const String updateTokenStatus                  = "updateTokenStatus";
        public const String removeTokenStatus                  = "removeTokenStatus";
        public const String removeAllTokenStatus               = "removeAllTokenStatus";

        public const String addChargeDetailRecord              = "addChargeDetailRecord";
        public const String addChargeDetailRecordIfNotExists   = "addChargeDetailRecordIfNotExists";
        public const String addOrUpdateChargeDetailRecord      = "addOrUpdateChargeDetailRecord";
        public const String updateChargeDetailRecord           = "updateChargeDetailRecord";
        public const String removeChargeDetailRecord           = "removeChargeDetailRecord";
        public const String removeAllChargeDetailRecords       = "removeAllChargeDetailRecords";

        public const String addTerminal                        = "addTerminal";
        public const String addTerminalIfNotExists             = "addTerminalIfNotExists";
        public const String addOrUpdateTerminal                = "addOrUpdateTerminal";
        public const String updateTerminal                     = "updateTerminal";
        public const String removeTerminal                     = "removeTerminal";
        public const String removeAllTerminals                 = "removeAllTerminals";

        public const String addBooking                         = "addBooking";
        public const String addBookingIfNotExists              = "addBookingIfNotExists";
        public const String addOrUpdateBooking                 = "addOrUpdateBooking";
        public const String updateBooking                      = "updateBooking";
        public const String removeBooking                      = "removeBooking";
        public const String removeAllBookings                  = "removeAllBookings";

        public const String addBookingLocation                 = "addBookingLocation";
        public const String addBookingLocationIfNotExists      = "addBookingLocationIfNotExists";
        public const String addOrUpdateBookingLocation         = "addOrUpdateBookingLocation";
        public const String updateBookingLocation              = "updateBookingLocation";
        public const String removeBookingLocation              = "removeBookingLocation";
        public const String removeAllBookingLocations          = "removeAllBookingLocations";


        // EMSPs

        public const String addRemoteLocation                        = "addRemoteLocation";
        public const String addRemoteLocationIfNotExists             = "addRemoteLocationIfNotExists";
        public const String addOrUpdateRemoteLocation                = "addOrUpdateRemoteLocation";
        public const String updateRemoteLocation                     = "updateRemoteLocation";
        public const String removeRemoteLocation                     = "removeRemoteLocation";
        public const String removeAllRemoteLocations                 = "removeAllRemoteLocations";

        public const String addRemoteEVSE                            = "addRemoteEVSE";
        public const String addRemoteEVSEIfNotExists                 = "addRemoteEVSEIfNotExists";
        public const String addOrUpdateRemoteEVSE                    = "addOrUpdateRemoteEVSE";
        public const String updateRemoteEVSE                         = "updateRemoteEVSE";
        public const String removeRemoteEVSE                         = "removeRemoteEVSE";
        public const String removeAllRemoteEVSEs                     = "removeAllRemoteEVSEs";

        public const String addRemoteTariff                          = "addRemoteTariff";
        public const String addRemoteTariffIfNotExists               = "addRemoteTariffIfNotExists";
        public const String addOrUpdateRemoteTariff                  = "addOrUpdateRemoteTariff";
        public const String updateRemoteTariff                       = "updateRemoteTariff";
        public const String removeRemoteTariff                       = "removeRemoteTariff";
        public const String removeAllRemoteTariffs                   = "removeAllRemoteTariffs";

        public const String addRemoteSession                         = "addRemoteSession";
        public const String addRemoteSessionIfNotExists              = "addRemoteSessionIfNotExists";
        public const String addOrUpdateRemoteSession                 = "addOrUpdateRemoteSession";
        public const String updateRemoteSession                      = "updateRemoteSession";
        public const String removeRemoteSession                      = "removeRemoteSession";
        public const String removeAllRemoteSessions                  = "removeAllRemoteSessions";

        public const String addRemoteChargeDetailRecord              = "addRemoteChargeDetailRecord";
        public const String addRemoteChargeDetailRecordIfNotExists   = "addRemoteChargeDetailRecordIfNotExists";
        public const String addOrUpdateRemoteChargeDetailRecord      = "addOrUpdateRemoteChargeDetailRecord";
        public const String updateRemoteChargeDetailRecord           = "updateRemoteChargeDetailRecord";
        public const String removeRemoteChargeDetailRecord           = "removeRemoteChargeDetailRecord";
        public const String removeAllRemoteChargeDetailRecords       = "removeAllRemoteChargeDetailRecords";

        #endregion

        #endregion

        #region Properties

        /// <summary>
        /// The URL for your API endpoint.
        /// </summary>
        public URL                      OurBaseURL                 { get; }

        /// <summary>
        /// The URL to your OCPI /versions endpoint.
        /// </summary>
        [Mandatory]
        public URL                      OurVersionsURL             { get; }

        /// <summary>
        /// An optional additional URL path prefix.
        /// </summary>
        public HTTPPath?                AdditionalURLPathPrefix    { get; }

        /// <summary>
        /// Allow anonymous access to locations as Open Data.
        /// </summary>
        public Boolean                  LocationsAsOpenData        { get; }

        /// <summary>
        /// Which remote addresses the OCPI clients of this API may connect to, or null for any: the versions URL a
        /// peer hands in with its credentials, the URLs its versions lead to, and every module endpoint after them are
        /// connected to only where it allows, checked against every address they resolve to. A peer holding a token of ours
        /// otherwise has this API call the hosts of the network it runs in for it, with the token in the header.
        /// See org.GraphDefined.Vanaheimr.Hermod.SSH.NetworkAcl.DenyNonPublicNetworks().
        /// </summary>
        public org.GraphDefined.Vanaheimr.Hermod.SSH.NetworkAcl?  RemoteNetworkAcl  { get; set; }

        /// <summary>
        /// How the OCPI clients of this API judge the TLS certificate of a remote party that was given no validator
        /// of its own, or null to refuse every certificate of such a party, as remote access information does by
        /// itself - see <see cref="RemoteAccessInfo.RefuseAllRemoteCertificates"/>. Read when a client is made: a
        /// change reaches the clients made after it.
        /// </summary>
        public RemoteTLSServerCertificateValidationHandler<IHTTPClient>?  RemoteCertificateValidator  { get; set; }

        /// <summary>
        /// Allow anonymous access to tariffs as Open Data.
        /// </summary>
        public Boolean                  TariffsAsOpenData          { get; }

        /// <summary>
        /// (Dis-)allow PUTting of object having an earlier 'LastUpdated'-timestamp then already existing objects.
        /// OCPI v2.2 does not define any behaviour for this.
        /// </summary>
        public Boolean?                 AllowDowngrades            { get; }

        ///// <summary>
        ///// The logging context.
        ///// </summary>
        //public String?                  LoggingContext             { get; }

        /// <summary>
        /// A template for OCPI client configurations.
        /// </summary>
        public ClientConfigurator       ClientConfigurations       { get; }

        /// <summary>
        /// The OCPI Common HTTP API logger.
        /// </summary>
        public CommonHTTPAPILogger?     HTTPLogger                 { get; set; }



        /// <summary>
        /// The database file name for all remote party configuration.
        /// </summary>
        public String                   RemotePartyDBFileName      { get; protected set; }

        #endregion

        #region Events

        #region (protected internal) GetRootRequest      (Request)

        /// <summary>
        /// An event sent whenever a GET / request was received.
        /// </summary>
        public HTTPRequestLogEvent OnGetRootRequest = new();

        /// <summary>
        /// An event sent whenever a GET / request was received.
        /// </summary>
        /// <param name="Timestamp">The timestamp of the request.</param>
        /// <param name="API">The Common API.</param>
        /// <param name="Request">A HTTP request.</param>
        protected internal Task GetRootRequest(DateTimeOffset     Timestamp,
                                               HTTPAPI            API,
                                               HTTPRequest        Request,
                                               CancellationToken  CancellationToken)

            => OnGetRootRequest.WhenAll(
                   Timestamp,
                   API,
                   Request,
                   CancellationToken
               );

        #endregion

        #region (protected internal) GetRootResponse     (Response)

        /// <summary>
        /// An event sent whenever a GET / response was sent.
        /// </summary>
        public HTTPResponseLogEvent OnGetRootResponse = new();

        /// <summary>
        /// An event sent whenever a GET / response was sent.
        /// </summary>
        /// <param name="Timestamp">The timestamp of the request.</param>
        /// <param name="API">The Common API.</param>
        /// <param name="Request">A HTTP request.</param>
        /// <param name="Response">A HTTP response.</param>
        protected internal Task GetRootResponse(DateTimeOffset     Timestamp,
                                                HTTPAPI            API,
                                                HTTPRequest        Request,
                                                HTTPResponse       Response,
                                                CancellationToken  CancellationToken)

            => OnGetRootResponse.WhenAll(
                   Timestamp,
                   API,
                   Request,
                   Response,
                   CancellationToken
               );

        #endregion


        #region (protected internal) GetVersionsRequest  (Request)

        /// <summary>
        /// An event sent whenever a GET versions request was received.
        /// </summary>
        public OCPIRequestLogEvent OnGetVersionsRequest = new();

        /// <summary>
        /// An event sent whenever a GET versions request was received.
        /// </summary>
        /// <param name="Timestamp">The timestamp of the request.</param>
        /// <param name="API">The Common API.</param>
        /// <param name="Request">A HTTP request.</param>
        protected internal Task GetVersionsRequest(DateTimeOffset     Timestamp,
                                                   HTTPExtAPI         API,
                                                   OCPIRequest        Request,
                                                   CancellationToken  CancellationToken)

            => OnGetVersionsRequest.WhenAll(
                   Timestamp,
                   API,
                   Request,
                   CancellationToken
               );

        #endregion

        #region (protected internal) GetVersionsResponse (Response)

        /// <summary>
        /// An event sent whenever a GET versions response was sent.
        /// </summary>
        public OCPIResponseLogEvent OnGetVersionsResponse = new();

        /// <summary>
        /// An event sent whenever a GET versions response was sent.
        /// </summary>
        /// <param name="Timestamp">The timestamp of the request.</param>
        /// <param name="API">The Common API.</param>
        /// <param name="Request">A HTTP request.</param>
        /// <param name="Response">A HTTP response.</param>
        protected internal Task GetVersionsResponse(DateTimeOffset     Timestamp,
                                                    HTTPExtAPI         API,
                                                    OCPIRequest        Request,
                                                    OCPIResponse       Response,
                                                    CancellationToken  CancellationToken)

            => OnGetVersionsResponse.WhenAll(
                   Timestamp,
                   API,
                   Request,
                   Response,
                   CancellationToken
               );

        #endregion


        #region OnRequestFailed

        /// <summary>
        /// An OCPI request whose handling threw: what was asked, the ids its
        /// caller was answered with, who it was where its token was known, and
        /// what was thrown.
        /// </summary>
        public delegate Task OnRequestFailedDelegate(DateTimeOffset   Timestamp,
                                                     HTTPRequest      Request,
                                                     Request_Id       RequestId,
                                                     Correlation_Id   CorrelationId,
                                                     RemoteParty_Id?  RemotePartyId,
                                                     Exception        Exception);

        /// <summary>
        /// The handling of an OCPI request threw.
        /// </summary>
        /// <remarks>
        /// <para>
        /// Its caller is answered OCPI 3000 with HTTP 500, a message that says
        /// nothing of this server, and the request and correlation ids - see
        /// AnswerFailedRequest. What was thrown would tell whoever asked what
        /// runs here and where it was built, and where it was the request
        /// itself that could not be read, before any token was looked at. This
        /// says it instead, to whoever made this API, to say it where somebody
        /// reads it; the ids join the two.
        /// </para>
        /// <para>
        /// The request still carries its Authorization header, and with it a
        /// token: say its line, not its headers.
        /// </para>
        /// </remarks>
        public event OnRequestFailedDelegate? OnRequestFailed;

        #endregion

        #endregion

        #region AnswerFailedRequest (Request, RequestId, CorrelationId, RemotePartyId, Exception)

        /// <summary>
        /// What the caller of an OCPI request whose handling threw is told:
        /// nothing of this server, and what to quote.
        /// </summary>
        public const String FailedRequestMessage = "Internal server error! Please quote the request id when reporting it.";

        /// <summary>
        /// The answer to an OCPI request whose handling threw: OCPI 3000 with
        /// HTTP 500, FailedRequestMessage, and the request and correlation ids,
        /// as headers and in the body. What was thrown goes to OnRequestFailed,
        /// or to DebugX where nobody listens.
        /// </summary>
        /// <param name="Request">The HTTP request whose handling threw.</param>
        /// <param name="RequestId">Its request id, where its OCPI request could be read.</param>
        /// <param name="CorrelationId">Its correlation id, where its OCPI request could be read.</param>
        /// <param name="RemotePartyId">Who sent it, where its token was known.</param>
        /// <param name="Exception">What was thrown.</param>
        /// <remarks>
        /// Where it was the OCPI request itself that could not be read, the ids
        /// are taken from the headers it came with, or made up as OCPIRequest
        /// makes them: the caller gets them either way, and so does the log.
        /// A subscriber that throws changes nothing of the answer.
        /// </remarks>
        public async Task<HTTPResponse.Builder> AnswerFailedRequest(HTTPRequest      Request,
                                                                    Request_Id?      RequestId,
                                                                    Correlation_Id?  CorrelationId,
                                                                    RemoteParty_Id?  RemotePartyId,
                                                                    Exception        Exception)
        {

            var timestamp      = Timestamp.Now;

            var requestId      = RequestId     ?? Request.TryParseHeaderStruct<Request_Id>    (HTTPHeaders.X_Request_ID,     Request_Id.    TryParse)
                                               ?? Request_Id.    NewRandom(IsLocal: true);

            var correlationId  = CorrelationId ?? Request.TryParseHeaderStruct<Correlation_Id>(HTTPHeaders.X_Correlation_ID, Correlation_Id.TryParse)
                                               ?? Correlation_Id.NewRandom(IsLocal: true);

            var onRequestFailed = OnRequestFailed;

            if (onRequestFailed is not null)
                await onRequestFailed.InvokeAllAsync(
                          handler => handler(
                                         timestamp,
                                         Request,
                                         requestId,
                                         correlationId,
                                         RemotePartyId,
                                         Exception
                                     ),
                          (handlerException, eventName) => {
                              DebugX.LogException(handlerException, $"{nameof(CommonHTTPAPI)}.{eventName}");
                              return Task.CompletedTask;
                          },
                          nameof(OnRequestFailed)
                      );

            else
                DebugX.LogException(
                    Exception,
                    $"{nameof(CommonHTTPAPI)}: {Request.HTTPMethod} {Request.Path} (request id {requestId}, correlation id {correlationId})"
                );

            return new HTTPResponse.Builder(Request) {
                       HTTPStatusCode             = HTTPStatusCode.InternalServerError,
                       Server                     = HTTPServiceName,
                       Date                       = timestamp,
                       AccessControlAllowOrigin   = "*",
                       AccessControlAllowHeaders  = [ "Authorization" ],
                       ContentType                = HTTPContentType.Application.JSON_UTF8,
                       Content                    = JSONObject.Create(
                                                        new JProperty("status_code",     StatusCode.ServerErrors.GenericServerError.Value),
                                                        new JProperty("status_message",  FailedRequestMessage),
                                                        new JProperty("requestId",       requestId.    ToString()),
                                                        new JProperty("correlationId",   correlationId.ToString()),
                                                        new JProperty("timestamp",       timestamp.    ToISO8601())
                                                    ).ToUTF8Bytes(),
                       Connection                 = ConnectionType.Close
                   }.
                   Set(HTTPHeaders.X_Request_ID,      requestId).
                   Set(HTTPHeaders.X_Correlation_ID,  correlationId);

        }

        #endregion

        #region Custom JSON serializers

        public CustomJObjectSerializerDelegate<VersionInformation>?           CustomVersionInformationSerializer            { get; set; }

        #endregion

        #region Constructor(s)

        /// <summary>
        /// Create a new CommonBaseAPI.
        /// </summary>
        /// <param name="OurBaseURL">The URL for your API endpoint.</param>
        /// <param name="OurVersionsURL">The URL of our VERSIONS endpoint.</param>
        /// 
        /// <param name="AdditionalURLPathPrefix"></param>
        /// <param name="LocationsAsOpenData">Allow anonymous access to locations as Open Data.</param>
        /// <param name="TariffsAsOpenData">Allow anonymous access to tariffs as Open Data.</param>
        /// <param name="AllowDowngrades">(Dis-)allow PUTting of object having an earlier 'LastUpdated'-timestamp then already existing objects.</param>
        /// 
        /// <param name="ExternalDNSName">The official URL/DNS name of this service, e.g. for sending e-mails.</param>
        /// <param name="BasePath">When the API is served from an optional subdirectory path.</param>
        /// <param name="HTTPServerName">The default HTTP server name, used whenever no HTTP Host-header has been given.</param>
        /// 
        /// <param name="URLPathPrefix">A common prefix for all URLs.</param>
        /// <param name="HTTPServiceName">The name of the HTTP service.</param>
        /// <param name="APIVersionHashes">The API version hashes (git commit hash values).</param>
        /// 
        /// <param name="IsDevelopment">This HTTP API runs in development mode.</param>
        /// <param name="DevelopmentServers">An enumeration of server names which will imply to run this service in development mode.</param>
        /// <param name="DisableLogging">Disable any logging.</param>
        /// <param name="LoggingPath">The path for all logfiles.</param>
        /// <param name="LogfileName">The name of the logfile.</param>
        /// <param name="LogfileCreator">A delegate for creating the name of the logfile for this API.</param>
        public CommonHTTPAPI(HTTPExtAPI                     HTTPAPI,
                             URL                            OurBaseURL,
                             URL                            OurVersionsURL,

                             IEnumerable<HTTPHostname>?     Hostnames                 = null,
                             HTTPPath?                      RootPath                  = null,
                             IEnumerable<HTTPContentType>?  HTTPContentTypes          = null,
                             I18NString?                    Description               = null,

                             HTTPPath?                      BasePath                  = null,  // For URL prefixes in HTML!

                             String?                        ExternalDNSName           = null,
                             String?                        HTTPServerName            = DefaultHTTPServerName,
                             String?                        HTTPServiceName           = DefaultHTTPServiceName,
                             String?                        APIVersionHash            = null,
                             JObject?                       APIVersionHashes          = null,

                             EMailAddress?                  APIRobotEMailAddress      = null,
                             String?                        APIRobotGPGPassphrase     = null,
                             ISMTPSubmissionClient?         SMTPClient                = null,

                             HTTPPath?                      AdditionalURLPathPrefix   = null,
                             Boolean?                       LocationsAsOpenData       = null,
                             Boolean?                       TariffsAsOpenData         = null,
                             Boolean?                       AllowDowngrades           = null,

                             String?                        RemotePartyDBFileName     = null,

                             Boolean?                       IsDevelopment             = null,
                             IEnumerable<String>?           DevelopmentServers        = null,
                             //Boolean?                       SkipURLTemplates          = false,
                             String?                        DatabaseFileName          = DefaultAssetsDBFileName,
                             Boolean?                       DisableNotifications      = false,

                             Boolean?                       DisableLogging            = null,
                             String?                        LoggingContext            = null,
                             String?                        LoggingPath               = null,
                             String?                        LogfileName               = null,
                             OCPILogfileCreatorDelegate?    LogfileCreator            = null)

            : base(Description ?? I18NString.Create("OCPI Common HTTP API"),
                   HTTPAPI,
                   RootPath,
                   BasePath,

                   ExternalDNSName,
                   HTTPServerName,
                   HTTPServiceName,
                   APIVersionHash,
                   APIVersionHashes,

                   IsDevelopment,
                   DevelopmentServers,
                   DisableLogging,
                   LoggingPath,
                   LogfileName,
                   LogfileCreator is not null
                       ? (loggingPath, context, logfileName) => LogfileCreator(loggingPath, null, context, logfileName)
                       : (loggingPath, context, logfileName) => String.Concat(
                                                                    loggingPath + Path.DirectorySeparatorChar,
                                                                 //   remoteParty is not null
                                                                 //       ? remoteParty.Id.ToString() + Path.DirectorySeparatorChar
                                                                 //       : null,
                                                                    context is not null ? context + "_" : "",
                                                                    logfileName, "_",
                                                                    Timestamp.Now.ToString("yyyy-MM", CultureInfo.InvariantCulture),
                                                                    ".log"
                                                                ))

        {

            this.OurBaseURL               = OurBaseURL;
            this.OurVersionsURL           = OurVersionsURL;

            this.AdditionalURLPathPrefix  = AdditionalURLPathPrefix;
            this.LocationsAsOpenData      = LocationsAsOpenData ?? true;
            this.TariffsAsOpenData        = TariffsAsOpenData   ?? true;
            this.AllowDowngrades          = AllowDowngrades     ?? false;

            this.RemotePartyDBFileName    = Path.Combine(
                                                this.LoggingPath,
                                                RemotePartyDBFileName ?? DefaultRemotePartyDBFileName
                                            );

            this.ClientConfigurations     = new ClientConfigurator();

            RegisterURLTemplates();

            if (!this.DisableLogging)
                HTTPLogger                = new CommonHTTPAPILogger(
                                                this,
                                                LoggingPath ?? AppContext.BaseDirectory,
                                                LoggingContext,
                                                LogfileCreator:   LogfileCreator is not null
                                                                      ? LogfileCreator
                                                                      : (loggingPath,
                                                                         remoteParty,
                                                                         context,
                                                                         logfileName) => String.Concat(
                                                                                             loggingPath + Path.DirectorySeparatorChar,
                                                                                             remoteParty is not null
                                                                                                 ? remoteParty.Id.ToString() + Path.DirectorySeparatorChar
                                                                                                 : null,
                                                                                             context is not null
                                                                                                 ? context + "_"
                                                                                                 : "",
                                                                                             logfileName, "_",
                                                                                             Timestamp.Now.ToString("yyyy-MM", CultureInfo.InvariantCulture),
                                                                                             ".log"
                                                                                         )
                                            );

        }

        #endregion


        #region Version Informations

        private readonly ConcurrentDictionary<Version_Id, VersionInformation> versionInformations = [];

        public IEnumerable<VersionInformation> VersionInformations
            => versionInformations.Values;


        #region AddVersionInformation            (VersionInformation, ...)

        public async Task<AddResult<VersionInformation>>

            AddVersionInformation(VersionInformation  VersionInformation,
                                  Boolean             SkipNotifications   = false,
                                  EventTracking_Id?   EventTrackingId     = null,
                                  User_Id?            CurrentUserId       = null)

        {

            EventTrackingId ??= EventTracking_Id.New;

            if (versionInformations.TryAdd(VersionInformation.Id, VersionInformation))
            {

                //await LogAsset(
                //          addLocation,
                //          Location.ToJSON(true,
                //                          true,
                //                          true,
                //                          CustomLocationSerializer,
                //                          CustomPublishTokenSerializer,
                //                          CustomAddressSerializer,
                //                          CustomAdditionalGeoLocationSerializer,
                //                          CustomChargingStationSerializer,
                //                          CustomEVSESerializer,
                //                          CustomStatusScheduleSerializer,
                //                          CustomConnectorSerializer,
                //                          CustomEnergyMeterSerializer,
                //                          CustomTransparencySoftwareStatusSerializer,
                //                          CustomTransparencySoftwareSerializer,
                //                          CustomDisplayTextSerializer,
                //                          CustomBusinessDetailsSerializer,
                //                          CustomHoursSerializer,
                //                          CustomImageSerializer,
                //                          CustomEnergyMixSerializer,
                //                          CustomEnergySourceSerializer,
                //                          CustomEnvironmentalImpactSerializer,
                //                          CustomLocationMaxPowerSerializer),
                //          EventTrackingId,
                //          CurrentUserId
                //      );

                //if (!SkipNotifications)
                //{

                //    var OnLocationAddedLocal = OnLocationAdded;
                //    if (OnLocationAddedLocal is not null)
                //    {
                //        try
                //        {
                //            await OnLocationAddedLocal(Location);
                //        }
                //        catch (Exception e)
                //        {
                //            DebugX.LogT($"OCPI {Version.String} {nameof(CommonAPI)} ", nameof(AddLocation), " ", nameof(OnLocationAdded), ": ",
                //                        Environment.NewLine, e.Message,
                //                        Environment.NewLine, e.StackTrace ?? "");
                //        }
                //    }

                //}

                return AddResult<VersionInformation>.Success(
                           EventTrackingId,
                           VersionInformation
                       );

            }

            return AddResult<VersionInformation>.Failed(
                       EventTrackingId,
                       VersionInformation,
                       "The given version information already exists!"
                   );

        }

        #endregion

        #endregion

        #region Access Tokens

        // OCPI Access Tokens are managed via RemoteParties.
        // Yet, it can happen, that you want e.g. to block a specific access token globally.
        private readonly ConcurrentDictionary<AccessToken, AccessStatus> accessTokens = [];

        public AccessStatus DefaultAccessStatus { get; set; } = AccessStatus.ALLOWED;


        #region AddAccessToken    (Token, Status)

        public async Task AddAccessToken(AccessToken   Token,
                                         AccessStatus  Status)
        {

            accessTokens.AddOrUpdate(
                Token,
                Status,
                (a, b) => b
            );

            //ToDo: Persist!

        }

        #endregion

        #region RemoveAccessToken (Token)

        public async Task RemoveAccessToken(AccessToken Token)
        {

            accessTokens.TryRemove(Token, out _);

            //ToDo: Persist!

        }

        #endregion


        public Boolean AccessTokenIs(AccessToken   Token,
                                     AccessStatus  Status)
        {

            if (accessTokens.TryGetValue(Token, out var status))
                return status == Status;

            return DefaultAccessStatus ==  Status;

        }

        public Boolean AccessTokenIsAllowed(AccessToken Token)

            => AccessTokenIs(
                   Token,
                   AccessStatus.ALLOWED
               );

        public Boolean AccessTokenIsBlocked(AccessToken Token)

            => AccessTokenIs(
                   Token,
                   AccessStatus.BLOCKED
               );

        #endregion

        #region Remote Parties

        #region Data

        private readonly ConcurrentDictionary<RemoteParty_Id, RemoteParty> remoteParties = new();

        /// <summary>
        /// Return an enumeration of all remote parties.
        /// </summary>
        public IEnumerable<RemoteParty> RemoteParties
            => remoteParties.Values;

        #endregion

        #region RemoteCertificateValidatorFor(Given)

        /// <summary>
        /// How a client of this API judges the TLS certificate of a remote party with the given validator: by that
        /// validator, where it was given one of its own; by <see cref="RemoteCertificateValidator"/> where it was given
        /// none - null, or <see cref="RemoteAccessInfo.RefuseAllRemoteCertificates"/> - and this API has one.
        /// </summary>
        /// <param name="Given">The validator of the remote party's access information.</param>
        public RemoteTLSServerCertificateValidationHandler<IHTTPClient>? RemoteCertificateValidatorFor(RemoteTLSServerCertificateValidationHandler<IHTTPClient>? Given)

            => Given is null || ReferenceEquals(Given, RemoteAccessInfo.RefuseAllRemoteCertificates)
                   ? RemoteCertificateValidator ?? Given
                   : Given;

        #endregion


        #region AddRemoteParty            (Id, CredentialsRoles, LocalAccessToken, ...)

        /// <summary>
        /// Create a new Remote Party with local access only.
        /// The remote party will start the OCPI registration process afterwards.
        /// Maybe some remote access parameters need already to be set for a successful registration.
        /// </summary>
        /// <param name="Id"></param>
        /// 
        /// <param name="LocalAccessToken"></param>
        /// <param name="LocalAccessTokenBase64Encoding"></param>
        /// <param name="LocalTOTPConfig"></param>
        /// <param name="LocalAccessNotBefore"></param>
        /// <param name="LocalAccessNotAfter"></param>
        /// <param name="LocalAllowDowngrades"></param>
        /// <param name="LocalAccessStatus"></param>
        /// 
        /// <param name="RemoteAccessTokenBase64Encoding"></param>
        /// <param name="RemoteTOTPConfig"></param>
        /// <param name="RemoteAccessNotBefore"></param>
        /// <param name="RemoteAccessNotAfter"></param>
        /// <param name="PreferIPv4"></param>
        /// <param name="RemoteCertificateValidator"></param>
        /// <param name="LocalCertificateSelector"></param>
        /// <param name="ClientCertificates"></param>
        /// <param name="ClientCertificateContext"></param>
        /// <param name="ClientCertificateChain"></param>
        /// <param name="TLSProtocols"></param>
        /// <param name="ContentType"></param>
        /// <param name="Accept"></param>
        /// <param name="HTTPUserAgent"></param>
        /// <param name="RequestTimeout"></param>
        /// <param name="TransmissionRetryDelay"></param>
        /// <param name="MaxNumberOfRetries"></param>
        /// <param name="InternalBufferSize"></param>
        /// <param name="UseHTTPPipelining"></param>
        /// <param name="RemoteStatus"></param>
        /// <param name="RemoteAllowDowngrades"></param>
        /// 
        /// <param name="Status"></param>
        /// 
        /// <param name="Created"></param>
        /// <param name="LastUpdated"></param>
        /// <param name="EventTrackingId"></param>
        /// <param name="CurrentUserId"></param>
        public async Task<AddResult<RemoteParty>>

            AddRemoteParty(RemoteParty_Id                                             Id,

                           AccessToken                                                LocalAccessToken,
                           Boolean?                                                   LocalAccessTokenBase64Encoding    = null,
                           TOTPConfig?                                                LocalTOTPConfig                   = null,
                           HTTPModifiers?                                             IN                                = null,
                           DateTimeOffset?                                            LocalAccessNotBefore              = null,
                           DateTimeOffset?                                            LocalAccessNotAfter               = null,
                           Boolean?                                                   LocalAllowDowngrades              = null,
                           AccessStatus?                                              LocalAccessStatus                 = null,

                           Boolean?                                                   RemoteAccessTokenBase64Encoding   = null,
                           TOTPConfig?                                                RemoteTOTPConfig                  = null,
                           DateTimeOffset?                                            RemoteAccessNotBefore             = null,
                           DateTimeOffset?                                            RemoteAccessNotAfter              = null,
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
                           RemoteAccessStatus?                                        RemoteStatus                      = null,
                           Boolean?                                                   RemoteAllowDowngrades             = null,

                           PartyStatus?                                               Status                            = null,
                           IEnumerable<Version_Id>?                                   VisibleVersionIds                 = null,

                           DateTimeOffset?                                            Created                           = null,
                           DateTimeOffset?                                            LastUpdated                       = null,
                           EventTracking_Id?                                          EventTrackingId                   = null,
                           User_Id?                                                   CurrentUserId                     = null)

        {

            var newRemoteParty = new RemoteParty(

                                     Id,

                                     LocalAccessToken,
                                     LocalAccessTokenBase64Encoding,
                                     LocalTOTPConfig,
                                     IN,
                                     LocalAccessNotBefore,
                                     LocalAccessNotAfter,
                                     LocalAllowDowngrades,
                                     LocalAccessStatus,

                                     RemoteAccessTokenBase64Encoding,
                                     RemoteTOTPConfig,
                                     RemoteAccessNotBefore,
                                     RemoteAccessNotAfter,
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
                                     RemoteStatus,
                                     RemoteAllowDowngrades,

                                     Status,
                                     VisibleVersionIds,

                                     Created,
                                     LastUpdated

                                 );

            if (remoteParties.TryAdd(newRemoteParty.Id,
                                     newRemoteParty))
            {

                await LogRemoteParty(
                          CommonHTTPAPI.addRemoteParty,
                          newRemoteParty.ToJSON(true),
                          EventTrackingId ?? EventTracking_Id.New,
                          CurrentUserId
                      );

                return AddResult<RemoteParty>.Success(
                           EventTracking_Id.New,
                           newRemoteParty
                       );

            }

            return AddResult<RemoteParty>.Failed(
                       EventTracking_Id.New,
                       newRemoteParty,
                       "The remote party could not be added!"
                   );

        }

        #endregion

        #region AddRemoteParty            (Id, CredentialsRoles,                   RemoteVersionsURL, RemoteAccessToken, ...)

        public async Task<AddResult<RemoteParty>>

            AddRemoteParty(RemoteParty_Id                                             Id,

                           URL                                                        RemoteVersionsURL,
                           AccessToken                                                RemoteAccessToken,
                           Boolean?                                                   RemoteAccessTokenBase64Encoding   = null,
                           TOTPConfig?                                                RemoteTOTPConfig                  = null,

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

                           RemoteAccessStatus?                                        RemoteStatus                      = RemoteAccessStatus.ONLINE,
                           IEnumerable<Version_Id>?                                   RemoteVersionIds                  = null,
                           Version_Id?                                                SelectedVersionId                 = null,
                           DateTimeOffset?                                            RemoteAccessNotBefore             = null,
                           DateTimeOffset?                                            RemoteAccessNotAfter              = null,
                           Boolean?                                                   RemoteAllowDowngrades             = null,

                           PartyStatus?                                               Status                            = null,
                           IEnumerable<Version_Id>?                                   VisibleVersionIds                 = null,

                           DateTimeOffset?                                            Created                           = null,
                           DateTimeOffset?                                            LastUpdated                       = null,
                           EventTracking_Id?                                          EventTrackingId                   = null,
                           User_Id?                                                   CurrentUserId                     = null)

        {

            var newRemoteParty = new RemoteParty(

                                     Id,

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

                                     RemoteStatus,
                                     RemoteVersionIds,
                                     SelectedVersionId,
                                     RemoteAccessNotBefore,
                                     RemoteAccessNotAfter,
                                     RemoteAllowDowngrades,

                                     Status,
                                     VisibleVersionIds,

                                     Created,
                                     LastUpdated

                                 );

            if (remoteParties.TryAdd(newRemoteParty.Id,
                                     newRemoteParty))
            {

                await LogRemoteParty(
                          CommonHTTPAPI.addRemoteParty,
                          newRemoteParty.ToJSON(true),
                          EventTrackingId ?? EventTracking_Id.New,
                          CurrentUserId
                      );

                return AddResult<RemoteParty>.Success(
                           EventTracking_Id.New,
                           newRemoteParty
                       );

            }

            return AddResult<RemoteParty>.Failed(
                       EventTracking_Id.New,
                       newRemoteParty,
                       "The remote party could not be added!"
                   );

        }

        #endregion

        #region AddRemoteParty            (Id, CredentialsRoles, LocalAccessToken, RemoteVersionsURL, RemoteAccessToken, ...)

        public async Task<AddResult<RemoteParty>>

            AddRemoteParty(RemoteParty_Id                                             Id,

                           AccessToken                                                LocalAccessToken,

                           URL                                                        RemoteVersionsURL,
                           AccessToken                                                RemoteAccessToken,
                           Boolean?                                                   RemoteAccessTokenBase64Encoding   = null,
                           TOTPConfig?                                                RemoteTOTPConfig                  = null,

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
                           RemoteAccessStatus?                                        RemoteStatus                      = RemoteAccessStatus.ONLINE,
                           IEnumerable<Version_Id>?                                   RemoteVersionIds                  = null,
                           Version_Id?                                                SelectedVersionId                 = null,
                           DateTimeOffset?                                            RemoteAccessNotBefore             = null,
                           DateTimeOffset?                                            RemoteAccessNotAfter              = null,
                           Boolean?                                                   RemoteAllowDowngrades             = null,

                           Boolean?                                                   LocalAccessTokenBase64Encoding    = null,
                           TOTPConfig?                                                LocalTOTPConfig                   = null,
                           HTTPModifiers?                                             IN                                = null,
                           DateTimeOffset?                                            LocalAccessNotBefore              = null,
                           DateTimeOffset?                                            LocalAccessNotAfter               = null,
                           Boolean?                                                   LocalAllowDowngrades              = false,
                           AccessStatus?                                              LocalAccessStatus                 = AccessStatus.ALLOWED,

                           PartyStatus?                                               Status                            = null,
                           IEnumerable<Version_Id>?                                   VisibleVersionIds                 = null,

                           DateTimeOffset?                                            Created                           = null,
                           DateTimeOffset?                                            LastUpdated                       = null,
                           EventTracking_Id?                                          EventTrackingId                   = null,
                           User_Id?                                                   CurrentUserId                     = null)

        {

            var newRemoteParty = new RemoteParty(

                                     Id,

                                     LocalAccessToken,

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
                                     RemoteStatus,
                                     RemoteVersionIds,
                                     SelectedVersionId,
                                     RemoteAccessNotBefore,
                                     RemoteAccessNotAfter,
                                     RemoteAllowDowngrades,

                                     LocalAccessTokenBase64Encoding,
                                     LocalTOTPConfig,
                                     IN,
                                     LocalAccessNotBefore,
                                     LocalAccessNotAfter,
                                     LocalAllowDowngrades,
                                     LocalAccessStatus,

                                     Status,
                                     VisibleVersionIds,

                                     Created,
                                     LastUpdated

                                 );

            if (remoteParties.TryAdd(newRemoteParty.Id,
                                     newRemoteParty)) {

                await LogRemoteParty(
                          CommonHTTPAPI.addRemoteParty,
                          newRemoteParty.ToJSON(true),
                          EventTrackingId ?? EventTracking_Id.New,
                          CurrentUserId
                      );

                return AddResult<RemoteParty>.Success(
                           EventTracking_Id.New,
                           newRemoteParty
                       );

            }

            return AddResult<RemoteParty>.Failed(
                       EventTracking_Id.New,
                       newRemoteParty,
                       "The remote party could not be added!"
                   );

        }

        #endregion

        #region AddRemoteParty            (Id, CredentialsRoles, LocalAccessInfos, RemoteAccessInfos, ...)

        public async Task<AddResult<RemoteParty>>

            AddRemoteParty(RemoteParty_Id                 Id,

                           IEnumerable<LocalAccessInfo>   LocalAccessInfos,
                           IEnumerable<RemoteAccessInfo>  RemoteAccessInfos,

                           PartyStatus?                   Status              = null,
                           IEnumerable<Version_Id>?       VisibleVersionIds   = null,

                           DateTimeOffset?                Created             = null,
                           DateTimeOffset?                LastUpdated         = null,
                           EventTracking_Id?              EventTrackingId     = null,
                           User_Id?                       CurrentUserId       = null)

        {

            var newRemoteParty = new RemoteParty(

                                     Id,

                                     LocalAccessInfos,
                                     RemoteAccessInfos,

                                     Status,
                                     VisibleVersionIds,

                                     Created,
                                     LastUpdated

                                 );

            if (remoteParties.TryAdd(newRemoteParty.Id,
                                     newRemoteParty))
            {

                await LogRemoteParty(
                          CommonHTTPAPI.addRemoteParty,
                          newRemoteParty.ToJSON(true),
                          EventTrackingId ?? EventTracking_Id.New,
                          CurrentUserId
                      );

                return AddResult<RemoteParty>.Success(
                           EventTracking_Id.New,
                           newRemoteParty
                       );

            }

            return AddResult<RemoteParty>.Failed(
                       EventTracking_Id.New,
                       newRemoteParty,
                       "The remote party could not be added!"
                   );

        }

        #endregion


        #region AddRemotePartyIfNotExists (Id, CredentialsRoles, LocalAccessToken, ...)

        /// <summary>
        /// Create a new Remote Party with local access only, if it does not already exist.
        /// The remote party will start the OCPI registration process afterwards.
        /// Maybe some remote access parameters need already to be set for a successful registration.
        /// </summary>
        /// <param name="Id"></param>
        /// 
        /// <param name="LocalAccessToken"></param>
        /// <param name="LocalAccessTokenBase64Encoding"></param>
        /// <param name="LocalTOTPConfig"></param>
        /// <param name="LocalAccessNotBefore"></param>
        /// <param name="LocalAccessNotAfter"></param>
        /// <param name="LocalAllowDowngrades"></param>
        /// <param name="LocalAccessStatus"></param>
        /// 
        /// <param name="RemoteAccessTokenBase64Encoding"></param>
        /// <param name="RemoteTOTPConfig"></param>
        /// <param name="RemoteAccessNotBefore"></param>
        /// <param name="RemoteAccessNotAfter"></param>
        /// <param name="PreferIPv4"></param>
        /// <param name="RemoteCertificateValidator"></param>
        /// <param name="LocalCertificateSelector"></param>
        /// <param name="ClientCertificates"></param>
        /// <param name="ClientCertificateContext"></param>
        /// <param name="ClientCertificateChain"></param>
        /// <param name="TLSProtocols"></param>
        /// <param name="ContentType"></param>
        /// <param name="Accept"></param>
        /// <param name="HTTPUserAgent"></param>
        /// <param name="RequestTimeout"></param>
        /// <param name="TransmissionRetryDelay"></param>
        /// <param name="MaxNumberOfRetries"></param>
        /// <param name="InternalBufferSize"></param>
        /// <param name="UseHTTPPipelining"></param>
        /// <param name="RemoteStatus"></param>
        /// <param name="RemoteAllowDowngrades"></param>
        /// 
        /// <param name="Status"></param>
        /// 
        /// <param name="Created"></param>
        /// <param name="LastUpdated"></param>
        /// <param name="EventTrackingId"></param>
        /// <param name="CurrentUserId"></param>
        public async Task<AddResult<RemoteParty>>

            AddRemotePartyIfNotExists(RemoteParty_Id                                             Id,

                                      AccessToken                                                LocalAccessToken,
                                      Boolean?                                                   LocalAccessTokenBase64Encoding    = null,
                                      TOTPConfig?                                                LocalTOTPConfig                   = null,
                                      HTTPModifiers?                                             IN                                = null,
                                      DateTimeOffset?                                            LocalAccessNotBefore              = null,
                                      DateTimeOffset?                                            LocalAccessNotAfter               = null,
                                      Boolean?                                                   LocalAllowDowngrades              = null,
                                      AccessStatus?                                              LocalAccessStatus                 = null,

                                      Boolean?                                                   RemoteAccessTokenBase64Encoding   = null,
                                      TOTPConfig?                                                RemoteTOTPConfig                  = null,
                                      DateTimeOffset?                                            RemoteAccessNotBefore             = null,
                                      DateTimeOffset?                                            RemoteAccessNotAfter              = null,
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
                                      RemoteAccessStatus?                                        RemoteStatus                      = null,
                                      Boolean?                                                   RemoteAllowDowngrades             = null,

                                      PartyStatus?                                               Status                            = null,
                                      IEnumerable<Version_Id>?                                   VisibleVersionIds                 = null,

                                      DateTimeOffset?                                            Created                           = null,
                                      DateTimeOffset?                                            LastUpdated                       = null,
                                      EventTracking_Id?                                          EventTrackingId                   = null,
                                      User_Id?                                                   CurrentUserId                     = null)

        {

            if (remoteParties.TryGetValue(Id, out var existingRemoteParty))
                return AddResult<RemoteParty>.NoOperation(
                           EventTracking_Id.New,
                           existingRemoteParty,
                           "The remote party already exists!"
                       );

            var newRemoteParty = new RemoteParty(

                                     Id,

                                     LocalAccessToken,
                                     LocalAccessTokenBase64Encoding,
                                     LocalTOTPConfig,
                                     IN,
                                     LocalAccessNotBefore,
                                     LocalAccessNotAfter,
                                     LocalAllowDowngrades,
                                     LocalAccessStatus,

                                     RemoteAccessTokenBase64Encoding,
                                     RemoteTOTPConfig,
                                     RemoteAccessNotBefore,
                                     RemoteAccessNotAfter,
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
                                     RemoteStatus,
                                     RemoteAllowDowngrades,

                                     Status,
                                     VisibleVersionIds,

                                     Created,
                                     LastUpdated

                                 );

            if (remoteParties.TryAdd(newRemoteParty.Id,
                                     newRemoteParty))
            {

                await LogRemoteParty(
                          CommonHTTPAPI.addRemotePartyIfNotExists,
                          newRemoteParty.ToJSON(true),
                          EventTrackingId ?? EventTracking_Id.New,
                          CurrentUserId
                      );

                return AddResult<RemoteParty>.Success(
                           EventTracking_Id.New,
                           newRemoteParty
                       );

            }

            return AddResult<RemoteParty>.Failed(
                       EventTracking_Id.New,
                       newRemoteParty,
                       "The remote party could not be added!"
                   );

        }

        #endregion

        #region AddRemotePartyIfNotExists (Id, CredentialsRoles,                   RemoteVersionsURL, RemoteAccessToken, ...)

        public async Task<AddResult<RemoteParty>>

            AddRemotePartyIfNotExists(RemoteParty_Id                                             Id,

                                      URL                                                        RemoteVersionsURL,
                                      AccessToken                                                RemoteAccessToken,
                                      Boolean?                                                   RemoteAccessTokenBase64Encoding   = null,
                                      TOTPConfig?                                                RemoteTOTPConfig                  = null,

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

                                      RemoteAccessStatus?                                        RemoteStatus                      = RemoteAccessStatus.ONLINE,
                                      IEnumerable<Version_Id>?                                   RemoteVersionIds                  = null,
                                      Version_Id?                                                SelectedVersionId                 = null,
                                      DateTimeOffset?                                            RemoteAccessNotBefore             = null,
                                      DateTimeOffset?                                            RemoteAccessNotAfter              = null,
                                      Boolean?                                                   RemoteAllowDowngrades             = null,

                                      PartyStatus?                                               Status                            = null,
                                      IEnumerable<Version_Id>?                                   VisibleVersionIds                 = null,

                                      DateTimeOffset?                                            Created                           = null,
                                      DateTimeOffset?                                            LastUpdated                       = null,
                                      EventTracking_Id?                                          EventTrackingId                   = null,
                                      User_Id?                                                   CurrentUserId                     = null)

        {

            if (remoteParties.TryGetValue(Id, out var existingRemoteParty))
                return AddResult<RemoteParty>.NoOperation(
                           EventTracking_Id.New,
                           existingRemoteParty,
                           "The remote party already exists!"
                       );

            var newRemoteParty = new RemoteParty(

                                     Id,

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

                                     RemoteStatus,
                                     RemoteVersionIds,
                                     SelectedVersionId,
                                     RemoteAccessNotBefore,
                                     RemoteAccessNotAfter,
                                     RemoteAllowDowngrades,

                                     Status,
                                     VisibleVersionIds,

                                     Created,
                                     LastUpdated

                                 );

            if (remoteParties.TryAdd(newRemoteParty.Id,
                                     newRemoteParty))
            {

                await LogRemoteParty(
                          CommonHTTPAPI.addRemotePartyIfNotExists,
                          newRemoteParty.ToJSON(true),
                          EventTrackingId ?? EventTracking_Id.New,
                          CurrentUserId
                      );

                return AddResult<RemoteParty>.Success(
                           EventTracking_Id.New,
                           newRemoteParty
                       );

            }

            return AddResult<RemoteParty>.Failed(
                       EventTracking_Id.New,
                       newRemoteParty,
                       "The remote party could not be added!"
                   );

        }

        #endregion

        #region AddRemotePartyIfNotExists (Id, CredentialsRoles, LocalAccessToken, RemoteVersionsURL, RemoteAccessToken, ...)

        public async Task<AddResult<RemoteParty>>

            AddRemotePartyIfNotExists(RemoteParty_Id                                             Id,

                                      AccessToken                                                LocalAccessToken,

                                      URL                                                        RemoteVersionsURL,
                                      AccessToken                                                RemoteAccessToken,
                                      Boolean?                                                   RemoteAccessTokenBase64Encoding   = null,
                                      TOTPConfig?                                                RemoteTOTPConfig                  = null,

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
                                      RemoteAccessStatus?                                        RemoteStatus                      = RemoteAccessStatus.ONLINE,
                                      IEnumerable<Version_Id>?                                   RemoteVersionIds                  = null,
                                      Version_Id?                                                SelectedVersionId                 = null,
                                      DateTimeOffset?                                            RemoteAccessNotBefore             = null,
                                      DateTimeOffset?                                            RemoteAccessNotAfter              = null,
                                      Boolean?                                                   RemoteAllowDowngrades             = null,

                                      Boolean?                                                   LocalAccessTokenBase64Encoding    = null,
                                      TOTPConfig?                                                LocalTOTPConfig                   = null,
                                      HTTPModifiers?                                             IN                                = null,
                                      DateTimeOffset?                                            LocalAccessNotBefore              = null,
                                      DateTimeOffset?                                            LocalAccessNotAfter               = null,
                                      Boolean?                                                   LocalAllowDowngrades              = false,
                                      AccessStatus?                                              LocalAccessStatus                 = AccessStatus.ALLOWED,

                                      PartyStatus?                                               Status                            = null,
                                      IEnumerable<Version_Id>?                                   VisibleVersionIds                 = null,

                                      DateTimeOffset?                                            Created                           = null,
                                      DateTimeOffset?                                            LastUpdated                       = null,
                                      EventTracking_Id?                                          EventTrackingId                   = null,
                                      User_Id?                                                   CurrentUserId                     = null)

        {

            if (remoteParties.TryGetValue(Id, out var existingRemoteParty))
                return AddResult<RemoteParty>.NoOperation(
                           EventTracking_Id.New,
                           existingRemoteParty,
                           "The remote party already exists!"
                       );

            var newRemoteParty = new RemoteParty(

                                     Id,

                                     LocalAccessToken,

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
                                     RemoteStatus,
                                     RemoteVersionIds,
                                     SelectedVersionId,
                                     RemoteAccessNotBefore,
                                     RemoteAccessNotAfter,
                                     RemoteAllowDowngrades,

                                     LocalAccessTokenBase64Encoding,
                                     LocalTOTPConfig,
                                     IN,
                                     LocalAccessNotBefore,
                                     LocalAccessNotAfter,
                                     LocalAllowDowngrades,
                                     LocalAccessStatus,

                                     Status,
                                     VisibleVersionIds,

                                     Created,
                                     LastUpdated

                                 );

            if (remoteParties.TryAdd(newRemoteParty.Id,
                                     newRemoteParty))
            {

                await LogRemoteParty(
                          CommonHTTPAPI.addRemotePartyIfNotExists,
                          newRemoteParty.ToJSON(true),
                          EventTrackingId ?? EventTracking_Id.New,
                          CurrentUserId
                      );

                return AddResult<RemoteParty>.Success(
                           EventTracking_Id.New,
                           newRemoteParty
                       );

            }

            return AddResult<RemoteParty>.Failed(
                       EventTracking_Id.New,
                       newRemoteParty,
                       "The remote party could not be added!"
                   );

        }

        #endregion

        #region AddRemotePartyIfNotExists (Id, CredentialsRoles, LocalAccessInfos, RemoteAccessInfos, ...)

        public async Task<AddResult<RemoteParty>>

            AddRemotePartyIfNotExists(RemoteParty_Id                 Id,

                                      IEnumerable<LocalAccessInfo>   LocalAccessInfos,
                                      IEnumerable<RemoteAccessInfo>  RemoteAccessInfos,

                                      PartyStatus?                   Status              = null,
                                      IEnumerable<Version_Id>?       VisibleVersionIds   = null,

                                      DateTimeOffset?                Created             = null,
                                      DateTimeOffset?                LastUpdated         = null,
                                      EventTracking_Id?              EventTrackingId     = null,
                                      User_Id?                       CurrentUserId       = null)

        {

            if (remoteParties.TryGetValue(Id, out var existingRemoteParty))
                return AddResult<RemoteParty>.NoOperation(
                           EventTracking_Id.New,
                           existingRemoteParty,
                           "The remote party already exists!"
                       );

            var newRemoteParty = new RemoteParty(

                                     Id,

                                     LocalAccessInfos,
                                     RemoteAccessInfos,

                                     Status,
                                     VisibleVersionIds,

                                     Created,
                                     LastUpdated

                                 );

            if (remoteParties.TryAdd(newRemoteParty.Id,
                                     newRemoteParty))
            {

                await LogRemoteParty(
                          CommonHTTPAPI.addRemotePartyIfNotExists,
                          newRemoteParty.ToJSON(true),
                          EventTrackingId ?? EventTracking_Id.New,
                          CurrentUserId
                      );

                return AddResult<RemoteParty>.Success(
                           EventTracking_Id.New,
                           newRemoteParty
                       );

            }

            return AddResult<RemoteParty>.Failed(
                       EventTracking_Id.New,
                       newRemoteParty,
                       "The remote party could not be added!"
                   );

        }

        #endregion


        #region AddOrUpdateRemoteParty    (Id, CredentialsRoles, LocalAccessToken, ...)

        /// <summary>
        /// Create or update a Remote Party with local access only.
        /// The remote party will start the OCPI registration process afterwards.
        /// Maybe some remote access parameters need already to be set for a successful registration.
        /// </summary>
        /// <param name="Id"></param>
        /// 
        /// <param name="LocalAccessToken"></param>
        /// <param name="LocalAccessTokenBase64Encoding"></param>
        /// <param name="LocalTOTPConfig"></param>
        /// <param name="LocalAccessNotBefore"></param>
        /// <param name="LocalAccessNotAfter"></param>
        /// <param name="LocalAllowDowngrades"></param>
        /// <param name="LocalAccessStatus"></param>
        /// 
        /// <param name="RemoteAccessTokenBase64Encoding"></param>
        /// <param name="RemoteTOTPConfig"></param>
        /// <param name="RemoteAccessNotBefore"></param>
        /// <param name="RemoteAccessNotAfter"></param>
        /// <param name="PreferIPv4"></param>
        /// <param name="RemoteCertificateValidator"></param>
        /// <param name="LocalCertificateSelector"></param>
        /// <param name="ClientCertificates"></param>
        /// <param name="ClientCertificateContext"></param>
        /// <param name="ClientCertificateChain"></param>
        /// <param name="TLSProtocols"></param>
        /// <param name="ContentType"></param>
        /// <param name="Accept"></param>
        /// <param name="HTTPUserAgent"></param>
        /// <param name="RequestTimeout"></param>
        /// <param name="TransmissionRetryDelay"></param>
        /// <param name="MaxNumberOfRetries"></param>
        /// <param name="InternalBufferSize"></param>
        /// <param name="UseHTTPPipelining"></param>
        /// <param name="RemoteStatus"></param>
        /// <param name="RemoteAllowDowngrades"></param>
        /// 
        /// <param name="Status"></param>
        /// 
        /// <param name="Created"></param>
        /// <param name="LastUpdated"></param>
        /// <param name="EventTrackingId"></param>
        /// <param name="CurrentUserId"></param>
        public async Task<AddOrUpdateResult<RemoteParty>>

            AddOrUpdateRemoteParty(RemoteParty_Id                                             Id,

                                   AccessToken                                                LocalAccessToken,
                                   Boolean?                                                   LocalAccessTokenBase64Encoding    = null,
                                   TOTPConfig?                                                LocalTOTPConfig                   = null,
                                   HTTPModifiers?                                             IN                                = null,
                                   DateTimeOffset?                                            LocalAccessNotBefore              = null,
                                   DateTimeOffset?                                            LocalAccessNotAfter               = null,
                                   Boolean?                                                   LocalAllowDowngrades              = null,
                                   AccessStatus?                                              LocalAccessStatus                 = null,

                                   Boolean?                                                   RemoteAccessTokenBase64Encoding   = null,
                                   TOTPConfig?                                                RemoteTOTPConfig                  = null,
                                   DateTimeOffset?                                            RemoteAccessNotBefore             = null,
                                   DateTimeOffset?                                            RemoteAccessNotAfter              = null,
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
                                   RemoteAccessStatus?                                        RemoteStatus                      = null,
                                   Boolean?                                                   RemoteAllowDowngrades             = null,

                                   PartyStatus?                                               Status                            = null,
                                   IEnumerable<Version_Id>?                                   VisibleVersionIds                 = null,

                                   DateTimeOffset?                                            Created                           = null,
                                   DateTimeOffset?                                            LastUpdated                       = null,
                                   EventTracking_Id?                                          EventTrackingId                   = null,
                                   User_Id?                                                   CurrentUserId                     = null)

        {

            var newRemoteParty = new RemoteParty(

                                     Id,

                                     LocalAccessToken,
                                     LocalAccessTokenBase64Encoding,
                                     LocalTOTPConfig,
                                     IN,
                                     LocalAccessNotBefore,
                                     LocalAccessNotAfter,
                                     LocalAllowDowngrades,
                                     LocalAccessStatus,

                                     RemoteAccessTokenBase64Encoding,
                                     RemoteTOTPConfig,
                                     RemoteAccessNotBefore,
                                     RemoteAccessNotAfter,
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
                                     RemoteStatus,
                                     RemoteAllowDowngrades,

                                     Status,
                                     VisibleVersionIds,

                                     Created,
                                     LastUpdated

                                 );

            var added = false;

            remoteParties.AddOrUpdate(
                newRemoteParty.Id,

                // Add
                id => {
                    added = true;
                    return newRemoteParty;
                },

                // Update
                (id, oldRemoteParty) => {
                    return newRemoteParty;
                }
            );

            await LogRemoteParty(
                      CommonHTTPAPI.addOrUpdateRemoteParty,
                      newRemoteParty.ToJSON(true),
                      EventTrackingId ?? EventTracking_Id.New,
                      CurrentUserId
                  );

            return added
                       ? AddOrUpdateResult<RemoteParty>.Created(
                             EventTracking_Id.New,
                             newRemoteParty
                         )
                       : AddOrUpdateResult<RemoteParty>.Updated(
                             EventTracking_Id.New,
                             newRemoteParty
                         );

        }

        #endregion

        #region AddOrUpdateRemoteParty    (Id, CredentialsRoles,                   RemoteVersionsURL, RemoteAccessToken, ...)

        public async Task<AddOrUpdateResult<RemoteParty>>

            AddOrUpdateRemoteParty(RemoteParty_Id                                             Id,

                                   URL                                                        RemoteVersionsURL,
                                   AccessToken                                                RemoteAccessToken,
                                   Boolean?                                                   RemoteAccessTokenBase64Encoding   = null,
                                   TOTPConfig?                                                RemoteTOTPConfig                  = null,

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

                                   RemoteAccessStatus?                                        RemoteStatus                      = RemoteAccessStatus.ONLINE,
                                   IEnumerable<Version_Id>?                                   RemoteVersionIds                  = null,
                                   Version_Id?                                                SelectedVersionId                 = null,
                                   DateTimeOffset?                                            RemoteAccessNotBefore             = null,
                                   DateTimeOffset?                                            RemoteAccessNotAfter              = null,
                                   Boolean?                                                   RemoteAllowDowngrades             = null,

                                   PartyStatus?                                               Status                            = null,
                                   IEnumerable<Version_Id>?                                   VisibleVersionIds                 = null,

                                   DateTimeOffset?                                            Created                           = null,
                                   DateTimeOffset?                                            LastUpdated                       = null,
                                   EventTracking_Id?                                          EventTrackingId                   = null,
                                   User_Id?                                                   CurrentUserId                     = null)

        {

            var newRemoteParty = new RemoteParty(

                                     Id,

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

                                     RemoteStatus,
                                     RemoteVersionIds,
                                     SelectedVersionId,
                                     RemoteAccessNotBefore,
                                     RemoteAccessNotAfter,
                                     RemoteAllowDowngrades,

                                     Status,
                                     VisibleVersionIds,

                                     Created,
                                     LastUpdated

                                 );

            var added = false;

            remoteParties.AddOrUpdate(
                newRemoteParty.Id,

                // Add
                id => {
                    added = true;
                    return newRemoteParty;
                },

                // Update
                (id, oldRemoteParty) => {
                    return newRemoteParty;
                }
            );

            await LogRemoteParty(
                      CommonHTTPAPI.addOrUpdateRemoteParty,
                      newRemoteParty.ToJSON(true),
                      EventTrackingId ?? EventTracking_Id.New,
                      CurrentUserId
                  );

            return added
                       ? AddOrUpdateResult<RemoteParty>.Created(
                             EventTracking_Id.New,
                             newRemoteParty
                         )
                       : AddOrUpdateResult<RemoteParty>.Updated(
                             EventTracking_Id.New,
                             newRemoteParty
                         );

        }

        #endregion

        #region AddOrUpdateRemoteParty    (Id, CredentialsRoles, LocalAccessToken, RemoteVersionsURL, RemoteAccessToken, ...)

        public async Task<AddOrUpdateResult<RemoteParty>>

            AddOrUpdateRemoteParty(RemoteParty_Id                                             Id,

                                   AccessToken                                                LocalAccessToken,

                                   URL                                                        RemoteVersionsURL,
                                   AccessToken                                                RemoteAccessToken,
                                   Boolean?                                                   RemoteAccessTokenBase64Encoding   = null,
                                   TOTPConfig?                                                RemoteTOTPConfig                  = null,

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
                                   RemoteAccessStatus?                                        RemoteStatus                      = RemoteAccessStatus.ONLINE,
                                   IEnumerable<Version_Id>?                                   RemoteVersionIds                  = null,
                                   Version_Id?                                                SelectedVersionId                 = null,
                                   DateTimeOffset?                                            RemoteAccessNotBefore             = null,
                                   DateTimeOffset?                                            RemoteAccessNotAfter              = null,
                                   Boolean?                                                   RemoteAllowDowngrades             = null,

                                   Boolean?                                                   LocalAccessTokenBase64Encoding    = null,
                                   TOTPConfig?                                                LocalTOTPConfig                   = null,
                                   HTTPModifiers?                                             IN                                = null,
                                   DateTimeOffset?                                            LocalAccessNotBefore              = null,
                                   DateTimeOffset?                                            LocalAccessNotAfter               = null,
                                   Boolean?                                                   LocalAllowDowngrades              = false,
                                   AccessStatus?                                              LocalAccessStatus                 = AccessStatus.ALLOWED,

                                   PartyStatus?                                               Status                            = null,
                                   IEnumerable<Version_Id>?                                   VisibleVersionIds                 = null,

                                   DateTimeOffset?                                            Created                           = null,
                                   DateTimeOffset?                                            LastUpdated                       = null,
                                   EventTracking_Id?                                          EventTrackingId                   = null,
                                   User_Id?                                                   CurrentUserId                     = null)

        {

            var newRemoteParty = new RemoteParty(

                                     Id,

                                     LocalAccessToken,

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
                                     RemoteStatus,
                                     RemoteVersionIds,
                                     SelectedVersionId,
                                     RemoteAccessNotBefore,
                                     RemoteAccessNotAfter,
                                     RemoteAllowDowngrades,

                                     LocalAccessTokenBase64Encoding,
                                     LocalTOTPConfig,
                                     IN,
                                     LocalAccessNotBefore,
                                     LocalAccessNotAfter,
                                     LocalAllowDowngrades,
                                     LocalAccessStatus,

                                     Status,
                                     VisibleVersionIds,

                                     Created,
                                     LastUpdated

                                 );

            var added = false;

            remoteParties.AddOrUpdate(
                newRemoteParty.Id,

                // Add
                id => {
                    added = true;
                    return newRemoteParty;
                },

                // Update
                (id, oldRemoteParty) => {
                    return newRemoteParty;
                }
            );

            await LogRemoteParty(
                      CommonHTTPAPI.addOrUpdateRemoteParty,
                      newRemoteParty.ToJSON(true),
                      EventTrackingId ?? EventTracking_Id.New,
                      CurrentUserId
                  );

            return added
                       ? AddOrUpdateResult<RemoteParty>.Created(
                             EventTracking_Id.New,
                             newRemoteParty
                         )
                       : AddOrUpdateResult<RemoteParty>.Updated(
                             EventTracking_Id.New,
                             newRemoteParty
                         );

        }

        #endregion

        #region AddOrUpdateRemoteParty    (Id, CredentialsRoles, LocalAccessInfos, RemoteAccessInfos, ...)

        public async Task<AddOrUpdateResult<RemoteParty>>

            AddOrUpdateRemoteParty(RemoteParty_Id                 Id,

                                   IEnumerable<LocalAccessInfo>   LocalAccessInfos,
                                   IEnumerable<RemoteAccessInfo>  RemoteAccessInfos,

                                   PartyStatus?                   Status              = null,
                                   IEnumerable<Version_Id>?       VisibleVersionIds   = null,

                                   DateTimeOffset?                Created             = null,
                                   DateTimeOffset?                LastUpdated         = null,
                                   EventTracking_Id?              EventTrackingId     = null,
                                   User_Id?                       CurrentUserId       = null)

        {

            var newRemoteParty = new RemoteParty(

                                     Id,

                                     LocalAccessInfos,
                                     RemoteAccessInfos,

                                     Status,
                                     VisibleVersionIds,

                                     Created,
                                     LastUpdated

                                 );

            var added = false;

            remoteParties.AddOrUpdate(
                newRemoteParty.Id,

                // Add
                id => {
                    added = true;
                    return newRemoteParty;
                },

                // Update
                (id, oldRemoteParty) => {
                    return newRemoteParty;
                }
            );

            await LogRemoteParty(
                      CommonHTTPAPI.addOrUpdateRemoteParty,
                      newRemoteParty.ToJSON(true),
                      EventTrackingId ?? EventTracking_Id.New,
                      CurrentUserId
                  );

            return added
                       ? AddOrUpdateResult<RemoteParty>.Created(
                             EventTracking_Id.New,
                             newRemoteParty
                         )
                       : AddOrUpdateResult<RemoteParty>.Updated(
                             EventTracking_Id.New,
                             newRemoteParty
                         );

        }

        #endregion


        #region UpdateRemoteParty         (Id, CredentialsRoles, LocalAccessToken, ...)

        /// <summary>
        /// Update a Remote Party with local access only.
        /// The remote party will start the OCPI registration process afterwards.
        /// Maybe some remote access parameters need already to be set for a successful registration.
        /// </summary>
        /// <param name="ExistingRemoteParty"></param>
        /// <param name="CredentialsRoles"></param>
        /// 
        /// <param name="LocalAccessToken"></param>
        /// <param name="LocalAccessTokenBase64Encoding"></param>
        /// <param name="LocalTOTPConfig"></param>
        /// <param name="LocalAccessNotBefore"></param>
        /// <param name="LocalAccessNotAfter"></param>
        /// <param name="LocalAllowDowngrades"></param>
        /// <param name="LocalAccessStatus"></param>
        /// 
        /// <param name="RemoteAccessTokenBase64Encoding"></param>
        /// <param name="RemoteTOTPConfig"></param>
        /// <param name="RemoteAccessNotBefore"></param>
        /// <param name="RemoteAccessNotAfter"></param>
        /// <param name="PreferIPv4"></param>
        /// <param name="RemoteCertificateValidator"></param>
        /// <param name="LocalCertificateSelector"></param>
        /// <param name="ClientCertificates"></param>
        /// <param name="ClientCertificateContext"></param>
        /// <param name="ClientCertificateChain"></param>
        /// <param name="TLSProtocols"></param>
        /// <param name="ContentType"></param>
        /// <param name="Accept"></param>
        /// <param name="HTTPUserAgent"></param>
        /// <param name="RequestTimeout"></param>
        /// <param name="TransmissionRetryDelay"></param>
        /// <param name="MaxNumberOfRetries"></param>
        /// <param name="InternalBufferSize"></param>
        /// <param name="UseHTTPPipelining"></param>
        /// <param name="RemoteStatus"></param>
        /// <param name="RemoteAllowDowngrades"></param>
        /// 
        /// <param name="Status"></param>
        /// 
        /// <param name="Created"></param>
        /// <param name="LastUpdated"></param>
        /// <param name="EventTrackingId"></param>
        /// <param name="CurrentUserId"></param>
        public async Task<UpdateResult<RemoteParty>>

            UpdateRemoteParty(RemoteParty                                                ExistingRemoteParty,

                              AccessToken                                                LocalAccessToken,
                              Boolean?                                                   LocalAccessTokenBase64Encoding    = null,
                              TOTPConfig?                                                LocalTOTPConfig                   = null,
                              HTTPModifiers?                                             IN                                = null,
                              DateTimeOffset?                                            LocalAccessNotBefore              = null,
                              DateTimeOffset?                                            LocalAccessNotAfter               = null,
                              Boolean?                                                   LocalAllowDowngrades              = null,
                              AccessStatus?                                              LocalAccessStatus                 = null,

                              Boolean?                                                   RemoteAccessTokenBase64Encoding   = null,
                              TOTPConfig?                                                RemoteTOTPConfig                  = null,
                              DateTimeOffset?                                            RemoteAccessNotBefore             = null,
                              DateTimeOffset?                                            RemoteAccessNotAfter              = null,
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
                              HTTPModifiers?                                             OUT                               = null,
                              TimeSpan?                                                  RequestTimeout                    = null,
                              TransmissionRetryDelayDelegate?                            TransmissionRetryDelay            = null,
                              UInt16?                                                    MaxNumberOfRetries                = null,
                              UInt32?                                                    InternalBufferSize                = null,
                              Boolean?                                                   UseHTTPPipelining                 = null,
                              RemoteAccessStatus?                                        RemoteStatus                      = null,
                              Boolean?                                                   RemoteAllowDowngrades             = null,

                              PartyStatus?                                               Status                            = null,
                              IEnumerable<Version_Id>?                                   VisibleVersionIds                 = null,

                              DateTimeOffset?                                            Created                           = null,
                              DateTimeOffset?                                            LastUpdated                       = null,
                              EventTracking_Id?                                          EventTrackingId                   = null,
                              User_Id?                                                   CurrentUserId                     = null)

        {

            var newRemoteParty = new RemoteParty(

                                     ExistingRemoteParty.Id,

                                     LocalAccessToken,
                                     LocalAccessTokenBase64Encoding,
                                     LocalTOTPConfig,
                                     IN,
                                     LocalAccessNotBefore,
                                     LocalAccessNotAfter,
                                     LocalAllowDowngrades,
                                     LocalAccessStatus,

                                     RemoteAccessTokenBase64Encoding,
                                     RemoteTOTPConfig,
                                     RemoteAccessNotBefore,
                                     RemoteAccessNotAfter,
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
                                     RemoteStatus,
                                     RemoteAllowDowngrades,

                                     Status,
                                     VisibleVersionIds,

                                     Created,
                                     LastUpdated

                                 );

            if (remoteParties.TryUpdate(newRemoteParty.Id,
                                        newRemoteParty,
                                        ExistingRemoteParty))
            {

                await LogRemoteParty(
                          CommonHTTPAPI.updateRemoteParty,
                          newRemoteParty.ToJSON(true),
                          EventTrackingId ?? EventTracking_Id.New,
                          CurrentUserId
                      );

                return UpdateResult<RemoteParty>.Success(
                           EventTracking_Id.New,
                           newRemoteParty
                       );

            }

            return UpdateResult<RemoteParty>.Failed(
                       EventTracking_Id.New,
                       newRemoteParty,
                       "The remote party could not be updated!"
                   );

        }

        #endregion

        #region UpdateRemoteParty         (Id, CredentialsRoles,                   RemoteVersionsURL, RemoteAccessToken, ...)

        public async Task<UpdateResult<RemoteParty>>

            UpdateRemoteParty(RemoteParty                                                ExistingRemoteParty,

                              URL                                                        RemoteVersionsURL,
                              AccessToken                                                RemoteAccessToken,
                              Boolean?                                                   RemoteAccessTokenBase64Encoding   = null,
                              TOTPConfig?                                                RemoteTOTPConfig                  = null,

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

                              RemoteAccessStatus?                                        RemoteStatus                      = RemoteAccessStatus.ONLINE,
                              IEnumerable<Version_Id>?                                   RemoteVersionIds                  = null,
                              Version_Id?                                                SelectedVersionId                 = null,
                              DateTimeOffset?                                            RemoteAccessNotBefore             = null,
                              DateTimeOffset?                                            RemoteAccessNotAfter              = null,
                              Boolean?                                                   RemoteAllowDowngrades             = null,

                              PartyStatus?                                               Status                            = null,
                              IEnumerable<Version_Id>?                                   VisibleVersionIds                 = null,

                              DateTimeOffset?                                            Created                           = null,
                              DateTimeOffset?                                            LastUpdated                       = null,
                              EventTracking_Id?                                          EventTrackingId                   = null,
                              User_Id?                                                   CurrentUserId                     = null)

        {

            var newRemoteParty = new RemoteParty(

                                     ExistingRemoteParty.Id,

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

                                     RemoteStatus,
                                     RemoteVersionIds,
                                     SelectedVersionId,
                                     RemoteAccessNotBefore,
                                     RemoteAccessNotAfter,
                                     RemoteAllowDowngrades,

                                     Status,
                                     VisibleVersionIds,

                                     Created,
                                     LastUpdated

                                 );

            if (remoteParties.TryUpdate(newRemoteParty.Id,
                                        newRemoteParty,
                                        ExistingRemoteParty))
            {

                await LogRemoteParty(
                          CommonHTTPAPI.updateRemoteParty,
                          newRemoteParty.ToJSON(true),
                          EventTrackingId ?? EventTracking_Id.New,
                          CurrentUserId
                      );

                return UpdateResult<RemoteParty>.Success(
                           EventTracking_Id.New,
                           newRemoteParty
                       );

            }

            return UpdateResult<RemoteParty>.Failed(
                       EventTracking_Id.New,
                       newRemoteParty,
                       "The remote party could not be updated!"
                   );

        }

        #endregion

        #region UpdateRemoteParty         (Id, CredentialsRoles, LocalAccessToken, RemoteVersionsURL, RemoteAccessToken, ...)

        public async Task<UpdateResult<RemoteParty>>

            UpdateRemoteParty(RemoteParty                                                ExistingRemoteParty,

                              AccessToken                                                LocalAccessToken,

                              URL                                                        RemoteVersionsURL,
                              AccessToken                                                RemoteAccessToken,
                              Boolean?                                                   RemoteAccessTokenBase64Encoding   = null,
                              TOTPConfig?                                                RemoteTOTPConfig                  = null,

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
                              RemoteAccessStatus?                                        RemoteStatus                      = RemoteAccessStatus.ONLINE,
                              IEnumerable<Version_Id>?                                   RemoteVersionIds                  = null,
                              Version_Id?                                                SelectedVersionId                 = null,
                              DateTimeOffset?                                            RemoteAccessNotBefore             = null,
                              DateTimeOffset?                                            RemoteAccessNotAfter              = null,
                              Boolean?                                                   RemoteAllowDowngrades             = null,

                              Boolean?                                                   LocalAccessTokenBase64Encoding    = null,
                              TOTPConfig?                                                LocalTOTPConfig                   = null,
                              HTTPModifiers?                                             IN                                = null,
                              DateTimeOffset?                                            LocalAccessNotBefore              = null,
                              DateTimeOffset?                                            LocalAccessNotAfter               = null,
                              Boolean?                                                   LocalAllowDowngrades              = false,
                              AccessStatus?                                              LocalAccessStatus                 = AccessStatus.ALLOWED,

                              PartyStatus?                                               Status                            = null,
                              IEnumerable<Version_Id>?                                   VisibleVersionIds                 = null,

                              DateTimeOffset?                                            Created                           = null,
                              DateTimeOffset?                                            LastUpdated                       = null,
                              EventTracking_Id?                                          EventTrackingId                   = null,
                              User_Id?                                                   CurrentUserId                     = null)

        {

            var newRemoteParty = new RemoteParty(

                                     ExistingRemoteParty.Id,

                                     LocalAccessToken,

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
                                     RemoteStatus,
                                     RemoteVersionIds,
                                     SelectedVersionId,
                                     RemoteAccessNotBefore,
                                     RemoteAccessNotAfter,
                                     RemoteAllowDowngrades,

                                     LocalAccessTokenBase64Encoding,
                                     LocalTOTPConfig,
                                     IN,
                                     LocalAccessNotBefore,
                                     LocalAccessNotAfter,
                                     LocalAllowDowngrades,
                                     LocalAccessStatus,

                                     Status,
                                     VisibleVersionIds,

                                     Created,
                                     LastUpdated

                                 );

            if (remoteParties.TryUpdate(newRemoteParty.Id,
                                        newRemoteParty,
                                        ExistingRemoteParty))
            {

                await LogRemoteParty(
                          CommonHTTPAPI.updateRemoteParty,
                          newRemoteParty.ToJSON(true),
                          EventTrackingId ?? EventTracking_Id.New,
                          CurrentUserId
                      );

                return UpdateResult<RemoteParty>.Success(
                           EventTracking_Id.New,
                           newRemoteParty
                       );

            }

            return UpdateResult<RemoteParty>.Failed(
                       EventTracking_Id.New,
                       newRemoteParty,
                       "The remote party could not be updated!"
                   );

        }

        #endregion

        #region UpdateRemoteParty         (Id, CredentialsRoles, LocalAccessInfos, RemoteAccessInfos, ...)

        public async Task<UpdateResult<RemoteParty>>

            UpdateRemoteParty(RemoteParty                    ExistingRemoteParty,

                              IEnumerable<LocalAccessInfo>   LocalAccessInfos,
                              IEnumerable<RemoteAccessInfo>  RemoteAccessInfos,

                              PartyStatus?                   Status              = null,
                              IEnumerable<Version_Id>?       VisibleVersionIds   = null,

                              DateTimeOffset?                Created             = null,
                              DateTimeOffset?                LastUpdated         = null,
                              EventTracking_Id?              EventTrackingId     = null,
                              User_Id?                       CurrentUserId       = null)

        {

            var newRemoteParty = new RemoteParty(

                                     ExistingRemoteParty.Id,

                                     LocalAccessInfos,
                                     RemoteAccessInfos,

                                     Status,
                                     VisibleVersionIds,

                                     Created,
                                     LastUpdated

                                 );

            if (remoteParties.TryUpdate(newRemoteParty.Id,
                                        newRemoteParty,
                                        ExistingRemoteParty))
            {

                await LogRemoteParty(
                          CommonHTTPAPI.updateRemoteParty,
                          newRemoteParty.ToJSON(true),
                          EventTrackingId ?? EventTracking_Id.New,
                          CurrentUserId
                      );

                return UpdateResult<RemoteParty>.Success(
                           EventTracking_Id.New,
                           newRemoteParty
                       );

            }

            return UpdateResult<RemoteParty>.Failed(
                       EventTracking_Id.New,
                       newRemoteParty,
                       "The remote party could not be updated!"
                   );

        }

        #endregion


        #region ContainsRemoteParty       (RemotePartyId)

        /// <summary>
        /// Whether this API contains a remote party having the given unique identification.
        /// </summary>
        /// <param name="RemotePartyId">The unique identification of the remote party.</param>
        public Boolean ContainsRemoteParty(RemoteParty_Id RemotePartyId)

            => remoteParties.ContainsKey(RemotePartyId);

        #endregion

        #region GetRemoteParty            (RemotePartyId)

        /// <summary>
        /// Get the remote party having the given unique identification.
        /// </summary>
        /// <param name="RemotePartyId">The unique identification of the remote party.</param>
        public RemoteParty? GetRemoteParty(RemoteParty_Id RemotePartyId)
        {

            if (remoteParties.TryGetValue(RemotePartyId, out var remoteParty))
                return remoteParty;

            return null;

        }

        #endregion

        #region TryGetRemoteParty         (RemotePartyId, out RemoteParty)

        /// <summary>
        /// Try to get the remote party having the given unique identification.
        /// </summary>
        /// <param name="RemotePartyId">The unique identification of the remote party.</param>
        /// <param name="RemoteParty">The remote party.</param>
        public Boolean TryGetRemoteParty(RemoteParty_Id                        RemotePartyId,
                                         [NotNullWhen(true)] out RemoteParty?  RemoteParty)

            => remoteParties.TryGetValue(
                   RemotePartyId,
                   out RemoteParty
               );

        #endregion

        #region GetRemoteParties          (IncludeFilter = null)

        ///// <summary>
        ///// Get all remote parties machting the given optional filter.
        ///// </summary>
        ///// <param name="IncludeFilter">A delegate for filtering remote parties.</param>
        //public IEnumerable<RemoteParty> GetRemoteParties(IncludeRemoteParty? IncludeFilter = null)

        //    => IncludeFilter is null
        //           ? remoteParties.Values
        //           : remoteParties.Values.
        //                           Where(remoteParty => IncludeFilter(remoteParty));

        #endregion

        #region GetRemoteParties          (CountryCode, PartyId)

        ///// <summary>
        ///// Get all remote parties having the given country code and party identification.
        ///// </summary>
        ///// <param name="CountryCode">A country code.</param>
        ///// <param name="PartyId">A party identification.</param>
        //public IEnumerable<RemoteParty> GetRemoteParties(CountryCode  CountryCode,
        //                                                 Party_Id     PartyId)

        //    => remoteParties.Values.
        //                     Where(remoteParty => remoteParty.Roles.Any(credentialsRole => credentialsRole.PartyId.CountryCode == CountryCode &&
        //                                                                                   credentialsRole.PartyId.Party       == PartyId));

        #endregion

        #region GetRemoteParties          (CountryCode, PartyId, Role)

        ///// <summary>
        ///// Get all remote parties having the given country code, party identification and role.
        ///// </summary>
        ///// <param name="CountryCode">A country code.</param>
        ///// <param name="PartyId">A party identification.</param>
        ///// <param name="Role">A role.</param>
        //public IEnumerable<RemoteParty> GetRemoteParties(CountryCode  CountryCode,
        //                                                 Party_Id     PartyId,
        //                                                 Role         Role)

        //    => remoteParties.Values.
        //                     Where(remoteParty => remoteParty.Roles.Any(credentialsRole => credentialsRole.PartyId.CountryCode == CountryCode &&
        //                                                                                   credentialsRole.PartyId.Party       == PartyId &&
        //                                                                                   credentialsRole.Role                == Role));

        #endregion

        #region GetRemoteParties          (AccessToken)

        public IEnumerable<RemoteParty> GetRemoteParties(AccessToken AccessToken)

            => remoteParties.Values.
                             Where(remoteParty => remoteParty.LocalAccessInfos.Any(accessInfo => accessInfo.AccessToken == AccessToken));

        #endregion

        #region GetRemoteParties          (AccessToken, AccessStatus)

        public IEnumerable<RemoteParty> GetRemoteParties(AccessToken   AccessToken,
                                                         AccessStatus  AccessStatus)

            => remoteParties.Values.
                             Where(remoteParty => remoteParty.LocalAccessInfos.Any(localAccessInfo => localAccessInfo.AccessToken == AccessToken &&
                                                                                                      localAccessInfo.Status      == AccessStatus));

        #endregion

        #region BeforeDisposing           (Action)

        private readonly List<Func<Task>> beforeDisposing = [];

        /// <summary>
        /// Something DisposeAsync is to do first, while the files can still be
        /// written: a version API attached to this one writes down there what
        /// it kept in memory where its file refused it.
        /// </summary>
        public void BeforeDisposing(Func<Task> Action)
        {
            lock (beforeDisposing)
            {
                beforeDisposing.Add(Action);
            }
        }

        #endregion

        #region AddRemotePartyProvider    (Provider)

        private readonly List<Func<IEnumerable<RemoteParty>>> remotePartyProviders = [];

        /// <summary>
        /// Let a version API attached to this one say where its roaming
        /// parties are, so that this one can recognise their access tokens.
        /// </summary>
        /// <remarks>
        /// The versions list and the version details are served here, by the
        /// API every version hangs off, and a partner presents its access
        /// token to both of them - which is where an OCPI peering starts. The
        /// parties themselves live in the CommonAPI of the version they were
        /// added under, one store per version, because what a party is differs
        /// between the versions. So this one asks them rather than keeping a
        /// copy: a copy would be right until the first credentials exchange
        /// replaced a token, and quietly wrong from then on.
        /// </remarks>
        public void AddRemotePartyProvider(Func<IEnumerable<RemoteParty>> Provider)
        {
            lock (remotePartyProviders)
            {
                remotePartyProviders.Add(Provider);
            }
        }

        /// <summary>
        /// The roaming parties of this API and of every version attached to
        /// it, each identification once.
        /// </summary>
        private IEnumerable<RemoteParty> KnownRemoteParties
        {
            get
            {

                Func<IEnumerable<RemoteParty>>[] providers;

                lock (remotePartyProviders)
                {
                    providers = [.. remotePartyProviders];
                }

                if (providers.Length == 0)
                    return remoteParties.Values;

                var seen   = new HashSet<RemoteParty_Id>();
                var found  = new List<RemoteParty>();

                foreach (var remoteParty in remoteParties.Values.Concat(providers.SelectMany(provider => provider())))
                {
                    if (seen.Add(remoteParty.Id))
                        found.Add(remoteParty);
                }

                return found;

            }
        }

        #endregion

        #region TryGetRemoteParties       (AccessToken, TOTP, TLSExporterMaterial, out RemoteParties, out ErrorMessage)

        public Boolean TryGetRemoteParties(AccessToken                                           AccessToken,
                                           TOTPHTTPHeader?                                       TOTP,
                                           Byte[]?                                               TLSExporterMaterial,
                                           out IEnumerable<Tuple<RemoteParty, LocalAccessInfo>>  RemoteParties,
                                           [NotNullWhen(false)] out String?                      ErrorMessage)
        {

            var remoteParties = new List<Tuple<RemoteParty, LocalAccessInfo>>();

            foreach (var remoteParty in KnownRemoteParties)
            {
                foreach (var localAccessInfo in remoteParty.LocalAccessInfos)
                {

                    if (localAccessInfo.AccessToken == AccessToken)
                    {

                        if (localAccessInfo.TOTPConfig is not null)
                        {

                            var (previous,
                                 current,
                                 next,
                                 _,
                                 _) = TOTPGenerator.GenerateTOTPs(
                                          localAccessInfo.TOTPConfig.SharedSecret,
                                          localAccessInfo.TOTPConfig.ValidityTime,
                                          localAccessInfo.TOTPConfig.Length,
                                          localAccessInfo.TOTPConfig.Alphabet,
                                          null,
                                          TLSExporterMaterial
                                      );

                            if (TOTP?.Value == current || TOTP?.Value == previous || TOTP?.Value == next)
                                remoteParties.Add(
                                    new Tuple<RemoteParty, LocalAccessInfo>(
                                        remoteParty,
                                        localAccessInfo
                                    )
                                );

                            else
                            {
                                RemoteParties  = [];
                                ErrorMessage   = "Invalid Time-based One-Time Password (TOTP)!";
                                return false;
                            }

                        }

                        else
                            remoteParties.Add(
                                new Tuple<RemoteParty, LocalAccessInfo>(
                                    remoteParty,
                                    localAccessInfo
                                )
                            );

                    }

                }
            }

            RemoteParties  = remoteParties;
            ErrorMessage   = remoteParties.Count == 0
                                 ? "Unknown access token!"
                                 : null;

            return remoteParties.Count > 0;

        }

        #endregion


        #region RemoveRemoteParty         (RemoteParty)

        public async Task<Boolean> RemoveRemoteParty(RemoteParty        RemoteParty,
                                                     EventTracking_Id?  EventTrackingId   = null,
                                                     User_Id?           CurrentUserId     = null)
        {

            if (remoteParties.TryRemove(RemoteParty.Id, out var remoteParty))
            {

                await LogRemoteParty(
                          CommonHTTPAPI.removeRemoteParty,
                          remoteParty.ToJSON(true),
                          EventTrackingId ?? EventTracking_Id.New,
                          CurrentUserId
                      );

                return true;

            }

            return false;

        }

        #endregion

        #region RemoveRemoteParty         (RemotePartyId)

        public async Task<Boolean> RemoveRemoteParty(RemoteParty_Id     RemotePartyId,
                                                     EventTracking_Id?  EventTrackingId   = null,
                                                     User_Id?           CurrentUserId     = null)
        {

            if (remoteParties.Remove(RemotePartyId, out var remoteParty))
            {

                await LogRemoteParty(
                          CommonHTTPAPI.removeRemoteParty,
                          remoteParty.ToJSON(true),
                          EventTrackingId ?? EventTracking_Id.New,
                          CurrentUserId
                      );

                return true;

            }

            return false;

        }

        #endregion

        #region RemoveRemoteParty         (CountryCode, PartyId, Role)

        //public async Task<Boolean> RemoveRemoteParty(CountryCode        CountryCode,
        //                                             Party_Id           PartyId,
        //                                             Role               Role,
        //                                             EventTracking_Id?  EventTrackingId   = null,
        //                                             User_Id?           CurrentUserId     = null)
        //{

        //    foreach (var remoteParty in GetRemoteParties(CountryCode,
        //                                                 PartyId,
        //                                                 Role))
        //    {

        //        remoteParties.TryRemove(remoteParty.Id, out _);

        //        await LogRemoteParty(
        //                  CommonHTTPAPI.removeRemoteParty,
        //                  remoteParty.ToJSON(true),
        //                  EventTrackingId ?? EventTracking_Id.New,
        //                  CurrentUserId
        //              );

        //    }

        //    return true;

        //}

        #endregion

        #region RemoveRemoteParty         (CountryCode, PartyId, Role, AccessToken)

        //public async Task<Boolean> RemoveRemoteParty(CountryCode        CountryCode,
        //                                             Party_Id           PartyId,
        //                                             Role               Role,
        //                                             AccessToken        AccessToken,
        //                                             EventTracking_Id?  EventTrackingId   = null,
        //                                             User_Id?           CurrentUserId     = null)
        //{

        //    foreach (var remoteParty in remoteParties.Values.
        //                                              Where(remoteParty => remoteParty.Roles.            Any(credentialsRole  => credentialsRole.PartyId.CountryCode == CountryCode &&
        //                                                                                                                         credentialsRole.PartyId.Party       == PartyId &&
        //                                                                                                                         credentialsRole.Role                == Role) &&

        //                                                                   remoteParty.RemoteAccessInfos.Any(remoteAccessInfo => remoteAccessInfo.AccessToken == AccessToken)))
        //    {

        //        remoteParties.TryRemove(remoteParty.Id, out _);

        //        await LogRemoteParty(
        //                  CommonHTTPAPI.removeRemoteParty,
        //                  remoteParty.ToJSON(true),
        //                  EventTrackingId ?? EventTracking_Id.New,
        //                  CurrentUserId
        //              );

        //    }

        //    return true;

        //}

        #endregion

        #region RemoveAllRemoteParties    ()

        public async Task RemoveAllRemoteParties(EventTracking_Id?  EventTrackingId   = null,
                                                 User_Id?           CurrentUserId     = null)
        {

            remoteParties.Clear();

            await LogRemoteParty("removeAllRemoteParties",
                                 EventTrackingId ?? EventTracking_Id.New,
                                 CurrentUserId);

        }

        #endregion

        #endregion


        #region (private) RegisterURLTemplates()

        private void RegisterURLTemplates()
        {

            #region OPTIONS  ~/

            HTTPBaseAPI.AddHandler(

                HTTPMethod.OPTIONS,
                URLPathPrefix,
                HTTPDelegate: request =>

                    Task.FromResult(
                        new HTTPResponse.Builder(request) {
                            HTTPStatusCode             = HTTPStatusCode.OK,
                            Server                     = HTTPServiceName,
                            Date                       = Timestamp.Now,
                            AccessControlAllowOrigin   = "*",
                            AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET ],
                            Allow                      = [ HTTPMethod.OPTIONS, HTTPMethod.GET ],
                            AccessControlAllowHeaders  = [ "Authorization" ],
                            Connection                 = ConnectionType.KeepAlive
                        }.AsImmutable)

            );

            #endregion

            #region GET      ~/

            HTTPBaseAPI.AddHandler(

                HTTPMethod.GET,
                URLPathPrefix,
                HTTPContentType.Text.PLAIN,
                HTTPRequestLogger:   GetRootRequest,
                HTTPResponseLogger:  GetRootResponse,
                HTTPDelegate:        request =>

                    Task.FromResult(
                        new HTTPResponse.Builder(request) {
                            HTTPStatusCode             = HTTPStatusCode.OK,
                            Server                     = HTTPServiceName,
                            Date                       = Timestamp.Now,
                            AccessControlAllowOrigin   = "*",
                            AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET ],
                            AccessControlAllowHeaders  = [ "Authorization" ],
                            ContentType                = HTTPContentType.Text.PLAIN,
                            Content                    = "This is an Open Charge Point Interface v2.x HTTP service!\r\nPlease check ~/versions!".ToUTF8Bytes(),
                            Connection                 = ConnectionType.KeepAlive,
                            Vary                       = "Accept"
                        }.AsImmutable)

            );


            HTTPBaseAPI.AddHandler(

                HTTPMethod.GET,
                URLPathPrefix,
                HTTPContentType.Application.JSON_UTF8,
                HTTPRequestLogger:   GetRootRequest,
                HTTPResponseLogger:  GetRootResponse,
                HTTPDelegate:        request =>

                    Task.FromResult(
                        new HTTPResponse.Builder(request) {
                            HTTPStatusCode             = HTTPStatusCode.OK,
                            Server                     = HTTPServiceName,
                            Date                       = Timestamp.Now,
                            AccessControlAllowOrigin   = "*",
                            AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET ],
                            AccessControlAllowHeaders  = [ "Authorization" ],
                            ContentType                = HTTPContentType.Application.JSON_UTF8,
                            Content                    = JSONObject.Create(
                                                             new JProperty(
                                                                 "message",
                                                                 "This is an Open Charge Point Interface v2.x HTTP service! Please check ~/versions!"
                                                             )
                                                         ).ToUTF8Bytes(),
                            Connection                 = ConnectionType.KeepAlive,
                            Vary                       = "Accept"
                        }.AsImmutable),

                AllowReplacement: URLReplacement.Allow

            );

            #endregion


            #region OPTIONS  ~/versions

            // ----------------------------------------------------
            // curl -v -X OPTIONS http://127.0.0.1:2502/versions
            // ----------------------------------------------------
            HTTPBaseAPI.AddHandler(

                HTTPMethod.OPTIONS,
                URLPathPrefix + "versions",
                request =>

                    Task.FromResult(
                        new HTTPResponse.Builder(request) {
                            HTTPStatusCode             = HTTPStatusCode.OK,
                            Server                     = HTTPServiceName,
                            Date                       = Timestamp.Now,
                            AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET ],
                            Allow                      = [ HTTPMethod.OPTIONS, HTTPMethod.GET ],
                            AccessControlAllowHeaders  = [ "Authorization" ],
                            Vary                       = "Accept"
                        }.AsImmutable)

            );

            #endregion

            #region GET      ~/versions

            // ----------------------------------------------------------------------
            // curl -v -H "Accept: application/json" http://127.0.0.1:2502/versions
            // ----------------------------------------------------------------------
            this.AddOCPIMethod(

                HTTPMethod.GET,
                URLPathPrefix + "versions",
                OCPIRequestLogger:   GetVersionsRequest,
                OCPIResponseLogger:  GetVersionsResponse,
                OCPIRequestHandler:  request => {

                    //var requestId            = request.HTTPRequest.TryParseHeaderStruct            ("X-Request-ID",           Request_Id.    TryParse, Request_Id.    NewRandom(IsLocal: true));
                    //var correlationId        = request.HTTPRequest.TryParseHeaderStruct            ("X-Correlation-ID",       Correlation_Id.TryParse, Correlation_Id.NewRandom(IsLocal: true));
                    //var toCountryCode        = request.HTTPRequest.TryParseHeaderField<CountryCode>(HTTPHeaders.OCPI_To_Country_Code,   CountryCode.   TryParse);
                    //var toPartyId            = request.HTTPRequest.TryParseHeaderStruct<Party_Id>  (HTTPHeaders.OCPI_To_PartyId,       Party_Id.      TryParse);
                    //var fromCountryCode      = request.HTTPRequest.TryParseHeaderField<CountryCode>(HTTPHeaders.OCPI_From_Country_Code, CountryCode.   TryParse);
                    //var fromPartyId          = request.HTTPRequest.TryParseHeaderStruct<Party_Id>  (HTTPHeaders.OCPI_From_PartyId,     Party_Id.      TryParse);

                    var versionInformations  = VersionInformations.ToList();

                    #region Check access token

                    // Blocked in the table of this API's access tokens: a token
                    // no remote party has is blocked there as well, and a
                    // client may have sent it BASE64-encoded - so every form it
                    // was presented in is asked, not only a remote party's.
                    if (request.PresentedAccessTokens.Any(AccessTokenIsBlocked))
                        return Task.FromResult(
                                    new OCPIResponse.Builder(request) {
                                        StatusCode           = StatusCode.ClientErrors.GenericClientError,
                                        StatusMessage        = "Invalid or blocked access token!",
                                        HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                            HTTPStatusCode             = HTTPStatusCode.OK,
                                            Server                     = HTTPServiceName,
                                            Date                       = Timestamp.Now,
                                            AccessControlAllowOrigin   = "*",
                                            AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET ],
                                            Allow                      = [ HTTPMethod.OPTIONS, HTTPMethod.GET ],
                                            AccessControlAllowHeaders  = [ "Authorization" ],
                                            ContentType                = HTTPContentType.Application.JSON_UTF8,
                                            Connection                 = ConnectionType.KeepAlive,
                                            Vary                       = "Accept"
                                        }
                                    }
                                );

                    if (request.AccessToken.HasValue)
                    {

                        // Filter the version information based on the remote party's visible version ids
                        if (request.RemoteParty?.VisibleVersionIds.Count > 0)
                            versionInformations = [.. versionInformations.Where(versionInformation => request.RemoteParty.VisibleVersionIds.Contains(versionInformation.Id))];

                    }

                    #endregion


                    return Task.FromResult(
                               new OCPIResponse.Builder(request) {
                                   StatusCode           = StatusCode.Success,
                                   StatusMessage        = "Hello world!",
                                   Data                 = new JArray(
                                                              versionInformations.
                                                                  OrderBy(versionInformation => versionInformation.Id).
                                                                  Select (versionInformation => versionInformation.ToJSON(CustomVersionInformationSerializer))
                                                          ),
                                   HTTPResponseBuilder  = new HTTPResponse.Builder(request.HTTPRequest) {
                                       HTTPStatusCode             = HTTPStatusCode.OK,
                                       Server                     = HTTPServiceName,
                                       Date                       = Timestamp.Now,
                                       AccessControlAllowOrigin   = "*",
                                       AccessControlAllowMethods  = [ HTTPMethod.OPTIONS, HTTPMethod.GET ],
                                       Allow                      = [ HTTPMethod.OPTIONS, HTTPMethod.GET ],
                                       AccessControlAllowHeaders  = [ "Authorization" ],
                                       ContentType                = HTTPContentType.Application.JSON_UTF8,
                                       Connection                 = ConnectionType.KeepAlive,
                                       Vary                       = "Accept"
                                   }
                               }
                           );

                }

            );

            #endregion


            #region GET      ~/support

            HTTPBaseAPI.AddHandler(

                HTTPMethod.GET,
                URLPathPrefix + "/support",
                HTTPContentType.Text.PLAIN,
                request =>

                    Task.FromResult(
                        new HTTPResponse.Builder(request) {
                            HTTPStatusCode             = HTTPStatusCode.OK,
                            Server                     = HTTPServerName,
                            Date                       = Timestamp.Now,
                            AccessControlAllowOrigin   = "*",
                            AccessControlAllowMethods  = [ HTTPMethod.GET ],
                            AccessControlAllowHeaders  = [ "Content-Type", "Accept", "Authorization" ],
                            ContentType                = HTTPContentType.Text.PLAIN,
                            Content                    = "https://github.com/OpenChargingCloud/WWCP_OCPI".ToUTF8Bytes(),
                            Connection                 = ConnectionType.KeepAlive,
                            Vary                       = "Accept"
                        }.AsImmutable
                    )

            );

            #endregion

        }

        #endregion


        //ToDo: Wrap the following into a pluggable interface!

        #region Log/Read   Remote Parties

        #region LogRemoteParty        (Command,              ...)

        public ValueTask LogRemoteParty(String            Command,
                                        EventTracking_Id  EventTrackingId,
                                        User_Id?          CurrentUserId   = null)

            => WriteToDatabase(
                   RemotePartyDBFileName,
                   Command,
                   null,
                   EventTrackingId,
                   CurrentUserId
               );

        #endregion

        #region LogRemoteParty        (Command, Text = null, ...)

        public ValueTask LogRemoteParty(String            Command,
                                        String?           Text,
                                        EventTracking_Id  EventTrackingId,
                                        User_Id?          CurrentUserId   = null)

            => WriteToDatabase(
                   RemotePartyDBFileName,
                   Command,
                   Text is not null
                       ? JToken.Parse(Text)
                       : null,
                   EventTrackingId,
                   CurrentUserId
               );

        #endregion

        #region LogRemoteParty        (Command, JSON,        ...)

        public ValueTask LogRemoteParty(String            Command,
                                        JObject           JSON,
                                        EventTracking_Id  EventTrackingId,
                                        User_Id?          CurrentUserId   = null)

            => WriteToDatabase(
                   RemotePartyDBFileName,
                   Command,
                   JSON,
                   EventTrackingId,
                   CurrentUserId
               );

        #endregion

        #region LogRemoteParty        (Command, Number,      ...)

        public ValueTask Log(String            Command,
                             Int64             Number,
                             EventTracking_Id  EventTrackingId,
                             User_Id?          CurrentUserId   = null)

            => WriteToDatabase(
                   RemotePartyDBFileName,
                   Command,
                   Number,
                   EventTrackingId,
                   CurrentUserId
               );

        #endregion

        #region LogRemotePartyComment (Text,                 ...)

        public ValueTask LogRemotePartyComment(String            Text,
                                               EventTracking_Id  EventTrackingId,
                                               User_Id?          CurrentUserId   = null)

            => WriteCommentToDatabase(
                   RemotePartyDBFileName,
                   Text,
                   EventTrackingId,
                   CurrentUserId
               );

        #endregion


        #region ReadRemotePartyDatabaseFile (DatabaseFileName = null, CancellationToken = default)

        public async Task ReadRemotePartyDatabaseFile(String?            DatabaseFileName    = null,
                                                      CancellationToken  CancellationToken   = default)
        {

            try
            {

                await foreach (var command in LoadCommandsFromDatabaseFile(
                                                  DatabaseFileName ?? RemotePartyDBFileName,
                                                  CancellationToken
                                              ))
                {
                    ProcessRemotePartyCommand(command, DatabaseFileName ?? RemotePartyDBFileName);
                }

            }
            catch (FileNotFoundException)
            { }
            catch (DirectoryNotFoundException)
            { }

        }

        #endregion

        #region ProcessRemotePartyCommand  (Command, FileName = null)

        /// <summary>
        /// One command of the given file - by default RemotePartyDBFileName. What
        /// it said that cannot be made is told to OnDatabaseLineNotRead.
        /// </summary>
        /// <param name="command">The command.</param>
        /// <param name="FileName">The file the command was read from.</param>
        public void ProcessRemotePartyCommand(Command  command,
                                              String?  FileName   = null)
        {

            String?      errorResponse   = null;
            RemoteParty? remoteParty;

            var errorResponses = new List<Tuple<Command, String>>();

            switch (command.CommandName)
            {

                #region addRemoteParty

                case CommonHTTPAPI.addRemoteParty:
                    try
                    {
                        if (command.JSONObject is not null &&
                            RemoteParty.TryParse(command.JSONObject,
                                                 out remoteParty,
                                                 out errorResponse))
                        {
                            remoteParties.TryAdd(remoteParty.Id, remoteParty);
                        }
                    }
                    catch (Exception e)
                    {
                        errorResponse ??= e.Message;
                    }
                    if (errorResponse is not null)
                        errorResponses.Add(new Tuple<Command, String>(command, errorResponse));
                    break;

                #endregion

                #region addRemotePartyIfNotExists

                case CommonHTTPAPI.addRemotePartyIfNotExists:
                    try
                    {
                        if (command.JSONObject is not null &&
                            RemoteParty.TryParse(command.JSONObject,
                                                 out remoteParty,
                                                 out errorResponse))
                        {
                            remoteParties.TryAdd(remoteParty.Id, remoteParty);
                        }
                    }
                    catch (Exception e)
                    {
                        errorResponse ??= e.Message;
                    }
                    if (errorResponse is not null)
                        errorResponses.Add(new Tuple<Command, String>(command, errorResponse));
                    break;

                #endregion

                #region addOrUpdateRemoteParty

                case CommonHTTPAPI.addOrUpdateRemoteParty:
                    try
                    {
                        if (command.JSONObject is not null &&
                            RemoteParty.TryParse(command.JSONObject,
                                                 out remoteParty,
                                                 out errorResponse))
                        {

                            if (remoteParties.ContainsKey(remoteParty.Id))
                                remoteParties.Remove(remoteParty.Id, out _);

                            remoteParties.TryAdd(remoteParty.Id, remoteParty);

                        }
                    }
                    catch (Exception e)
                    {
                        errorResponse ??= e.Message;
                    }
                    if (errorResponse is not null)
                        errorResponses.Add(new Tuple<Command, String>(command, errorResponse));
                    break;

                #endregion

                #region updateRemoteParty

                case CommonHTTPAPI.updateRemoteParty:
                    try
                    {
                        if (command.JSONObject is not null &&
                            RemoteParty.TryParse(command.JSONObject,
                                                 out remoteParty,
                                                 out errorResponse))
                        {
                            remoteParties.Remove(remoteParty.Id, out _);
                            remoteParties.TryAdd(remoteParty.Id, remoteParty);
                        }
                    }
                    catch (Exception e)
                    {
                        errorResponse ??= e.Message;
                    }
                    if (errorResponse is not null)
                        errorResponses.Add(new Tuple<Command, String>(command, errorResponse));
                    break;

                #endregion

                #region updateRemoteParty

                case CommonHTTPAPI.removeRemoteParty:
                    try
                    {
                        if (command.JSONObject is not null &&
                            RemoteParty.TryParse(command.JSONObject,
                                                 out remoteParty,
                                                 out errorResponse))
                        {
                            remoteParties.Remove(remoteParty.Id, out _);
                        }
                    }
                    catch (Exception e)
                    {
                        errorResponse ??= e.Message;
                    }
                    if (errorResponse is not null)
                        errorResponses.Add(new Tuple<Command, String>(command, errorResponse));
                    break;

                #endregion

                #region removeAllRemoteParties

                case CommonHTTPAPI.removeAllRemoteParties:
                    remoteParties.Clear();
                    break;

                #endregion

            }

            foreach (var notRead in errorResponses)
                DatabaseLineNotRead(
                    FileName ?? RemotePartyDBFileName,
                    notRead.Item1,
                    notRead.Item2
                );

        }

        #endregion

        #endregion

        #region Read/Write Database Files

        const String CommentPrefix1  = "//";
        const String CommentPrefix2  = "#";

        #region OnDatabaseLineNotRead

        /// <summary>
        /// A line of a database file was not read - it was no command, or what
        /// the command said could not be made - and is passed over. What it
        /// said, the API does not know.
        /// </summary>
        /// <remarks>
        /// The Common API of a version reads its files while it is made, and
        /// the EMSP and the hub of 2.2.1 the remote CPOs' lines while they are:
        /// subscribe on this API before they are made. Lines of a command the
        /// reader does not know are not told: a file may hold the lines of
        /// another reader as well.
        /// </remarks>
        public event OnDatabaseLineNotReadDelegate? OnDatabaseLineNotRead;

        #endregion

        #region DatabaseLineNotRead                              (FileName, Line,    Reason)

        /// <summary>
        /// Tell OnDatabaseLineNotRead that the given line of the given file was
        /// not read. A subscriber that throws is told to the debug log, and the
        /// others are told all the same.
        /// </summary>
        /// <param name="FileName">The database file.</param>
        /// <param name="Line">The line.</param>
        /// <param name="Reason">Why it was not read.</param>
        public void DatabaseLineNotRead(String  FileName,
                                        String  Line,
                                        String  Reason)
        {

            var timestamp = Timestamp.Now;

            foreach (var subscriber in OnDatabaseLineNotRead?.GetInvocationList().Cast<OnDatabaseLineNotReadDelegate>() ?? [])
            {
                try
                {
                    subscriber(timestamp, this, FileName, Line, Reason);
                }
                catch (Exception e)
                {
                    DebugX.LogException(e, $"{nameof(CommonHTTPAPI)}.{nameof(OnDatabaseLineNotRead)}");
                }
            }

        }

        #endregion

        #region DatabaseLineNotRead                              (FileName, Command, Reason)

        /// <summary>
        /// Tell OnDatabaseLineNotRead that the given command of the given file
        /// was not read: what it said could not be made.
        /// </summary>
        /// <param name="FileName">The database file.</param>
        /// <param name="Command">The command.</param>
        /// <param name="Reason">Why it was not read.</param>
        public void DatabaseLineNotRead(String   FileName,
                                        Command  Command,
                                        String   Reason)

            => DatabaseLineNotRead(
                   FileName,
                   Command.ToJSON().ToString(Newtonsoft.Json.Formatting.None),
                   Reason
               );

        #endregion

        #region OnDatabaseLineNotWritten

        /// <summary>
        /// A line handed to WriteToDatabase is not in its file: the file
        /// refused it, or DisposeAsync ran out of time before its turn came.
        /// What the line said, the next start will not know.
        /// </summary>
        /// <remarks>
        /// WriteToDatabase returned long before, so nobody else hears of it:
        /// whoever made this API says it where somebody reads it. Raised on
        /// the queue's own loop, which waits for every subscriber.
        /// </remarks>
        public event OnLineNotWrittenDelegate? OnDatabaseLineNotWritten
        {
            add    => logFileWriter.OnLineNotWritten += value;
            remove => logFileWriter.OnLineNotWritten -= value;
        }

        #endregion

        #region WriteToDatabase                                  (FileName, Text,   ...)

        public ValueTask WriteToDatabase(String             FileName,
                                         String             Text,
                                         CancellationToken  CancellationToken   = default)

          => logFileWriter.EnqueueAsync(
                 FileName,
                 Text,
                 CancellationToken
             );

        #endregion

        #region WriteToDatabase                                  (FileName, JToken, ...)

        public ValueTask WriteToDatabase(String             FileName,
                                         String             Command,
                                         JToken?            JToken,
                                         EventTracking_Id   EventTrackingId,
                                         User_Id?           CurrentUserId       = null,
                                         CancellationToken  CancellationToken   = default)

            => WriteToDatabase(
                   FileName,
                   DatabaseLine(Command, JToken, EventTrackingId, CurrentUserId),
                   CancellationToken
               );

        #endregion

        #region WriteCommentToDatabase                           (FileName, Text,   ...)

        public ValueTask WriteCommentToDatabase(String             FileName,
                                                String             Text,
                                                EventTracking_Id   EventTrackingId,
                                                User_Id?           CurrentUserId       = null,
                                                CancellationToken  CancellationToken   = default)

            => WriteToDatabase(
                   FileName,
                   DatabaseComment(Text, EventTrackingId, CurrentUserId),
                   CancellationToken
               );

        #endregion


        #region AppendToDatabase                                 (FileName, Text,   ...)

        /// <summary>
        /// Append a line to a database file, and return when the file has it.
        /// </summary>
        /// <remarks>
        /// <para>
        /// Not through the queue WriteToDatabase hands its lines to: that queue
        /// can only tell OnDatabaseLineNotWritten that a file refused a line,
        /// long after the caller was told the change was made, and a line waits
        /// there behind everything handed to it before. A change that must not be
        /// believed unless it was written down is written here, and a file that
        /// refuses it says so to the caller - as the exception it threw.
        /// </para>
        /// <para>
        /// One line at a time per file, so that no two lines are written into
        /// one another and the file has them in the order they were handed over.
        /// </para>
        /// </remarks>
        /// <param name="FileName">The database file.</param>
        /// <param name="Text">The line.</param>
        /// <param name="CancellationToken">An optional cancellation token.</param>
        public async Task AppendToDatabase(String             FileName,
                                           String             Text,
                                           CancellationToken  CancellationToken   = default)
        {

            var fileLock = databaseFileLocks.GetOrAdd(
                               Path.GetFullPath(FileName),
                               _ => new SemaphoreSlim(1, 1)
                           );

            await fileLock.WaitAsync(CancellationToken);

            try
            {

                await File.AppendAllTextAsync(
                          FileName,
                          Text + Environment.NewLine,
                          Encoding.UTF8,
                          CancellationToken
                      );

            }
            finally
            {
                fileLock.Release();
            }

        }

        #endregion

        #region AppendToDatabase                                 (FileName, JToken, ...)

        /// <summary>
        /// Append a command to a database file, and return when the file has it
        /// - see AppendToDatabase(FileName, Text, ...).
        /// </summary>
        public Task AppendToDatabase(String             FileName,
                                     String             Command,
                                     JToken?            JToken,
                                     EventTracking_Id   EventTrackingId,
                                     User_Id?           CurrentUserId       = null,
                                     CancellationToken  CancellationToken   = default)

            => AppendToDatabase(
                   FileName,
                   DatabaseLine(Command, JToken, EventTrackingId, CurrentUserId),
                   CancellationToken
               );

        #endregion

        #region AppendCommentToDatabase                          (FileName, Text,   ...)

        /// <summary>
        /// Append a comment to a database file, and return when the file has it
        /// - see AppendToDatabase(FileName, Text, ...).
        /// </summary>
        public Task AppendCommentToDatabase(String             FileName,
                                            String             Text,
                                            EventTracking_Id   EventTrackingId,
                                            User_Id?           CurrentUserId       = null,
                                            CancellationToken  CancellationToken   = default)

            => AppendToDatabase(
                   FileName,
                   DatabaseComment(Text, EventTrackingId, CurrentUserId),
                   CancellationToken
               );

        #endregion

        #region (private static) DatabaseLine   (Command, JToken, EventTrackingId, CurrentUserId)

        /// <summary>
        /// A command as a line of a database file: the command first, with a
        /// JSON null where it carries no data.
        /// </summary>
        /// <remarks>
        /// Not JSONObject.Create, which leaves out every property whose value is
        /// null - the command's as well. A command without data was written as
        /// a line without its command - "removeAllRemoteParties",
        /// "removeAllLocations", "removeAllTokens" and the like - and the next
        /// start passed over it: what had been removed at once was there again
        /// (found by the roaming hub).
        /// </remarks>
        private static String DatabaseLine(String            Command,
                                           JToken?           JToken,
                                           EventTracking_Id  EventTrackingId,
                                           User_Id?          CurrentUserId)
        {

            var line = new JObject(

                           // Command is always the first property!
                           new JProperty(Command,            JToken ?? JValue.CreateNull()),
                           new JProperty("timestamp",        Timestamp.Now.  ToISO8601()),
                           new JProperty("eventTrackingId",  EventTrackingId.ToString())

                       );

            if (CurrentUserId is not null)
                line.Add(new JProperty("userId", CurrentUserId.Value.ToString()));

            return line.ToString(Newtonsoft.Json.Formatting.None);

        }

        #endregion

        #region (private static) DatabaseComment(Text,    EventTrackingId, CurrentUserId)

        /// <summary>
        /// A comment as a line of a database file.
        /// </summary>
        private static String DatabaseComment(String            Text,
                                              EventTracking_Id  EventTrackingId,
                                              User_Id?          CurrentUserId)

            => $"{CommentPrefix1}{Timestamp.Now.ToISO8601()} {EventTrackingId} {(CurrentUserId is not null ? CurrentUserId : "-")}: {Text}{Environment.NewLine}";

        #endregion


        #region LoadCommandsFromDatabaseFile                     (DBFileName,                       CancellationToken = default)

        public async IAsyncEnumerable<Command> LoadCommandsFromDatabaseFile(String                                      DBFileName,
                                                                            [EnumeratorCancellation] CancellationToken  CancellationToken = default)
        {

            await foreach (var line in File.ReadLinesAsync(
                                           DBFileName,
                                           Encoding.UTF8,
                                           CancellationToken
                                       ))
            {

                Command? command = null;

                try
                {

                    var trimmed = line.AsSpan().Trim();

                    if (trimmed.IsEmpty                    ||
                        trimmed.StartsWith(CommentPrefix1) ||
                        trimmed.StartsWith(CommentPrefix2))
                    {
                        continue;
                    }

                    command = ParseCommand(trimmed);

                }
                catch (Exception e)
                {
                    DebugX.LogException(e, $"{nameof(CommonHTTPAPI)}.{nameof(LoadCommandsFromDatabaseFile)}('{DBFileName}')!");
                    DatabaseLineNotRead(DBFileName, line, e.Message);
                    continue;
                }

                if (command is not null)
                    yield return command;

                else
                    DatabaseLineNotRead(DBFileName, line, "The line is no JSON object with a command.");

            }

        }

        #endregion

        #region LoadCommandsFromDatabaseFileBuffered             (DBFileName, BufferSize = 1048576, CancellationToken = default)

        public async IAsyncEnumerable<Command> LoadCommandsFromDatabaseFileBuffered(String                                      DBFileName,
                                                                                    UInt32                                      BufferSize          = 1048576,
                                                                                    [EnumeratorCancellation] CancellationToken  CancellationToken   = default)
        {

            await using var fileStream = new FileStream(
                                             DBFileName,
                                             FileMode.  Open,
                                             FileAccess.Read,
                                             FileShare. Read,
                                             bufferSize: (Int32) BufferSize,
                                             options: FileOptions.SequentialScan | FileOptions.Asynchronous
                                         );

            using var reader = new StreamReader(
                                   fileStream,
                                   Encoding.UTF8,
                                   detectEncodingFromByteOrderMarks: false,
                                   bufferSize: (Int32) BufferSize
                               );

            String? line;

            while ((line = await reader.ReadLineAsync(CancellationToken).ConfigureAwait(false)) != null)
            {

                Command? command = null;

                try
                {

                    var trimmed = line.AsSpan().Trim();

                    if (trimmed.IsEmpty ||
                        trimmed.StartsWith(CommentPrefix1.AsSpan()) ||
                        trimmed.StartsWith(CommentPrefix2.AsSpan()))
                    {
                        continue;
                    }

                    command = ParseCommand(trimmed);

                }
                catch (Exception ex)
                {
                    DebugX.LogException(ex, $"{nameof(LoadCommandsFromDatabaseFileBuffered)}('{DBFileName}') failed!");
                    DatabaseLineNotRead(DBFileName, line, ex.Message);
                    continue;
                }

                if (command is not null)
                    yield return command;

                else
                    DatabaseLineNotRead(DBFileName, line, "The line is no JSON object with a command.");

            }

        }

        #endregion

        #region LoadCommandsWithMetadataFromDatabaseFile         (DBFileName,                       CancellationToken = default)

        public async IAsyncEnumerable<CommandWithMetadata> LoadCommandsWithMetadataFromDatabaseFile(String                                      DBFileName,
                                                                                                    [EnumeratorCancellation] CancellationToken  CancellationToken = default)
        {

            await foreach (var line in File.ReadLinesAsync(
                                           DBFileName,
                                           Encoding.UTF8,
                                           CancellationToken
                                       ))
            {

                CommandWithMetadata? command = null;

                try
                {

                    var trimmed = line.AsSpan().Trim();

                    if (trimmed.IsEmpty                    ||
                        trimmed.StartsWith(CommentPrefix1) ||
                        trimmed.StartsWith(CommentPrefix2))
                    {
                        continue;
                    }

                    command = ParseCommandWithMetadata(trimmed);

                }
                catch (Exception e)
                {
                    DebugX.LogException(e, $"{nameof(CommonHTTPAPI)}.{nameof(LoadCommandsWithMetadataFromDatabaseFile)}('{DBFileName}')!");
                    // Option A: silently skip bad line          → continue;
                    // Option B: yield some error command        → yield return Command.FromException(ex);
                    // Option C: stop whole stream               → yield break;
                    // Option D: rethrow → caller sees exception → throw;
                    continue;   // ← most common choice in streaming parsers
                }

                if (command is not null)
                    yield return command;

            }

        }

        #endregion

        #region LoadCommandsWithMetadataFromDatabaseFileBuffered (DBFileName, BufferSize = 1048576, CancellationToken = default)

        public async IAsyncEnumerable<CommandWithMetadata> LoadCommandsWithMetadataFromDatabaseFileBuffered(String                                      DBFileName,
                                                                                                            UInt32                                      BufferSize          = 1048576,
                                                                                                            [EnumeratorCancellation] CancellationToken  CancellationToken   = default)
        {

            await using var fileStream = new FileStream(
                                             DBFileName,
                                             FileMode.  Open,
                                             FileAccess.Read,
                                             FileShare. Read,
                                             bufferSize: (Int32) BufferSize,
                                             options: FileOptions.SequentialScan | FileOptions.Asynchronous
                                         );

            using var reader = new StreamReader(
                                   fileStream,
                                   Encoding.UTF8,
                                   detectEncodingFromByteOrderMarks: false,
                                   bufferSize: (Int32) BufferSize
                               );

            String? line;

            while ((line = await reader.ReadLineAsync(CancellationToken).ConfigureAwait(false)) != null)
            {

                CommandWithMetadata? command = null;

                try
                {

                    var trimmed = line.AsSpan().Trim();

                    if (trimmed.IsEmpty ||
                        trimmed.StartsWith(CommentPrefix1.AsSpan()) ||
                        trimmed.StartsWith(CommentPrefix2.AsSpan()))
                    {
                        continue;
                    }

                    command = ParseCommandWithMetadata(trimmed);

                }
                catch (Exception ex)
                {
                    DebugX.LogException(ex, $"{nameof(LoadCommandsFromDatabaseFileBuffered)}('{DBFileName}') failed!");
                    continue;
                }

                if (command is not null)
                    yield return command;

            }

        }

        #endregion


        #region ParseCommand                                     (Command)

        public static Command? ParseCommand(ReadOnlySpan<Char> Command)
        {

            try
            {

                if (Command.StartsWith("//") || Command.StartsWith('#'))
                    return null;

                var json     = JObject.Parse(Command.ToString());
                var command  = json.Properties().First();

                if (     command.Value.Type == JTokenType.Object)
                    return new Command(
                               command.Name,
                               command.Value as JObject
                           );

                else if (command.Value.Type == JTokenType.Array)
                    return new Command(
                               command.Name,
                               command.Value as JArray
                           );

                else if (command.Value.Type == JTokenType.String)
                    return new Command(
                               command.Name,
                               command.Value<String>()
                           );

                else if (command.Value.Type == JTokenType.Integer)
                    return new Command(
                               command.Name,
                               command.Value<Int64>()
                           );

                else if (command.Value.Type == JTokenType.Float)
                    return new Command(
                               command.Name,
                               command.Value<Single>()
                           );

                else if (command.Value.Type == JTokenType.Boolean)
                    return new Command(
                               command.Name,
                               command.Value<Boolean>()
                           );

                // A command without data, written with a JSON null - see
                // DatabaseLine.
                else if (command.Value.Type == JTokenType.Null)
                    return new Command(
                               command.Name,
                               (String?) null
                           );

            }
            catch (Exception e)
            {
                DebugX.LogException(e, $"{nameof(CommonHTTPAPI)}.ParseCommand()");
            }

            return null;

        }

        #endregion

        #region ParseCommandWithMetadata                         (Command)

        public static CommandWithMetadata? ParseCommandWithMetadata(ReadOnlySpan<Char> Command)
        {

            try
            {

                if (Command.StartsWith("//") || Command.StartsWith('#'))
                    return null;

                var json                   = JObject.Parse(Command.ToString());
                var command                = json.Properties().First();
                var timestamp              = json["timestamp"]?.      Value<DateTime>() ?? Timestamp.Now;
                var eventTrackingIdString  = json["eventTrackingId"]?.Value<String>();
                var eventTrackingId        = eventTrackingIdString is not null ? EventTracking_Id.Parse(eventTrackingIdString) : EventTracking_Id.New;
                var userIdString           = json["userId"]?.         Value<String>();
                var userId                 = userIdString          is not null ? User_Id.         Parse(userIdString)          : new User_Id?();


                if (     command.Value.Type == JTokenType.Object)
                    return new CommandWithMetadata(
                               command.Name,
                               command.Value as JObject,
                               timestamp,
                               eventTrackingId,
                               userId
                           );

                else if (command.Value.Type == JTokenType.Array)
                    return new CommandWithMetadata(
                               command.Name,
                               command.Value as JArray,
                               timestamp,
                               eventTrackingId,
                               userId
                           );

                else if (command.Value.Type == JTokenType.String)
                    return new CommandWithMetadata(
                               command.Name,
                               command.Value<String>(),
                               timestamp,
                               eventTrackingId,
                               userId
                           );

                else if (command.Value.Type == JTokenType.Integer)
                    return new CommandWithMetadata(
                               command.Name,
                               command.Value<Int64>(),
                               timestamp,
                               eventTrackingId,
                               userId
                           );

                else if (command.Value.Type == JTokenType.Float)
                    return new CommandWithMetadata(
                               command.Name,
                               command.Value<Single>(),
                               timestamp,
                               eventTrackingId,
                               userId
                           );

                else if (command.Value.Type == JTokenType.Boolean)
                    return new CommandWithMetadata(
                               command.Name,
                               command.Value<Boolean>(),
                               timestamp,
                               eventTrackingId,
                               userId
                           );

                // A command without data, written with a JSON null - see
                // DatabaseLine.
                else if (command.Value.Type == JTokenType.Null)
                    return new CommandWithMetadata(
                               command.Name,
                               (String?) null,
                               timestamp,
                               eventTrackingId,
                               userId
                           );

            }
            catch (Exception e)
            {
                DebugX.LogException(e, $"{nameof(CommonHTTPAPI)}.ParseCommandWithMetadata()");
            }

            return null;

        }

        #endregion

        #endregion


        #region DisposeAsync()

        /// <summary>
        /// Let the version APIs attached to this one write down what they kept
        /// where their files refused it - see BeforeDisposing - then write out
        /// what WriteToDatabase still holds, and take no more lines: once this
        /// returns, every line handed to it is in its file or has been told to
        /// <see cref="OnDatabaseLineNotWritten"/>.
        /// </summary>
        /// <remarks>
        /// <para>
        /// For whoever made this API, once nothing changes any more - after its
        /// HTTP server has stopped. A line handed over afterwards is refused
        /// with a ChannelClosedException. Twice does no harm.
        /// </para>
        /// <para>
        /// The locks AppendToDatabase takes are left alone: they belong to the
        /// process, and another API on the same directory may still need them.
        /// </para>
        /// </remarks>
        public async ValueTask DisposeAsync()
        {

            Func<Task>[] actions;

            lock (beforeDisposing)
            {
                actions = [.. beforeDisposing];
            }

            // Each on its own: one that throws keeps neither the others nor the
            // queue below from their turn.
            foreach (var action in actions)
            {
                try
                {
                    await action();
                }
                catch (Exception e)
                {
                    DebugX.LogException(e, $"{nameof(CommonHTTPAPI)}.{nameof(DisposeAsync)}");
                }
            }

            await logFileWriter.DisposeAsync();

            GC.SuppressFinalize(this);

        }

        #endregion


    }

}
