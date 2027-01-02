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

using System.Net;
using System.Net.Sockets;
using System.Collections.Concurrent;

using NUnit.Framework;

using Newtonsoft.Json.Linq;

using org.GraphDefined.Vanaheimr.Illias;
using org.GraphDefined.Vanaheimr.Hermod;
using org.GraphDefined.Vanaheimr.Hermod.HTTP;
using org.GraphDefined.Vanaheimr.Hermod.SSH;
using org.GraphDefined.Vanaheimr.Hermod.SSH.Client;
using org.GraphDefined.Vanaheimr.Hermod.SSH.Server;
using org.GraphDefined.Vanaheimr.Hermod.Messaging;
using org.GraphDefined.Vanaheimr.Hermod.WebSocket;

using cloud.charging.open.protocols.WWCP.SSH;
using cloud.charging.open.protocols.WWCP.WebSockets;
using cloud.charging.open.protocols.WWCP.NetworkingNode;
using cloud.charging.open.protocols.OCPI.Transport;

using V2_2_1 = cloud.charging.open.protocols.OCPIv2_2_1;
using V2_3_0 = cloud.charging.open.protocols.OCPIv2_3_0;

#endregion

namespace cloud.charging.open.protocols.OCPI.UnitTests.Transport
{

    /// <summary>
    /// OCPI as messages between two networking nodes of OCPI: a hub, which a
    /// CPO connects to over a WebSocket - as JSON and as CBOR - or over SSH,
    /// and the HubClientInfo module between them in both directions.
    /// </summary>
    [TestFixture]
    public class OCPIMessagingTests
    {

        #region Data

        private static readonly NetworkingNode_Id  HubId      = NetworkingNode_Id.Parse("DE-HUB");
        private static readonly NetworkingNode_Id  CPOLogin   = NetworkingNode_Id.Parse("cpo-01");

        private static readonly OCPIParty          CPOParty   = new (Party_Idv3.Parse("DEGEF"), Role.CPO);
        private static readonly OCPIParty          HubParty   = new (Party_Idv3.Parse("DEHUB"), Role.HUB);

        private readonly ISshHostKey               hostKey    = SshHostKey.GenerateEd25519();
        private readonly ISshHostKey               cpoKey     = SshHostKey.GenerateEd25519();

        private readonly List<Func<Task>>          cleanUps   = [];

        #endregion

        #region TearDown()

        [TearDown]
        public async Task TearDown()
        {

            foreach (var cleanUp in Enumerable.Reverse(cleanUps))
            {
                try
                {
                    await cleanUp();
                }
                catch
                { }
            }

            cleanUps.Clear();

        }

        #endregion


        #region (private) Helpers

        private static OCPINetworkingNode Node(NetworkingNode_Id Id)

            => new (Id);

        private static IPPort FreePort()
        {
            var listener = new TcpListener(System.Net.IPAddress.Loopback, 0);
            listener.Start();
            var port = ((IPEndPoint) listener.LocalEndpoint).Port;
            listener.Stop();
            return IPPort.Parse((UInt16) port);
        }

        /// <summary>
        /// A hub listening for WebSockets of the given version, and a CPO
        /// connected to it - offering the given subprotocols.
        /// </summary>
        private async Task<(OCPINetworkingNode Hub, OCPINetworkingNode CPO)> OverAWebSocket(String               Version,
                                                                                           IEnumerable<String>  Offer)
        {

            var hub  = Node(HubId);
            var cpo  = Node(CPOLogin);

            for (var attempt = 1; ; attempt++)
            {

                var port    = FreePort();
                var server  = hub.AttachWebSocketServer(
                                  IPAddress:              IPv4Address.Localhost,
                                  TCPPort:                port,
                                  RequireAuthentication:  false,
                                  SecWebSocketProtocols:  OCPIWireNames.SubprotocolsOf(Version)
                              );

                try
                {
                    await server.Start();
                }
                catch (Exception) when (attempt < 5)
                {
                    continue;
                }

                cleanUps.Add(() => server.Stop());

                var client = new WWCPWebSocketClient(
                                 cpo,
                                 URL.Parse($"ws://127.0.0.1:{port}/{CPOLogin}"),
                                 SecWebSocketProtocols:  Offer,
                                 DisableWebSocketPings:  true
                             );

                cleanUps.Add(() => client.Close());

                var response = await cpo.ConnectWebSocketClient(client, HubId);

                Assert.That(response.HTTPStatusCode.Code, Is.EqualTo(101), "The CPO could not connect to the hub.");

                break;

            }

            await Until(() => hub.Messaging.LineTo(CPOLogin) is not null, "The hub routes the CPO's line");

            return (hub, cpo);

        }

        /// <summary>
        /// A hub serving the SSH subsystem of OCPI of the given version, and a
        /// CPO connected to it.
        /// </summary>
        private async Task<(OCPINetworkingNode Hub, OCPINetworkingNode CPO)> OverSSH(String    Version,
                                                                                    Boolean   CBOR    = false,
                                                                                    String[]?  Offer   = null)
        {

            var hub        = Node(HubId);
            var cpo        = Node(CPOLogin);
            var sshServer  = hub.AttachSshServer(Version);

            SshServer? listener = null;
            IPPort     port     = default;

            for (var attempt = 1; listener is null; attempt++)
            {

                port = FreePort();

                var server = new SshServer(new SshServerOptions {
                                 HostKeys       = [ hostKey ],
                                 Authenticator  = SshUserAuthenticator.ForAuthorizedKeys(cpoKey.PublicKeyBlob),
                                 Subsystems     = (session, name, ct) => ValueTask.FromResult(name == OCPIWireNames.SshSubsystem ? sshServer.Handler : null)
                             });

                try
                {
                    await server.StartAsync(new IPSocket(IPv4Address.Localhost, port), CancellationToken.None);
                    listener = server;
                }
                catch (Exception) when (attempt < 5)
                {
                    await server.DisposeAsync();
                }

            }

            cleanUps.Add(async () => await listener.DisposeAsync());

            var client = new WWCPSshClient(
                             cpo,
                             new SshMessageClientOptions {
                                 Host          = "127.0.0.1",
                                 Port          = port,
                                 Ssh           = new SSHClientOptions {
                                                     Username       = User_Id.Parse(CPOLogin.ToString()),
                                                     VerifyHostKey  = blob => blob.AsSpan().SequenceEqual(hostKey.PublicKeyBlob),
                                                     Credentials    = [ cpoKey ]
                                                 },
                                 Subsystem     = OCPIWireNames.SshSubsystem,
                                 Subprotocols  = Offer ?? [ CBOR ? OCPIWireNames.CBOROf(Version) : OCPIWireNames.SubprotocolOf(Version) ]
                             }
                         );

            cleanUps.Add(() => client.Close(MessageCloseCode.NormalClosure, "The test is over."));

            await cpo.ConnectSshClient(client, HubId);

            await Until(() => hub.Messaging.LineTo(CPOLogin) is not null, "The hub routes the CPO's line");

            return (hub, cpo);

        }

        /// <summary>
        /// Who is on the hub, as it says it: three parties, whose status
        /// changed one after the other.
        /// </summary>
        private static IEnumerable<V2_3_0.ClientInfo> ClientInfos_2_3_0()

            => [
                   new (CountryCode.Parse("DE"), Party_Id.Parse("GEF"), Role.CPO,  V2_3_0.ConnectionStatus.CONNECTED, DateTimeOffset.Parse("2026-11-30T10:00:00Z")),
                   new (CountryCode.Parse("DE"), Party_Id.Parse("EMP"), Role.EMSP, V2_3_0.ConnectionStatus.OFFLINE,   DateTimeOffset.Parse("2026-11-30T11:00:00Z")),
                   new (CountryCode.Parse("NL"), Party_Id.Parse("ABC"), Role.CPO,  V2_3_0.ConnectionStatus.PLANNED,   DateTimeOffset.Parse("2026-11-30T12:00:00Z"))
               ];

        private static IEnumerable<V2_2_1.ClientInfo> ClientInfos_2_2_1()

            => [
                   new (CountryCode.Parse("DE"), Party_Id.Parse("GEF"), Role.CPO,  V2_2_1.ConnectionStatus.CONNECTED, DateTimeOffset.Parse("2026-11-30T10:00:00Z")),
                   new (CountryCode.Parse("DE"), Party_Id.Parse("EMP"), Role.EMSP, V2_2_1.ConnectionStatus.OFFLINE,   DateTimeOffset.Parse("2026-11-30T11:00:00Z"))
               ];

        /// <summary>
        /// The hub answers whom it knows, to the CPO only, and the CPO takes
        /// what the hub says, from the hub only.
        /// </summary>
        private static ConcurrentQueue<(OCPIIncomingRequest, V2_3_0.ClientInfo)> Serve_2_3_0(OCPINetworkingNode Hub, OCPINetworkingNode CPO)
        {

            var told = new ConcurrentQueue<(OCPIIncomingRequest, V2_3_0.ClientInfo)>();

            Hub.Messaging.PartyOf = line => line.FarEnd == CPOLogin ? CPOParty : null;
            V2_3_0.HubClientInfoMessages.OnGetClientInfos(Hub.Messaging, (request, cancellationToken) => Task.FromResult(ClientInfos_2_3_0()));

            CPO.Messaging.PartyOf = line => line.FarEnd == HubId ? HubParty : null;
            V2_3_0.HubClientInfoMessages.OnPutClientInfo(CPO.Messaging, (request, clientInfo, cancellationToken) => {
                told.Enqueue((request, clientInfo));
                return Task.FromResult(OCPIReply.Answer());
            });

            return told;

        }

        private static async Task Until(Func<Boolean> Condition, String What)
        {

            var until = DateTimeOffset.UtcNow + TimeSpan.FromSeconds(10);

            while (DateTimeOffset.UtcNow < until)
            {
                if (Condition())
                    return;
                await Task.Delay(20);
            }

            Assert.That(Condition(), Is.True, $"{What} did not happen within 10 s.");

        }

        #endregion


        #region Frames_RoundTrip()

        [Test]
        public void Frames_RoundTrip()
        {

            var request   = new OCPIRequestFrame ("901", "PutClientInfo", new JObject(new JProperty("a", 1)));
            var response  = new OCPIResponseFrame("901", []);
            var error     = new OCPIErrorFrame   ("901", OCPIFrameErrors.NotImplemented, "No such action!", []);

            Assert.That(request. ToJSON().ToString(Newtonsoft.Json.Formatting.None), Is.EqualTo("[2,\"901\",\"PutClientInfo\",{\"a\":1}]"));
            Assert.That(response.ToJSON().ToString(Newtonsoft.Json.Formatting.None), Is.EqualTo("[3,\"901\",{}]"));
            Assert.That(error.   ToJSON().ToString(Newtonsoft.Json.Formatting.None), Is.EqualTo("[4,\"901\",\"NotImplemented\",\"No such action!\",{}]"));

            foreach (var frame in new OCPIFrame[] { request, response, error })
            {
                Assert.That(OCPIFrame.TryParse(frame.ToJSON(), out var parsed, out var id, out var problem), Is.True, problem);
                Assert.That(parsed!.ToJSON().ToString(), Is.EqualTo(frame.ToJSON().ToString()));
                Assert.That(id, Is.EqualTo("901"));
            }

        }

        #endregion

        #region Frames_Refused()

        [Test]
        public void Frames_Refused()
        {

            // Read so far as to have an id: a request may be told why.
            Assert.That(OCPIFrame.TryParse(JArray.Parse("[2,\"7\",\"PutClientInfo\",[]]"), out _, out var id, out _), Is.False);
            Assert.That(id, Is.EqualTo("7"));

            Assert.That(OCPIFrame.TryParse(JArray.Parse("[2,\"7\",\"\",{}]"),          out _, out _,  out _), Is.False, "An empty action");
            Assert.That(OCPIFrame.TryParse(JArray.Parse("[3,\"7\"]"),                   out _, out _,  out _), Is.False, "A response without a payload");
            Assert.That(OCPIFrame.TryParse(JArray.Parse("[4,\"7\",\"X\",\"Y\"]"),       out _, out _,  out _), Is.False, "An error without details");
            Assert.That(OCPIFrame.TryParse(JArray.Parse("[5,\"7\",{}]"),                out _, out _,  out _), Is.False, "No such type");
            Assert.That(OCPIFrame.TryParse(JArray.Parse("[2,7,\"A\",{}]"),              out _, out var noId, out _), Is.False, "An id that is no text");
            Assert.That(noId, Is.Null);

        }

        #endregion


        #region OverAWebSocket_ThePartyAsksTheHub()

        [Test]
        public async Task OverAWebSocket_ThePartyAsksTheHub()
        {

            var (hub, cpo) = await OverAWebSocket("2.3.0", [ "ocpi2.3.0" ]);

            Serve_2_3_0(hub, cpo);

            var all = await V2_3_0.HubClientInfoMessages.SendGetClientInfos(cpo.Messaging, HubId);

            Assert.That(all.IsAnswer,            Is.True, all.ToString());
            Assert.That(all.Data!.TotalCount,    Is.EqualTo(3));
            Assert.That(all.Data. Items.Count,   Is.EqualTo(3));

            // The window, then the page of it.
            var page = await V2_3_0.HubClientInfoMessages.SendGetClientInfos(cpo.Messaging, HubId,
                                                                             From:    DateTimeOffset.Parse("2026-11-30T10:30:00Z"),
                                                                             Offset:  1,
                                                                             Limit:   5);

            Assert.That(page.IsAnswer,                            Is.True, page.ToString());
            Assert.That(page.Data!.TotalCount,                    Is.EqualTo(2));
            Assert.That(page.Data. Items.Single().PartyId.ToString(), Is.EqualTo("ABC"));

        }

        #endregion

        #region OverAWebSocket_TheHubTellsTheParty()

        [Test]
        public async Task OverAWebSocket_TheHubTellsTheParty()
        {

            var (hub, cpo)  = await OverAWebSocket("2.3.0", [ "ocpi2.3.0" ]);
            var told        = Serve_2_3_0(hub, cpo);

            var result      = await V2_3_0.HubClientInfoMessages.SendPutClientInfo(hub.Messaging, CPOLogin, ClientInfos_2_3_0().Last());

            Assert.That(result.IsAnswer, Is.True, result.ToString());
            Assert.That(told.Count,      Is.EqualTo(1));

            var (request, clientInfo) = told.Single();

            Assert.That(clientInfo.PartyId.ToString(),  Is.EqualTo("ABC"));
            Assert.That(clientInfo.Status,              Is.EqualTo(V2_3_0.ConnectionStatus.PLANNED));
            Assert.That(request.Party,                  Is.EqualTo(HubParty), "Who said it is the party of the login of the line.");
            Assert.That(request.Line.IsCBOR,            Is.False);

        }

        #endregion

        #region OverAWebSocket_AsCBOR()

        [Test]
        public async Task OverAWebSocket_AsCBOR()
        {

            var (hub, cpo)  = await OverAWebSocket("2.3.0", [ "ocpi2.3.0cbor" ]);
            var told        = Serve_2_3_0(hub, cpo);

            Assert.That(cpo.Messaging.LineTo(HubId)!.IsCBOR, Is.True, "The line agreed on CBOR.");

            var all         = await V2_3_0.HubClientInfoMessages.SendGetClientInfos(cpo.Messaging, HubId);

            Assert.That(all.IsAnswer,          Is.True, all.ToString());
            Assert.That(all.Data!.TotalCount,  Is.EqualTo(3));
            Assert.That(all.Data. Items.Select(clientInfo => clientInfo.LastUpdated),
                        Is.EqualTo(ClientInfos_2_3_0().Select(clientInfo => clientInfo.LastUpdated)),
                        "The moments come back as they went.");

            var result      = await V2_3_0.HubClientInfoMessages.SendPutClientInfo(hub.Messaging, CPOLogin, ClientInfos_2_3_0().First());

            Assert.That(result.IsAnswer,            Is.True, result.ToString());
            Assert.That(told.Single().Item1.Line.IsCBOR, Is.True);

        }

        #endregion

        #region OverSSH_BothWays(CBOR)

        [TestCase(false)]
        [TestCase(true)]
        public async Task OverSSH_BothWays(Boolean CBOR)
        {

            var (hub, cpo)  = await OverSSH("2.2.1", CBOR);

            Assert.That(cpo.Messaging.LineTo(HubId)!.IsCBOR, Is.EqualTo(CBOR));
            var told        = new ConcurrentQueue<V2_2_1.ClientInfo>();

            hub.Messaging.PartyOf = line => line.FarEnd == CPOLogin ? CPOParty : null;
            V2_2_1.HubClientInfoMessages.OnGetClientInfos(hub.Messaging, (request, cancellationToken) => Task.FromResult(ClientInfos_2_2_1()));

            cpo.Messaging.PartyOf = line => line.FarEnd == HubId ? HubParty : null;
            V2_2_1.HubClientInfoMessages.OnPutClientInfo(cpo.Messaging, (request, clientInfo, cancellationToken) => {
                told.Enqueue(clientInfo);
                return Task.FromResult(OCPIReply.Answer());
            });

            var all = await V2_2_1.HubClientInfoMessages.SendGetClientInfos(cpo.Messaging, HubId);

            Assert.That(all.IsAnswer,          Is.True, all.ToString());
            Assert.That(all.Data!.TotalCount,  Is.EqualTo(2));

            var result = await V2_2_1.HubClientInfoMessages.SendPutClientInfo(hub.Messaging, CPOLogin, ClientInfos_2_2_1().Last());

            Assert.That(result.IsAnswer,                     Is.True, result.ToString());
            Assert.That(told.Single().PartyId.ToString(),    Is.EqualTo("EMP"));

        }

        #endregion


        #region NoSuchAction_NotImplemented()

        [Test]
        public async Task NoSuchAction_NotImplemented()
        {

            var (hub, cpo) = await OverAWebSocket("2.3.0", [ "ocpi2.3.0" ]);

            // The hub answers nothing at all.
            var result = await V2_3_0.HubClientInfoMessages.SendGetClientInfos(cpo.Messaging, HubId);

            Assert.That(result.IsAnswer,   Is.False);
            Assert.That(result.ErrorCode,  Is.EqualTo(OCPIFrameErrors.NotImplemented));

        }

        #endregion

        #region AClientInfoFromTheFuture_IsRefused(MinutesAhead, Taken)

        [TestCase( 4, true)]
        [TestCase(10, false)]
        public async Task AClientInfoFromTheFuture_IsRefused(Int32 MinutesAhead, Boolean Taken)
        {

            var (hub, cpo)  = await OverAWebSocket("2.3.0", [ "ocpi2.3.0" ]);
            var told        = Serve_2_3_0(hub, cpo);
            var clientInfo  = ClientInfos_2_3_0().First().ToJSON();

            clientInfo["last_updated"] = (DateTimeOffset.UtcNow + TimeSpan.FromMinutes(MinutesAhead)).ToISO8601();

            var result      = await hub.Messaging.SendRequest(CPOLogin, "2.3.0", "PutClientInfo", clientInfo);

            Assert.That(result.ErrorCode,  Is.EqualTo(Taken ? null : OCPIFrameErrors.FormationViolation), result.ToString());
            Assert.That(told.Count,        Is.EqualTo(Taken ? 1 : 0));

        }

        #endregion

        #region AnActionThatNamesItsVersion_IsTheSameAction(Action)

        [TestCase("GetClientInfos")]
        [TestCase("GetClientInfos.v2.3.0")]
        [TestCase("ocpi.GetClientInfos.v2.3.0")]
        [TestCase("ocpi.GetClientInfos")]
        public async Task AnActionThatNamesItsVersion_IsTheSameAction(String Action)
        {

            var (hub, cpo)  = await OverAWebSocket("2.3.0", [ "ocpi2.3.0" ]);
            var asked       = new ConcurrentQueue<String>();

            Serve_2_3_0(hub, cpo);

            hub.Messaging.RequestGate = (line, action, payload) => {
                asked.Enqueue(action);
                return null;
            };

            var result = await cpo.Messaging.SendRequest(HubId, "2.3.0", Action, []);

            Assert.That(result.IsAnswer,  Is.True, result.ToString());
            Assert.That(asked,            Is.EqualTo(new[] { "GetClientInfos" }), "The rights are those of the action, however it is written.");

            // And nobody gets past a rule by writing it in another way.
            hub.Messaging.RequestGate = (line, action, payload) => action == "GetClientInfos" ? "Not for you!" : null;

            Assert.That((await cpo.Messaging.SendRequest(HubId, "2.3.0", Action, [])).ErrorCode,
                        Is.EqualTo(OCPIFrameErrors.SecurityError));

        }

        #endregion

        #region AnActionOfAnother_NotImplemented(Action, Versions)

        [TestCase("GetClientInfos.v2.2.1",         "2.3.0")]
        [TestCase("ocpi.GetClientInfos.v9.9",      "2.3.0")]
        [TestCase("getclientinfos.v2.3.0",         null)]
        [TestCase("nltnm.GetClientInfos.v2.3.0",   null)]
        [TestCase("ocpp.GetClientInfos.v2.3.0",    null)]
        public async Task AnActionOfAnother_NotImplemented(String Action, String? Versions)
        {

            var (hub, cpo) = await OverAWebSocket("2.3.0", [ "ocpi2.3.0" ]);

            Serve_2_3_0(hub, cpo);

            var result = await cpo.Messaging.SendRequest(HubId, "2.3.0", Action, []);

            Assert.That(result.ErrorCode,                                              Is.EqualTo(OCPIFrameErrors.NotImplemented));
            Assert.That(result.Details?["versions"]?.Single().Value<String>(),         Is.EqualTo(Versions), "In which versions it is there.");

        }

        #endregion

        #region AnActionInTwoVersions_IsAmbiguous_WhereItNamesTheNamespaceAlone()

        [Test]
        public async Task AnActionInTwoVersions_IsAmbiguous_WhereItNamesTheNamespaceAlone()
        {

            var (hub, cpo) = await OverAWebSocket("2.3.0", [ "ocpi2.3.0" ]);

            Serve_2_3_0(hub, cpo);
            V2_2_1.HubClientInfoMessages.OnGetClientInfos(hub.Messaging, (request, cancellationToken) => Task.FromResult(ClientInfos_2_2_1()));

            var ambiguous = await cpo.Messaging.SendRequest(HubId, "2.3.0", "ocpi.GetClientInfos", []);

            Assert.That(ambiguous.ErrorCode,                                           Is.EqualTo(OCPIFrameErrors.AmbiguousAction));
            Assert.That(ambiguous.Details?["versions"]?.Select(version => version.Value<String>()),
                                                                                       Is.EqualTo(new[] { "2.2.1", "2.3.0" }));

            // Without a namespace the version is that of the line.
            var clear     = await cpo.Messaging.SendRequest(HubId, "2.3.0", "GetClientInfos", []);

            Assert.That(clear.Payload?["total_count"]?.Value<Int32>(),                 Is.EqualTo(3), clear.ToString());

        }

        #endregion

        #region OverSSH_AClientWithoutASubprotocol_IsRefused()

        [Test]
        public async Task OverSSH_AClientWithoutASubprotocol_IsRefused()
        {

            var refused = await Assert.ThrowsAsync<SshMessageRefusedException>(() => OverSSH("2.3.0", Offer: []));

            Assert.That(refused!.Code, Is.EqualTo(SshMessageRefusal.UnsupportedSubprotocol));

        }

        #endregion

        #region OverAWebSocket_AServerWithoutASubprotocol_IsLeft()

        [Test]
        public async Task OverAWebSocket_AServerWithoutASubprotocol_IsLeft()
        {

            var cpo     = Node(CPOLogin);
            var server  = new WebSocketServer(HTTPPort: IPPort.Zero, RequireAuthentication: false, AutoStart: true);

            cleanUps.Add(() => server.Shutdown(Wait: true));

            var client  = new WWCPWebSocketClient(cpo,
                                                  URL.Parse($"ws://127.0.0.1:{server.IPPort}/{CPOLogin}"),
                                                  SecWebSocketProtocols:  [ "ocpi2.3.0" ],
                                                  DisableWebSocketPings:  true);

            cleanUps.Add(() => client.Close());

            var closed  = new TaskCompletionSource<WebSocketFrame.ClosingStatusCode>(TaskCreationOptions.RunContinuationsAsynchronously);

            server.OnCloseMessageReceived += (timestamp, webSocketServer, connection, frame, eventTrackingId, statusCode, reason, cancellationToken) => {
                closed.TrySetResult(statusCode);
                return Task.CompletedTask;
            };

            await cpo.ConnectWebSocketClient(client, HubId);

            Assert.That(await closed.Task.WaitAsync(TimeSpan.FromSeconds(10)),  Is.EqualTo(WebSocketFrame.ClosingStatusCode.ProtocolError));
            Assert.That(cpo.Messaging.LineTo(HubId),                            Is.Null, "There is no line of OCPI.");

        }

        #endregion

        #region AnotherVersion_NotSent()

        [Test]
        public async Task AnotherVersion_NotSent()
        {

            var (hub, cpo) = await OverAWebSocket("2.3.0", [ "ocpi2.3.0" ]);

            Serve_2_3_0(hub, cpo);

            var result = await V2_2_1.HubClientInfoMessages.SendGetClientInfos(cpo.Messaging, HubId);

            Assert.That(result.ErrorCode, Is.EqualTo(OCPIFrameErrors.WrongVersion),
                        "A request of 2.2.1 does not go over a line of 2.3.0.");

        }

        #endregion

        #region NoParty_Refused()

        [Test]
        public async Task NoParty_Refused()
        {

            var (hub, cpo) = await OverAWebSocket("2.3.0", [ "ocpi2.3.0" ]);

            Serve_2_3_0(hub, cpo);

            // The login of the line is of no party the hub speaks OCPI with.
            hub.Messaging.PartyOf = line => null;

            var result = await V2_3_0.HubClientInfoMessages.SendGetClientInfos(cpo.Messaging, HubId);

            Assert.That(result.ErrorCode, Is.EqualTo(OCPIFrameErrors.SecurityError));

        }

        #endregion

        #region NoParty_HandedOn_WhereTheNodeSaysSo()

        /// <summary>
        /// A node may answer a line of no party all the same: a message that says
        /// itself whose it is reaches its handler, without one.
        /// </summary>
        [Test]
        public async Task NoParty_HandedOn_WhereTheNodeSaysSo()
        {

            var (hub, cpo)  = await OverAWebSocket("2.3.0", [ "ocpi2.3.0" ]);
            var asked       = new ConcurrentQueue<OCPIParty?>();

            hub.Messaging.PartyOf        = line => null;
            hub.Messaging.AnswerNoParty  = true;

            V2_3_0.TokenAuthorizationMessages.OnAuthorizeToken(hub.Messaging, (request, authorizeToken, cancellationToken) => {
                asked.Enqueue(request.Party);
                return Task.FromResult(OCPIReply.Answer());
            });

            var answer = await cpo.Messaging.SendRequest(HubId, "2.3.0", "AuthorizeToken", new JObject(new JProperty("token_uid", "012345678")));

            Assert.Multiple(() => {
                Assert.That(answer.ErrorCode, Is.Null, answer.Description);
                Assert.That(asked,            Is.EqualTo(new OCPIParty?[] { null }));
            });

        }

        #endregion

        #region PutClientInfo_OnlyFromAHub()

        [Test]
        public async Task PutClientInfo_OnlyFromAHub()
        {

            var (hub, cpo)  = await OverAWebSocket("2.3.0", [ "ocpi2.3.0" ]);
            var told        = Serve_2_3_0(hub, cpo);

            // What the CPO takes for the hub is an EMSP.
            cpo.Messaging.PartyOf = line => new OCPIParty(Party_Idv3.Parse("DEEMP"), Role.EMSP);

            var result = await V2_3_0.HubClientInfoMessages.SendPutClientInfo(hub.Messaging, CPOLogin, ClientInfos_2_3_0().First());

            Assert.That(result.ErrorCode, Is.EqualTo(OCPIFrameErrors.SecurityError));
            Assert.That(told,             Is.Empty);

        }

        #endregion

        #region BadPayload_FormationViolation()

        [Test]
        public async Task BadPayload_FormationViolation()
        {

            var (hub, cpo) = await OverAWebSocket("2.3.0", [ "ocpi2.3.0" ]);

            Serve_2_3_0(hub, cpo);

            var result = await cpo.Messaging.SendRequest(HubId, "2.3.0", V2_3_0.HubClientInfoMessages.GetClientInfos,
                                                         new JObject(new JProperty("limit", -1)));

            Assert.That(result.ErrorCode, Is.EqualTo(OCPIFrameErrors.FormationViolation), result.ToString());

            var put = await hub.Messaging.SendRequest(CPOLogin, "2.3.0", V2_3_0.HubClientInfoMessages.PutClientInfo,
                                                      new JObject(new JProperty("party_id", "GEF")));

            Assert.That(put.ErrorCode, Is.EqualTo(OCPIFrameErrors.FormationViolation), put.ToString());

        }

        #endregion

        #region HandlerFails_InternalError()

        [Test]
        public async Task HandlerFails_InternalError()
        {

            var (hub, cpo)  = await OverAWebSocket("2.3.0", [ "ocpi2.3.0" ]);
            var problems    = new ConcurrentQueue<String>();

            hub.Messaging.OnProblem += (line, problem) => problems.Enqueue(problem);
            V2_3_0.HubClientInfoMessages.OnGetClientInfos(hub.Messaging, (request, cancellationToken) => throw new InvalidOperationException("Broken!"));

            var result = await V2_3_0.HubClientInfoMessages.SendGetClientInfos(cpo.Messaging, HubId);

            Assert.That(result.ErrorCode,  Is.EqualTo(OCPIFrameErrors.InternalError));
            Assert.That(result.Description, Does.Not.Contain("Broken"), "What failed inside is not told the far end.");
            Assert.That(problems.Single(), Does.Contain("Broken"));

        }

        #endregion

        #region NobodyThere_Unreachable()

        [Test]
        public async Task NobodyThere_Unreachable()
        {

            var hub     = Node(HubId);

            var result  = await V2_3_0.HubClientInfoMessages.SendPutClientInfo(hub.Messaging, CPOLogin, ClientInfos_2_3_0().First());

            Assert.That(result.ErrorCode, Is.EqualTo(OCPIFrameErrors.Unreachable));

        }

        #endregion

        #region TheCatalogue_HasEveryActionOverTheLine()

        /// <summary>
        /// Every action OCPI over the line answers, in every version, is in the
        /// catalogue of what an action needs - or no rights profile but "*" and
        /// its name could ever allow it.
        /// </summary>
        [Test]
        public void TheCatalogue_HasEveryActionOverTheLine()
        {

            var node = Node(HubId);

            V2_2_1.HubClientInfoMessages.OnGetClientInfos(node.Messaging, (request, cancellationToken) => Task.FromResult(ClientInfos_2_2_1()));
            V2_2_1.HubClientInfoMessages.OnPutClientInfo (node.Messaging, (request, clientInfo, cancellationToken) => Task.FromResult(OCPIReply.Answer()));
            V2_3_0.HubClientInfoMessages.OnGetClientInfos(node.Messaging, (request, cancellationToken) => Task.FromResult(ClientInfos_2_3_0()));
            V2_3_0.HubClientInfoMessages.OnPutClientInfo (node.Messaging, (request, clientInfo, cancellationToken) => Task.FromResult(OCPIReply.Answer()));
            V2_2_1.TokenAuthorizationMessages.OnAuthorizeToken(node.Messaging, (request, authorizeToken, cancellationToken) => Task.FromResult(OCPIReply.Answer()));
            V2_3_0.TokenAuthorizationMessages.OnAuthorizeToken(node.Messaging, (request, authorizeToken, cancellationToken) => Task.FromResult(OCPIReply.Answer()));
            V2_3_0.LocationMessages. OnGetLocations            (node.Messaging, (request, cancellationToken) => Task.FromResult<IEnumerable<V2_3_0.Location>>([]));
            V2_3_0.LocationMessages. OnGetLocation             (node.Messaging, (request, asked, cancellationToken) => Task.FromResult(OCPIReply.Answer()));
            V2_3_0.LocationMessages. OnGetEVSE                 (node.Messaging, (request, asked, cancellationToken) => Task.FromResult(OCPIReply.Answer()));
            V2_3_0.LocationMessages. OnGetConnector            (node.Messaging, (request, asked, cancellationToken) => Task.FromResult(OCPIReply.Answer()));
            V2_3_0.LocationMessages. OnPutLocation             (node.Messaging, (request, asked, cancellationToken) => Task.FromResult(OCPIReply.Answer()));
            V2_3_0.LocationMessages. OnPutEVSE                 (node.Messaging, (request, asked, cancellationToken) => Task.FromResult(OCPIReply.Answer()));
            V2_3_0.LocationMessages. OnPutConnector            (node.Messaging, (request, asked, cancellationToken) => Task.FromResult(OCPIReply.Answer()));
            V2_3_0.LocationMessages. OnPatchLocation           (node.Messaging, (request, asked, cancellationToken) => Task.FromResult(OCPIReply.Answer()));
            V2_3_0.LocationMessages. OnPatchEVSE               (node.Messaging, (request, asked, cancellationToken) => Task.FromResult(OCPIReply.Answer()));
            V2_3_0.LocationMessages. OnPatchConnector          (node.Messaging, (request, asked, cancellationToken) => Task.FromResult(OCPIReply.Answer()));
            V2_3_0.SessionMessages.  OnGetSessions             (node.Messaging, (request, cancellationToken) => Task.FromResult<IEnumerable<V2_3_0.Session>>([]));
            V2_3_0.SessionMessages.  OnGetSession              (node.Messaging, (request, asked, cancellationToken) => Task.FromResult(OCPIReply.Answer()));
            V2_3_0.SessionMessages.  OnPutSession              (node.Messaging, (request, asked, cancellationToken) => Task.FromResult(OCPIReply.Answer()));
            V2_3_0.SessionMessages.  OnPatchSession            (node.Messaging, (request, asked, cancellationToken) => Task.FromResult(OCPIReply.Answer()));
            V2_3_0.SessionMessages.  OnSetChargingPreferences  (node.Messaging, (request, asked, cancellationToken) => Task.FromResult(OCPIReply.Answer()));
            V2_3_0.CDRMessages.      OnGetCDRs                 (node.Messaging, (request, cancellationToken) => Task.FromResult<IEnumerable<V2_3_0.CDR>>([]));
            V2_3_0.CDRMessages.      OnGetCDR                  (node.Messaging, (request, asked, cancellationToken) => Task.FromResult(OCPIReply.Answer()));
            V2_3_0.CDRMessages.      OnPostCDR                 (node.Messaging, (request, asked, cancellationToken) => Task.FromResult(OCPIReply.Answer()));
            V2_3_0.TariffMessages.   OnGetTariffs              (node.Messaging, (request, cancellationToken) => Task.FromResult<IEnumerable<V2_3_0.Tariff>>([]));
            V2_3_0.TariffMessages.   OnGetTariff               (node.Messaging, (request, asked, cancellationToken) => Task.FromResult(OCPIReply.Answer()));
            V2_3_0.TariffMessages.   OnPutTariff               (node.Messaging, (request, asked, cancellationToken) => Task.FromResult(OCPIReply.Answer()));
            V2_3_0.TariffMessages.   OnDeleteTariff            (node.Messaging, (request, asked, cancellationToken) => Task.FromResult(OCPIReply.Answer()));
            V2_3_0.TokenMessages.    OnGetTokens               (node.Messaging, (request, cancellationToken) => Task.FromResult<IEnumerable<V2_3_0.Token>>([]));
            V2_3_0.TokenMessages.    OnGetToken                (node.Messaging, (request, asked, cancellationToken) => Task.FromResult(OCPIReply.Answer()));
            V2_3_0.TokenMessages.    OnPutToken                (node.Messaging, (request, asked, cancellationToken) => Task.FromResult(OCPIReply.Answer()));
            V2_3_0.TokenMessages.    OnPatchToken              (node.Messaging, (request, asked, cancellationToken) => Task.FromResult(OCPIReply.Answer()));
            V2_3_0.CommandMessages.  OnStartSession            (node.Messaging, (request, asked, cancellationToken) => Task.FromResult(OCPIReply.Answer()));
            V2_3_0.CommandMessages.  OnStopSession             (node.Messaging, (request, asked, cancellationToken) => Task.FromResult(OCPIReply.Answer()));
            V2_3_0.CommandMessages.  OnReserveNow              (node.Messaging, (request, asked, cancellationToken) => Task.FromResult(OCPIReply.Answer()));
            V2_3_0.CommandMessages.  OnCancelReservation       (node.Messaging, (request, asked, cancellationToken) => Task.FromResult(OCPIReply.Answer()));
            V2_3_0.CommandMessages.  OnUnlockConnector         (node.Messaging, (request, asked, cancellationToken) => Task.FromResult(OCPIReply.Answer()));
            V2_3_0.CommandMessages.  OnCommandResult           (node.Messaging, (request, asked, cancellationToken) => Task.FromResult(OCPIReply.Answer()));

            var known = OCPIActionPermissions.All.Select(permission => permission.Action).ToHashSet(StringComparer.Ordinal);

            Assert.Multiple(() => {

                Assert.That(node.Messaging.Actions.Select(action => action.Action).Distinct().Where(action => !known.Contains(action)),
                            Is.Empty);

                // And nothing is in it that no node answers.
                Assert.That(known.Except(node.Messaging.Actions.Select(action => action.Action)),
                            Is.Empty);

            });

        }

        #endregion

        #region TheRequestGate_RefusesWithASecurityError_AndTheHandlerIsNotAsked(SSH)

        /// <summary>
        /// A request the gate refuses - the rights of the login of the line, at
        /// a node - is answered with a SecurityError and its reason, and never
        /// reaches its handler; the gate is asked with the line, which knows its
        /// connection, the action and what it asks with.
        /// </summary>
        [TestCase(false)]
        [TestCase(true)]
        public async Task TheRequestGate_RefusesWithASecurityError_AndTheHandlerIsNotAsked(Boolean SSH)
        {

            var (hub, cpo)  = SSH
                                  ? await OverSSH       ("2.3.0")
                                  : await OverAWebSocket("2.3.0", [ "ocpi2.3.0" ]);

            var asked       = 0;
            var gated       = new ConcurrentQueue<(OCPIMessageLine Line, String Action, JObject Payload)>();

            hub.Messaging.PartyOf      = line => line.FarEnd == CPOLogin ? CPOParty : null;
            hub.Messaging.RequestGate  = (line, action, payload) => {
                                             gated.Enqueue((line, action, payload));
                                             return action == "GetClientInfos" ? "the login may not read the client infos" : null;
                                         };

            V2_3_0.HubClientInfoMessages.OnGetClientInfos(hub.Messaging, (request, cancellationToken) => {
                Interlocked.Increment(ref asked);
                return Task.FromResult(ClientInfos_2_3_0());
            });

            var result      = await V2_3_0.HubClientInfoMessages.SendGetClientInfos(cpo.Messaging, HubId);

            Assert.Multiple(() => {
                Assert.That(result.ErrorCode,                       Is.EqualTo(OCPIFrameErrors.SecurityError));
                Assert.That(result.Description,                     Does.Contain("may not read the client infos"));
                Assert.That(asked,                                  Is.Zero, "The handler was asked what the gate refused.");
                Assert.That(gated.Single().Action,                  Is.EqualTo("GetClientInfos"));
                Assert.That(gated.Single().Line.Connection,         Is.Not.Null);
                Assert.That(gated.Single().Line.Connection.Role,    Is.EqualTo(ConnectionRole.Server));
            });

        }

        #endregion

        #region TheSendGate_KeepsARequestBack(Throws)

        /// <summary>
        /// A request the send gate keeps back - or whose gate throws - is not
        /// sent, and the sender is answered with a SecurityError.
        /// </summary>
        [TestCase(false)]
        [TestCase(true)]
        public async Task TheSendGate_KeepsARequestBack(Boolean Throws)
        {

            var (hub, cpo)  = await OverAWebSocket("2.3.0", [ "ocpi2.3.0" ]);
            var told        = Serve_2_3_0(hub, cpo);

            hub.Messaging.SendGate = (line, action, payload) => Throws
                                                                    ? throw new InvalidOperationException("no rights to ask")
                                                                    : $"{line.FarEnd} may not be sent {action}";

            var result      = await V2_3_0.HubClientInfoMessages.SendPutClientInfo(hub.Messaging, CPOLogin, ClientInfos_2_3_0().Last());

            Assert.Multiple(() => {
                Assert.That(result.ErrorCode,    Is.EqualTo(OCPIFrameErrors.SecurityError));
                Assert.That(result.Description,  Does.Contain(Throws ? "no rights to ask" : "may not be sent PutClientInfo"));
                Assert.That(told,                Is.Empty, "What the gate kept back was sent.");
            });

        }

        #endregion

        #region ADetachedServer_IsHeardNoLonger(SSH)

        /// <summary>
        /// A server detached from the node - to be handed on to another one - is
        /// heard by its messaging no longer: what comes over it is answered by
        /// nobody here.
        /// </summary>
        [TestCase(false)]
        [TestCase(true)]
        public async Task ADetachedServer_IsHeardNoLonger(Boolean SSH)
        {

            var (hub, cpo)  = SSH
                                  ? await OverSSH       ("2.3.0")
                                  : await OverAWebSocket("2.3.0", [ "ocpi2.3.0" ]);

            var asked       = 0;

            hub.Messaging.PartyOf = line => line.FarEnd == CPOLogin ? CPOParty : null;
            V2_3_0.HubClientInfoMessages.OnGetClientInfos(hub.Messaging, (request, cancellationToken) => {
                Interlocked.Increment(ref asked);
                return Task.FromResult(ClientInfos_2_3_0());
            });

            var before      = await V2_3_0.HubClientInfoMessages.SendGetClientInfos(cpo.Messaging, HubId);

            Assert.That(before.IsAnswer, Is.True, before.ToString());

            var transport   = hub.Messaging.LineTo(CPOLogin)!.Transport;

            Assert.That(SSH
                            ? hub.DetachSshServer      ((WWCPSshServer)        transport)
                            : hub.DetachWebSocketServer((IWWCPWebSocketServer) transport),
                        Is.True);

            var after       = await V2_3_0.HubClientInfoMessages.SendGetClientInfos(cpo.Messaging, HubId,
                                                                                    RequestTimeout: TimeSpan.FromMilliseconds(500));

            Assert.Multiple(() => {
                Assert.That(after.IsAnswer,  Is.False, after.ToString());
                Assert.That(asked,           Is.EqualTo(1), "the hub was asked over a server it no longer has");
            });

        }

        #endregion

        #region NoAnswer_Timeout()

        [Test]
        public async Task NoAnswer_Timeout()
        {

            var (hub, cpo) = await OverAWebSocket("2.3.0", [ "ocpi2.3.0" ]);

            // A handler that never finishes: the hub waits no longer than it was told to.
            var never = new TaskCompletionSource<OCPIReply>();
            V2_3_0.HubClientInfoMessages.OnPutClientInfo(cpo.Messaging, (request, clientInfo, cancellationToken) => never.Task);

            var result = await V2_3_0.HubClientInfoMessages.SendPutClientInfo(hub.Messaging, CPOLogin, ClientInfos_2_3_0().First(),
                                                                              RequestTimeout: TimeSpan.FromMilliseconds(300));

            Assert.That(result.ErrorCode, Is.EqualTo(OCPIFrameErrors.Timeout));

        }

        #endregion

    }

}
