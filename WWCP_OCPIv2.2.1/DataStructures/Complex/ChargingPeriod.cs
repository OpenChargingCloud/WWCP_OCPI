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

using cloud.charging.open.protocols.OCPI;
using org.GraphDefined.Vanaheimr.MetrologicalCBOR;

#endregion

namespace cloud.charging.open.protocols.OCPIv2_2_1
{

    public enum MeteringValueSource
    {
        Measured,
        Imputed
    }

    public readonly struct MeteringValue(DateTimeOffset       Timestamp,
                                         WattHour             WattHours,
                                         MeteringValueSource  Source = MeteringValueSource.Measured) : IEquatable<MeteringValue>
    {

        public DateTimeOffset       Timestamp    { get; }  = Timestamp;
        public WattHour             WattHours    { get; }  = WattHours;
        public MeteringValueSource  Source       { get; }  = Source;


        public static MeteringValue Measured(DateTimeOffset Timestamp, WattHour WattHours)
            => new (Timestamp, WattHours, MeteringValueSource.Measured);

        public static MeteringValue Imputed (DateTimeOffset Timestamp, WattHour WattHours)
            => new (Timestamp, WattHours, MeteringValueSource.Imputed);


        #region Operator overloading

        #region Operator == (MeteringValue1, MeteringValue2)

        /// <summary>
        /// Compares two instances of this object.
        /// </summary>
        /// <param name="MeteringValue1">A metering value.</param>
        /// <param name="MeteringValue2">Another metering value.</param>
        /// <returns>true|false</returns>
        public static Boolean operator == (MeteringValue MeteringValue1,
                                           MeteringValue MeteringValue2)

            => MeteringValue1.Equals(MeteringValue2);

        #endregion

        #region Operator != (MeteringValue1, MeteringValue2)

        /// <summary>
        /// Compares two instances of this object.
        /// </summary>
        /// <param name="MeteringValue1">A metering value.</param>
        /// <param name="MeteringValue2">Another metering value.</param>
        /// <returns>true|false</returns>
        public static Boolean operator != (MeteringValue MeteringValue1,
                                           MeteringValue MeteringValue2)

            => !MeteringValue1.Equals(MeteringValue2);

        #endregion

        #endregion

        #region IEquatable<MeteringValue> Members

        #region Equals(Object)

        /// <summary>
        /// Compares two metering valuess for equality.
        /// </summary>
        /// <param name="Object">A metering value to compare with.</param>
        public override Boolean Equals(Object? Object)

            => Object is MeteringValue chargingPeriod &&
                   Equals(chargingPeriod);

        #endregion

        #region Equals(MeteringValue)

        /// <summary>
        /// Compares two metering valuess for equality.
        /// </summary>
        /// <param name="ChargingPeriod">A metering value to compare with.</param>
        public Boolean Equals(MeteringValue MeteringValue)

            => Timestamp.ToISO8601().Equals(MeteringValue.Timestamp.ToISO8601()) &&
               WattHours.            Equals(MeteringValue.WattHours)             &&
               Source.               Equals(MeteringValue.Source);

        #endregion

        #endregion

        #region (override) GetHashCode()

        /// <summary>
        /// Return the hash code of this object.
        /// </summary>
        /// <returns>The hash code of this object.</returns>
        public override Int32 GetHashCode()
        {
            unchecked
            {

                return Timestamp.GetHashCode() * 5 ^
                       WattHours.GetHashCode() * 3 ^
                       Source.   GetHashCode();

            }
        }

        #endregion

        #region (override) ToString()

        /// <summary>
        /// Return a text representation of this object.
        /// </summary>
        public override String ToString()

            => Source == MeteringValueSource.Measured
                   ? $"{Timestamp} => {WattHours.kWh} kWh (measured)"
                   : $"{Timestamp} => {WattHours.kWh} kWh (imputed)";

        #endregion

    }


    /// <summary>
    /// A charging period consists of a start timestamp and a list of
    /// possible values that influence this period, for example:
    /// Amount of energy charged this period, maximum current during
    /// this period etc.
    /// </summary>
    public class ChargingPeriod : IEquatable<ChargingPeriod>,
                                  IComparable<ChargingPeriod>,
                                  IComparable
    {

        #region Properties

        public  UInt32                    Id                 { get; set; }

        /// <summary>
        /// Start timestamp of the charging period.
        /// This period ends when a next period starts,
        /// the last period ends when the session ends.
        /// </summary>
        [Mandatory]
        public DateTimeOffset             StartTimestamp     { get; }

        /// <summary>
        /// List of relevant values for this charging period.
        /// </summary>
        [Mandatory]
        public HashSet<CDRDimension>      Dimensions         { get; }

        /// <summary>
        /// Unique identifier of the tariff that is relevant for this charging period.
        /// If not provided, no tariff is relevant during this period.
        /// </summary>
        [Optional]
        public Tariff_Id?                 TariffId           { get;}



        #region Our extensions!!!

        /// <summary>
        /// The final stop timestamp when this charging period and
        /// with it the entire charging session ends.
        /// Thus there is no 'next' charging period having a start
        /// timestamp.
        /// </summary>
        private  DateTimeOffset?                             endTimestamp;

        public DateTimeOffset? SetEndTimestamp(DateTimeOffset? Timestamp)
        {
            endTimestamp = Timestamp;
            return endTimestamp;
        }

        /// <summary>
        /// Stop timestamp of the charging period.
        /// This period ends when a next period starts,
        /// the last period ends when the session ends.
        /// </summary>
        [Optional]
        public  DateTimeOffset?                              StopTimestamp
            => Next is not null
                   ? Next.StartTimestamp
                   : endTimestamp;



        public  Decimal   FlatPrice         { get; set; }



        public  WattHour  Energy            { get; set; }
        public  Decimal   EnergyPrice       { get; set; }
        public  UInt32    EnergyStepSize    { get; set; }



        public  TimeSpan  Duration
             => StopTimestamp.HasValue
                    ? StopTimestamp.Value - StartTimestamp
                    : Timestamp.Now       - StartTimestamp;

        public  Decimal   TimePrice         { get; set; }
        public  UInt32    TimeStepSize      { get; set; }

        public  TimeSpan                                     TotalDuration
            => TimeSpan.FromSeconds(GetThisAndAllPrevious.Sum(chargingPeriods => chargingPeriods.Duration.TotalSeconds));




        public  Watt       PowerAverage        { get; set; }




        public  Dictionary<TariffDimension, PriceComponent>  PriceComponents       { get; } = [];





        public  MeteringValue?                               StartMeteringValue    { get; set; }


        private MeteringValue?                               stopMeteringValue;
        public  MeteringValue?                               StopMeteringValue {

            get
            {

                if (next is not null)
                    return next.StartMeteringValue;

                return stopMeteringValue;

            }

            set
            {
                stopMeteringValue = value;
            }

        }



        public  ChargingPeriod                               First
        {
            get
            {

                var current = this;

                while (current.Previous is not null)
                    current = current.Previous;

                return current;

            }
        }
        public  ChargingPeriod?                              Previous              { get; set; }

        private ChargingPeriod? next;
        public ChargingPeriod?                               Next {

            get
            {
                return next;
            }

            set
            {
                next          = value;
                endTimestamp  = null;
            }

        }

        public  IEnumerable<ChargingPeriod>                  GetAllPrevious
        {
            get
            {

                var allPrevious = new List<ChargingPeriod>();

                var current = this;

                while (current.Previous is not null)
                {
                    allPrevious.Add(current.Previous);
                    current = current.Previous;
                }

                return allPrevious;

            }
        }

        public  IEnumerable<ChargingPeriod>                  GetThisAndAllPrevious
        {
            get
            {

                var allPrevious = new List<ChargingPeriod>() { this };

                var current = this;

                while (current.Previous is not null)
                {
                    allPrevious.Add(current.Previous);
                    current = current.Previous;
                }

                return allPrevious;

            }
        }

        #endregion


        #endregion

        #region Constructor(s)

        /// <summary>
        /// A charging period consists of a start timestamp and a
        /// list of possible values that influence this period.
        /// </summary>
        /// <param name="StartTimestamp">Start timestamp of the charging period.</param>
        /// <param name="Dimensions">List of relevant values for this charging period.</param>
        /// <param name="TariffId">Unique identifier of the tariff that is relevant for this charging period.</param>
        private ChargingPeriod(DateTimeOffset             StartTimestamp,
                               IEnumerable<CDRDimension>  Dimensions,
                               Tariff_Id?                 TariffId   = null)
        {

            if (!Dimensions.Any())
                throw new ArgumentNullException(nameof(Dimensions), "The given enumeration of relevant values for this charging period must not be null or empty!");

            this.StartTimestamp  = StartTimestamp;
            this.Dimensions      = Dimensions is not null
                                       ? [.. Dimensions]
                                       : [];
            this.TariffId        = TariffId;

        }


        /// <summary>
        /// A charging period consists of a start timestamp and a
        /// list of possible values that influence this period.
        /// </summary>
        /// <param name="StartTimestamp">Start timestamp of the charging period.</param>
        /// <param name="Dimensions">List of relevant values for this charging period.</param>
        public ChargingPeriod(DateTimeOffset              StartTimestamp,
                              ChargingPeriod              Previous,
                              ChargingPeriod              Next,
                              IEnumerable<CDRDimension>?  Dimensions   = null,
                              Tariff_Id?                  TariffId     = null)
        {

            this.StartTimestamp  = StartTimestamp;
            this.Dimensions      = Dimensions is not null
                                       ? [.. Dimensions]
                                       : [];
            this.TariffId        = TariffId;

            this.Previous        = Previous;
            this.next            = Next;

            Previous.next        = this;
            next.Previous        = this;

        }


        /// <summary>
        /// A charging period consists of a start timestamp and a
        /// list of possible values that influence this period.
        /// </summary>
        /// <param name="StartTimestamp">Start timestamp of the charging period.</param>
        /// <param name="Dimensions">List of relevant values for this charging period.</param>
        public ChargingPeriod(DateTimeOffset              StartTimestamp,
                              DateTimeOffset              EndTimestamp,
                              ChargingPeriod              Previous,
                              IEnumerable<CDRDimension>?  Dimensions   = null,
                              Tariff_Id?                  TariffId     = null)
        {

            this.StartTimestamp     = StartTimestamp;
            this.endTimestamp       = EndTimestamp;
            this.Dimensions         = Dimensions is not null
                                          ? [.. Dimensions]
                                          : [];
            this.TariffId           = TariffId;

            this.Previous           = Previous;
            this.next               = Next;

            Previous.next           = this;

        }

        #endregion


        #region (static) Create  (StartTimestamp, Dimensions = null, TariffId = null)

        /// <summary>
        /// A charging period consists of a start timestamp and a
        /// list of possible values that influence this period.
        /// </summary>
        /// <param name="StartTimestamp">Start timestamp of the charging period.</param>
        /// <param name="Dimensions">List of relevant values for this charging period.</param>
        /// <param name="TariffId">Unique identifier of the tariff that is relevant for this charging period.</param>
        public static ChargingPeriod Create(DateTimeOffset              StartTimestamp,
                                            IEnumerable<CDRDimension>?  Dimensions   = null,
                                            Tariff_Id?                  TariffId     = null)

            => new (StartTimestamp,
                    Dimensions ?? [],
                    TariffId);

        #endregion

        #region (static) Parse   (JSON, CustomChargingPeriodParser = null)

        /// <summary>
        /// Parse the given JSON representation of a charging period.
        /// </summary>
        /// <param name="JSON">The JSON to parse.</param>
        /// <param name="CustomChargingPeriodParser">A delegate to parse custom charging period JSON objects.</param>
        public static ChargingPeriod Parse(JObject                                       JSON,
                                           CustomJObjectParserDelegate<ChargingPeriod>?  CustomChargingPeriodParser   = null)
        {

            if (TryParse(JSON,
                         out var chargingPeriod,
                         out var errorResponse,
                         CustomChargingPeriodParser))
            {
                return chargingPeriod;
            }

            throw new ArgumentException("The given JSON representation of a charging period is invalid: " + errorResponse,
                                        nameof(JSON));

        }

        #endregion

        #region (static) TryParse(JSON, CustomChargingPeriodParser = null)

        /// <summary>
        /// Try to parse the given JSON representation of a charging period.
        /// </summary>
        /// <param name="JSON">The JSON to parse.</param>
        /// <param name="CustomChargingPeriodParser">A delegate to parse custom charging period JSON objects.</param>
        public static ChargingPeriod? TryParse(JObject                                       JSON,
                                               CustomJObjectParserDelegate<ChargingPeriod>?  CustomChargingPeriodParser   = null)
        {

            if (TryParse(JSON,
                         out var chargingPeriod,
                         out var errorResponse,
                         CustomChargingPeriodParser))
            {
                return chargingPeriod;
            }

            return default;

        }

        #endregion

        #region (static) TryParse(JSON, out ChargingPeriod, out ErrorResponse, CustomChargingPeriodParser = null)

        // Note: The following is needed to satisfy pattern matching delegates! Do not refactor it!

        /// <summary>
        /// Try to parse the given JSON representation of a charging period.
        /// </summary>
        /// <param name="JSON">The JSON to parse.</param>
        /// <param name="ChargingPeriod">The parsed charging period.</param>
        /// <param name="ErrorResponse">An optional error response.</param>
        public static Boolean TryParse(JObject                                   JSON,
                                       [NotNullWhen(true)]  out ChargingPeriod?  ChargingPeriod,
                                       [NotNullWhen(false)] out String?          ErrorResponse)

            => TryParse(JSON,
                        out ChargingPeriod,
                        out ErrorResponse,
                        null);


        /// <summary>
        /// Try to parse the given JSON representation of a charging period.
        /// </summary>
        /// <param name="JSON">The JSON to parse.</param>
        /// <param name="ChargingPeriod">The parsed charging period.</param>
        /// <param name="ErrorResponse">An optional error response.</param>
        /// <param name="CustomChargingPeriodParser">A delegate to parse custom charging period JSON objects.</param>
        public static Boolean TryParse(JObject                                       JSON,
                                       [NotNullWhen(true)]  out ChargingPeriod?      ChargingPeriod,
                                       [NotNullWhen(false)] out String?              ErrorResponse,
                                       CustomJObjectParserDelegate<ChargingPeriod>?  CustomChargingPeriodParser   = null)
        {

            ChargingPeriod = null;

            try
            {

                if (JSON?.HasValues != true)
                {
                    ErrorResponse = "The given JSON object must not be null or empty!";
                    return false;
                }

                #region Parse StartTimestamp    [mandatory]

                if (!JSON.ParseMandatory("start_date_time",
                                         "start timestamp",
                                         out DateTimeOffset StartTimestamp,
                                         out ErrorResponse))
                {
                    return false;
                }

                #endregion

                #region Parse Dimensions        [mandatory]

                if (!JSON.ParseMandatoryJSON("dimensions",
                                             "charging dimensions",
                                             CDRDimension.TryParse,
                                             out IEnumerable<CDRDimension> Dimensions,
                                             out ErrorResponse))
                {
                    return false;
                }

                #endregion

                #region Parse TariffId          [optional]

                if (JSON.ParseOptional("tariff_id",
                                       "tariff identification",
                                       Tariff_Id.TryParse,
                                       out Tariff_Id? TariffId,
                                       out ErrorResponse))
                {
                    if (ErrorResponse is not null)
                        return false;
                }

                #endregion


                ChargingPeriod = new ChargingPeriod(
                                     StartTimestamp,
                                     Dimensions,
                                     TariffId
                                 );


                if (CustomChargingPeriodParser is not null)
                    ChargingPeriod = CustomChargingPeriodParser(JSON,
                                                                ChargingPeriod);

                return true;

            }
            catch (Exception e)
            {
                ChargingPeriod  = default;
                ErrorResponse   = "The given JSON representation of a charging period is invalid: " + e.Message;
                return false;
            }

        }

        #endregion

        #region ToJSON(CustomChargingPeriodSerializer = null)

        /// <summary>
        /// Return a JSON representation of this object.
        /// </summary>
        /// <param name="CustomChargingPeriodSerializer">A delegate to serialize custom charging period JSON objects.</param>
        /// <param name="CustomCDRDimensionSerializer">A delegate to serialize custom charge detail record dimension JSON objects.</param>
        public JObject ToJSON(CustomJObjectSerializerDelegate<ChargingPeriod>?  CustomChargingPeriodSerializer   = null,
                              CustomJObjectSerializerDelegate<CDRDimension>?    CustomCDRDimensionSerializer     = null)
        {

            var json = JSONObject.Create(

                                 new JProperty("start_date_time",   StartTimestamp.ToISO8601()),

                                 new JProperty("dimensions",        new JArray(Dimensions.Select(cdrDimension => cdrDimension.ToJSON(CustomCDRDimensionSerializer)))),

                           TariffId.HasValue
                               ? new JProperty("tariff_id",         TariffId.Value.ToString())
                               : null

                       );

            return CustomChargingPeriodSerializer is not null
                       ? CustomChargingPeriodSerializer(this, json)
                       : json;

        }

        #endregion

        #region Clone()

        /// <summary>
        /// Clone this charging period.
        /// </summary>
        public ChargingPeriod Clone()

            => new (
                   StartTimestamp,
                   Dimensions.Select(cdrDimension => cdrDimension.Clone())
               );

        #endregion


        #region Operator overloading

        #region Operator == (ChargingPeriod1, ChargingPeriod2)

        /// <summary>
        /// Compares two instances of this object.
        /// </summary>
        /// <param name="ChargingPeriod1">A charging period.</param>
        /// <param name="ChargingPeriod2">Another charging period.</param>
        /// <returns>true|false</returns>
        public static Boolean operator == (ChargingPeriod ChargingPeriod1,
                                           ChargingPeriod ChargingPeriod2)

            => ChargingPeriod1.Equals(ChargingPeriod2);

        #endregion

        #region Operator != (ChargingPeriod1, ChargingPeriod2)

        /// <summary>
        /// Compares two instances of this object.
        /// </summary>
        /// <param name="ChargingPeriod1">A charging period.</param>
        /// <param name="ChargingPeriod2">Another charging period.</param>
        /// <returns>true|false</returns>
        public static Boolean operator != (ChargingPeriod ChargingPeriod1,
                                           ChargingPeriod ChargingPeriod2)

            => !(ChargingPeriod1 == ChargingPeriod2);

        #endregion

        #region Operator <  (ChargingPeriod1, ChargingPeriod2)

        /// <summary>
        /// Compares two instances of this object.
        /// </summary>
        /// <param name="ChargingPeriod1">A charging period.</param>
        /// <param name="ChargingPeriod2">Another charging period.</param>
        /// <returns>true|false</returns>
        public static Boolean operator < (ChargingPeriod ChargingPeriod1,
                                          ChargingPeriod ChargingPeriod2)

            => ChargingPeriod1.CompareTo(ChargingPeriod2) < 0;

        #endregion

        #region Operator <= (ChargingPeriod1, ChargingPeriod2)

        /// <summary>
        /// Compares two instances of this object.
        /// </summary>
        /// <param name="ChargingPeriod1">A charging period.</param>
        /// <param name="ChargingPeriod2">Another charging period.</param>
        /// <returns>true|false</returns>
        public static Boolean operator <= (ChargingPeriod ChargingPeriod1,
                                           ChargingPeriod ChargingPeriod2)

            => !(ChargingPeriod1 > ChargingPeriod2);

        #endregion

        #region Operator >  (ChargingPeriod1, ChargingPeriod2)

        /// <summary>
        /// Compares two instances of this object.
        /// </summary>
        /// <param name="ChargingPeriod1">A charging period.</param>
        /// <param name="ChargingPeriod2">Another charging period.</param>
        /// <returns>true|false</returns>
        public static Boolean operator > (ChargingPeriod ChargingPeriod1,
                                          ChargingPeriod ChargingPeriod2)

            => ChargingPeriod1.CompareTo(ChargingPeriod2) > 0;

        #endregion

        #region Operator >= (ChargingPeriod1, ChargingPeriod2)

        /// <summary>
        /// Compares two instances of this object.
        /// </summary>
        /// <param name="ChargingPeriod1">A charging period.</param>
        /// <param name="ChargingPeriod2">Another charging period.</param>
        /// <returns>true|false</returns>
        public static Boolean operator >= (ChargingPeriod ChargingPeriod1,
                                           ChargingPeriod ChargingPeriod2)

            => !(ChargingPeriod1 < ChargingPeriod2);

        #endregion

        #endregion

        #region IComparable<ChargingPeriod> Members

        #region CompareTo(Object)

        /// <summary>
        /// Compares two charging periods.
        /// </summary>
        /// <param name="Object">A charging period to compare with.</param>
        public Int32 CompareTo(Object? Object)

            => Object is ChargingPeriod chargingPeriod
                   ? CompareTo(chargingPeriod)
                   : throw new ArgumentException("The given object is not a charging period!",
                                                 nameof(Object));

        #endregion

        #region CompareTo(ChargingPeriod)

        /// <summary>
        /// Compares two charging periods.
        /// </summary>
        /// <param name="ChargingPeriod">A charging period to compare with.</param>
        public Int32 CompareTo(ChargingPeriod? ChargingPeriod)
        {

            if (ChargingPeriod is null)
                throw new ArgumentNullException(nameof(ChargingPeriod), "The given charging period must not be null!");

            var c = StartTimestamp.CompareTo(ChargingPeriod.StartTimestamp);

            if (c == 0 && TariffId.HasValue && ChargingPeriod.TariffId.HasValue)
                c = TariffId.Value.CompareTo(ChargingPeriod.TariffId.HasValue);

            return c;

        }

        #endregion

        #endregion

        #region IEquatable<ChargingPeriod> Members

        #region Equals(Object)

        /// <summary>
        /// Compares two charging periods for equality.
        /// </summary>
        /// <param name="Object">A charging period to compare with.</param>
        public override Boolean Equals(Object? Object)

            => Object is ChargingPeriod chargingPeriod &&
                   Equals(chargingPeriod);

        #endregion

        #region Equals(ChargingPeriod)

        /// <summary>
        /// Compares two charging periods for equality.
        /// </summary>
        /// <param name="ChargingPeriod">A charging period to compare with.</param>
        public Boolean Equals(ChargingPeriod? ChargingPeriod)

            => ChargingPeriod is not null &&
               StartTimestamp.ToISO8601().Equals(ChargingPeriod.StartTimestamp.ToISO8601()) &&

            ((!TariffId.HasValue && !ChargingPeriod.TariffId.HasValue) ||
              (TariffId.HasValue &&  ChargingPeriod.TariffId.HasValue && TariffId.Value.Equals(ChargingPeriod.TariffId.Value))) &&

               Dimensions.Count().        Equals(ChargingPeriod.Dimensions.    Count()) &&
               Dimensions.All(dimension =>       ChargingPeriod.Dimensions.    Contains(dimension));

        #endregion

        #endregion

        #region (override) GetHashCode()

        /// <summary>
        /// Return the hash code of this object.
        /// </summary>
        /// <returns>The hash code of this object.</returns>
        public override Int32 GetHashCode()
        {
            unchecked
            {

                return StartTimestamp.ToISO8601().GetHashCode()  * 5 ^
                       Dimensions.                CalcHashCode() * 3 ^
                      (TariffId?.                 GetHashCode() ?? 0);

            }
        }

        #endregion

        #region (override) ToString()

        /// <summary>
        /// Return a text representation of this object.
        /// </summary>
        public override String ToString()

            => String.Concat(

                   StartTimestamp,
                   ": ",

                   Dimensions.Count(),
                   " charging dimension(s)",

                   TariffId.HasValue
                       ? ", tariffId: " + TariffId
                       : ""

               );

        #endregion

    }

}
