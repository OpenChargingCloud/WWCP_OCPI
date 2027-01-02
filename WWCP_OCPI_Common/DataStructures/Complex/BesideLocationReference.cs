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

using Newtonsoft.Json.Linq;

#endregion

namespace cloud.charging.open.protocols.OCPI
{

    /// <summary>
    /// What a CPO sends beside the location reference of a real-time
    /// authorization, in the same JSON object: fields OCPI does not know, for
    /// an EMSP that decides on more than an identification - a charging ticket
    /// and its start request, say. Whoever does not know them reads the
    /// location reference and nothing else.
    /// </summary>
    public static class BesideLocationReference
    {

        #region (private static) IsOCPIs(Name)

        /// <summary>
        /// Whether a field is one of the location reference itself.
        /// </summary>
        private static Boolean IsOCPIs(String Name)

            => Name is "location_id" or "evse_uids";

        #endregion


        #region (static) Of  (JSON)

        /// <summary>
        /// What is beside the location reference in the given JSON - or null,
        /// where there is nothing else.
        /// </summary>
        /// <param name="JSON">The JSON a location reference came in.</param>
        public static JObject? Of(JObject? JSON)
        {

            var beside = new JObject(
                             (JSON?.Properties() ?? []).
                                 Where (property => !IsOCPIs(property.Name)).
                                 Select(property => new JProperty(property.Name, property.Value.DeepClone()))
                         );

            return beside.HasValues
                       ? beside
                       : null;

        }

        #endregion

        #region (static) With(JSON, Beside)

        /// <summary>
        /// The given JSON of a location reference with something beside it: the
        /// location reference itself is never overwritten.
        /// </summary>
        /// <param name="JSON">The JSON of a location reference.</param>
        /// <param name="Beside">What goes beside it, or null.</param>
        public static JObject With(JObject   JSON,
                                   JObject?  Beside)
        {

            foreach (var property in Beside?.Properties() ?? [])
                if (!IsOCPIs(property.Name))
                    JSON[property.Name] = property.Value.DeepClone();

            return JSON;

        }

        #endregion

    }

}
