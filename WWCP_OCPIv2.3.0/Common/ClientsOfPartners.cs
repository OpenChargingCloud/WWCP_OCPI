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

#endregion

namespace cloud.charging.open.protocols.OCPIv2_3_0
{

    /// <summary>
    /// The HTTP clients kept for roaming partners, each only for as long as what
    /// its partner is reached with stays the same.
    /// </summary>
    /// <remarks>
    /// A client is made of the versions URL and the token its partner had then,
    /// and keeps them. A partner that was removed, or that handed out another
    /// token or URL since, would still be called with the old ones. A client
    /// that is let go is not closed: what it is asking right now is answered.
    /// </remarks>
    internal static class ClientsOfPartners
    {

        #region (private) IsFor(Client, RemoteParty)

        /// <summary>
        /// Whether a client was made of what the partner is reached with now. A
        /// change of anything else about the partner keeps its client.
        /// </summary>
        private static Boolean IsFor(CommonHTTPClient  Client,
                                     RemoteParty       RemoteParty)

            => ReferenceEquals(
                   Client.RemoteParty.RemoteAccessInfos.FirstOrDefault(),
                   RemoteParty.       RemoteAccessInfos.FirstOrDefault()
               );

        #endregion

        #region TryGetFor(this Clients, RemoteParty, Id, out Client)

        /// <summary>
        /// The client kept for a partner, as the partner is now. One that is of
        /// an earlier state is let go.
        /// </summary>
        /// <param name="Clients">The clients kept.</param>
        /// <param name="RemoteParty">The partner as it is now.</param>
        /// <param name="Id">The identification the client is kept by.</param>
        /// <param name="Client">The client.</param>
        public static Boolean TryGetFor<TId, TClient>(this ConcurrentDictionary<TId, TClient>  Clients,
                                                      RemoteParty                              RemoteParty,
                                                      TId                                      Id,
                                                      [NotNullWhen(true)] out TClient?         Client)

            where TId     : notnull
            where TClient : CommonHTTPClient

        {

            if (Clients.TryGetValue(Id, out Client))
            {

                if (IsFor(Client, RemoteParty))
                    return true;

                Clients.TryRemove(new KeyValuePair<TId, TClient>(Id, Client));
                Client = null;

            }

            return false;

        }

        #endregion

        #region Keep(this Clients, Id, Client)

        /// <summary>
        /// Keep a client, unless there is one for the same state of the partner.
        /// </summary>
        /// <param name="Clients">The clients kept.</param>
        /// <param name="Id">The identification the client is kept by.</param>
        /// <param name="Client">The client.</param>
        public static void Keep<TId, TClient>(this ConcurrentDictionary<TId, TClient>  Clients,
                                              TId                                      Id,
                                              TClient                                  Client)

            where TId     : notnull
            where TClient : CommonHTTPClient

            => Clients.AddOrUpdate(
                   Id,
                   Client,
                   (_, kept) => IsFor(kept, Client.RemoteParty)
                                    ? kept
                                    : Client
               );

        #endregion

    }

}
