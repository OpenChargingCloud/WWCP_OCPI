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

using NUnit.Framework;

using org.GraphDefined.Vanaheimr.Aegir;
using org.GraphDefined.Vanaheimr.Illias;

using cloud.charging.open.protocols.OCPI;
using org.GraphDefined.Vanaheimr.MetrologicalCBOR;

#endregion

namespace cloud.charging.open.protocols.OCPIv2_2_1.UnitTests
{

    /// <summary>
    /// A CPO with two EMSPs: each EMSP that asks for the CPO's charge detail
    /// records is given the records of its own tokens, and not the other's.
    /// </summary>
    [TestFixture]
    public class CDRsByEMSPTests : ANodeTests
    {

        #region Data

        private static readonly Party_Idv3 cpoId   = Party_Idv3.From(CountryCode.Parse("DE"), Party_Id.Parse("GEF"));
        private static readonly Party_Idv3 emsp1Id = Party_Idv3.From(CountryCode.Parse("DE"), Party_Id.Parse("GDF"));
        private static readonly Party_Idv3 emsp2Id = Party_Idv3.From(CountryCode.Parse("DE"), Party_Id.Parse("GD2"));

        #endregion


        #region EachEMSPGetsTheCDRsOfItsOwnTokens()

        [Test]
        public async Task EachEMSPGetsTheCDRsOfItsOwnTokens()
        {

            var added1 = await cpoCommonAPI!.AddCDR(ACDR("CDR0001", emsp1Id));
            var added2 = await cpoCommonAPI. AddCDR(ACDR("CDR0002", emsp2Id));

            Assert.That(added1.IsSuccess && added2.IsSuccess, Is.True, "The CPO did not keep the CDRs.");

            var ofEMSP1 = await TheCPO(emsp1EMSPAPI).GetCDRs();
            var ofEMSP2 = await TheCPO(emsp2EMSPAPI).GetCDRs();

            Assert.Multiple(() => {

                Assert.That(ofEMSP1.StatusCode.Value, Is.EqualTo(1000), ofEMSP1.StatusMessage);
                Assert.That(ofEMSP2.StatusCode.Value, Is.EqualTo(1000), ofEMSP2.StatusMessage);

                Assert.That(ofEMSP1.Data?.Select(cdr => cdr.Id.ToString()), Is.EquivalentTo(new[] { "CDR0001" }),
                            "EMSP #1 is not given the CDRs of its own tokens alone.");

                Assert.That(ofEMSP2.Data?.Select(cdr => cdr.Id.ToString()), Is.EquivalentTo(new[] { "CDR0002" }),
                            "EMSP #2 is not given the CDRs of its own tokens alone.");

            });

        }

        #endregion

        #region AnEMSPGetsNoCDROfTheOthersTokens()

        [Test]
        public async Task AnEMSPGetsNoCDROfTheOthersTokens()
        {

            await cpoCommonAPI!.AddCDR(ACDR("CDR0001", emsp1Id));
            await cpoCommonAPI. AddCDR(ACDR("CDR0002", emsp2Id));

            var own    = await TheCPO(emsp1EMSPAPI).GetCDR(CDR_Id.Parse("CDR0001"));
            var other  = await TheCPO(emsp1EMSPAPI).GetCDR(CDR_Id.Parse("CDR0002"));

            Assert.Multiple(() => {

                Assert.That(own.StatusCode.Value,   Is.EqualTo(1000),      own.StatusMessage);
                Assert.That(own.Data?.Id.ToString(), Is.EqualTo("CDR0001"), "EMSP #1 is not given the CDR of its own token.");

                Assert.That(other.StatusCode.Value, Is.Not.EqualTo(1000),  "EMSP #1 is given the CDR of EMSP #2's token.");
                Assert.That(other.Data,             Is.Null,               "EMSP #1 is given the CDR of EMSP #2's token.");

            });

        }

        #endregion


        #region (private) TheCPO(EMSPAPI) / ACDR(Id, EMSPId)

        /// <summary>
        /// The given EMSP's client of the CPO.
        /// </summary>
        private static EMSP.HTTP.EMSP2CPO_HTTPClient TheCPO(EMSP_HTTPAPI? EMSPAPI)
        {

            var client = EMSPAPI?.GetCPOClient(
                             CountryCode: cpoId.CountryCode,
                             PartyId:     cpoId.PartyId
                         );

            Assert.That(client, Is.Not.Null);

            return client!;

        }

        /// <summary>
        /// A charge detail record of the CPO, of a token of the given EMSP.
        /// </summary>
        private static CDR ACDR(String Id, Party_Idv3 EMSPId)

            => new (
                   cpoId.CountryCode,
                   cpoId.PartyId,
                   CDR_Id.Parse(Id),
                   new DateTimeOffset(2026, 10, 1,  8, 0, 0, TimeSpan.Zero),
                   new DateTimeOffset(2026, 10, 1,  9, 0, 0, TimeSpan.Zero),
                   new CDRToken(
                       EMSPId.CountryCode,
                       EMSPId.PartyId,
                       Token_Id.   Parse($"{Id}TOKEN"),
                       TokenType.  RFID,
                       Contract_Id.Parse($"{EMSPId.CountryCode}-{EMSPId.PartyId}-C12345678-X")
                   ),
                   AuthMethod.WHITELIST,
                   new CDRLocation(
                       Location_Id.     Parse("LOC0001"),
                       "Biberweg 18",
                       "Jena",
                       Country.Germany,
                       GeoCoordinate.   Parse(50.9, 11.6),
                       EVSE_UId.        Parse("DE*GEF*E*LOC0001*1"),
                       EVSE_Id.         Parse("DE*GEF*E*LOC0001*1"),
                       Connector_Id.    Parse("1"),
                       ConnectorType.   IEC_62196_T2,
                       ConnectorFormats.SOCKET,
                       PowerTypes.      AC_3_PHASE
                   ),
                   Currency.EUR,
                   [
                       ChargingPeriod.Create(
                           new DateTimeOffset(2026, 10, 1,  8, 0, 0, TimeSpan.Zero),
                           [ CDRDimension.Create(CDRDimensionType.ENERGY, 10M) ]
                       )
                   ],
                   new Price(5.00m, 5.95m),
                   WattHour.FromKWh(10M),
                   TimeSpan.FromHours(1),
                   LastUpdated: new DateTimeOffset(2026, 10, 1, 9, 0, 0, TimeSpan.Zero)
               );

        #endregion

    }

}
