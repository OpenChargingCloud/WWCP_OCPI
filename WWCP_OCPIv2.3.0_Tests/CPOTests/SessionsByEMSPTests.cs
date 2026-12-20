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

using cloud.charging.open.protocols.OCPI;
using org.GraphDefined.Vanaheimr.MetrologicalCBOR;

#endregion

namespace cloud.charging.open.protocols.OCPIv2_3_0.UnitTests
{

    /// <summary>
    /// A CPO with two EMSPs: each EMSP that asks for the CPO's sessions is
    /// given the sessions of its own tokens, and not the other's.
    /// </summary>
    [TestFixture]
    public class SessionsByEMSPTests : ANodeTests
    {

        #region Data

        private static readonly Party_Idv3 cpoId   = Party_Idv3.From(CountryCode.Parse("DE"), Party_Id.Parse("GEF"));
        private static readonly Party_Idv3 emsp1Id = Party_Idv3.From(CountryCode.Parse("DE"), Party_Id.Parse("GDF"));
        private static readonly Party_Idv3 emsp2Id = Party_Idv3.From(CountryCode.Parse("DE"), Party_Id.Parse("GD2"));

        #endregion


        #region EachEMSPGetsTheSessionsOfItsOwnTokens()

        [Test]
        public async Task EachEMSPGetsTheSessionsOfItsOwnTokens()
        {

            var added1 = await cpoCommonAPI!.AddSession(ASession("SESSION0001", emsp1Id));
            var added2 = await cpoCommonAPI. AddSession(ASession("SESSION0002", emsp2Id));

            Assert.That(added1.IsSuccess && added2.IsSuccess, Is.True, "The CPO did not keep the sessions.");

            var ofEMSP1 = await TheCPO(emsp1EMSPAPI).GetSessions();
            var ofEMSP2 = await TheCPO(emsp2EMSPAPI).GetSessions();

            Assert.Multiple(() => {

                Assert.That(ofEMSP1.StatusCode.Value, Is.EqualTo(1000), ofEMSP1.StatusMessage);
                Assert.That(ofEMSP2.StatusCode.Value, Is.EqualTo(1000), ofEMSP2.StatusMessage);

                Assert.That(ofEMSP1.Data?.Select(session => session.Id.ToString()), Is.EquivalentTo(new[] { "SESSION0001" }),
                            "EMSP #1 is not given the sessions of its own tokens alone.");

                Assert.That(ofEMSP2.Data?.Select(session => session.Id.ToString()), Is.EquivalentTo(new[] { "SESSION0002" }),
                            "EMSP #2 is not given the sessions of its own tokens alone.");

            });

        }

        #endregion

        #region AnEMSPGetsNoSessionOfTheOthersTokens()

        [Test]
        public async Task AnEMSPGetsNoSessionOfTheOthersTokens()
        {

            await cpoCommonAPI!.AddSession(ASession("SESSION0001", emsp1Id));
            await cpoCommonAPI. AddSession(ASession("SESSION0002", emsp2Id));

            var own    = await TheCPO(emsp1EMSPAPI).GetSession(Session_Id.Parse("SESSION0001"));
            var other  = await TheCPO(emsp1EMSPAPI).GetSession(Session_Id.Parse("SESSION0002"));

            Assert.Multiple(() => {

                Assert.That(own.StatusCode.Value,     Is.EqualTo(1000),          own.StatusMessage);
                Assert.That(own.Data?.Id.ToString(),  Is.EqualTo("SESSION0001"), "EMSP #1 is not given the session of its own token.");

                Assert.That(other.StatusCode.Value,   Is.Not.EqualTo(1000),      "EMSP #1 is given the session of EMSP #2's token.");
                Assert.That(other.Data,               Is.Null,                   "EMSP #1 is given the session of EMSP #2's token.");

            });

        }

        #endregion


        #region (private) TheCPO(EMSPAPI) / ASession(Id, EMSPId)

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
        /// A session of the CPO, of a token of the given EMSP.
        /// </summary>
        private static Session ASession(String Id, Party_Idv3 EMSPId)

            => new (
                   cpoId.CountryCode,
                   cpoId.PartyId,
                   Session_Id.Parse(Id),
                   new DateTimeOffset(2026, 10, 1,  8, 0, 0, TimeSpan.Zero),
                   WattHour.FromKWh(1.11M),
                   new CDRToken(
                       EMSPId.CountryCode,
                       EMSPId.PartyId,
                       Token_Id.   Parse($"{Id}TOKEN"),
                       TokenType.  RFID,
                       Contract_Id.Parse($"{EMSPId.CountryCode}-{EMSPId.PartyId}-C12345678-X")
                   ),
                   AuthMethod.WHITELIST,
                   Location_Id. Parse("LOC0001"),
                   EVSE_UId.    Parse("DE*GEF*E*LOC0001*1"),
                   Connector_Id.Parse("1"),
                   Currency.EUR,
                   SessionStatusType.ACTIVE,
                   LastUpdated: new DateTimeOffset(2026, 10, 1, 8, 30, 0, TimeSpan.Zero)
               );

        #endregion

    }

}
