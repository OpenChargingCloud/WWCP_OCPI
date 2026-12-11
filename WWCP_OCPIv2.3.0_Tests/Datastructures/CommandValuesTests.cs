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

using org.GraphDefined.Vanaheimr.Hermod.HTTP;

using cloud.charging.open.protocols.OCPI;
using cloud.charging.open.protocols.WWCP.NetworkingNode;

#endregion

namespace cloud.charging.open.protocols.OCPIv2_3_0.UnitTests.Datastructures
{

    /// <summary>
    /// A command remembers whom it was sent to, and its result is taken from
    /// there alone.
    /// </summary>
    [TestFixture]
    public class CommandValuesTests
    {

        private static StopSessionCommand ACommand()

            => new (Session_Id.Parse("S1"),
                    URL.Parse("http://127.0.0.1/ocpi/v2.3.0/emsp/commands/STOP_SESSION/C1"),
                    Command_Id.Parse("C1"));


        #region ACommandOverHTTP_IsAnsweredByItsPartyAlone()

        [Test]
        public void ACommandOverHTTP_IsAnsweredByItsPartyAlone()
        {

            var values = CommandValues.FromCommand(ACommand(), RemoteParty_Id.Parse("DE-CP1_CPO"));

            Assert.Multiple(() => {
                Assert.That(values.IsAnsweredBy(RemoteParty_Id.Parse("DE-CP1_CPO")),           Is.True,  "The party the command went to is not taken.");
                Assert.That(values.IsAnsweredBy(RemoteParty_Id.Parse("DE-CP2_CPO")),           Is.False, "Another party is taken.");
                Assert.That(values.IsAnsweredBy(null),                                          Is.False, "No party is taken.");
                Assert.That(values.IsAnsweredOverTheLineBy(NetworkingNode_Id.Parse("cp1")),    Is.False, "A node is taken for a command sent over HTTP.");
            });

        }

        #endregion

        #region ACommandOverTheLine_IsAnsweredByItsNodeAlone()

        [Test]
        public void ACommandOverTheLine_IsAnsweredByItsNodeAlone()
        {

            var values = CommandValues.FromCommandOverTheLine(ACommand(), NetworkingNode_Id.Parse("cp1"));

            Assert.Multiple(() => {
                Assert.That(values.IsAnsweredOverTheLineBy(NetworkingNode_Id.Parse("cp1")),    Is.True,  "The node the command went to is not taken.");
                Assert.That(values.IsAnsweredOverTheLineBy(NetworkingNode_Id.Parse("cp2")),    Is.False, "Another node is taken.");
                Assert.That(values.IsAnsweredBy(RemoteParty_Id.Parse("DE-CP1_CPO")),           Is.False, "A party is taken for a command sent over the line.");
            });

        }

        #endregion

        #region ACommandOfUnknownDestination_IsAnsweredByNone()

        [Test]
        public void ACommandOfUnknownDestination_IsAnsweredByNone()
        {

            var values = CommandValues.FromCommand(ACommand());

            Assert.Multiple(() => {
                Assert.That(values.IsAnsweredBy(RemoteParty_Id.Parse("DE-CP1_CPO")),           Is.False, "A party is taken for a command sent to none known.");
                Assert.That(values.IsAnsweredOverTheLineBy(NetworkingNode_Id.Parse("cp1")),    Is.False, "A node is taken for a command sent to none known.");
            });

        }

        #endregion

    }

}
