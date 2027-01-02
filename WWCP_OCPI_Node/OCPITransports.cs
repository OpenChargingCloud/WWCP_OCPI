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

using System.Diagnostics.CodeAnalysis;

using Newtonsoft.Json.Linq;

#endregion

namespace cloud.charging.open.protocols.OCPI.Node
{

    #region OCPITransport

    /// <summary>
    /// The way a node speaks OCPI to a roaming partner.
    /// </summary>
    public enum OCPITransport
    {

        /// <summary>
        /// Over the WebSocket or SSH connection to the partner, where there is
        /// one, and over HTTPS with a token otherwise.
        /// </summary>
        Auto,

        /// <summary>
        /// Over HTTPS with a token alone, as OCPI says, whatever connections
        /// there are.
        /// </summary>
        HTTPS,

        /// <summary>
        /// As messages over a WebSocket or SSH alone: without a connection
        /// nothing is sent.
        /// </summary>
        WebSocketOrSSH

    }

    #endregion


    /// <summary>
    /// Which way a node speaks OCPI to its roaming partners: one for all of them,
    /// and another one for some.
    /// </summary>
    /// <remarks>
    /// <para>
    /// In the "ocpi" section of the configuration file:
    /// "transport": "auto", "https" or "websocketOrSSH", and
    /// "partnerTransports": { "DE-GDF": "https" }. What is not said is "auto".
    /// </para>
    /// <para>
    /// It says what the node sends. What a partner sends is answered the way it
    /// came: whether it may come at all is said by the connections and logins, and
    /// by the tokens the node handed out.
    /// </para>
    /// </remarks>
    public sealed class OCPITransports
    {

        #region Data

        /// <summary>
        /// The property with the way to all partners.
        /// </summary>
        public const String  TransportProperty          = "transport";

        /// <summary>
        /// The property with the partners that have another way.
        /// </summary>
        public const String  PartnerTransportsProperty  = "partnerTransports";

        /// <summary>
        /// The names of the ways, as they are written.
        /// </summary>
        private static readonly IReadOnlyList<(OCPITransport Transport, String Name)>  names  = [
                                                                                                     (OCPITransport.Auto,            "auto"),
                                                                                                     (OCPITransport.HTTPS,           "https"),
                                                                                                     (OCPITransport.WebSocketOrSSH,  "websocketOrSSH")
                                                                                                 ];

        /// <summary>
        /// Nothing said: "auto" for all.
        /// </summary>
        public static readonly OCPITransports  Automatic  = new ();

        #endregion

        #region Properties

        /// <summary>
        /// The way to every partner that has none of its own.
        /// </summary>
        public OCPITransport                                   Default     { get; }

        /// <summary>
        /// The partners that have a way of their own.
        /// </summary>
        public IReadOnlyDictionary<Party_Idv3, OCPITransport>  Partners    { get; }

        #endregion

        #region Constructor(s)

        /// <summary>
        /// Create new ways to the roaming partners.
        /// </summary>
        /// <param name="Default">The way to every partner that has none of its own.</param>
        /// <param name="Partners">The partners that have a way of their own.</param>
        public OCPITransports(OCPITransport                                    Default    = OCPITransport.Auto,
                              IReadOnlyDictionary<Party_Idv3, OCPITransport>?  Partners   = null)
        {
            this.Default   = Default;
            this.Partners  = Partners ?? new Dictionary<Party_Idv3, OCPITransport>();
        }

        #endregion


        #region (static) TryParse(JSON, SectionName, out Transports, out Error)

        /// <summary>
        /// Read the ways from the "ocpi" section of a configuration file. Null,
        /// where it says nothing about them.
        /// </summary>
        /// <param name="JSON">The section.</param>
        /// <param name="SectionName">Its name, for the error.</param>
        /// <param name="Transports">The ways, or null.</param>
        /// <param name="Error">What is wrong with them.</param>
        public static Boolean TryParse(JObject                           JSON,
                                       String                            SectionName,
                                       out OCPITransports?               Transports,
                                       [NotNullWhen(false)] out String?  Error)
        {

            Transports  = null;
            Error       = null;

            var all      = JSON[TransportProperty];
            var partners = JSON[PartnerTransportsProperty];

            if (all      is { Type: JTokenType.Null }) all      = null;
            if (partners is { Type: JTokenType.Null }) partners = null;

            if (all is null && partners is null)
                return true;

            var byDefault = OCPITransport.Auto;

            if (all is not null && !TryRead(all, out byDefault))
            {
                Error = NoWay($"{SectionName}.{TransportProperty}", all);
                return false;
            }

            var byPartner = new Dictionary<Party_Idv3, OCPITransport>();

            if (partners is not null)
            {

                if (partners is not JObject partnersJSON)
                {
                    Error = $"'{SectionName}.{PartnerTransportsProperty}' must be a JSON object, e.g. {{ \"DE-GDF\": \"https\" }}.";
                    return false;
                }

                foreach (var (name, way) in partnersJSON)
                {

                    if (!Party_Idv3.TryParse(name.Trim().ToUpperInvariant().Replace("*", "").Replace("-", ""), out var party))
                    {
                        Error = $"'{SectionName}.{PartnerTransportsProperty}': \"{name}\" is no OCPI party; they look like \"DE-GDF\".";
                        return false;
                    }

                    if (way is null || !TryRead(way, out var transport))
                    {
                        Error = NoWay($"{SectionName}.{PartnerTransportsProperty}.{name}", way);
                        return false;
                    }

                    if (!byPartner.TryAdd(party, transport))
                    {
                        Error = $"'{SectionName}.{PartnerTransportsProperty}' names \"{name}\" twice.";
                        return false;
                    }

                }

            }

            Transports = new OCPITransports(byDefault, byPartner);

            return true;

        }

        private static Boolean TryRead(JToken JSON, out OCPITransport Transport)
        {

            var said = JSON.Type == JTokenType.String
                           ? JSON.Value<String>()?.Trim()
                           : null;

            foreach (var (transport, name) in names)
            {
                if (String.Equals(name, said, StringComparison.OrdinalIgnoreCase))
                {
                    Transport = transport;
                    return true;
                }
            }

            Transport = default;
            return false;

        }

        private static String NoWay(String Property, JToken? Said)
            => $"'{Property}' must be {String.Join(", ", names.SkipLast(1).Select(way => $"\"{way.Name}\""))} or \"{names[^1].Name}\", and not {Said?.ToString(Newtonsoft.Json.Formatting.None) ?? "null"}.";

        #endregion

        #region AddTo(JSON) / ToJSON()

        /// <summary>
        /// Write the ways into the "ocpi" section of a configuration file.
        /// </summary>
        /// <param name="JSON">The section.</param>
        public void AddTo(JObject JSON)
        {

            JSON.Add(TransportProperty, NameOf(Default));

            if (Partners.Count > 0)
                JSON.Add(
                    PartnerTransportsProperty,
                    new JObject(
                        Partners.OrderBy(partner => partner.Key.ToString()).
                                 Select (partner => new JProperty($"{partner.Key.CountryCode}-{partner.Key.PartyId}", NameOf(partner.Value)))
                    )
                );

        }

        /// <summary>
        /// The ways as JSON, as they are written into the "ocpi" section.
        /// </summary>
        public JObject ToJSON()
        {
            var json = new JObject();
            AddTo(json);
            return json;
        }

        private static String NameOf(OCPITransport Transport)
            => names.First(way => way.Transport == Transport).Name;

        #endregion


        #region For(Party) / MayUseHTTPS(Party) / MayUseLines(Party)

        /// <summary>
        /// The way to a partner.
        /// </summary>
        /// <param name="Party">The OCPI party of the partner.</param>
        public OCPITransport For(Party_Idv3 Party)
            => Partners.TryGetValue(Party, out var transport)
                   ? transport
                   : Default;

        /// <summary>
        /// Whether a partner may be called over HTTPS with its token.
        /// </summary>
        /// <param name="Party">The OCPI party of the partner.</param>
        public Boolean MayUseHTTPS(Party_Idv3 Party)
            => For(Party) != OCPITransport.WebSocketOrSSH;

        /// <summary>
        /// Whether a partner may be sent messages over a WebSocket or SSH.
        /// </summary>
        /// <param name="Party">The OCPI party of the partner.</param>
        public Boolean MayUseLines(Party_Idv3 Party)
            => For(Party) != OCPITransport.HTTPS;

        #endregion


        #region (override) ToString()

        /// <summary>
        /// Return a text representation of this object.
        /// </summary>
        public override String ToString()
            => String.Join(", ", new[] { NameOf(Default) }.Concat(Partners.Select(partner => $"{partner.Key}: {NameOf(partner.Value)}")));

        #endregion

    }

}
