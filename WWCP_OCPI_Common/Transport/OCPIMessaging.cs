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

using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;

using Newtonsoft.Json.Linq;

using org.GraphDefined.Vanaheimr.Illias;
using org.GraphDefined.Vanaheimr.Hermod.Messaging;
using org.GraphDefined.Vanaheimr.Hermod.WebSocket;

using cloud.charging.open.protocols.WWCP;
using cloud.charging.open.protocols.WWCP.SSH;
using cloud.charging.open.protocols.WWCP.WebSockets;
using cloud.charging.open.protocols.WWCP.NetworkingNode;
using org.GraphDefined.Vanaheimr.MetrologicalCBOR;

#endregion

namespace cloud.charging.open.protocols.OCPI.Transport
{

    #region OCPIParty

    /// <summary>
    /// The party at the far end of a line of OCPI: over a WebSocket or over SSH
    /// not told by a token, as over HTTP, but by the login of the connection -
    /// which the node says, see <see cref="OCPIMessaging.PartyOf"/>.
    /// </summary>
    /// <param name="Id">Who it is: "DEGEF".</param>
    /// <param name="Role">What it is: a CPO, an EMSP.</param>
    public sealed record OCPIParty(Party_Idv3  Id,
                                   Role        Role)
    {

        /// <inheritdoc/>
        public override String ToString()

            => $"{Id} ({Role})";

    }

    #endregion

    #region OCPIMessageLine

    /// <summary>
    /// One connection OCPI goes over, as a message came by it or as one is sent
    /// over it: whom it leads to, the subprotocol it agreed on - and with it the
    /// version of OCPI and whether its messages are CBOR - and how to say
    /// something over it.
    /// </summary>
    public sealed class OCPIMessageLine
    {

        private readonly Func<JArray, EventTracking_Id, CancellationToken, Task<SentMessageResult>>  sendJSON;
        private readonly Func<Byte[], EventTracking_Id, CancellationToken, Task<SentMessageResult>>  sendBinary;

        /// <summary>
        /// The networking node at the far end, by the name it has at this node.
        /// </summary>
        public NetworkingNode_Id  FarEnd         { get; }

        /// <summary>
        /// The subprotocol the connection agreed on: "ocpi2.2.1" - or null.
        /// </summary>
        public String?            Subprotocol    { get; }

        /// <summary>
        /// The transport the connection is one of: a WebSocket server or client,
        /// an SSH server or client.
        /// </summary>
        public IWWCPTransport     Transport      { get; }

        /// <summary>
        /// The connection itself: what the login it was let in under is kept
        /// with, where it came in - see OCPIMessaging.RequestGate.
        /// </summary>
        public IMessageConnection Connection     { get; }

        /// <summary>
        /// The version of OCPI the line speaks: "2.2.1" - or null, where its
        /// subprotocol is none of OCPI.
        /// </summary>
        public String?            Version
            => OCPIWireNames.VersionOf(Subprotocol);

        /// <summary>
        /// Whether the messages of the line are CBOR, in binary frames.
        /// </summary>
        public Boolean            IsCBOR
            => OCPIWireNames.IsCBOR(Subprotocol);

        internal OCPIMessageLine(NetworkingNode_Id                                                          FarEnd,
                                 String?                                                                    Subprotocol,
                                 IWWCPTransport                                                             Transport,
                                 IMessageConnection                                                         Connection,
                                 Func<JArray, EventTracking_Id, CancellationToken, Task<SentMessageResult>>  SendJSON,
                                 Func<Byte[], EventTracking_Id, CancellationToken, Task<SentMessageResult>>  SendBinary)
        {

            this.FarEnd       = FarEnd;
            this.Subprotocol  = Subprotocol;
            this.Transport    = Transport;
            this.Connection   = Connection;
            this.sendJSON     = SendJSON;
            this.sendBinary   = SendBinary;

        }

        /// <summary>
        /// Say the given frame over the line: as JSON in a text frame, or as CBOR
        /// in a binary frame where the line agreed on CBOR.
        /// </summary>
        /// <param name="Frame">The frame.</param>
        /// <param name="EventTrackingId">The event tracking id it is said under.</param>
        /// <param name="CancellationToken">A cancellation token.</param>
        public Task<SentMessageResult> Send(OCPIFrame          Frame,
                                            EventTracking_Id   EventTrackingId,
                                            CancellationToken  CancellationToken = default)

            => IsCBOR
                   ? sendBinary(CBORJSON.ToCBOR(Frame.ToJSON()).ToByteArray(), EventTrackingId, CancellationToken)
                   : sendJSON  (Frame.ToJSON(),                                EventTrackingId, CancellationToken);

        /// <inheritdoc/>
        public override String ToString()

            => $"'{FarEnd}' over {Subprotocol ?? "no subprotocol"}";

    }

    #endregion

    #region OCPIIncomingRequest / OCPIReply / OCPIRequestHandler

    /// <summary>
    /// A request that came over a line of OCPI.
    /// </summary>
    /// <param name="Line">The line it came over.</param>
    /// <param name="Party">The party it came from, as the node said it - or null, where the node says nothing of parties.</param>
    /// <param name="RequestId">Its id.</param>
    /// <param name="Action">What it asks for: the name of the action alone, also where the frame names its namespace or version.</param>
    /// <param name="Payload">What it asks with.</param>
    /// <param name="EventTrackingId">The event tracking id it came under.</param>
    public sealed record OCPIIncomingRequest(OCPIMessageLine   Line,
                                             OCPIParty?        Party,
                                             String            RequestId,
                                             String            Action,
                                             JObject           Payload,
                                             EventTracking_Id  EventTrackingId);


    /// <summary>
    /// The answer to a request that came over a line of OCPI: its payload, or
    /// why there is none.
    /// </summary>
    public sealed class OCPIReply
    {

        /// <summary>
        /// The answer, where there is one.
        /// </summary>
        public JObject?  Payload        { get; }

        /// <summary>
        /// Why there is none, as one of <see cref="OCPIFrameErrors"/>.
        /// </summary>
        public String?   ErrorCode      { get; }

        /// <summary>
        /// Why there is none, in words.
        /// </summary>
        public String?   Description    { get; }

        /// <summary>
        /// What else there is to say about why.
        /// </summary>
        public JObject?  Details        { get; }

        private OCPIReply(JObject?  Payload,
                          String?   ErrorCode,
                          String?   Description,
                          JObject?  Details)
        {
            this.Payload      = Payload;
            this.ErrorCode    = ErrorCode;
            this.Description  = Description;
            this.Details      = Details;
        }

        /// <summary>
        /// The answer.
        /// </summary>
        /// <param name="Payload">The answer - an empty object, where there is nothing to say but yes.</param>
        public static OCPIReply Answer(JObject? Payload = null)

            => new (Payload ?? [], null, null, null);

        /// <summary>
        /// No answer, and why.
        /// </summary>
        /// <param name="ErrorCode">Why, as one of <see cref="OCPIFrameErrors"/>.</param>
        /// <param name="Description">Why, in words.</param>
        /// <param name="Details">What else there is to say about why.</param>
        public static OCPIReply Error(String    ErrorCode,
                                      String    Description,
                                      JObject?  Details = null)

            => new (null, ErrorCode, Description, Details);

        internal OCPIFrame FrameFor(String RequestId)

            => Payload is not null
                   ? new OCPIResponseFrame(RequestId, Payload)
                   : new OCPIErrorFrame   (RequestId, ErrorCode!, Description ?? "", Details ?? []);

    }


    /// <summary>
    /// What answers a request of one action of one version of OCPI.
    /// </summary>
    /// <param name="Request">The request.</param>
    /// <param name="CancellationToken">A cancellation token.</param>
    public delegate Task<OCPIReply> OCPIRequestHandler(OCPIIncomingRequest  Request,
                                                       CancellationToken    CancellationToken);

    #endregion

    #region OCPIMessageResult

    /// <summary>
    /// What became of a request sent over a line of OCPI: its answer, or why
    /// there is none - an error frame of the far end, or what the sender found
    /// itself (<see cref="OCPIFrameErrors.Unreachable"/>,
    /// <see cref="OCPIFrameErrors.TransmissionFailed"/>,
    /// <see cref="OCPIFrameErrors.Timeout"/>,
    /// <see cref="OCPIFrameErrors.WrongVersion"/>).
    /// </summary>
    public sealed class OCPIMessageResult
    {

        /// <summary>
        /// The answer, where there is one.
        /// </summary>
        public JObject?  Payload        { get; }

        /// <summary>
        /// Why there is none.
        /// </summary>
        public String?   ErrorCode      { get; }

        /// <summary>
        /// Why there is none, in words.
        /// </summary>
        public String?   Description    { get; }

        /// <summary>
        /// What else the far end said about why.
        /// </summary>
        public JObject?  Details        { get; }

        /// <summary>
        /// Whether the far end answered.
        /// </summary>
        public Boolean   IsAnswer
            => Payload is not null;

        private OCPIMessageResult(JObject?  Payload,
                                  String?   ErrorCode,
                                  String?   Description,
                                  JObject?  Details)
        {
            this.Payload      = Payload;
            this.ErrorCode    = ErrorCode;
            this.Description  = Description;
            this.Details      = Details;
        }

        internal static OCPIMessageResult Answer(JObject Payload)
            => new (Payload, null, null, null);

        internal static OCPIMessageResult Error(String    ErrorCode,
                                                String    Description,
                                                JObject?  Details = null)
            => new (null, ErrorCode, Description, Details);

        /// <inheritdoc/>
        public override String ToString()

            => IsAnswer
                   ? "answered"
                   : $"{ErrorCode}: {Description}";

    }


    /// <summary>
    /// Read the answer of an action: what it says, or why it could not be read.
    /// </summary>
    /// <typeparam name="T">What the answer says.</typeparam>
    /// <param name="Payload">The payload of the answer.</param>
    /// <param name="Data">What it says.</param>
    /// <param name="Error">Why it could not be read.</param>
    public delegate Boolean OCPIAnswerParser<T>(JObject      Payload,
                                                out T?       Data,
                                                out String?  Error);


    /// <summary>
    /// What became of a request sent over a line of OCPI, its answer read: what
    /// the answer says, or why there is none - or why it could not be read
    /// (<see cref="OCPIFrameErrors.FormationViolation"/>).
    /// </summary>
    /// <typeparam name="T">What the answer says.</typeparam>
    public sealed class OCPIMessageResult<T>
    {

        /// <summary>
        /// What the answer says, where there is one.
        /// </summary>
        public T?        Data           { get; }

        /// <summary>
        /// Why there is none.
        /// </summary>
        public String?   ErrorCode      { get; }

        /// <summary>
        /// Why there is none, in words.
        /// </summary>
        public String?   Description    { get; }

        /// <summary>
        /// What else the far end said about why.
        /// </summary>
        public JObject?  Details        { get; }

        /// <summary>
        /// Whether the far end answered, and its answer could be read.
        /// </summary>
        public Boolean   IsAnswer
            => ErrorCode is null;

        private OCPIMessageResult(T?        Data,
                                  String?   ErrorCode,
                                  String?   Description,
                                  JObject?  Details)
        {
            this.Data         = Data;
            this.ErrorCode    = ErrorCode;
            this.Description  = Description;
            this.Details      = Details;
        }

        /// <summary>
        /// Read the answer of the given result by the given parser.
        /// </summary>
        /// <param name="Result">What became of the request.</param>
        /// <param name="Parser">What reads its answer.</param>
        public static OCPIMessageResult<T> Of(OCPIMessageResult     Result,
                                              OCPIAnswerParser<T>   Parser)
        {

            if (!Result.IsAnswer)
                return new (default, Result.ErrorCode, Result.Description, Result.Details);

            return Parser(Result.Payload!, out var data, out var error)
                       ? new (data,    null,                                 null,                                           null)
                       : new (default, OCPIFrameErrors.FormationViolation,   $"The answer could not be read: {error}",       null);

        }

        /// <inheritdoc/>
        public override String ToString()

            => IsAnswer
                   ? "answered"
                   : $"{ErrorCode}: {Description}";

    }

    #endregion


    /// <summary>
    /// OCPI over a WebSocket or over SSH, as messages: a request is answered
    /// over the connection it came over, by what is registered for its action
    /// in the version of OCPI the connection speaks, and a request this node
    /// sends waits for its answer.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The frames are OCPP-J's: [2, id, action, payload], [3, id, payload] and
    /// [4, id, error code, description, details] - as JSON in text frames, or as
    /// CBOR in binary frames where the connection agreed on a "...cbor"
    /// subprotocol (see <see cref="OCPIWireNames"/>).
    /// </para>
    /// <para>
    /// Who sent a request is not said in it, as a token says it over HTTP: it
    /// is the party of the login of the connection, which the node knows and
    /// says by <see cref="PartyOf"/>. A request from a connection that is of
    /// no party is refused before anything is asked of it.
    /// </para>
    /// <para>
    /// The actions are each version's - see the messages of the modules of
    /// OCPIv2_2_1 and OCPIv2_3_0 - and are registered here by
    /// <see cref="Handle"/>.
    /// </para>
    /// </remarks>
    public sealed class OCPIMessaging
    {

        #region Data

        /// <summary>
        /// How long a request waits for its answer, unless told otherwise.
        /// </summary>
        public static readonly TimeSpan DefaultRequestTimeout = TimeSpan.FromSeconds(30);

        private readonly OCPINetworkingNode                                                     node;

        private readonly ConcurrentDictionary<(String Version, String Action), OCPIRequestHandler>  handlers  = [];

        private readonly ConcurrentDictionary<String, Pending>                                  pending   = [];

        private sealed record Pending(NetworkingNode_Id                               FarEnd,
                                      TaskCompletionSource<OCPIMessageResult>         Answer);

        /// <summary>
        /// The transports wired to this messaging, each with what unwires it
        /// again: wired once, however often it is attached.
        /// </summary>
        private readonly ConcurrentDictionary<Object, Action>                                   wired     = new (ReferenceEqualityComparer.Instance);

        #endregion

        #region Properties

        /// <summary>
        /// The party at the far end of a line - as its login says it -, or null
        /// where the line is of no party this node speaks OCPI with. Unset, no
        /// party is asked for, and every request is handed on without one.
        /// </summary>
        public Func<OCPIMessageLine, OCPIParty?>?  PartyOf           { get; set; }

        /// <summary>
        /// Whether a request over a line <see cref="PartyOf"/> says no party of is
        /// handed on without one, instead of being refused: a message that needs
        /// to know who asks refuses it then, and one that says itself whose it
        /// is does not.
        /// </summary>
        public Boolean                             AnswerNoParty     { get; set; }

        /// <summary>
        /// Why a request that came over a line may not be handed to its
        /// handler - the rights of the login the line came in under, say -, or
        /// null where it may. A reason is answered with a SecurityError; a gate
        /// that throws with an InternalError, and the handler is not asked
        /// either. Unset, every request is handed on.
        /// </summary>
        /// <remarks>
        /// Asked with the line, the action and what it asks with. The action is
        /// its name alone, whether the frame says "PutLocation" or
        /// "ocpi.PutLocation.v2.3.0": nobody gets past a rule by writing it in
        /// another way.
        /// </remarks>
        public Func<OCPIMessageLine, String, JObject, String?>?  RequestGate  { get; set; }

        /// <summary>
        /// Why a request may not be sent over a line - the rights of the login
        /// at its far end, say -, or null where it may. A reason, or a gate that
        /// throws, keeps it back, and the sender is answered with a
        /// SecurityError. Unset, every request is sent.
        /// </summary>
        public Func<OCPIMessageLine, String, JObject, String?>?  SendGate     { get; set; }

        /// <summary>
        /// How long a request waits for its answer.
        /// </summary>
        public TimeSpan                            RequestTimeout    { get; set; } = DefaultRequestTimeout;

        /// <summary>
        /// The actions this node answers, by version.
        /// </summary>
        public IEnumerable<(String Version, String Action)> Actions
            => handlers.Keys;

        #endregion

        #region Events

        /// <summary>
        /// Something went wrong that nobody waits to be told of: a frame that
        /// could not be read, an answer to no request, a handler that failed.
        /// </summary>
        public event Action<OCPIMessageLine, String>?  OnProblem;

        #endregion

        #region Constructor(s)

        internal OCPIMessaging(OCPINetworkingNode Node)
        {
            this.node = Node;
        }

        #endregion


        #region Handle(Version, Action, Handler)

        /// <summary>
        /// Answer the given action of the given version of OCPI by the given
        /// handler - in place of the one it had.
        /// </summary>
        /// <param name="Version">The version, as OCPI labels it: "2.2.1".</param>
        /// <param name="Action">The action: "PutClientInfo".</param>
        /// <param name="Handler">What answers it.</param>
        public void Handle(String              Version,
                           String              Action,
                           OCPIRequestHandler  Handler)
        {
            handlers[(Version, Action)] = Handler;
        }

        /// <summary>
        /// Answer the given action of the given version of OCPI no more.
        /// </summary>
        /// <param name="Version">The version, as OCPI labels it: "2.2.1".</param>
        /// <param name="Action">The action: "PutClientInfo".</param>
        public Boolean StopHandling(String  Version,
                                    String  Action)

            => handlers.TryRemove((Version, Action), out _);

        #endregion

        #region LineTo(Destination)

        /// <summary>
        /// The line OCPI goes over to the given networking node, as this node
        /// routes it - or null, where nothing of this node leads there.
        /// </summary>
        /// <param name="Destination">The networking node, by the name it has at this node.</param>
        public OCPIMessageLine? LineTo(NetworkingNode_Id Destination)
        {

            if (!node.Routing.LookupNetworkingNode(Destination, out var reachability))
                return null;

            switch (reachability.Server ?? (IWWCPTransport?) reachability.Client)
            {

                case WWCPWebSocketServer webSocketServer
                    when webSocketServer.GetConnectionsFor(Destination).FirstOrDefault() is WebSocketServerConnection connection:

                    return LineOf(webSocketServer, connection, Destination);

                case WWCPSshServer sshServer
                    when sshServer.GetConnectionsFor(Destination).FirstOrDefault() is IMessageConnection connection:

                    return LineOf(sshServer, connection, Destination);

                case WWCPWebSocketClient webSocketClient
                    when webSocketClient.WebSocketClientConnection is WebSocketClientConnection connection:

                    return LineOf(webSocketClient, connection, Destination);

                case WWCPSshClient sshClient
                    when sshClient.Connection is IMessageConnection connection && connection.IsAlive:

                    return LineOf(sshClient, connection, Destination);

                default:
                    return null;

            }

        }

        #endregion

        #region SendRequest(Destination, Version, Action, Payload, RequestTimeout = null, EventTrackingId = null, CancellationToken = default)

        /// <summary>
        /// Send a request of the given action of the given version of OCPI to the
        /// given networking node, and wait for its answer.
        /// </summary>
        /// <param name="Destination">The networking node, by the name it has at this node.</param>
        /// <param name="Version">The version of OCPI the request is of: the line must speak it.</param>
        /// <param name="Action">The action: "PutClientInfo".</param>
        /// <param name="Payload">What it asks with.</param>
        /// <param name="RequestTimeout">How long to wait for the answer.</param>
        /// <param name="EventTrackingId">The event tracking id it is sent under.</param>
        /// <param name="CancellationToken">A cancellation token.</param>
        public async Task<OCPIMessageResult> SendRequest(NetworkingNode_Id  Destination,
                                                         String             Version,
                                                         String             Action,
                                                         JObject            Payload,
                                                         TimeSpan?          RequestTimeout      = null,
                                                         EventTracking_Id?  EventTrackingId     = null,
                                                         CancellationToken  CancellationToken   = default)
        {

            var line = LineTo(Destination);

            if (line is null)
                return OCPIMessageResult.Error(OCPIFrameErrors.Unreachable,
                                               $"'{Destination}' is not connected over OCPI!");

            if (line.Version != Version)
                return OCPIMessageResult.Error(OCPIFrameErrors.WrongVersion,
                                               $"'{Destination}' speaks {(line.Version is null ? "no OCPI" : $"OCPI {line.Version}")}, not OCPI {Version}!");

            if (SendGate is not null)
            {

                String? keptBack;

                try
                {
                    keptBack = SendGate(line, Action, Payload);
                }
                catch (Exception e)
                {
                    keptBack = $"whether it may be sent could not be asked: {e.Message}";
                }

                if (keptBack is not null)
                    return OCPIMessageResult.Error(OCPIFrameErrors.SecurityError,
                                                   $"'{Action}' was not sent to '{Destination}': {keptBack}");

            }

            var requestId  = node.NextRequestId.ToString();
            var answer     = new TaskCompletionSource<OCPIMessageResult>(TaskCreationOptions.RunContinuationsAsynchronously);

            pending[requestId] = new Pending(line.FarEnd, answer);

            try
            {

                var sent = await line.Send(
                                     new OCPIRequestFrame(requestId, Action, Payload),
                                     EventTrackingId ?? EventTracking_Id.New,
                                     CancellationToken
                                 ).ConfigureAwait(false);

                if (sent.Result != SentMessageResults.Success)
                    return OCPIMessageResult.Error(OCPIFrameErrors.TransmissionFailed,
                                                   $"The request could not be sent to '{Destination}': {sent.Result}{(sent.Exception is null ? "" : $", {sent.Exception.Message}")}");

                try
                {
                    return await answer.Task.WaitAsync(RequestTimeout ?? this.RequestTimeout, CancellationToken).ConfigureAwait(false);
                }
                catch (TimeoutException)
                {
                    return OCPIMessageResult.Error(OCPIFrameErrors.Timeout,
                                                   $"'{Destination}' did not answer within {(RequestTimeout ?? this.RequestTimeout).TotalSeconds} seconds!");
                }

            }
            finally
            {
                pending.TryRemove(requestId, out _);
            }

        }

        #endregion


        #region (internal) Wire(...) / Unwire(Transport)

        internal void Wire(WWCPWebSocketServer Server)
        {

            OnWebSocketServerJSONMessageReceivedDelegate json = (timestamp, server, connection, messageTimestamp, eventTrackingId, sourceNodeId, message, cancellationToken) =>
                Receive(LineOf(Server, connection, sourceNodeId), message, eventTrackingId, cancellationToken);

            OnWebSocketServerCBORMessageReceivedDelegate cbor = (timestamp, server, connection, messageTimestamp, eventTrackingId, sourceNodeId, message, cancellationToken) =>
                ReceiveCBOR(LineOf(Server, connection, sourceNodeId), message, eventTrackingId, cancellationToken);

            if (!wired.TryAdd(Server, () => {
                                          Server.OnJSONMessageReceived2 -= json;
                                          Server.OnCBORMessageReceived2 -= cbor;
                                      }))
                return;

            // Which subprotocols have CBOR in their binary frames is for OCPI to say.
            Server.SubprotocolIsCBOR = OCPIWireNames.IsCBOR;

            Server.OnJSONMessageReceived2 += json;
            Server.OnCBORMessageReceived2 += cbor;

        }

        internal void Wire(WWCPWebSocketClient Client)
        {

            OnWebSocketClientJSONMessageReceivedDelegate json = (timestamp, client, connection, eventTrackingId, messageTimestamp, sourceNodeId, message, cancellationToken) =>
                Receive(LineOf(Client, connection, sourceNodeId), message, eventTrackingId, cancellationToken);

            OnWebSocketClientCBORMessageReceivedDelegate cbor = (timestamp, client, connection, eventTrackingId, messageTimestamp, sourceNodeId, message, cancellationToken) =>
                ReceiveCBOR(LineOf(Client, connection, sourceNodeId), message, eventTrackingId, cancellationToken);

            if (!wired.TryAdd(Client, () => {
                                          Client.OnJSONMessageReceived -= json;
                                          Client.OnCBORMessageReceived -= cbor;
                                      }))
                return;

            // Which subprotocols have CBOR in their binary frames is for OCPI to say.
            Client.SubprotocolIsCBOR = OCPIWireNames.IsCBOR;

            Client.OnJSONMessageReceived += json;
            Client.OnCBORMessageReceived += cbor;

        }

        internal void Wire(WWCPSshServer Server)
        {

            OnWWCPJSONMessageReceivedDelegate json = (timestamp, transport, connection, messageTimestamp, eventTrackingId, sourceNodeId, message, cancellationToken) =>
                Receive(LineOf(Server, connection, sourceNodeId), message, eventTrackingId, cancellationToken);

            OnWWCPCBORMessageReceivedDelegate cbor = (timestamp, transport, connection, messageTimestamp, eventTrackingId, sourceNodeId, message, cancellationToken) =>
                ReceiveCBOR(LineOf(Server, connection, sourceNodeId), message, eventTrackingId, cancellationToken);

            if (!wired.TryAdd(Server, () => {
                                          Server.OnJSONMessageReceived -= json;
                                          Server.OnCBORMessageReceived -= cbor;
                                      }))
                return;

            // Which subprotocols have CBOR in their binary frames is for OCPI to say.
            Server.SubprotocolIsCBOR = OCPIWireNames.IsCBOR;

            Server.OnJSONMessageReceived += json;
            Server.OnCBORMessageReceived += cbor;

        }

        internal void Wire(WWCPSshClient Client)
        {

            OnWWCPJSONMessageReceivedDelegate json = (timestamp, transport, connection, messageTimestamp, eventTrackingId, sourceNodeId, message, cancellationToken) =>
                Receive(LineOf(Client, connection, sourceNodeId), message, eventTrackingId, cancellationToken);

            OnWWCPCBORMessageReceivedDelegate cbor = (timestamp, transport, connection, messageTimestamp, eventTrackingId, sourceNodeId, message, cancellationToken) =>
                ReceiveCBOR(LineOf(Client, connection, sourceNodeId), message, eventTrackingId, cancellationToken);

            if (!wired.TryAdd(Client, () => {
                                          Client.OnJSONMessageReceived -= json;
                                          Client.OnCBORMessageReceived -= cbor;
                                      }))
                return;

            // Which subprotocols have CBOR in their binary frames is for OCPI to say.
            Client.SubprotocolIsCBOR = OCPIWireNames.IsCBOR;

            Client.OnJSONMessageReceived += json;
            Client.OnCBORMessageReceived += cbor;

        }

        /// <summary>
        /// A transport the node let go of, or handed on to another node: what
        /// comes over it is no longer heard here. Requests sent over it and
        /// still waiting run into their timeout - unless the far end answers
        /// over another line.
        /// </summary>
        /// <param name="Transport">A WebSocket server or client, an SSH server or client.</param>
        /// <returns>Whether it was wired.</returns>
        internal Boolean Unwire(Object Transport)
        {

            if (!wired.TryRemove(Transport, out var unwire))
                return false;

            unwire();

            return true;

        }

        #endregion

        #region (private) LineOf(...)

        private static OCPIMessageLine LineOf(WWCPWebSocketServer        Server,
                                              WebSocketServerConnection  Connection,
                                              NetworkingNode_Id          FarEnd)

            => new (FarEnd,
                    Connection.Subprotocol,
                    Server,
                    Connection,
                    (message, eventTrackingId, cancellationToken) => Server.SendJSONMessage  (Connection, message, Timestamp.Now, eventTrackingId, cancellationToken),
                    (message, eventTrackingId, cancellationToken) => Server.SendBinaryMessage(Connection, message, Timestamp.Now, eventTrackingId, cancellationToken));

        private static OCPIMessageLine LineOf(WWCPWebSocketClient        Client,
                                              WebSocketClientConnection  Connection,
                                              NetworkingNode_Id          FarEnd)

            => new (FarEnd,
                    Connection.Subprotocol,
                    Client,
                    Connection,
                    (message, eventTrackingId, cancellationToken) => Client.SendJSONMessage  (message, Timestamp.Now, eventTrackingId, cancellationToken),
                    (message, eventTrackingId, cancellationToken) => Client.SendBinaryMessage(message, Timestamp.Now, eventTrackingId, cancellationToken));

        private static OCPIMessageLine LineOf(WWCPSshServer       Server,
                                              IMessageConnection  Connection,
                                              NetworkingNode_Id   FarEnd)

            => new (FarEnd,
                    Connection.Subprotocol,
                    Server,
                    Connection,
                    (message, eventTrackingId, cancellationToken) => Server.SendJSONMessage  (Connection, message, Timestamp.Now, eventTrackingId, cancellationToken),
                    (message, eventTrackingId, cancellationToken) => Server.SendBinaryMessage(Connection, message, Timestamp.Now, eventTrackingId, cancellationToken));

        private static OCPIMessageLine LineOf(WWCPSshClient       Client,
                                              IMessageConnection  Connection,
                                              NetworkingNode_Id   FarEnd)

            => new (FarEnd,
                    Connection.Subprotocol,
                    Client,
                    Connection,
                    (message, eventTrackingId, cancellationToken) => Client.SendJSONMessage  (message, Timestamp.Now, eventTrackingId, cancellationToken),
                    (message, eventTrackingId, cancellationToken) => Client.SendBinaryMessage(message, Timestamp.Now, eventTrackingId, cancellationToken));

        #endregion

        #region (private) Receive(Line, Message, EventTrackingId, CancellationToken)

        private Task ReceiveCBOR(OCPIMessageLine    Line,
                                 CBORValue          Message,
                                 EventTracking_Id   EventTrackingId,
                                 CancellationToken  CancellationToken)
        {

            JToken json;

            try
            {
                json = CBORJSON.ToJSON(Message);
            }
            catch (Exception e)
            {
                Problem(Line, $"A CBOR frame could not be read as JSON: {e.Message}");
                return Task.CompletedTask;
            }

            if (json is not JArray frame)
            {
                Problem(Line, "A CBOR frame that is no array was ignored.");
                return Task.CompletedTask;
            }

            return Receive(Line, frame, EventTrackingId, CancellationToken);

        }

        private Task Receive(OCPIMessageLine    Line,
                             JArray             Message,
                             EventTracking_Id   EventTrackingId,
                             CancellationToken  CancellationToken)
        {

            if (!OCPIFrame.TryParse(Message, out var frame, out var id, out var error))
            {

                // A request whose id could be read is told why; anything else
                // is not answered at all - an answer to an answer would be
                // answered in turn.
                if (id is not null &&
                    Message.Count > 0 &&
                    Message[0].Type == JTokenType.Integer &&
                    Message[0].Value<Int32>() == (Int32) OCPIFrameTypes.Request)
                {
                    return Reply(Line, new OCPIErrorFrame(id, OCPIFrameErrors.FormationViolation, error, []), EventTrackingId);
                }

                Problem(Line, $"A frame was ignored: {error}");
                return Task.CompletedTask;

            }

            switch (frame)
            {

                case OCPIRequestFrame request:

                    // Answered off the line, so that a handler which asks the far
                    // end something in turn does not wait for an answer that only
                    // this very line could read.
                    _ = Task.Run(() => Answer(Line, request, EventTrackingId), CancellationToken.None);
                    return Task.CompletedTask;

                case OCPIResponseFrame response:
                    Complete(Line, response.Id, OCPIMessageResult.Answer(response.Payload));
                    return Task.CompletedTask;

                case OCPIErrorFrame errorFrame:
                    Complete(Line, errorFrame.Id, OCPIMessageResult.Error(errorFrame.ErrorCode, errorFrame.Description, errorFrame.Details));
                    return Task.CompletedTask;

                default:
                    return Task.CompletedTask;

            }

        }

        #endregion

        #region (private) HandlerOf(Line, Request, out Action, out Handler, out Error)

        /// <summary>
        /// What answers a request: by the name of its action, which may say its
        /// namespace and its version as well.
        /// </summary>
        /// <remarks>
        /// Without a namespace, a missing version is that of the line. With one it
        /// is not: then the version has to be clear. A line carries the actions of
        /// its own version alone, as the party at its other end is known in that
        /// version - what is asked of another one is not implemented here.
        /// </remarks>
        /// <param name="Line">The line the request came over.</param>
        /// <param name="Request">The request.</param>
        /// <param name="Action">The name of the action alone.</param>
        /// <param name="Handler">What answers it.</param>
        /// <param name="Error">Why nothing does.</param>
        private Boolean HandlerOf(OCPIMessageLine                               Line,
                                  OCPIRequestFrame                              Request,
                                  out String                                    Action,
                                  [NotNullWhen(true)]  out OCPIRequestHandler?  Handler,
                                  [NotNullWhen(false)] out OCPIErrorFrame?      Error)
        {

            var name       = OCPIActionName.Parse(Request.Action);
            var versions   = name.IsOfOCPI
                                 ? handlers.Keys.Where  (handled => handled.Action == name.Action).
                                                 Select (handled => handled.Version).
                                                 OrderBy(version => version, StringComparer.Ordinal).
                                                 ToArray()
                                 : [];

            Action         = name.Action;
            Handler        = null;
            Error          = null;

            JObject Versions()
                => versions.Length > 0
                       ? new JObject(new JProperty("versions", new JArray(versions)))
                       : [];

            if (Line.Version is null)
            {
                Error = new OCPIErrorFrame(Request.Id,
                                           OCPIFrameErrors.NotImplemented,
                                           $"There is no action '{Request.Action}' in no version of OCPI here!",
                                           []);
                return false;
            }

            if (name.Namespace is not null &&
                name.Version   is     null &&
                versions.Length > 1)
            {
                Error = new OCPIErrorFrame(Request.Id,
                                           OCPIFrameErrors.AmbiguousAction,
                                           $"'{Request.Action}' exists in more than one version!",
                                           Versions());
                return false;
            }

            var version    = name.Version ??
                                 (name.Namespace is null
                                      ? Line.Version
                                      : versions.SingleOrDefault());

            if (name.IsOfOCPI           &&
                version == Line.Version &&
                handlers.TryGetValue((version, name.Action), out var handler))
            {
                Handler = handler;
                return true;
            }

            Error = new OCPIErrorFrame(Request.Id,
                                       OCPIFrameErrors.NotImplemented,
                                       $"There is no action '{Request.Action}' in OCPI {Line.Version} here!",
                                       Versions());
            return false;

        }

        #endregion

        #region (private) Answer(Line, Request, EventTrackingId)

        private async Task Answer(OCPIMessageLine    Line,
                                  OCPIRequestFrame   Request,
                                  EventTracking_Id   EventTrackingId)
        {

            OCPIFrame reply;

            try
            {

                if (!HandlerOf(Line, Request, out var action, out var handler, out var error))
                    reply = error;

                else if (RequestGate?.Invoke(Line, action, Request.Payload) is String refused)
                {
                    reply = new OCPIErrorFrame(Request.Id,
                                               OCPIFrameErrors.SecurityError,
                                               refused,
                                               []);
                }

                else
                {

                    OCPIParty? party = null;

                    if (PartyOf is not null &&
                        (party = PartyOf(Line)) is null &&
                        !AnswerNoParty)
                    {
                        reply = new OCPIErrorFrame(Request.Id,
                                                   OCPIFrameErrors.SecurityError,
                                                   $"'{Line.FarEnd}' is no party OCPI is spoken with here!",
                                                   []);
                    }

                    else
                        reply = (await handler(
                                           new OCPIIncomingRequest(
                                               Line,
                                               party,
                                               Request.Id,
                                               action,
                                               Request.Payload,
                                               EventTrackingId
                                           ),
                                           CancellationToken.None
                                       ).ConfigureAwait(false)).FrameFor(Request.Id);

                }

            }
            catch (Exception e)
            {

                Problem(Line, $"'{Request.Action}' failed: {e.Message}");

                reply = new OCPIErrorFrame(Request.Id,
                                           OCPIFrameErrors.InternalError,
                                           $"'{Request.Action}' could not be answered!",
                                           []);

            }

            await Reply(Line, reply, EventTrackingId).ConfigureAwait(false);

        }

        #endregion

        #region (private) Reply(Line, Frame, EventTrackingId)

        private async Task Reply(OCPIMessageLine   Line,
                                 OCPIFrame         Frame,
                                 EventTracking_Id  EventTrackingId)
        {
            try
            {

                var sent = await Line.Send(Frame, EventTrackingId).ConfigureAwait(false);

                if (sent.Result != SentMessageResults.Success)
                    Problem(Line, $"The answer to '{Frame.Id}' could not be sent: {sent.Result}");

            }
            catch (Exception e)
            {
                Problem(Line, $"The answer to '{Frame.Id}' could not be sent: {e.Message}");
            }
        }

        #endregion

        #region (private) Complete(Line, RequestId, Result)

        private void Complete(OCPIMessageLine    Line,
                              String             RequestId,
                              OCPIMessageResult  Result)
        {

            // Only from where the request went: an id is a counter, and another
            // far end can not answer for the one that was asked.
            if (pending.TryGetValue(RequestId, out var waiting) &&
                waiting.FarEnd == Line.FarEnd &&
                pending.TryRemove(RequestId, out _))
            {
                waiting.Answer.TrySetResult(Result);
                return;
            }

            Problem(Line, $"An answer to '{RequestId}', which is no request waiting for one from there, was ignored.");

        }

        #endregion

        #region (private) Problem(Line, Problem)

        private void Problem(OCPIMessageLine  Line,
                             String           Problem)
        {
            try
            {
                OnProblem?.Invoke(Line, Problem);
            }
            catch
            { }
        }

        #endregion

    }

}
