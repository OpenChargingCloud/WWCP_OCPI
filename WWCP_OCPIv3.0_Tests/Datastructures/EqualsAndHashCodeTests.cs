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

using Newtonsoft.Json.Linq;

using NUnit.Framework;

using org.GraphDefined.Vanaheimr.Aegir;
using org.GraphDefined.Vanaheimr.Illias;
using org.GraphDefined.Vanaheimr.MetrologicalCBOR;
using org.GraphDefined.Vanaheimr.Hermod.HTTP;

using cloud.charging.open.protocols.OCPI;

#endregion

namespace cloud.charging.open.protocols.OCPIv3_0.UnitTests.Datastructures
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
                   CountryCode.Parse("DE"), Party_Idv3.Parse("DEGEF"),
                   Token_Id.Parse("1234"), TokenType.RFID, Contract_Id.Parse("C1234")
               );

        private static ChargingPeriod NewPeriod(DateTimeOffset Timestamp, Decimal Energy = 1, Int32 Number = 0)

            => ChargingPeriod.Create(
                   Timestamp.AddHours(Number),
                   [ CDRDimension.Create(CDRDimensionType.ENERGY, Energy) ]
               );

        private static CDR NewCDR(DateTimeOffset Timestamp, Decimal Energy = 1, Int32 Number = 1, String Tariff = "T1")

            => new (
                   Party_Idv3.Parse("DEGEF"), CDR_Id.Parse($"CDR{Number}"), 1,
                   now, now, NewCDRToken(), AuthMethod.AUTH_REQUEST,
                   new CDRLocation(
                       Location_Id.Parse("LOC1"), "Biberweg 18", "Jena", Country.Germany, GeoCoordinate.Parse(10, 20),
                       EVSE_UId.Parse("DE*GEF*E1"), EVSE_Id.Parse("DE*GEF*E1"), Connector_Id.Parse("1"),
                       ConnectorType.IEC_62196_T2, ConnectorFormats.SOCKET, PowerTypes.AC_3_PHASE
                   ),
                   Currency.EUR, TariffAssociation_Id.Parse(Tariff), Tariff_Id.Parse(Tariff),
                   [ NewPeriod(now, Energy) ],
                   new Price(10), WattHour.FromKWh(5), TimeSpan.FromHours(1),
                   Created: Timestamp, LastUpdated: Timestamp
               );

        private static Tariff NewTariff(DateTimeOffset Timestamp, String? URL = null, Int32 Number = 1)

            => new (
                   Party_Idv3.Parse("DEGEF"), Tariff_Id.Parse($"T{Number}"), 1, Currency.EUR,
                   [ new TariffElement(PriceComponent.FlatRate(1)) ],
                   TariffAltURL: URL is null ? null : org.GraphDefined.Vanaheimr.Hermod.HTTP.URL.Parse(URL),
                   Created: Timestamp, LastUpdated: Timestamp
               );

        private static Token NewToken()

            => new (
                   Party_Idv3.Parse("DEGEF"), Token_Id.Parse("1234"), 1, TokenType.RFID, Contract_Id.Parse("C1234"),
                   "GraphDefined", now, WhitelistType.ALWAYS,
                   Created: now, LastUpdated: now
               );

        private static StartSessionCommand NewStartSession(Int32 Number = 1)

            => new (
                   NewToken(), Location_Id.Parse($"LOC{Number}"), URL.Parse("https://example.org/response"),
                   Id: Command_Id.Parse("1"), RequestId: Request_Id.Parse("2"), CorrelationId: Correlation_Id.Parse("3")
               );

        private static ReserveNowRequest NewReserveNow(String CallbackId, Int32 Number = 1)

            => new (
                   CallbackId, NewToken(), now, Reservation_Id.Parse($"R{Number}"), Location_Id.Parse("LOC1")
               );

        private static AuthorizeResponse NewAuthorizeResponse(String CallbackId, AsyncResultType Result, Int32 Number = 0)

            => new (
                   new AuthorizeRequest(CallbackId, Token_Id.Parse("1234"), now, Location_Id.Parse("LOC1")),
                   Result, AllowedType.ALLOWED, NewToken(), now, now.AddHours(Number)
               );

        private static ReservationErrorResponse NewReservationError(String CallbackId, String Status = "S1")

            => new (
                   NewReserveNow(CallbackId), AsyncResultType.FAILED, ReservationStatus.Parse(Status)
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

        #region CDRsWithAnotherTariffIdAreEqualToEqualsAndHaveEqualHashCodes()

        [Test]
        public static void CDRsWithAnotherTariffIdAreEqualToEqualsAndHaveEqualHashCodes()

            => AssertEqualWithEqualHashCodes(
                   NewCDR(now, Tariff: "T1"),
                   NewCDR(now, Tariff: "T2")
               );

        #endregion

        #region ReserveNowRequestsWithAnotherCallbackAreEqualToEqualsAndHaveEqualHashCodes()

        [Test]
        public static void ReserveNowRequestsWithAnotherCallbackAreEqualToEqualsAndHaveEqualHashCodes()

            => AssertEqualWithEqualHashCodes(
                   NewReserveNow("1"),
                   NewReserveNow("2")
               );

        #endregion

        #region ReserveNowRequestsDoNotShareOneHashCode()

        [Test]
        public static void ReserveNowRequestsDoNotShareOneHashCode()

            => AssertOwnHashCodes(
                   number => NewReserveNow("1", number)
               );

        #endregion

        #region ReservationErrorsForAnotherRequestAreEqualToEqualsAndHaveEqualHashCodes()

        [Test]
        public static void ReservationErrorsForAnotherRequestAreEqualToEqualsAndHaveEqualHashCodes()

            => AssertEqualWithEqualHashCodes(
                   NewReservationError("1"),
                   NewReservationError("2")
               );

        #endregion

        #region ReservationErrorsDoNotShareOneHashCode()

        [Test]
        public static void ReservationErrorsDoNotShareOneHashCode()

            => AssertOwnHashCodes(
                   number => NewReservationError("1", $"S{number}")
               );

        #endregion

        #region AuthorizeResponsesForAnotherRequestAreEqualToEqualsAndHaveEqualHashCodes()

        [Test]
        public static void AuthorizeResponsesForAnotherRequestAreEqualToEqualsAndHaveEqualHashCodes()

            => AssertEqualWithEqualHashCodes(
                   NewAuthorizeResponse("1", AsyncResultType.SUCCESS),
                   NewAuthorizeResponse("2", AsyncResultType.FAILED)
               );

        #endregion

        #region AuthorizeResponsesDoNotShareOneHashCode()

        [Test]
        public static void AuthorizeResponsesDoNotShareOneHashCode()

            => AssertOwnHashCodes(
                   number => NewAuthorizeResponse("1", AsyncResultType.SUCCESS, number)
               );

        #endregion

        #region PlatformsWithoutPartiesDoNotShareOneHashCode()

        [Test]
        public static void PlatformsWithoutPartiesDoNotShareOneHashCode()

            => AssertOwnHashCodes(
                   number => new PlatformParties(Party_Idv3.Parse($"DEGE{number}"))
               );

        #endregion

        #region AsyncRequestsWithTheSamePayloadHaveEqualHashCodes()

        [Test]
        public static void AsyncRequestsWithTheSamePayloadHaveEqualHashCodes()

            => AssertEqualWithEqualHashCodes(
                   new AsyncRequest("1", JObject.Parse("{ \"a\": 1 }")),
                   new AsyncRequest("1", JObject.Parse("{ \"a\": 1 }"))
               );

        #endregion

        #region AsyncResponsesWithTheSamePayloadHaveEqualHashCodes()

        [Test]
        public static void AsyncResponsesWithTheSamePayloadHaveEqualHashCodes()

            => AssertEqualWithEqualHashCodes(
                   new AsyncResponse(AsyncResultType.FAILED, JObject.Parse("{ \"a\": 1 }"), JObject.Parse("{ \"b\": 2 }")),
                   new AsyncResponse(AsyncResultType.FAILED, JObject.Parse("{ \"a\": 1 }"), JObject.Parse("{ \"b\": 2 }"))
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
