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

using cloud.charging.open.protocols.OCPI.Transport;

#endregion

namespace cloud.charging.open.protocols.OCPI.UnitTests.Transport
{

    /// <summary>
    /// How the name of an action in a frame is read: its namespace, the action,
    /// and its version.
    /// </summary>
    [TestFixture]
    public class OCPIActionNameTests
    {

        [TestCase("PutLocation",                       null,          "PutLocation",          null)]
        [TestCase("PutLocation.v2.3.0",                null,          "PutLocation",          "2.3.0")]
        [TestCase("ocpi.PutLocation.v2.3.0",           "ocpi",        "PutLocation",          "2.3.0")]
        [TestCase("ocpi.PutLocation",                  "ocpi",        "PutLocation",          null)]
        [TestCase("nltnm.GetParkingBarriers",          "nltnm",       "GetParkingBarriers",   null)]
        [TestCase("com.example.GetSomething.v1.0",     "com.example", "GetSomething",         "1.0")]
        [TestCase("15118.SessionSetup.v20",            "15118",       "SessionSetup",         "20")]

        // Not a version, and so a part of the name.
        [TestCase("PutLocation.V2.3.0",                "PutLocation.V2.3", "0",               null)]
        [TestCase("PutLocation.v",                     "PutLocation", "v",                    null)]
        [TestCase("PutLocation.v2.3.",                 "PutLocation.v2.3", "",                null)]
        [TestCase("PutLocation.v2.3.0\n",              "PutLocation.v2.3", "0\n",             null)]
        public void IsRead(String Text, String? Namespace, String Action, String? Version)
        {

            var name = OCPIActionName.Parse(Text);

            Assert.That(name,             Is.EqualTo(new OCPIActionName(Namespace, Action, Version)));
            Assert.That(name.ToString(),  Is.EqualTo(Text));

        }

        [TestCase("GetLocations",           true)]
        [TestCase("ocpi.GetLocations",      true)]
        [TestCase("OCPI.GetLocations",      false)]
        [TestCase("ocpp.GetLocations",      false)]
        [TestCase("x.ocpi.GetLocations",    false)]
        public void IsOfOCPI(String Text, Boolean Expected)
            => Assert.That(OCPIActionName.Parse(Text).IsOfOCPI, Is.EqualTo(Expected));

    }

}
