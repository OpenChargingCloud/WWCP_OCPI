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
using cloud.charging.open.protocols.WWCP.NetworkingNode;
using cloud.charging.open.protocols.WWCP.Node;
using cloud.charging.open.protocols.WWCP.Node.Connections;

#endregion

namespace cloud.charging.open.protocols.OCPI.Node
{

    /// <summary>
    /// The connections of roaming partners of a node, and the lines of OCPI
    /// over them: which OCPI party a connection is of, and by which name its
    /// line is reached - the same at a roaming hub and at a CSMS.
    /// </summary>
    public static class OCPIPartnerLines
    {

        #region PartyOf(Connection)

        /// <summary>
        /// The OCPI party a connection of a roaming partner is of: the name the
        /// partner comes under - of one that comes in -, or the node it leads
        /// to - of one the node makes -, read as the party: "DE-GEF", "DE*GEF"
        /// or "DEGEF", of the role its type says, CPO or EMSP. Null, where that
        /// name is no party.
        /// </summary>
        /// <param name="Connection">A connection of a roaming partner.</param>
        public static OCPIParty? PartyOf(ConnectionEntry Connection)
        {

            var role = Connection.ConnectionType == ConnectionType.CPO   ? Role.CPO
                     : Connection.ConnectionType == ConnectionType.EMSP  ? Role.EMSP
                     : (Role?) null;

            var said = Connection.Inbound
                           ? Connection.InboundName
                           : Connection.RemoteNodeId;

            var name = new String([.. (said ?? "").Where(character => character is not ('-' or '*' or '_' or ' '))]).ToUpperInvariant();

            return role.HasValue && Party_Idv3.TryParse(name, out var partyId)
                       ? new OCPIParty(partyId, role.Value)
                       : null;

        }

        #endregion

        #region DestinationOf(Messaging, Connection)

        /// <summary>
        /// The name the line of OCPI over a connection is reached by: the name
        /// the partner came under, of one that comes in and is connected under
        /// it - or else the node it leads to.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of the node.</param>
        /// <param name="Connection">A connection of a roaming partner.</param>
        public static NetworkingNode_Id DestinationOf(OCPIMessaging    Messaging,
                                                      ConnectionEntry  Connection)

            => Connection.Inbound &&
               Connection.InboundName is String inboundName &&
               NetworkingNode_Id.TryParse(inboundName, out var cameUnder) &&
               Messaging.LineTo(cameUnder) is not null
                   ? cameUnder
                   : WWCPNode.NextHopOf(Connection);

        #endregion

        #region LineTo(Messaging, Connections, Party, Version)

        /// <summary>
        /// The line of OCPI to a roaming partner, of the given version, over a
        /// WebSocket or SSH - and the name it is reached by -, or null where the
        /// partner is not connected so.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of the node.</param>
        /// <param name="Connections">The connections of the node.</param>
        /// <param name="Party">The OCPI party of the partner.</param>
        /// <param name="Version">The version of OCPI: "2.2.1".</param>
        public static (NetworkingNode_Id Destination, OCPIMessageLine Line)? LineTo(OCPIMessaging                 Messaging,
                                                                                    IEnumerable<ConnectionEntry>  Connections,
                                                                                    Party_Idv3                    Party,
                                                                                    String                        Version)
        {

            foreach (var connection in Connections)
            {

                if (connection.OCPIVersion != Version ||
                    PartyOf(connection)?.Id != Party)
                {
                    continue;
                }

                var destination = DestinationOf(Messaging, connection);

                if (Messaging.LineTo(destination) is OCPIMessageLine line &&
                    line.Version == Version)
                {
                    return (destination, line);
                }

            }

            return null;

        }

        #endregion

    }

}
