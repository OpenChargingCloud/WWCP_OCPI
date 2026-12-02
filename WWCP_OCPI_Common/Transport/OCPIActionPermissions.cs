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

using cloud.charging.open.protocols.WWCP;

#endregion

namespace cloud.charging.open.protocols.OCPI.Transport
{

    /// <summary>
    /// What each action of OCPI over a WebSocket or SSH needs, as
    /// "resource:operation" - read, edit, run -, the way the role model of a
    /// node and the signer roles of signed messages write it: what the
    /// permissions of a rights profile of a login allow at a node (round 2b of
    /// Node-Connections-Concept.md), as <see cref="OCPIMessaging.RequestGate"/>
    /// and <see cref="OCPIMessaging.SendGate"/> ask them.
    /// </summary>
    /// <remarks>
    /// The same in every version of OCPI that has the action: an action means
    /// the same wherever it is.
    /// </remarks>
    public static class OCPIActionPermissions
    {

        /// <summary>
        /// Every action of OCPI over the line, and what it needs.
        /// </summary>
        public static IReadOnlyList<ActionPermission> All { get; } = [

            // HubClientInfo, 2.2.1 and 2.3.0: the list of who is on the hub is
            // read, and a party is told of another.
            ActionPermission.Needs("GetClientInfos",  "hubclientinfo:read"),
            ActionPermission.Needs("PutClientInfo",   "hubclientinfo:edit"),

            // Tokens, 2.2.1 and 2.3.0: a CPO asks an EMSP whether a token may charge
            // now - real-time authorization, which changes nothing there.
            ActionPermission.Needs("AuthorizeToken",  "tokens:read"),

            // Locations, 2.3.0: a CPO sends an EMSP a location, whole, and what
            // changed at one of its EVSEs.
            ActionPermission.Needs("PutLocation",     "locations:edit"),
            ActionPermission.Needs("PatchEVSE",       "locations:edit"),

            // Commands, 2.3.0: an EMSP asks a CPO to unlock a connector, and the
            // CPO tells it how the command went.
            ActionPermission.Needs("UnlockConnector", "commands:run"),
            ActionPermission.Needs("CommandResult",   "commands:edit")

        ];

    }

}
