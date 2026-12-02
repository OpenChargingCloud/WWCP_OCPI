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

using cloud.charging.open.protocols.OCPI.Transport;
using cloud.charging.open.protocols.WWCP.Node.Logins;
using cloud.charging.open.protocols.WWCP.Node.Serving;
using cloud.charging.open.protocols.WWCP.Node.Connections;

#endregion

namespace cloud.charging.open.protocols.OCPI.Node
{

    /// <summary>
    /// OCPI as a protocol of a node's message server: its versions over a
    /// WebSocket each, the SSH subsystem beside them, the networking node they
    /// are attached to, and what each action needs - the same at a roaming
    /// hub, at an EMSP and at a CSMS that hosts it on its station port, so
    /// that each of them says only which versions, of which networking node,
    /// and with which presets of rights.
    /// </summary>
    public static class OCPIMessageServer
    {

        /// <summary>
        /// What the protocol is called, at the door and on the pages.
        /// </summary>
        public const String Name = "OCPI";


        #region Versions(Labels)

        /// <summary>
        /// Of the given versions those OCPI goes over a WebSocket or SSH in,
        /// in the order given.
        /// </summary>
        /// <param name="Labels">The versions a node speaks: "2.1.1", "2.2.1", ...</param>
        public static IReadOnlyList<String> Versions(IEnumerable<String> Labels)

            => [.. Labels.Where(OCPIWireNames.Versions.Contains).Distinct()];

        #endregion

        #region Protocol(NetworkingNode, Versions, Presets = null, PeerPresets = null)

        /// <summary>
        /// OCPI as the protocol of a message server of a node.
        /// </summary>
        /// <param name="NetworkingNode">The networking node of OCPI its servers are attached to, now.</param>
        /// <param name="Versions">The versions the node speaks; only those OCPI goes over a WebSocket or SSH in are served (see <see cref="Versions(IEnumerable{String})"/>).</param>
        /// <param name="Presets">The rights profiles the node brings for whoever connects - "readOnly", say -; "full" every protocol has.</param>
        /// <param name="PeerPresets">The rights profiles the node brings for its peers of OCPI - those it dials, and those let in as inbound connections -: one per role but Custom, "peer.observer" and so on, and any other a peer may be given by its name. Their rights are read with the same catalogue as those of the logins.</param>
        public static MessageServerProtocol Protocol(Func<OCPINetworkingNode>        NetworkingNode,
                                                     IEnumerable<String>             Versions,
                                                     IReadOnlyList<RightsProfile>?   Presets       = null,
                                                     IReadOnlyList<RightsProfile>?   PeerPresets   = null)

            => new (
                   Name:                   Name,
                   Use:                    ConnectionUse.OCPI,
                   Versions:               OCPIMessageServer.Versions(Versions),
                   SubprotocolsOf:         OCPIWireNames.SubprotocolsOf,
                   Offer:                  connection => OCPIWireNames.Offer(connection.OCPIVersion ?? "", connection.Encoding),
                   SshSubsystem:           OCPIWireNames.SshSubsystem,
                   NetworkingNode:         NetworkingNode,
                   AttachWebSocketServer:  (version, settings) => NetworkingNode().AttachWebSocketServer(
                                                                      HTTPServiceName:             settings.HTTPServiceName,
                                                                      IPAddress:                   settings.Address,
                                                                      TCPPort:                     settings.TCPPort,
                                                                      Description:                 settings.Description,
                                                                      // The door decides: whoever has a
                                                                      // certificate has no password to send.
                                                                      RequireAuthentication:       false,
                                                                      SecWebSocketProtocols:       settings.SecWebSocketProtocols,
                                                                      ClientCertificateValidator:  settings.ClientCertificateValidator,
                                                                      ClientCertificateRequired:   settings.ClientCertificateRequired,
                                                                      CheckCertificateRevocation:  settings.CheckCertificateRevocation
                                                                  ),
                   AttachSshServer:        version => NetworkingNode().AttachSshServer(version),
                   Actions:                OCPIActionPermissions.All,
                   Presets:                Presets,
                   PeerPresets:            PeerPresets
               );

        #endregion

    }

}
