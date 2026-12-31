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

namespace cloud.charging.open.protocols.OCPIv2_3_0.UnitTests.Datastructures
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

        private static CDRToken NewCDRToken()

            => new (
                   CountryCode.Parse("DE"), Party_Id.Parse("GEF"),
                   Token_Id.Parse("1234"), TokenType.RFID, Contract_Id.Parse("C1234")
               );

        private static ChargingPeriod NewPeriod(DateTimeOffset Timestamp, Decimal Energy = 1, Int32 Number = 0)

            => ChargingPeriod.Create(
                   Timestamp.AddHours(Number),
                   [ CDRDimension.Create(CDRDimensionType.ENERGY, Energy) ]
               );

        private static CDR NewCDR(DateTimeOffset Timestamp, Decimal Energy = 1, Int32 Number = 1, IEnumerable<Tariff>? Tariffs = null)

            => new (
                   CountryCode.Parse("DE"), Party_Id.Parse("GEF"), CDR_Id.Parse($"CDR{Number}"),
                   now, now, NewCDRToken(), AuthMethod.AUTH_REQUEST,
                   new CDRLocation(
                       Location_Id.Parse("LOC1"), "Biberweg 18", "Jena", Country.Germany, GeoCoordinate.Parse(10, 20),
                       EVSE_UId.Parse("DE*GEF*E1"), EVSE_Id.Parse("DE*GEF*E1"), Connector_Id.Parse("1"),
                       ConnectorType.IEC_62196_T2, ConnectorFormats.SOCKET, PowerTypes.AC_3_PHASE
                   ),
                   Currency.EUR,
                   [ NewPeriod(now, Energy) ],
                   new Price(10), WattHour.FromKWh(5), TimeSpan.FromHours(1),
                   Tariffs: Tariffs, Created: Timestamp, LastUpdated: Timestamp
               );

        private static Tariff NewTariff(DateTimeOffset Timestamp, String? URL = null, Int32 Number = 1, TaxIncluded Tax = TaxIncluded.Yes)

            => new (
                   CountryCode.Parse("DE"), Party_Id.Parse("GEF"), Tariff_Id.Parse($"T{Number}"), Currency.EUR,
                   [ new TariffElement(PriceComponent.FlatRate(1)) ],
                   Tax,
                   TariffAltURL: URL is null ? null : org.GraphDefined.Vanaheimr.Hermod.HTTP.URL.Parse(URL),
                   Created: Timestamp, LastUpdated: Timestamp
               );

        private static Token NewToken()

            => new (
                   CountryCode.Parse("DE"), Party_Id.Parse("GEF"), Token_Id.Parse("1234"), TokenType.RFID, Contract_Id.Parse("C1234"),
                   "GraphDefined", true, WhitelistType.ALWAYS,
                   Created: now, LastUpdated: now
               );

        private static StartSessionCommand NewStartSession(Int32 Number = 1)

            => new (
                   NewToken(), Location_Id.Parse($"LOC{Number}"), URL.Parse("https://example.org/response"),
                   Id: Command_Id.Parse("1"), RequestId: Request_Id.Parse("2"), CorrelationId: Correlation_Id.Parse("3")
               );

        private static Session NewSession(DateTimeOffset Timestamp, Int32 Number = 1)

            => new (
                   CountryCode.Parse("DE"), Party_Id.Parse("GEF"), Session_Id.Parse($"S{Number}"),
                   now, WattHour.FromKWh(5), NewCDRToken(), AuthMethod.AUTH_REQUEST, Location_Id.Parse("LOC1"),
                   EVSE_UId.Parse("DE*GEF*E1"), Connector_Id.Parse("1"), Currency.EUR, SessionStatusType.ACTIVE,
                   ChargingPeriods: [ NewPeriod(now) ], Created: Timestamp, LastUpdated: Timestamp
               );

        private static Location NewLocation(DateTimeOffset Timestamp, String? HelpPhone = null, IEnumerable<EnergyMeter<Location>>? EnergyMeters = null, Int32 Number = 1)

            => new (
                   CountryCode.Parse("DE"), Party_Id.Parse("GEF"), Location_Id.Parse($"LOC{Number}"), true,
                   "Biberweg 18", "Jena", Country.Germany, GeoCoordinate.Parse(10, 20), "Europe/Berlin",
                   EnergyMeters: EnergyMeters,
                   HelpPhone:    HelpPhone is null ? null : PhoneNumber.Parse(HelpPhone),
                   Created:      Timestamp, LastUpdated: Timestamp
               );

        private static BookingTerms NewBookingTerms(Int32 Number = 1)

            => new (
                   new[] { LocationAccess.OPEN, LocationAccess.TOKEN }.Where(access => true),
                   TimeSpan.FromMinutes(Number), TimeSpan.FromMinutes(5)
               );

        private static StatusSchedule NewStatusSchedule(DateTimeOffset Timestamp, Int32 Number = 0)

            => new (
                   StatusType.AVAILABLE, Timestamp.AddHours(Number)
               );

        private static TransparencySoftwareStatus NewSoftwareStatus(DateTimeOffset Timestamp)

            => new (
                   new TransparencySoftware([ new DisplayText(Languages.en, "Chargy") ], "v1.00", [ SoftwareLicense.AGPL3 ], "GraphDefined GmbH"),
                   LegalStatus.GermanCalibrationLaw, "cert", "PTB", Timestamp, Timestamp
               );

        #endregion


        #region CDRsOfTheSameMillisecondHaveEqualHashCodes()

        [Test]
        public static void CDRsOfTheSameMillisecondHaveEqualHashCodes()

            => AssertEqualWithEqualHashCodes(
                   NewCDR(now),
                   NewCDR(later)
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
                   NewCDR(now),
                   NewCDR(now, Tariffs: [ NewTariff(now) ])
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

        #region SessionsDoNotShareOneHashCode()

        [Test]
        public static void SessionsDoNotShareOneHashCode()

            => AssertOwnHashCodes(
                   number => NewSession(now, number)
               );

        #endregion

        #region ChargingPeriodsOfTheSameMillisecondHaveEqualHashCodes()

        [Test]
        public static void ChargingPeriodsOfTheSameMillisecondHaveEqualHashCodes()

            => AssertEqualWithEqualHashCodes(
                   NewPeriod(now),
                   NewPeriod(later)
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

        #region TariffsWithAnotherURLAreEqualToEqualsAndHaveEqualHashCodes()

        [Test]
        public static void TariffsWithAnotherURLAreEqualToEqualsAndHaveEqualHashCodes()

            => AssertEqualWithEqualHashCodes(
                   NewTariff(now, "https://example.org/1"),
                   NewTariff(now, "https://example.org/2")
               );

        #endregion

        #region CDRsDoNotShareOneHashCode()

        [Test]
        public static void CDRsDoNotShareOneHashCode()

            => AssertOwnHashCodes(
                   number => NewCDR(now, 1, number)
               );

        #endregion

        #region ChargingPeriodsDoNotShareOneHashCode()

        [Test]
        public static void ChargingPeriodsDoNotShareOneHashCode()

            => AssertOwnHashCodes(
                   number => NewPeriod(now, 1, number)
               );

        #endregion

        #region TariffsDoNotShareOneHashCode()

        [Test]
        public static void TariffsDoNotShareOneHashCode()

            => AssertOwnHashCodes(
                   number => NewTariff(now, null, number)
               );

        #endregion

        #region StartSessionCommandsWithoutAnAuthorizationReferenceDoNotShareOneHashCode()

        [Test]
        public static void StartSessionCommandsWithoutAnAuthorizationReferenceDoNotShareOneHashCode()

            => AssertOwnHashCodes(
                   number => NewStartSession(number)
               );

        #endregion

        #region TariffsWithOtherTaxesAreEqualToEqualsAndHaveEqualHashCodes()

        [Test]
        public static void TariffsWithOtherTaxesAreEqualToEqualsAndHaveEqualHashCodes()

            => AssertEqualWithEqualHashCodes(
                   NewTariff(now, Tax: TaxIncluded.Yes),
                   NewTariff(now, Tax: TaxIncluded.No)
               );

        #endregion

        #region LocationsOfTheSameMillisecondHaveEqualHashCodes()

        [Test]
        public static void LocationsOfTheSameMillisecondHaveEqualHashCodes()

            => AssertEqualWithEqualHashCodes(
                   NewLocation(now),
                   NewLocation(later)
               );

        #endregion

        #region LocationsWithAnotherHelpPhoneAreEqualToEqualsAndHaveEqualHashCodes()

        [Test]
        public static void LocationsWithAnotherHelpPhoneAreEqualToEqualsAndHaveEqualHashCodes()

            => AssertEqualWithEqualHashCodes(
                   NewLocation(now),
                   NewLocation(now, "+49 1234 5678")
               );

        #endregion

        #region LocationsWithOtherEnergyMetersAreEqualToEqualsAndHaveEqualHashCodes()

        [Test]
        public static void LocationsWithOtherEnergyMetersAreEqualToEqualsAndHaveEqualHashCodes()

            => AssertEqualWithEqualHashCodes(
                   NewLocation(now),
                   NewLocation(now, EnergyMeters: [ new EnergyMeter<Location>(EnergyMeter_Id.Parse("M1")) ])
               );

        #endregion

        #region LocationsDoNotShareOneHashCode()

        [Test]
        public static void LocationsDoNotShareOneHashCode()

            => AssertOwnHashCodes(
                   number => NewLocation(now, Number: number)
               );

        #endregion

        #region BookingTermsHaveTheHashCodesOfTheirContent()

        [Test]
        public static void BookingTermsHaveTheHashCodesOfTheirContent()

            => AssertOwnHashCodes(
                   number => NewBookingTerms(number)
               );

        #endregion

        #region StatusSchedulesOfTheSameMillisecondHaveEqualHashCodes()

        [Test]
        public static void StatusSchedulesOfTheSameMillisecondHaveEqualHashCodes()

            => AssertEqualWithEqualHashCodes(
                   NewStatusSchedule(now),
                   NewStatusSchedule(later)
               );

        #endregion

        #region OpenEndedStatusSchedulesDoNotShareOneHashCode()

        [Test]
        public static void OpenEndedStatusSchedulesDoNotShareOneHashCode()

            => AssertOwnHashCodes(
                   number => NewStatusSchedule(now, number)
               );

        #endregion

        #region TransparencySoftwareStatusOfTheSameMillisecondHaveEqualHashCodes()

        [Test]
        public static void TransparencySoftwareStatusOfTheSameMillisecondHaveEqualHashCodes()

            => AssertEqualWithEqualHashCodes(
                   NewSoftwareStatus(now),
                   NewSoftwareStatus(later)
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
