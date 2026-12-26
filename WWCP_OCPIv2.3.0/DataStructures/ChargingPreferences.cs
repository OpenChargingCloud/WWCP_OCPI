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

using System.Diagnostics.CodeAnalysis;

using Newtonsoft.Json.Linq;

using org.GraphDefined.Vanaheimr.Illias;
using org.GraphDefined.Vanaheimr.MetrologicalCBOR;

using cloud.charging.open.protocols.OCPI;

#endregion

namespace cloud.charging.open.protocols.OCPIv2_3_0
{

    /// <summary>
    /// How a driver wants to charge in a session: OCPI's ChargingPreferences.
    /// </summary>
    /// <param name="ProfileType">The type of smart charging profile the driver chose.</param>
    /// <param name="DepartureTime">When the driver expects to leave - which is an estimate.</param>
    /// <param name="EnergyNeed">How much energy the driver wants to have by then.</param>
    /// <param name="DischargeAllowed">Whether the vehicle may be discharged in between, as long as the rest is met.</param>
    public sealed record ChargingPreferences(ProfileType      ProfileType,
                                             DateTimeOffset?  DepartureTime      = null,
                                             WattHour?        EnergyNeed         = null,
                                             Boolean?         DischargeAllowed   = null)
    {

        #region ToJSON()

        /// <summary>
        /// Return a JSON representation of this object.
        /// </summary>
        public JObject ToJSON()

            => JSONObject.Create(

                         new JProperty("profile_type",       ProfileType.ToString()),

                   DepartureTime.   HasValue
                       ? new JProperty("departure_time",     DepartureTime.   Value.ToISO8601())
                       : null,

                   EnergyNeed.      HasValue
                       ? new JProperty("energy_need",        EnergyNeed.      Value.kWh)
                       : null,

                   DischargeAllowed.HasValue
                       ? new JProperty("discharge_allowed",  DischargeAllowed.Value)
                       : null

               );

        #endregion

        #region (static) TryParse(JSON, out ChargingPreferences, out ErrorResponse)

        /// <summary>
        /// Try to parse the given JSON representation of charging preferences.
        /// </summary>
        /// <param name="JSON">The JSON to parse.</param>
        /// <param name="ChargingPreferences">The parsed charging preferences.</param>
        /// <param name="ErrorResponse">An optional error response.</param>
        public static Boolean TryParse(JObject                                       JSON,
                                       [NotNullWhen(true)]  out ChargingPreferences?  ChargingPreferences,
                                       [NotNullWhen(false)] out String?               ErrorResponse)
        {

            ChargingPreferences = null;

            #region ProfileType         [mandatory]

            if (!JSON.TryReadId("profile_type",
                                ProfileType.TryParse,
                                out ProfileType profileType,
                                out _))
            {
                ErrorResponse = "'profile_type' is missing, or no type of a charging profile!";
                return false;
            }

            #endregion

            #region DepartureTime       [optional]

            DateTimeOffset? departureTime = null;

            if (JSON["departure_time"] is not (null or { Type: JTokenType.Null }))
            {

                if (!JSON["departure_time"].IsAMoment(out var moment))
                {
                    ErrorResponse = "'departure_time' is no moment in time!";
                    return false;
                }

                departureTime = moment;

            }

            #endregion

            #region EnergyNeed          [optional]

            WattHour? energyNeed = null;

            if (JSON["energy_need"] is not (null or { Type: JTokenType.Null }))
            {

                if (JSON["energy_need"]!.Type is not (JTokenType.Integer or JTokenType.Float) ||
                    JSON.Value<Decimal>("energy_need") < 0)
                {
                    ErrorResponse = "'energy_need' is no amount of energy in kWh!";
                    return false;
                }

                energyNeed = WattHour.FromKWh(JSON.Value<Decimal>("energy_need"));

            }

            #endregion

            #region DischargeAllowed    [optional]

            Boolean? dischargeAllowed = null;

            if (JSON["discharge_allowed"] is not (null or { Type: JTokenType.Null }))
            {

                if (JSON["discharge_allowed"]!.Type != JTokenType.Boolean)
                {
                    ErrorResponse = "'discharge_allowed' is neither true nor false!";
                    return false;
                }

                dischargeAllowed = JSON.Value<Boolean>("discharge_allowed");

            }

            #endregion


            ChargingPreferences  = new ChargingPreferences(
                                       profileType,
                                       departureTime,
                                       energyNeed,
                                       dischargeAllowed
                                   );

            ErrorResponse        = null;
            return true;

        }

        #endregion

    }

}
