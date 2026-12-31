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

using NUnit.Framework;

using org.GraphDefined.Vanaheimr.Aegir;
using org.GraphDefined.Vanaheimr.Illias;
using org.GraphDefined.Vanaheimr.MetrologicalCBOR;
using org.GraphDefined.Vanaheimr.Hermod.HTTP;

using cloud.charging.open.protocols.OCPI;

#endregion

namespace cloud.charging.open.protocols.OCPIv2_1_1.UnitTests.Datastructures
{

    /// <summary>
    /// Equal objects have equal hash codes, and different ones do not all
    /// share the same one.
    /// </summary>
    /// <remarks>
    /// The hash codes may only combine what Equals(...) compares, and the
    /// way it compares it: a timestamp by its milliseconds, an enumeration
    /// by its content. Otherwise a set or a dictionary does not find an
    /// equal object.
    /// </remarks>
    [TestFixture]
    public static class EqualsAndHashCodeTests
    {

        #region Data

        /// <summary>
        /// A timestamp, and one a few ticks later within the same millisecond.
        /// </summary>
        private static readonly DateTimeOffset  now    = new (2026, 1, 2, 3, 4, 5, 678, TimeSpan.Zero);
        private static readonly DateTimeOffset  later  = now.AddTicks(9);

        private static Location NewLocation()

            => new (
                   CountryCode.Parse("DE"), Party_Id.Parse("GEF"), Location_Id.Parse("LOC1"), LocationType.ON_STREET,
                   "Biberweg 18", "Jena", "07749", Country.Germany, GeoCoordinate.Parse(10, 20),
                   Created: now, LastUpdated: now
               );

        private static ChargingPeriod NewPeriod(Decimal Energy)

            => ChargingPeriod.Create(
                   now,
                   [ CDRDimension.Create(CDRDimensionType.ENERGY, Energy) ]
               );

        private static CDR NewCDR(DateTimeOffset Timestamp, Decimal Energy, Int32 Number = 1, IEnumerable<Tariff>? Tariffs = null, CDRCostDetails? CostDetails = null)

            => new (
                   CountryCode.Parse("DE"), Party_Id.Parse("GEF"), CDR_Id.Parse($"CDR{Number}"),
                   now, now, Auth_Id.Parse("1234"), AuthMethods.AUTH_REQUEST, NewLocation(), Currency.EUR,
                   [ NewPeriod(Energy) ],
                   10, WattHour.FromKWh(5), TimeSpan.FromHours(1),
                   CostDetails: CostDetails, Tariffs: Tariffs, Created: Timestamp, LastUpdated: Timestamp
               );

        private static Session NewSession(DateTimeOffset Timestamp, Int32 Number = 1)

            => new (
                   CountryCode.Parse("DE"), Party_Id.Parse("GEF"), Session_Id.Parse($"S{Number}"),
                   now, WattHour.FromKWh(5), Auth_Id.Parse("1234"), AuthMethods.AUTH_REQUEST, NewLocation(),
                   Currency.EUR, SessionStatusTypes.ACTIVE,
                   ChargingPeriods: [ NewPeriod(1) ], Created: Timestamp, LastUpdated: Timestamp
               );

        private static Tariff NewTariff(DateTimeOffset Timestamp, Int32 Number = 1)

            => new (
                   CountryCode.Parse("DE"), Party_Id.Parse("GEF"), Tariff_Id.Parse($"T{Number}"), Currency.EUR,
                   [ new TariffElement(PriceComponent.FlatRate(1)) ],
                   Created: Timestamp, LastUpdated: Timestamp
               );

        #endregion


        #region CDRsOfTheSameMillisecondHaveEqualHashCodes()

        [Test]
        public static void CDRsOfTheSameMillisecondHaveEqualHashCodes()

            => AssertEqualWithEqualHashCodes(
                   NewCDR(now,   1),
                   NewCDR(later, 1)
               );

        #endregion

        #region CDRsWithOtherChargingPeriodsAreEqualToEqualsAndHaveEqualHashCodes()

        [Test]
        public static void CDRsWithOtherChargingPeriodsAreEqualToEqualsAndHaveEqualHashCodes()

            => AssertEqualWithEqualHashCodes(
                   NewCDR(now, 1),
                   NewCDR(now, 2)
               );

        #endregion

        #region CDRsWithAndWithoutTariffsAreEqualToEqualsAndHaveEqualHashCodes()

        [Test]
        public static void CDRsWithAndWithoutTariffsAreEqualToEqualsAndHaveEqualHashCodes()

            => AssertEqualWithEqualHashCodes(
                   NewCDR(now, 1),
                   NewCDR(now, 1, Tariffs: [ NewTariff(now) ])
               );

        #endregion

        #region CDRsWithAndWithoutCostDetailsAreEqualToEqualsAndHaveEqualHashCodes()

        [Test]
        public static void CDRsWithAndWithoutCostDetailsAreEqualToEqualsAndHaveEqualHashCodes()

            => AssertEqualWithEqualHashCodes(
                   NewCDR(now, 1),
                   NewCDR(now, 1, CostDetails: new CDRCostDetails())
               );

        #endregion

        #region SessionsOfTheSameMillisecondHaveEqualHashCodes()

        [Test]
        public static void SessionsOfTheSameMillisecondHaveEqualHashCodes()

            => AssertEqualWithEqualHashCodes(
                   NewSession(now),
                   NewSession(later)
               );

        #endregion

        #region TariffsOfTheSameMillisecondHaveEqualHashCodes()

        [Test]
        public static void TariffsOfTheSameMillisecondHaveEqualHashCodes()

            => AssertEqualWithEqualHashCodes(
                   NewTariff(now),
                   NewTariff(later)
               );

        #endregion

        #region CDRsDoNotShareOneHashCode()

        [Test]
        public static void CDRsDoNotShareOneHashCode()

            => AssertOwnHashCodes(
                   number => NewCDR(now, 1, number)
               );

        #endregion

        #region SessionsDoNotShareOneHashCode()

        [Test]
        public static void SessionsDoNotShareOneHashCode()

            => AssertOwnHashCodes(
                   number => NewSession(now, number)
               );

        #endregion

        #region TariffsDoNotShareOneHashCode()

        [Test]
        public static void TariffsDoNotShareOneHashCode()

            => AssertOwnHashCodes(
                   number => NewTariff(now, number)
               );

        #endregion


        #region (private static) AssertEqualWithEqualHashCodes(One, Other)

        /// <summary>
        /// The given two objects are equal, and thus have the same hash code.
        /// </summary>
        private static void AssertEqualWithEqualHashCodes<T>(T One, T Other)
            where T : notnull
        {

            Assert.That(Other,               Is.EqualTo(One),
                        $"The two objects of {typeof(T).Name} are expected to be equal.");

            Assert.That(Other.GetHashCode(), Is.EqualTo(One.GetHashCode()),
                        $"Two equal objects of {typeof(T).Name} have different hash codes.");

        }

        #endregion

        #region (private static) AssertOwnHashCodes(Make)

        /// <summary>
        /// Three objects made from 1, 2 and 3 have three hash codes, and the
        /// one made from 1 again has the hash code of the first.
        /// </summary>
        private static void AssertOwnHashCodes<T>(Func<Int32, T> Make)
            where T : notnull
        {

            var hashCodes = new[] { 1, 2, 3 }.Select(number => Make(number).GetHashCode()).ToArray();

            Assert.That(hashCodes.Distinct().Count(), Is.EqualTo(3),
                        $"Three different objects of {typeof(T).Name} share a hash code: {String.Join(", ", hashCodes)}");

            Assert.That(Make(1).GetHashCode(),        Is.EqualTo(hashCodes[0]),
                        $"Two equal objects of {typeof(T).Name} have different hash codes.");

        }

        #endregion

    }

}
