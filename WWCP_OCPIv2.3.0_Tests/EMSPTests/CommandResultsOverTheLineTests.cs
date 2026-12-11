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

using System.Net;
using System.Net.Sockets;

using NUnit.Framework;

using org.GraphDefined.Vanaheimr.Illias;
using org.GraphDefined.Vanaheimr.Hermod;
using org.GraphDefined.Vanaheimr.Hermod.HTTP;

using cloud.charging.open.protocols.OCPI;
using cloud.charging.open.protocols.OCPI.Transport;
using cloud.charging.open.protocols.WWCP.WebSockets;
using cloud.charging.open.protocols.WWCP.NetworkingNode;

#endregion

namespace cloud.charging.open.protocols.OCPIv2_3_0.UnitTests.EMSPTests
{

    /// <summary>
    /// A command of EMSP #1 sent to the CPO over the line of a node - the
    /// message UnlockConnector -, and its result coming back the same way,
    /// as the message CommandResult.
    /// </summary>
    /// <remarks>
    /// The node of EMSP #1 listens for WebSockets; the node of the CPO and
    /// that of a second CPO connect to it.
    /// </remarks>
    [TestFixture]
    public class CommandResultsOverTheLineTests : ANodeTests
    {

        #region Data

        private static readonly NetworkingNode_Id  emspNodeId     = NetworkingNode_Id.Parse("emsp-01");
        private static readonly NetworkingNode_Id  cpo1NodeId     = NetworkingNode_Id.Parse("cpo-01");
        private static readonly NetworkingNode_Id  cpo2NodeId     = NetworkingNode_Id.Parse("cpo-02");

        private static readonly OCPIParty          emspParty      = new (Party_Idv3.From(CountryCode.Parse("DE"), Party_Id.Parse("GDF")), Role.EMSP);
        private static readonly OCPIParty          cpo1Party      = new (Party_Idv3.From(CountryCode.Parse("DE"), Party_Id.Parse("GEF")), Role.CPO);
        private static readonly OCPIParty          cpo2Party      = new (Party_Idv3.From(CountryCode.Parse("DE"), Party_Id.Parse("CP2")), Role.CPO);

        private static readonly Location_Id        locationId     = Location_Id. Parse("LOC0001");
        private static readonly EVSE_UId           evseUId        = EVSE_UId.    Parse("DE*GEF*E*LOC0001*1");
        private static readonly Connector_Id       connectorId    = Connector_Id.Parse("1");

        private readonly List<Func<Task>>          stops          = [];

        #endregion

        #region StopTheNodes()

        [TearDown]
        public async Task StopTheNodes()
        {

            foreach (var stop in Enumerable.Reverse(stops))
            {
                try
                {
                    await stop();
                }
                catch
                { }
            }

            stops.Clear();

        }

        #endregion


        #region TheResultComesFromTheNodeTheCommandWentToAlone()

        /// <summary>
        /// EMSP #1 sends the CPO a command over its line: a result a second
        /// CPO sends for it is refused as one of an unknown command and not
        /// kept, and the result of the CPO is.
        /// </summary>
        [Test]
        public async Task TheResultComesFromTheNodeTheCommandWentToAlone()
        {

            var (emspNode, cpo1Node, cpo2Node) = await ThreeNodes();

            var cpoAnswers = new TaskCompletionSource<CommandResult>(TaskCreationOptions.RunContinuationsAsynchronously);

            cpoCPOAPI!.OnUnlockConnectorCommand += (remotePartyId, from, to, command) => cpoAnswers.Task;

            cpoCPOAPI.     AnswerCommandsOverTheLine      (cpo1Node.Messaging);
            emsp1EMSPAPI!. AnswerCommandResultsOverTheLine(emspNode.Messaging);

            var commandId  = Command_Id.NewRandom();

            var response   = await emsp1EMSPAPI.UnlockConnectorOverTheLine(emspNode.Messaging,
                                                                           cpo1NodeId,
                                                                           locationId,
                                                                           evseUId,
                                                                           connectorId,
                                                                           commandId);

            Assert.That(response.Data?.Result, Is.EqualTo(CommandResponseTypes.ACCEPTED), $"The CPO did not accept the command: {response.ErrorCode} {response.Description}");

            // While the CPO is still at it, a second CPO says how it went.
            var forged     = await cpo2Node.Messaging.SendCommandResult(emspNodeId,
                                                                        commandId,
                                                                        new CommandResult(CommandResultTypes.FAILED));

            var unknown    = await cpo1Node.Messaging.SendCommandResult(emspNodeId,
                                                                        Command_Id.NewRandom(),
                                                                        new CommandResult(CommandResultTypes.ACCEPTED));

            Assert.Multiple(() => {
                Assert.That(forged. ErrorCode,                                       Is.EqualTo(OCPIFrameErrors.NotFound), $"EMSP #1 took a result from the second CPO: {forged.Description}");
                Assert.That(unknown.ErrorCode,                                       Is.EqualTo(OCPIFrameErrors.NotFound), $"EMSP #1 took a result of a command it never sent: {unknown.Description}");
                Assert.That(emsp1CommonAPI!.CommandValueStore[commandId].Result,     Is.Null,                              "EMSP #1 kept a result not from the CPO.");
            });

            cpoAnswers.SetResult(new CommandResult(CommandResultTypes.ACCEPTED));

            await Until(() => emsp1CommonAPI.CommandValueStore[commandId].Result is not null, "The result of the CPO coming back");

            Assert.That(emsp1CommonAPI.CommandValueStore[commandId].Result?.Result, Is.EqualTo(CommandResultTypes.ACCEPTED), "EMSP #1 did not keep the result of the CPO.");

        }

        #endregion


        #region (private) ThreeNodes()

        /// <summary>
        /// The node of EMSP #1, listening for WebSockets of OCPI 2.3.0, and the
        /// nodes of the CPO and of a second CPO, connected to it - each says
        /// which party the far end of its lines is.
        /// </summary>
        private async Task<(OCPINetworkingNode EMSP, OCPINetworkingNode CPO1, OCPINetworkingNode CPO2)> ThreeNodes()
        {

            var emspNode  = new OCPINetworkingNode(emspNodeId);
            var cpo1Node  = new OCPINetworkingNode(cpo1NodeId);
            var cpo2Node  = new OCPINetworkingNode(cpo2NodeId);

            emspNode.Messaging.PartyOf  = line => line.FarEnd == cpo1NodeId ? cpo1Party
                                                : line.FarEnd == cpo2NodeId ? cpo2Party
                                                : null;
            cpo1Node.Messaging.PartyOf  = line => line.FarEnd == emspNodeId ? emspParty : null;
            cpo2Node.Messaging.PartyOf  = line => line.FarEnd == emspNodeId ? emspParty : null;

            IPPort port = default;

            for (var attempt = 1; ; attempt++)
            {

                port = FreePort();

                var server = emspNode.AttachWebSocketServer(
                                 IPAddress:              IPv4Address.Localhost,
                                 TCPPort:                port,
                                 RequireAuthentication:  false,
                                 SecWebSocketProtocols:  OCPIWireNames.SubprotocolsOf("2.3.0")
                             );

                try
                {
                    await server.Start();
                }
                catch (Exception) when (attempt < 5)
                {
                    continue;
                }

                stops.Add(() => server.Stop());
                break;

            }

            foreach (var (node, nodeId) in new[] { (cpo1Node, cpo1NodeId), (cpo2Node, cpo2NodeId) })
            {

                var client = new WWCPWebSocketClient(
                                 node,
                                 URL.Parse($"ws://127.0.0.1:{port}/{nodeId}"),
                                 SecWebSocketProtocols:  [ "ocpi2.3.0" ],
                                 DisableWebSocketPings:  true
                             );

                stops.Add(() => client.Close());

                var connected = await node.ConnectWebSocketClient(client, emspNodeId);

                Assert.That(connected.HTTPStatusCode.Code, Is.EqualTo(101), $"{nodeId} could not connect to the node of EMSP #1.");

                await Until(() => emspNode.Messaging.LineTo(nodeId) is not null, $"The node of EMSP #1 routing the line of {nodeId}");

            }

            return (emspNode, cpo1Node, cpo2Node);

        }

        #endregion

        #region (private) FreePort() / Until(Condition, What)

        private static IPPort FreePort()
        {

            var listener = new TcpListener(System.Net.IPAddress.Loopback, 0);

            listener.Start();

            var port = IPPort.Parse((UInt16) ((IPEndPoint) listener.LocalEndpoint).Port);

            listener.Stop();

            return port;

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

    }

}
