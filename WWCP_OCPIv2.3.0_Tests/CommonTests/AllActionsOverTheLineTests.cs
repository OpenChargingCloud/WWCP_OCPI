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

using System.Net;
using System.Net.Sockets;
using System.Collections.Concurrent;

using NUnit.Framework;

using Newtonsoft.Json.Linq;

using org.GraphDefined.Vanaheimr.Illias;
using org.GraphDefined.Vanaheimr.Hermod;
using org.GraphDefined.Vanaheimr.Hermod.HTTP;
using org.GraphDefined.Vanaheimr.Hermod.SSH;
using org.GraphDefined.Vanaheimr.Hermod.SSH.Client;
using org.GraphDefined.Vanaheimr.Hermod.SSH.Server;
using org.GraphDefined.Vanaheimr.Hermod.Messaging;
using org.GraphDefined.Vanaheimr.MetrologicalCBOR;

using cloud.charging.open.protocols.OCPI;
using cloud.charging.open.protocols.OCPI.Transport;
using cloud.charging.open.protocols.WWCP.SSH;
using cloud.charging.open.protocols.WWCP.WebSockets;
using cloud.charging.open.protocols.WWCP.NetworkingNode;

#endregion

namespace cloud.charging.open.protocols.OCPIv2_3_0.UnitTests
{

    /// <summary>
    /// How OCPI goes over a line.
    /// </summary>
    public enum LineOfOCPI
    {
        WebSocket_JSON,
        WebSocket_CBOR,
        SSH_JSON,
        SSH_CBOR
    }


    /// <summary>
    /// The locations, sessions, charge detail records, tariffs, tokens and
    /// commands of OCPI 2.3.0 between a CPO and two EMSPs, with the stores of
    /// the CPO and the EMSPs behind them: the same over a WebSocket and over
    /// SSH, as JSON and as CBOR.
    /// </summary>
    /// <remarks>
    /// The node of the CPO listens, and those of the EMSPs connect to it: who
    /// connects does not say who may ask.
    /// </remarks>
    [TestFixture(LineOfOCPI.WebSocket_JSON)]
    [TestFixture(LineOfOCPI.WebSocket_CBOR)]
    [TestFixture(LineOfOCPI.SSH_JSON)]
    [TestFixture(LineOfOCPI.SSH_CBOR)]
    public class AllActionsOverTheLineTests(LineOfOCPI Line) : ANodeTests
    {

        #region Data

        private static readonly NetworkingNode_Id  cpoNodeId     = NetworkingNode_Id.Parse("cpo-01");
        private static readonly NetworkingNode_Id  emsp1NodeId   = NetworkingNode_Id.Parse("emsp-01");
        private static readonly NetworkingNode_Id  emsp2NodeId   = NetworkingNode_Id.Parse("emsp-02");

        private static readonly Party_Idv3         cpoId         = Party_Idv3.From(CountryCode.Parse("DE"), Party_Id.Parse("GEF"));
        private static readonly Party_Idv3         emsp1Id       = Party_Idv3.From(CountryCode.Parse("DE"), Party_Id.Parse("GDF"));
        private static readonly Party_Idv3         emsp2Id       = Party_Idv3.From(CountryCode.Parse("DE"), Party_Id.Parse("GD2"));
        private static readonly Party_Idv3         ptpId         = Party_Idv3.From(CountryCode.Parse("DE"), Party_Id.Parse("PTP"));

        private static readonly Location_Id        locationId    = Location_Id. Parse("LOC1");
        private static readonly EVSE_UId           evseUId       = EVSE_UId.    Parse("E1");
        private static readonly Connector_Id       connectorId   = Connector_Id.Parse("1");
        private static readonly Session_Id         sessionId     = Session_Id.  Parse("S1");
        private static readonly CDR_Id             cdrId         = CDR_Id.      Parse("C1");
        private static readonly Tariff_Id          tariffId      = Tariff_Id.   Parse("T1");
        private static readonly Token_Id           tokenId       = Token_Id.    Parse("04A1B2C3");

        private readonly ISshHostKey               hostKey       = SshHostKey.GenerateEd25519();
        private readonly ISshHostKey               clientKey     = SshHostKey.GenerateEd25519();

        private readonly List<Func<Task>>          stops         = [];

        private OCPINetworkingNode                 cpoNode       = null!;
        private OCPINetworkingNode                 emsp1Node     = null!;
        private OCPINetworkingNode                 emsp2Node     = null!;

        /// <summary>
        /// Everything the node of the CPO is asked, as it comes over the line.
        /// </summary>
        private readonly ConcurrentQueue<(String Action, JObject Payload)>  askedOfTheCPO = [];

        private IPPort                             port;

        /// <summary>
        /// The role the second EMSP comes in.
        /// </summary>
        private OCPIParty                          secondParty   = new (emsp2Id, Role.EMSP);

        private Boolean OverSSH
            => Line is LineOfOCPI.SSH_JSON or LineOfOCPI.SSH_CBOR;

        private String Subprotocol
            => Line is LineOfOCPI.WebSocket_CBOR or LineOfOCPI.SSH_CBOR
                   ? OCPIWireNames.CBOROf       ("2.3.0")
                   : OCPIWireNames.SubprotocolOf("2.3.0");

        #endregion

        #region SetupEachTest() / StopTheNodes()

        public override async Task SetupEachTest()
        {

            await base.SetupEachTest();

            secondParty  = new OCPIParty(emsp2Id, Role.EMSP);
            askedOfTheCPO.Clear();

            cpoNode      = new OCPINetworkingNode(cpoNodeId);
            emsp1Node    = new OCPINetworkingNode(emsp1NodeId);
            emsp2Node    = new OCPINetworkingNode(emsp2NodeId);

            cpoNode.  Messaging.PartyOf      = line => line.FarEnd == emsp1NodeId ? new OCPIParty(emsp1Id, Role.EMSP)
                                                     : line.FarEnd == emsp2NodeId ? secondParty
                                                     : null;
            emsp1Node.Messaging.PartyOf      = line => line.FarEnd == cpoNodeId   ? new OCPIParty(cpoId,   Role.CPO)  : null;
            emsp2Node.Messaging.PartyOf      = line => line.FarEnd == cpoNodeId   ? new OCPIParty(cpoId,   Role.CPO)  : null;

            cpoNode.  Messaging.RequestGate  = (line, action, payload) => {
                askedOfTheCPO.Enqueue((action, (JObject) payload.DeepClone()));
                return null;
            };

            cpoCPOAPI!.   AnswerOverTheLine(cpoNode.  Messaging);
            emsp1EMSPAPI!.AnswerOverTheLine(emsp1Node.Messaging);
            emsp2EMSPAPI!.AnswerOverTheLine(emsp2Node.Messaging);

            await Listen();
            await Connect(emsp1Node, emsp1NodeId);
            await Connect(emsp2Node, emsp2NodeId);

        }

        [TearDown]
        public async Task StopTheNodes()
        {

            foreach (var stop in Enumerable.Reverse(stops))
            {
                try
                {
                    await stop();
                }
                catch
                { }
            }

            stops.Clear();

        }

        #endregion


        // Locations

        #region GetLocations_WindowAndPages()

        [Test]
        public async Task GetLocations_WindowAndPages()
        {

            for (var i = 1; i <= 3; i++)
                Good(await cpoCommonAPI!.AddLocation(ALocation($"LOC{i}", At(i))));

            var all     = Good(await emsp1Node.Messaging.SendGetLocations(cpoNodeId));
            var second  = Good(await emsp1Node.Messaging.SendGetLocations(cpoNodeId, new ObjectsQuery(Offset: 1, Limit: 1)));
            var from    = Good(await emsp1Node.Messaging.SendGetLocations(cpoNodeId, new ObjectsQuery(From: At(2))));
            var to      = Good(await emsp1Node.Messaging.SendGetLocations(cpoNodeId, new ObjectsQuery(To:   At(2))));
            var past    = Good(await emsp1Node.Messaging.SendGetLocations(cpoNodeId, new ObjectsQuery(Offset: 3)));

            Assert.Multiple(() => {

                Assert.That(Ids(all),            Is.EqualTo(new[] { "LOC1", "LOC2", "LOC3" }));
                Assert.That(all.   TotalCount,   Is.EqualTo(3));

                Assert.That(Ids(second),         Is.EqualTo(new[] { "LOC2" }));
                Assert.That(second.TotalCount,   Is.EqualTo(3), "The total is that of the window, not of the page.");

                Assert.That(Ids(from),           Is.EqualTo(new[] { "LOC2", "LOC3" }), "'date_from' is part of the window.");
                Assert.That(from.  TotalCount,   Is.EqualTo(2));
                Assert.That(Ids(to),             Is.EqualTo(new[] { "LOC1" }),         "'date_to' is not.");

                Assert.That(past.  Items,        Is.Empty);
                Assert.That(past.  TotalCount,   Is.EqualTo(3));

                Assert.That(all.Items[0].EVSEs.Single().Connectors.Single().Id, Is.EqualTo(connectorId));
                Assert.That(all.Items[0].LastUpdated,                           Is.EqualTo(At(1)));

            });

            static IEnumerable<String> Ids(ObjectList<Location> List)
                => List.Items.Select(location => location.Id.ToString());

        }

        #endregion

        #region GetLocations_AnAnswerStaysBelow1MiB()

        /// <summary>
        /// The answerer sends fewer than there are, and whoever asks on by the
        /// number received has them all in the end.
        /// </summary>
        [Test]
        public async Task GetLocations_AnAnswerStaysBelow1MiB()
        {

            for (var i = 1; i <= 30; i++)
            {
                var json = ALocation($"LOC{i:D2}", At(i)).ToJSON();
                json["directions"] = new JArray(new JObject(new JProperty("language", "en"), new JProperty("text", new String('x', 60000))));
                Assert.That(Location.TryParse(json, out var location, out var errorResponse), Is.True, errorResponse);
                Good(await cpoCommonAPI!.AddLocation(location!));
            }

            var received = new List<Location>();
            var pages    = 0;

            while (true)
            {

                var page = Good(await emsp1Node.Messaging.SendGetLocations(cpoNodeId, new ObjectsQuery(Offset: (UInt64) received.Count)));

                Assert.That(page.TotalCount, Is.EqualTo(30));

                if (page.Items.Count == 0)
                    break;

                Assert.That(page.Items.Sum(location => location.ToJSON().ToString(Newtonsoft.Json.Formatting.None).Length), Is.LessThan(1024 * 1024));

                received.AddRange(page.Items);
                pages++;

            }

            Assert.Multiple(() => {
                Assert.That(pages,                                                     Is.GreaterThan(1));
                Assert.That(received.Select(location => location.Id.ToString()),       Is.EqualTo(Enumerable.Range(1, 30).Select(i => $"LOC{i:D2}")));
            });

        }

        #endregion

        #region SingleLocations_TheOriginalAndTheCopy()

        /// <summary>
        /// One message for both: an EMSP is given the CPO's, and the CPO what
        /// the EMSP has of it.
        /// </summary>
        [Test]
        public async Task SingleLocations_TheOriginalAndTheCopy()
        {

            Good(await cpoCommonAPI!.  AddLocation(ALocation("LOC1", At(2), Name: "The original")));
            Good(await emsp1CommonAPI!.AddLocation(ALocation("LOC1", At(1), Name: "The copy")));

            var original    = Good(await emsp1Node.Messaging.SendGetLocation (cpoNodeId,   cpoId, locationId));
            var copy        = Good(await cpoNode.  Messaging.SendGetLocation (emsp1NodeId, cpoId, locationId));

            var evse        = Good(await emsp1Node.Messaging.SendGetEVSE     (cpoNodeId,   cpoId, locationId, evseUId));
            var evseCopy    = Good(await cpoNode.  Messaging.SendGetEVSE     (emsp1NodeId, cpoId, locationId, evseUId));

            var connector   = Good(await emsp1Node.Messaging.SendGetConnector(cpoNodeId,   cpoId, locationId, evseUId, connectorId));
            var connCopy    = Good(await cpoNode.  Messaging.SendGetConnector(emsp1NodeId, cpoId, locationId, evseUId, connectorId));

            Assert.Multiple(() => {
                Assert.That(original. Name,          Is.EqualTo("The original"));
                Assert.That(copy.     Name,          Is.EqualTo("The copy"));
                Assert.That(evse.     LastUpdated,   Is.EqualTo(At(2)));
                Assert.That(evseCopy. LastUpdated,   Is.EqualTo(At(1)));
                Assert.That(connector.LastUpdated,   Is.EqualTo(At(2)));
                Assert.That(connCopy. LastUpdated,   Is.EqualTo(At(1)));
            });

        }

        #endregion

        #region SingleLocations_WhatIsNotKnown()

        [Test]
        public async Task SingleLocations_WhatIsNotKnown()
        {

            Good(await cpoCommonAPI!.AddLocation(ALocation("LOC1", At(1))));

            NotKnown(await emsp1Node.Messaging.SendGetLocation (cpoNodeId,   cpoId, Location_Id.Parse("LOC9")),                                          2003);
            NotKnown(await emsp1Node.Messaging.SendGetEVSE     (cpoNodeId,   cpoId, locationId, EVSE_UId.Parse("E9")),                                   2003);
            NotKnown(await emsp1Node.Messaging.SendGetConnector(cpoNodeId,   cpoId, locationId, evseUId, Connector_Id.Parse("9")),                       2003);
            NotKnown(await cpoNode.  Messaging.SendGetLocation (emsp1NodeId, cpoId, locationId),                                                         2003);

            // A CPO asks for its own alone.
            Refused (await cpoNode.  Messaging.SendGetLocation (emsp1NodeId, emsp2Id, locationId));

            // And an EMSP asks a CPO for no list of what it has not.
            Refused (await cpoNode.  Messaging.SendGetLocations(emsp1NodeId), OCPIFrameErrors.NotImplemented);

        }

        #endregion

        #region PutLocationEVSEConnector_AndAgain()

        [Test]
        public async Task PutLocationEVSEConnector_AndAgain()
        {

            var location   = ALocation ("LOC1", At(1));
            var newEVSE    = AnEVSE    ("E2",   At(2));
            var connector  = AConnector("2",    At(3));

            // Whatever is sent twice, as its answer was lost, is taken once.
            for (var i = 0; i < 2; i++)
                Good(await cpoNode.Messaging.SendPutLocation (emsp1NodeId, location));

            for (var i = 0; i < 2; i++)
                Good(await cpoNode.Messaging.SendPutEVSE     (emsp1NodeId, cpoId, locationId, newEVSE));

            for (var i = 0; i < 2; i++)
                Good(await cpoNode.Messaging.SendPutConnector(emsp1NodeId, cpoId, locationId, evseUId, connector));

            var stored = TheLocation();

            Assert.Multiple(() => {
                Assert.That(stored.EVSEs.Select(evse => evse.UId.ToString()),                                  Is.EquivalentTo(new[] { "E1", "E2" }));
                Assert.That(TheEVSE("E1").Connectors.Select(c => c.Id.ToString()),                             Is.EquivalentTo(new[] { "1", "2" }));
                Assert.That(TheEVSE("E2").Connectors.Select(c => c.Id.ToString()),                             Is.EquivalentTo(new[] { "1" }));
                Assert.That(TheEVSE("E1").LastUpdated,                                                         Is.EqualTo(At(3)));
                Assert.That(stored.LastUpdated,                                                                Is.EqualTo(At(3)));
            });

            // Older news is answered as if it had been taken, and is not.
            Good(await cpoNode.Messaging.SendPutLocation (emsp1NodeId, ALocation("LOC1", At(0), Name: "Older")));
            Good(await cpoNode.Messaging.SendPutEVSE     (emsp1NodeId, cpoId, locationId, AnEVSE("E2", At(0), "BLOCKED")));
            Good(await cpoNode.Messaging.SendPutConnector(emsp1NodeId, cpoId, locationId, evseUId, AConnector("2", At(0), MaxVoltage: 230)));

            Assert.Multiple(() => {
                Assert.That(TheLocation().Name,                                                                Is.EqualTo("A location"));
                Assert.That(TheEVSE("E2").Status,                                                              Is.EqualTo(StatusType.AVAILABLE));
                Assert.That(TheEVSE("E1").Connectors.Single(c => c.Id.ToString() == "2").MaxVoltage.ToString(), Is.EqualTo(connector.MaxVoltage.ToString()));
            });

            // Of the same moment, and another content.
            Wrong(await cpoNode.Messaging.SendPutConnector(emsp1NodeId, cpoId, locationId, evseUId, AConnector("2", At(3), MaxVoltage: 230)));

            // What it is of must be there.
            NotKnown(await cpoNode.Messaging.SendPutEVSE     (emsp1NodeId, cpoId, Location_Id.Parse("LOC9"), newEVSE),                      2003);
            NotKnown(await cpoNode.Messaging.SendPutConnector(emsp1NodeId, cpoId, locationId, EVSE_UId.Parse("E9"), connector),             2003);

        }

        #endregion

        #region AConnectorChangedBeforeItsEVSE_IsStored()

        /// <summary>
        /// A connector that was changed after what is known of it, but before
        /// its EVSE changed: it was in the EVSE and in no location stored, and
        /// nobody was told.
        /// </summary>
        [Test]
        public async Task AConnectorChangedBeforeItsEVSE_IsStored()
        {

            Good(await cpoNode.Messaging.SendPutLocation(emsp1NodeId, ALocation("LOC1", At(1))));
            Good(await cpoNode.Messaging.SendPatchEVSE  (emsp1NodeId, cpoId, locationId, evseUId, Patch(At(5), new JProperty("status", "CHARGING"))));

            var told = 0;
            emsp1CommonAPI!.OnLocationChanged += location => { Interlocked.Increment(ref told); return Task.CompletedTask; };

            Good(await cpoNode.Messaging.SendPatchConnector(emsp1NodeId, cpoId, locationId, evseUId, connectorId, Patch(At(3), new JProperty("max_voltage", 230))));

            Assert.Multiple(() => {
                Assert.That(told,                                               Is.EqualTo(1));
                Assert.That(TheEVSE("E1").Connectors.Single().ToJSON()["max_voltage"]!.Value<Int32>(), Is.EqualTo(230));
                Assert.That(TheEVSE("E1").Status,                               Is.EqualTo(StatusType.CHARGING));
                Assert.That(TheEVSE("E1").LastUpdated,                          Is.EqualTo(At(5)), "An EVSE does not go back in time for a connector.");
            });

        }

        #endregion

        #region PatchLocationEVSEConnector()

        [Test]
        public async Task PatchLocationEVSEConnector()
        {

            Good(await cpoNode.Messaging.SendPutLocation(emsp1NodeId, ALocation("LOC1", At(1))));

            for (var i = 0; i < 2; i++)
            {
                Good(await cpoNode.Messaging.SendPatchLocation (emsp1NodeId, cpoId, locationId,                       Patch(At(2), new JProperty("name",        "Another name"))));
                Good(await cpoNode.Messaging.SendPatchEVSE     (emsp1NodeId, cpoId, locationId, evseUId,              Patch(At(3), new JProperty("status",      "CHARGING"))));
                Good(await cpoNode.Messaging.SendPatchConnector(emsp1NodeId, cpoId, locationId, evseUId, connectorId, Patch(At(4), new JProperty("max_voltage", 230))));
            }

            // Older news, as JSON and as CBOR.
            Good(await cpoNode.Messaging.SendPatchLocation (emsp1NodeId, cpoId, locationId,                       Patch(At(0), new JProperty("name",        "Older"))));
            Good(await cpoNode.Messaging.SendPatchEVSE     (emsp1NodeId, cpoId, locationId, evseUId,              Patch(At(0), new JProperty("status",      "BLOCKED"))));
            Good(await cpoNode.Messaging.SendPatchConnector(emsp1NodeId, cpoId, locationId, evseUId, connectorId, Patch(At(0), new JProperty("max_voltage", 100))));

            Assert.Multiple(() => {
                Assert.That(TheLocation().Name,                    Is.EqualTo("Another name"));
                Assert.That(TheEVSE("E1").Status,                  Is.EqualTo(StatusType.CHARGING));
                Assert.That(TheEVSE("E1").Connectors.Single().ToJSON()["max_voltage"]!.Value<Int32>(), Is.EqualTo(230));
                Assert.That(TheLocation().LastUpdated,             Is.EqualTo(At(4)));
            });

            NotKnown(await cpoNode.Messaging.SendPatchLocation (emsp1NodeId, cpoId, Location_Id.Parse("LOC9"),                           Patch(At(9))), 2003);
            NotKnown(await cpoNode.Messaging.SendPatchConnector(emsp1NodeId, cpoId, locationId, evseUId, Connector_Id.Parse("9"),        Patch(At(9))), 2003);

        }

        #endregion

        #region APatch_SaysWhenAndNotWhose()

        [Test]
        public async Task APatch_SaysWhenAndNotWhose()
        {

            Good (await cpoNode.Messaging.SendPutLocation(emsp1NodeId, ALocation("LOC1", At(1))));

            Wrong(await cpoNode.Messaging.SendPatchLocation(emsp1NodeId, cpoId, locationId, new JObject(new JProperty("name", "Never"))));
            Wrong(await cpoNode.Messaging.SendPatchLocation(emsp1NodeId, cpoId, locationId, Patch(At(2), new JProperty("id",       "LOC2"))));
            Wrong(await cpoNode.Messaging.SendPatchLocation(emsp1NodeId, cpoId, locationId, Patch(At(2), new JProperty("party_id", "XXX"))));
            Wrong(await cpoNode.Messaging.SendPatchEVSE    (emsp1NodeId, cpoId, locationId, evseUId, Patch(At(2), new JProperty("uid", "E2"))));

            Assert.That(TheLocation().LastUpdated, Is.EqualTo(At(1)));

        }

        #endregion

        #region AnotherPartysObjects_AreRefused()

        /// <summary>
        /// Every message that changes something, about an object of a party the
        /// line is not of.
        /// </summary>
        [Test]
        public async Task AnotherPartysObjects_AreRefused()
        {

            static JObject OfAnother(JObject JSON)
            {
                JSON["party_id"] = "XXX";
                return JSON;
            }

            foreach (var (action, payload) in new (String, JObject)[] {
                         (LocationMessages.PutLocation,     OfAnother(ALocation("LOC1", At(1)).ToJSON())),
                         (LocationMessages.PutEVSE,         OfAnother(new PutEVSERequest       (cpoId, locationId, AnEVSE("E1", At(1))).                                ToJSON())),
                         (LocationMessages.PutConnector,    OfAnother(new PutConnectorRequest  (cpoId, locationId, evseUId, AConnector("1", At(1))).                   ToJSON())),
                         (LocationMessages.PatchLocation,   OfAnother(new PatchLocationRequest (cpoId, locationId, Patch(At(1))).                                       ToJSON())),
                         (LocationMessages.PatchEVSE,       OfAnother(new PatchEVSERequest     (cpoId, locationId, evseUId, Patch(At(1))).                              ToJSON())),
                         (LocationMessages.PatchConnector,  OfAnother(new PatchConnectorRequest(cpoId, locationId, evseUId, connectorId, Patch(At(1))).                 ToJSON())),
                         (SessionMessages. PutSession,      OfAnother(ASession("S1", emsp1Id, At(1)).ToJSON())),
                         (SessionMessages. PatchSession,    OfAnother(new PatchSessionRequest  (cpoId, sessionId, Patch(At(1))).                                        ToJSON())),
                         (CDRMessages.     PostCDR,         OfAnother(ACDR("C1", emsp1Id, At(1)).ToJSON())),
                         (TariffMessages.  PutTariff,       OfAnother(ATariff("T1", At(1)).ToJSON())),
                         (TariffMessages.  DeleteTariff,    OfAnother(new TariffRequest        (cpoId, tariffId).                                                       ToJSON()))
                     })
            {
                Refused(await cpoNode.Messaging.SendRequest(emsp1NodeId, "2.3.0", action, payload));
            }

            Refused(await emsp1Node.Messaging.SendPutToken  (cpoNodeId, AToken(emsp2Id, At(1))));
            Refused(await emsp1Node.Messaging.SendPatchToken(cpoNodeId, emsp2Id, tokenId, Patch(At(1))));

            // And who says it is somebody else.
            var disguised = ALocation("LOC1", At(1)).ToJSON();
            disguised["from_country_code"]  = "DE";
            disguised["from_party_id"]      = "XXX";

            Refused(await cpoNode.Messaging.SendRequest(emsp1NodeId, "2.3.0", LocationMessages.PutLocation, disguised));

            Assert.That(emsp1CommonAPI!.GetLocations(), Is.Empty);

        }

        #endregion

        #region UnknownProperties_AreIgnored()

        [Test]
        public async Task UnknownProperties_AreIgnored()
        {

            var location = ALocation("LOC1", At(1)).ToJSON();
            location["x_vendor"]                 = new JObject(new JProperty("anything", 1));
            location["evses"]![0]!["x_vendor"]   = "anything";

            Good(await cpoNode.Messaging.SendRequest(emsp1NodeId, "2.3.0", LocationMessages.PutLocation, location));

            var patch = new PatchLocationRequest(cpoId, locationId, Patch(At(2), new JProperty("name", "Another name"))).ToJSON();
            patch["x_vendor"] = "anything";

            Good(await cpoNode.Messaging.SendRequest(emsp1NodeId, "2.3.0", LocationMessages.PatchLocation, patch));

            Assert.That(TheLocation().Name, Is.EqualTo("Another name"));

            Good(await cpoCommonAPI!.AddLocation(ALocation("LOC1", At(1))));

            Good(await emsp1Node.Messaging.SendRequest(cpoNodeId, "2.3.0", LocationMessages.GetLocations, new JObject(new JProperty("x_vendor", "anything"))));

        }

        #endregion

        #region EVSEsAtTheSameTime_NoneIsLost()

        [Test]
        public async Task EVSEsAtTheSameTime_NoneIsLost()
        {

            Good(await cpoNode.Messaging.SendPutLocation(emsp1NodeId, ALocation("LOC1", At(1))));

            var results = await Task.WhenAll(Enumerable.Range(2, 40).Select(i => cpoNode.Messaging.SendPutEVSE(emsp1NodeId, cpoId, locationId, AnEVSE($"E{i}", At(i)))));

            foreach (var result in results)
                Good(result);

            Assert.That(TheLocation().EVSEs.Count(), Is.EqualTo(41));

        }

        #endregion


        // From the future

        #region WhatWasChangedInTheFuture_IsRefused()

        /// <summary>
        /// A clock that is wrong by more than five minutes would keep back every
        /// later change, as older news.
        /// </summary>
        [Test]
        public async Task WhatWasChangedInTheFuture_IsRefused()
        {

            Good(await cpoNode.Messaging.SendPutLocation(emsp1NodeId, ALocation("LOC1", At(1))));
            Good(await cpoNode.Messaging.SendPutSession (emsp1NodeId, ASession ("S1", emsp1Id, At(1))));
            Good(await cpoNode.Messaging.SendPutTariff  (emsp1NodeId, ATariff  ("T1", At(1))));
            Good(await emsp1Node.Messaging.SendPutToken (cpoNodeId,   AToken   (emsp1Id, At(1))));

            var tomorrow  = DateTimeOffset.UtcNow + TimeSpan.FromDays(1);

            // A location of now, with an EVSE and its connector of tomorrow.
            var within    = ALocation("LOC1", At(2)).ToJSON();
            within["evses"]![0]!["connectors"]![0]!["last_updated"] = tomorrow.ToISO8601();

            Wrong(await cpoNode.  Messaging.SendPutLocation   (emsp1NodeId, ALocation("LOC1", tomorrow)));
            Wrong(await cpoNode.  Messaging.SendPutLocation   (emsp1NodeId, ALocation("LOC2", tomorrow)));
            Wrong(await cpoNode.  Messaging.SendRequest       (emsp1NodeId, "2.3.0", "PutLocation", within));
            Wrong(await cpoNode.  Messaging.SendPutEVSE       (emsp1NodeId, cpoId, locationId, AnEVSE("E1", tomorrow)));
            Wrong(await cpoNode.  Messaging.SendPutConnector  (emsp1NodeId, cpoId, locationId, evseUId, AConnector("1", tomorrow)));
            Wrong(await cpoNode.  Messaging.SendPatchLocation (emsp1NodeId, cpoId, locationId,                       Patch(tomorrow, new JProperty("name",        "Never"))));
            Wrong(await cpoNode.  Messaging.SendPatchEVSE     (emsp1NodeId, cpoId, locationId, evseUId,              Patch(tomorrow, new JProperty("status",      "BLOCKED"))));
            Wrong(await cpoNode.  Messaging.SendPatchConnector(emsp1NodeId, cpoId, locationId, evseUId, connectorId, Patch(tomorrow, new JProperty("max_voltage", 100))));
            Wrong(await cpoNode.  Messaging.SendPutSession    (emsp1NodeId, ASession("S1", emsp1Id, tomorrow)));
            Wrong(await cpoNode.  Messaging.SendPatchSession  (emsp1NodeId, cpoId, sessionId, Patch(tomorrow, new JProperty("kwh", 99.5M))));
            Wrong(await cpoNode.  Messaging.SendPostCDR       (emsp1NodeId, ACDR("C1", emsp1Id, tomorrow)));
            Wrong(await cpoNode.  Messaging.SendPutTariff     (emsp1NodeId, ATariff("T1", tomorrow, Price: 0.99M)));
            Wrong(await emsp1Node.Messaging.SendPutToken      (cpoNodeId,   AToken(emsp1Id, tomorrow)));
            Wrong(await emsp1Node.Messaging.SendPatchToken    (cpoNodeId,   emsp1Id, tokenId, Patch(tomorrow, new JProperty("valid", false))));

            Assert.That(emsp1CommonAPI!.TryGetLocation(cpoId, Location_Id.Parse("LOC2"), out _), Is.False);
            Assert.That(TheLocation().LastUpdated,                                               Is.EqualTo(At(1)));

            // Nothing is kept back, and a clock may be a little ahead.
            Good(await cpoNode.Messaging.SendPatchLocation(emsp1NodeId, cpoId, locationId, Patch(DateTimeOffset.UtcNow + TimeSpan.FromMinutes(4), new JProperty("name", "Another name"))));

            Assert.That(TheLocation().Name,                                                      Is.EqualTo("Another name"));

        }

        #endregion


        // Sessions

        #region GetSessions_OfTheOwnTokensAlone()

        [Test]
        public async Task GetSessions_OfTheOwnTokensAlone()
        {

            Good(await cpoCommonAPI!.AddSession(ASession("S1", emsp1Id, At(1))));
            Good(await cpoCommonAPI. AddSession(ASession("S2", emsp2Id, At(2))));
            Good(await cpoCommonAPI. AddSession(ASession("S3", emsp1Id, At(3))));

            var of1 = Good(await emsp1Node.Messaging.SendGetSessions(cpoNodeId, At(0)));
            var of2 = Good(await emsp2Node.Messaging.SendGetSessions(cpoNodeId, At(0)));

            Assert.Multiple(() => {
                Assert.That(of1.Items.Select(session => session.Id.ToString()),  Is.EqualTo(new[] { "S1", "S3" }));
                Assert.That(of1.TotalCount,                                      Is.EqualTo(2), "The total tells how many the others have.");
                Assert.That(of2.Items.Select(session => session.Id.ToString()),  Is.EqualTo(new[] { "S2" }));
            });

            // OCPI wants to know since when.
            Wrong(await emsp1Node.Messaging.SendRequest(cpoNodeId, "2.3.0", SessionMessages.GetSessions, []));

        }

        #endregion

        #region PutPatchGetSession()

        [Test]
        public async Task PutPatchGetSession()
        {

            var session = ASession("S1", emsp1Id, At(1));

            for (var i = 0; i < 2; i++)
                Good(await cpoNode.Messaging.SendPutSession(emsp1NodeId, session));

            static JObject Period(Int32 Minute, Decimal kWh)
                => new (
                       new JProperty("start_date_time",  At(Minute).ToISO8601()),
                       new JProperty("dimensions",       new JArray(new JObject(new JProperty("type", "ENERGY"), new JProperty("volume", kWh))))
                   );

            // The charging periods are added, once, and the rest replaces.
            for (var i = 0; i < 2; i++)
                Good(await cpoNode.Messaging.SendPatchSession(emsp1NodeId, cpoId, sessionId,
                                                              Patch(At(2), new JProperty("kwh", 5.5M), new JProperty("charging_periods", new JArray(Period(10, 2))))));

            Good(await cpoNode.Messaging.SendPatchSession(emsp1NodeId, cpoId, sessionId,
                                                          Patch(At(3), new JProperty("kwh", 7.5M), new JProperty("charging_periods", new JArray(Period(20, 3))))));

            // Older news.
            Good(await cpoNode.Messaging.SendPatchSession(emsp1NodeId, cpoId, sessionId, Patch(At(1), new JProperty("kwh", 1.5M))));

            var copy = Good(await cpoNode.Messaging.SendGetSession(emsp1NodeId, cpoId, sessionId));

            Assert.Multiple(() => {
                Assert.That(copy.kWh.kWh,                                                      Is.EqualTo(7.5M));
                Assert.That(copy.LastUpdated,                                                  Is.EqualTo(At(3)));
                Assert.That(copy.ChargingPeriods.Select(period => period.StartTimestamp),      Is.EqualTo(new[] { At(10), At(20) }));
            });

            NotKnown(await cpoNode.Messaging.SendGetSession  (emsp1NodeId, cpoId, Session_Id.Parse("S9")),                2901);
            NotKnown(await cpoNode.Messaging.SendPatchSession(emsp1NodeId, cpoId, Session_Id.Parse("S9"), Patch(At(9))),  2901);

            // A session of a token of another EMSP.
            NotKnown(await cpoNode.Messaging.SendPutSession  (emsp1NodeId, ASession("S2", emsp2Id, At(1))),               2004);

            var token = ASession("S2", emsp2Id, At(1)).ToJSON()["cdr_token"]!;
            NotKnown(await cpoNode.Messaging.SendPatchSession(emsp1NodeId, cpoId, sessionId, Patch(At(9), new JProperty("cdr_token", token))), 2004);

        }

        #endregion

        #region SetChargingPreferences()

        [Test]
        public async Task SetChargingPreferences()
        {

            Good(await cpoCommonAPI!.AddSession(ASession("S1", emsp1Id, At(1))));
            Good(await cpoCommonAPI. AddSession(ASession("S2", emsp2Id, At(1))));

            var preferences = new ChargingPreferences(ProfileType.GREEN, At(60), WattHour.FromKWh(12.5M), true);

            Refused(await emsp1Node.Messaging.SendSetChargingPreferences(cpoNodeId, cpoId, sessionId, preferences), OCPIFrameErrors.NotImplemented);

            var asked = new ConcurrentQueue<(RemoteParty_Id, Session_Id, ChargingPreferences)>();

            cpoCPOAPI!.OnSetChargingPreferences += (remotePartyId, session, chargingPreferences) => {
                asked.Enqueue((remotePartyId, session.Id, chargingPreferences));
                return Task.FromResult(ChargingPreferencesResponses.PROFILE_TYPE_NOT_SUPPORTED);
            };

            var answer = Good(await emsp1Node.Messaging.SendSetChargingPreferences(cpoNodeId, cpoId, sessionId, preferences));

            Assert.Multiple(() => {
                Assert.That(answer.Result, Is.EqualTo(ChargingPreferencesResponses.PROFILE_TYPE_NOT_SUPPORTED));
                Assert.That(asked,         Is.EqualTo(new[] { (RemoteParty_Id.From(emsp1Id, Role.EMSP), sessionId, preferences) }));
            });

            // The session of another EMSP is as unknown as one that is none.
            NotKnown(await emsp1Node.Messaging.SendSetChargingPreferences(cpoNodeId, cpoId, Session_Id.Parse("S2"), preferences), 2901);
            NotKnown(await emsp1Node.Messaging.SendSetChargingPreferences(cpoNodeId, cpoId, Session_Id.Parse("S9"), preferences), 2901);
            Assert.That(asked.Count, Is.EqualTo(1));

        }

        #endregion


        // Charge detail records

        #region PostGetCDR_OnceHoweverOften()

        [Test]
        public async Task PostGetCDR_OnceHoweverOften()
        {

            var cdr   = ACDR("C1", emsp1Id, At(1));
            var added = 0;

            emsp1CommonAPI!.OnChargeDetailRecordAdded += _ => { Interlocked.Increment(ref added); return Task.CompletedTask; };

            for (var i = 0; i < 3; i++)
                Good(await cpoNode.Messaging.SendPostCDR(emsp1NodeId, cdr));

            var copy = Good(await cpoNode.Messaging.SendGetCDR(emsp1NodeId, cpoId, cdrId));

            Assert.Multiple(() => {
                Assert.That(added,                       Is.EqualTo(1));
                Assert.That(copy.TotalEnergy.kWh,        Is.EqualTo(cdr.TotalEnergy.kWh));
                Assert.That(copy.ToJSON()["total_cost"], Is.EqualTo(cdr.ToJSON()["total_cost"]).Using<JToken>(JToken.DeepEquals));
            });

            // One is never changed - not even by a later one.
            Wrong   (await cpoNode.Messaging.SendPostCDR(emsp1NodeId, ACDR("C1", emsp1Id, At(2), kWh: 99)));
            NotKnown(await cpoNode.Messaging.SendPostCDR(emsp1NodeId, ACDR("C2", emsp2Id, At(1))),        2004);
            NotKnown(await cpoNode.Messaging.SendGetCDR (emsp1NodeId, cpoId, CDR_Id.Parse("C9")),         2902);

            Assert.That(emsp1CommonAPI.GetCDRs().Count(), Is.EqualTo(1));

        }

        #endregion

        #region GetCDRs_OfTheOwnTokensAlone()

        [Test]
        public async Task GetCDRs_OfTheOwnTokensAlone()
        {

            Good(await cpoCommonAPI!.AddCDR(ACDR("C1", emsp1Id, At(1))));
            Good(await cpoCommonAPI. AddCDR(ACDR("C2", emsp2Id, At(2))));
            Good(await cpoCommonAPI. AddCDR(ACDR("C3", emsp1Id, At(3))));

            var of1  = Good(await emsp1Node.Messaging.SendGetCDRs(cpoNodeId));
            var of2  = Good(await emsp2Node.Messaging.SendGetCDRs(cpoNodeId));
            var last = Good(await emsp1Node.Messaging.SendGetCDRs(cpoNodeId, new ObjectsQuery(From: At(2))));

            Assert.Multiple(() => {
                Assert.That(of1. Items.Select(cdr => cdr.Id.ToString()),  Is.EqualTo(new[] { "C1", "C3" }));
                Assert.That(of1. TotalCount,                              Is.EqualTo(2));
                Assert.That(of2. Items.Select(cdr => cdr.Id.ToString()),  Is.EqualTo(new[] { "C2" }));
                Assert.That(last.Items.Select(cdr => cdr.Id.ToString()),  Is.EqualTo(new[] { "C3" }));
            });

        }

        #endregion


        // Tariffs

        #region Tariffs()

        [Test]
        public async Task Tariffs()
        {

            Good(await cpoCommonAPI!.AddTariff(ATariff("T1", At(1))));
            Good(await cpoCommonAPI. AddTariff(ATariff("T2", At(2))));

            var all = Good(await emsp1Node.Messaging.SendGetTariffs(cpoNodeId));

            Assert.That(all.Items.Select(tariff => tariff.Id.ToString()), Is.EqualTo(new[] { "T1", "T2" }));

            for (var i = 0; i < 2; i++)
                Good(await cpoNode.Messaging.SendPutTariff(emsp1NodeId, ATariff("T1", At(1))));

            Good (await cpoNode.Messaging.SendPutTariff(emsp1NodeId, ATariff("T1", At(3), Price: 0.59M)));
            Good (await cpoNode.Messaging.SendPutTariff(emsp1NodeId, ATariff("T1", At(2), Price: 0.99M)));    // older news
            Wrong(await cpoNode.Messaging.SendPutTariff(emsp1NodeId, ATariff("T1", At(3), Price: 0.99M)));

            var copy = Good(await cpoNode.Messaging.SendGetTariff(emsp1NodeId, cpoId, tariffId));

            Assert.That(copy.ToJSON()["elements"]![0]!["price_components"]![0]!["price"]!.Value<Decimal>(), Is.EqualTo(0.59M));

            // Deleted, and deleted again.
            for (var i = 0; i < 2; i++)
                Good(await cpoNode.Messaging.SendDeleteTariff(emsp1NodeId, cpoId, tariffId));

            NotKnown(await cpoNode.Messaging.SendGetTariff(emsp1NodeId, cpoId, tariffId), 2900);

        }

        #endregion


        // Tokens

        #region Tokens()

        [Test]
        public async Task Tokens()
        {

            Good(await emsp1CommonAPI!.AddToken(AToken(emsp1Id, At(1))));

            var all = Good(await cpoNode.Messaging.SendGetTokens(emsp1NodeId));

            Assert.That(all.Items.Select(token => token.Id), Is.EqualTo(new[] { tokenId }));

            NotKnown(await emsp1Node.Messaging.SendGetToken(cpoNodeId, emsp1Id, tokenId), 2004);

            for (var i = 0; i < 2; i++)
                Good(await emsp1Node.Messaging.SendPutToken  (cpoNodeId, AToken(emsp1Id, At(1))));

            for (var i = 0; i < 2; i++)
                Good(await emsp1Node.Messaging.SendPatchToken(cpoNodeId, emsp1Id, tokenId, Patch(At(2), new JProperty("valid", false))));

            // Older news: a card that was blocked stays so.
            Good(await emsp1Node.Messaging.SendPatchToken(cpoNodeId, emsp1Id, tokenId, Patch(At(1), new JProperty("valid", true))));
            Good(await emsp1Node.Messaging.SendPutToken  (cpoNodeId, AToken(emsp1Id, At(1))));

            var copy = Good(await emsp1Node.Messaging.SendGetToken(cpoNodeId, emsp1Id, tokenId));

            Assert.Multiple(() => {
                Assert.That(copy.IsValid,      Is.False);
                Assert.That(copy.LastUpdated,  Is.EqualTo(At(2)));
            });

            // An RFID card, where no type is said - and an app is another one.
            NotKnown(await emsp1Node.Messaging.SendGetToken  (cpoNodeId, emsp1Id, tokenId, TokenType.APP_USER),                 2004);
            NotKnown(await emsp1Node.Messaging.SendPatchToken(cpoNodeId, emsp1Id, tokenId, Patch(At(9)), TokenType.APP_USER),   2004);
            NotKnown(await emsp1Node.Messaging.SendPatchToken(cpoNodeId, emsp1Id, Token_Id.Parse("04FFFFFF"), Patch(At(9))),    2004);

            // The cards of an EMSP are nobody else's to see.
            Refused (await emsp2Node.Messaging.SendGetToken  (cpoNodeId, emsp1Id, tokenId));
            Wrong   (await emsp1Node.Messaging.SendPatchToken(cpoNodeId, emsp1Id, tokenId, Patch(At(9), new JProperty("uid", "04FFFFFF"))));

        }

        #endregion

        #region NobodyKnown_ReadsAndChangesNothing()

        /// <summary>
        /// A line that says of no party: nothing is read over it, nothing is
        /// changed - it could be anybody's -, and no command carried out.
        /// </summary>
        [Test]
        public async Task NobodyKnown_ReadsAndChangesNothing()
        {

            cpoNode.  Messaging.PartyOf = null;
            emsp1Node.Messaging.PartyOf = null;

            Good(await cpoCommonAPI!.AddLocation(ALocation("LOC1", At(1))));

            foreach (var action in new[] { "GetLocations", "GetLocation", "GetEVSE", "GetConnector", "GetSessions", "SetChargingPreferences", "GetCDRs", "GetTariffs",
                                           "GetToken", "PutToken", "PatchToken",
                                           "StartSession", "StopSession", "ReserveNow", "CancelReservation", "UnlockConnector" })
                Refused(await emsp1Node.Messaging.SendRequest(cpoNodeId, "2.3.0", action, []));

            foreach (var action in new[] { "GetTokens", "GetSession", "GetCDR", "GetTariff",
                                           "PutLocation", "PutEVSE", "PutConnector", "PatchLocation", "PatchEVSE", "PatchConnector",
                                           "PutSession", "PatchSession", "PostCDR", "PutTariff", "DeleteTariff" })
                Refused(await cpoNode.Messaging.SendRequest(emsp1NodeId, "2.3.0", action, []));

            Refused(await cpoNode.Messaging.SendPutLocation(emsp1NodeId, ALocation("LOC1", At(1))));

        }

        #endregion


        // Commands

        #region AllCommands_AndTheirResults()

        [Test]
        public async Task AllCommands_AndTheirResults()
        {

            Good(await cpoCommonAPI!.AddSession(ASession("S1", emsp1Id, At(1))));

            var token  = AToken(emsp1Id, At(1));
            var got    = new ConcurrentQueue<(String, RemoteParty_Id, EMSP_Id?, IOCPICommand)>();

            Task<CommandResult> Took(String Name, RemoteParty_Id RemotePartyId, EMSP_Id? From, IOCPICommand Command)
            {
                got.Enqueue((Name, RemotePartyId, From, Command));
                return Task.FromResult(new CommandResult(CommandResultTypes.ACCEPTED));
            }

            cpoCPOAPI!.OnStartSessionCommand       += (remotePartyId, from, to, command) => Took("StartSession",      remotePartyId, from, command);
            cpoCPOAPI. OnStopSessionCommand        += (remotePartyId, from, to, command) => Took("StopSession",       remotePartyId, from, command);
            cpoCPOAPI. OnReserveNowCommand         += (remotePartyId, from, to, command) => Took("ReserveNow",        remotePartyId, from, command);
            cpoCPOAPI. OnCancelReservationCommand  += (remotePartyId, from, to, command) => Took("CancelReservation", remotePartyId, from, command);
            cpoCPOAPI. OnUnlockConnectorCommand    += (remotePartyId, from, to, command) => Took("UnlockConnector",   remotePartyId, from, command);

            var m        = emsp1Node.Messaging;
            var answers  = new[] {
                               await emsp1EMSPAPI!.StartSessionOverTheLine     (m, cpoNodeId, token, locationId, evseUId, connectorId, AuthorizationReference.Parse("A-1")),
                               await emsp1EMSPAPI. StopSessionOverTheLine      (m, cpoNodeId, sessionId),
                               await emsp1EMSPAPI. ReserveNowOverTheLine       (m, cpoNodeId, token, At(600), Reservation_Id.Parse("R1"), locationId, evseUId),
                               await emsp1EMSPAPI. CancelReservationOverTheLine(m, cpoNodeId, Reservation_Id.Parse("R1")),
                               await emsp1EMSPAPI. UnlockConnectorOverTheLine  (m, cpoNodeId, locationId, evseUId, connectorId)
                           };

            foreach (var answer in answers)
                Assert.That(Good(answer).Result, Is.EqualTo(CommandResponseTypes.ACCEPTED));

            var kept = emsp1CommonAPI!.CommandValueStore.Values;

            await Until(() => kept.Count(values => values.Result is not null) == 5, "The results of all commands coming back");

            var names = new[] { "StartSession", "StopSession", "ReserveNow", "CancelReservation", "UnlockConnector" };

            Assert.Multiple(() => {

                Assert.That(kept.Select(values => values.Result?.Result),    Is.All.EqualTo(CommandResultTypes.ACCEPTED));
                Assert.That(kept.Select(values => values.Response?.Result),  Is.All.EqualTo(CommandResponseTypes.ACCEPTED));

                Assert.That(got.Select(command => command.Item1),            Is.EquivalentTo(names));
                Assert.That(got.Select(command => command.Item2),            Is.All.EqualTo(RemoteParty_Id.From(emsp1Id, Role.EMSP)));
                Assert.That(got.Select(command => command.Item3),            Is.All.EqualTo(emsp1Id.AsEMSPId()));

                Assert.That(got.Select(command => command.Item4.Id),         Is.EquivalentTo(kept.Select(values => values.Command.Id)));

                // Nobody could call the EMSP's URL: it never went over the line.
                Assert.That(askedOfTheCPO.Select(asked => asked.Action),                                 Is.EqualTo(names));
                Assert.That(askedOfTheCPO.Select(asked => asked.Payload.ContainsKey("response_url")),    Is.All.False);
                Assert.That(askedOfTheCPO.Select(asked => asked.Payload.Value<String>("id")!.Length),    Is.All.InRange(1, 36));

            });

            var start = (StartSessionCommand) got.Single(command => command.Item1 == "StartSession").Item4;

            Assert.Multiple(() => {
                Assert.That(start.Token.Id,                          Is.EqualTo(tokenId));
                Assert.That(start.LocationId,                        Is.EqualTo(locationId));
                Assert.That(start.EVSEUId,                           Is.EqualTo(evseUId));
                Assert.That(start.ConnectorId,                       Is.EqualTo(connectorId));
                Assert.That(start.AuthorizationReference.ToString(), Is.EqualTo("A-1"));
            });

        }

        #endregion

        #region ACommandTwice_IsCarriedOutOnce()

        [Test]
        public async Task ACommandTwice_IsCarriedOutOnce()
        {

            var runs = 0;

            cpoCPOAPI!.OnStartSessionCommand += (remotePartyId, from, to, command) => {
                Interlocked.Increment(ref runs);
                return Task.FromResult(new CommandResult(CommandResultTypes.ACCEPTED));
            };

            StartSessionCommand Command(Party_Idv3 EMSPId, String LocationId = "LOC1")
                => new (AToken(EMSPId, At(1)), Location_Id.Parse(LocationId), CommandMessages.NoResponseURL, Id: Command_Id.Parse("cmd-1"));

            var answers = await Task.WhenAll(Enumerable.Range(0, 10).Select(_ => emsp1Node.Messaging.SendStartSession(cpoNodeId, Command(emsp1Id))));

            Assert.That(answers.Select(answer => Good(answer).Result), Is.All.EqualTo(CommandResponseTypes.ACCEPTED));

            // Another EMSP may well have the same id.
            Good (await emsp2Node.Messaging.SendStartSession(cpoNodeId, Command(emsp2Id)));

            // And one with the same id that asks for something else is another one.
            Wrong(await emsp1Node.Messaging.SendStartSession(cpoNodeId, Command(emsp1Id, "LOC2")));
            Wrong(await emsp1Node.Messaging.SendStopSession (cpoNodeId, new StopSessionCommand(sessionId, CommandMessages.NoResponseURL, Command_Id.Parse("cmd-1"))));

            await Until(() => runs >= 2, "The commands being carried out");
            await Task.Delay(100);

            Assert.That(runs, Is.EqualTo(2));

        }

        #endregion

        #region Commands_ForTheOwnDriversAlone()

        [Test]
        public async Task Commands_ForTheOwnDriversAlone()
        {

            Good(await cpoCommonAPI!.AddSession(ASession("S2", emsp2Id, At(1))));

            var runs = 0;

            Task<CommandResult> Ran()
            {
                Interlocked.Increment(ref runs);
                return Task.FromResult(new CommandResult(CommandResultTypes.ACCEPTED));
            }

            // What nobody carries out is not supported.
            Assert.That(Good(await emsp1EMSPAPI!.StopSessionOverTheLine(emsp1Node.Messaging, cpoNodeId, Session_Id.Parse("S2"))).Result,
                        Is.EqualTo(CommandResponseTypes.NOT_SUPPORTED));

            cpoCPOAPI!.OnStartSessionCommand     += (remotePartyId, from, to, command) => Ran();
            cpoCPOAPI. OnStopSessionCommand      += (remotePartyId, from, to, command) => Ran();
            cpoCPOAPI. OnReserveNowCommand       += (remotePartyId, from, to, command) => Ran();
            cpoCPOAPI. OnUnlockConnectorCommand  += (remotePartyId, from, to, command) => Ran();

            var another  = AToken(emsp2Id, At(1));

            Refused(await emsp1EMSPAPI.StartSessionOverTheLine(emsp1Node.Messaging, cpoNodeId, another, locationId));
            Refused(await emsp1EMSPAPI.ReserveNowOverTheLine  (emsp1Node.Messaging, cpoNodeId, another, At(600), Reservation_Id.Parse("R1"), locationId));

            var stopped  = Good(await emsp1EMSPAPI.StopSessionOverTheLine    (emsp1Node.Messaging, cpoNodeId, Session_Id.Parse("S2")));
            var none     = Good(await emsp1EMSPAPI.StopSessionOverTheLine    (emsp1Node.Messaging, cpoNodeId, Session_Id.Parse("S9")));
            var unlocked = Good(await emsp1EMSPAPI.UnlockConnectorOverTheLine(emsp1Node.Messaging, cpoNodeId, locationId, evseUId, connectorId));

            await Task.Delay(100);

            Assert.Multiple(() => {
                Assert.That(stopped. Result,  Is.EqualTo(CommandResponseTypes.UNKNOWN_SESSION));
                Assert.That(none.    Result,  Is.EqualTo(CommandResponseTypes.UNKNOWN_SESSION));
                Assert.That(unlocked.Result,  Is.EqualTo(CommandResponseTypes.REJECTED));
                Assert.That(runs,             Is.EqualTo(0));
            });

            Assert.That(Good(await emsp2EMSPAPI!.StopSessionOverTheLine(emsp2Node.Messaging, cpoNodeId, Session_Id.Parse("S2"))).Result, Is.EqualTo(CommandResponseTypes.ACCEPTED));

        }

        #endregion

        #region ACommandWithoutAnId_AndWithAResponseURL()

        [Test]
        public async Task ACommandWithoutAnId_AndWithAResponseURL()
        {

            StartSessionCommand? got = null;

            cpoCPOAPI!.OnStartSessionCommand += (remotePartyId, from, to, command) => {
                got = command;
                return Task.FromResult(new CommandResult(CommandResultTypes.ACCEPTED));
            };

            var payload = new JObject(
                              new JProperty("token",         AToken(emsp1Id, At(1)).ToJSON()),
                              new JProperty("location_id",   "LOC1"),
                              new JProperty("response_url",  "http://127.0.0.1:1/internal")
                          );

            Wrong(await emsp1Node.Messaging.SendRequest(cpoNodeId, "2.3.0", CommandMessages.StartSession, payload));

            payload["id"] = "cmd-1";

            Good (await emsp1Node.Messaging.SendRequest(cpoNodeId, "2.3.0", CommandMessages.StartSession, payload));

            await Until(() => got is not null, "The command being carried out");

            Assert.That(got!.ResponseURL, Is.EqualTo(CommandMessages.NoResponseURL), "The CPO could call a URL somebody else chose.");

        }

        #endregion

        #region APaymentTerminalProvider_StartsAndStops()

        [Test]
        public async Task APaymentTerminalProvider_StartsAndStops()
        {

            secondParty = new OCPIParty(ptpId, Role.PTP);

            Good(await cpoCommonAPI!.AddTariff(ATariff("T1", At(1))));

            RemoteParty_Id? asker = null;

            cpoCPOAPI!.OnStartSessionCommand += (remotePartyId, from, to, command) => {
                asker = remotePartyId;
                return Task.FromResult(new CommandResult(CommandResultTypes.ACCEPTED));
            };

            Good(await emsp2Node.Messaging.SendStartSession(cpoNodeId, new StartSessionCommand(AToken(ptpId, At(1)), locationId, CommandMessages.NoResponseURL, Id: Command_Id.Parse("cmd-1"))));

            await Until(() => asker is not null, "The command being carried out");

            Assert.That(asker, Is.EqualTo(RemoteParty_Id.From(ptpId, Role.PTP)));

            Assert.That(Good(await emsp2Node.Messaging.SendGetTariffs(cpoNodeId)).Items.Count, Is.EqualTo(1));

            Refused(await emsp2Node.Messaging.SendGetLocations(cpoNodeId));
            Refused(await emsp2Node.Messaging.SendUnlockConnector(cpoNodeId, new UnlockConnectorCommand(locationId, evseUId, connectorId, CommandMessages.NoResponseURL, Command_Id.Parse("cmd-2"))));

        }

        #endregion

        #region AResult_WaitsForTheNextConnection()

        [Test]
        public async Task AResult_WaitsForTheNextConnection()
        {

            var stationAnswers = new TaskCompletionSource<CommandResult>(TaskCreationOptions.RunContinuationsAsynchronously);

            cpoCPOAPI!.OnStartSessionCommand += (remotePartyId, from, to, command) => stationAnswers.Task;

            Good(await emsp1EMSPAPI!.StartSessionOverTheLine(emsp1Node.Messaging, cpoNodeId, AToken(emsp1Id, At(1)), locationId));

            // Its line - the first of the two that connect.
            await stops[^2]();

            await Until(() => cpoNode.Messaging.LineTo(emsp1NodeId) is null, "The line of the EMSP being gone");

            stationAnswers.SetResult(new CommandResult(CommandResultTypes.ACCEPTED));

            await Task.Delay(200);
            await Connect(emsp1Node, emsp1NodeId);
            await Until(() => emsp1CommonAPI!.CommandValueStore.Values.Single().Result?.Result == CommandResultTypes.ACCEPTED, "The result coming over the next line");

        }

        #endregion


        #region (private) What is sent

        private static readonly DateTimeOffset start = new (2026, 12, 26, 12, 0, 0, TimeSpan.Zero);

        private static DateTimeOffset At(Int32 Minute)
            => start + TimeSpan.FromMinutes(Minute);

        private static JObject Patch(DateTimeOffset LastUpdated, params JProperty[] Changes)
        {

            var patch = new JObject(new JProperty("last_updated", LastUpdated.ToISO8601()));

            foreach (var change in Changes)
                patch.Add(change);

            return patch;

        }

        private delegate Boolean Parser<T>(JObject JSON, out T? Data, out String? ErrorResponse);

        private static T Read<T>(String JSON, Parser<T> Parser)
        {

            Assert.That(Parser(JObject.Parse(JSON.Replace('\'', '"')), out var data, out var errorResponse), Is.True, errorResponse);

            return data!;

        }

        private static String JSONOfConnector(String Id, DateTimeOffset LastUpdated, Int32 MaxVoltage)
            => $"{{ 'id': '{Id}', 'standard': 'IEC_62196_T2_COMBO', 'format': 'CABLE', 'power_type': 'DC', 'max_voltage': {MaxVoltage}, 'max_amperage': 500, 'max_electric_power': 300000, 'last_updated': '{LastUpdated.ToISO8601()}' }}";

        private static String JSONOfEVSE(String UId, DateTimeOffset LastUpdated, String Status)
            => $"{{ 'uid': '{UId}', 'evse_id': 'DE*GEF*{UId}*1', 'status': '{Status}', 'connectors': [ {JSONOfConnector("1", LastUpdated, 920)} ], 'last_updated': '{LastUpdated.ToISO8601()}' }}";

        private static Connector AConnector(String Id, DateTimeOffset LastUpdated, Int32 MaxVoltage = 920)
            => Read(JSONOfConnector(Id, LastUpdated, MaxVoltage),
                    (JObject json, out Connector? data, out String? error) => Connector.TryParse(json, out data, out error));

        private static EVSE AnEVSE(String UId, DateTimeOffset LastUpdated, String Status = "AVAILABLE")
            => Read<EVSE>(JSONOfEVSE(UId, LastUpdated, Status), EVSE.TryParse);

        private static Location ALocation(String Id, DateTimeOffset LastUpdated, String Name = "A location")
            => Read<Location>($"{{ 'country_code': 'DE', 'party_id': 'GEF', 'id': '{Id}', 'publish': true, 'name': '{Name}', 'address': 'Biberweg 18', 'city': 'Jena', 'postal_code': '07749', 'country': 'DEU', " +
                              $"'coordinates': {{ 'latitude': '50.929', 'longitude': '11.584' }}, 'evses': [ {JSONOfEVSE("E1", LastUpdated, "AVAILABLE")} ], 'time_zone': 'Europe/Berlin', 'last_updated': '{LastUpdated.ToISO8601()}' }}",
                              Location.TryParse);

        private static String JSONOfCDRToken(Party_Idv3 EMSPId)
            => $"{{ 'country_code': '{EMSPId.CountryCode}', 'party_id': '{EMSPId.PartyId}', 'uid': '{tokenId}', 'type': 'RFID', 'contract_id': 'DE-GDF-C12345678-X' }}";

        private static Session ASession(String Id, Party_Idv3 EMSPId, DateTimeOffset LastUpdated)
            => Read<Session>($"{{ 'country_code': 'DE', 'party_id': 'GEF', 'id': '{Id}', 'start_date_time': '{At(0).ToISO8601()}', 'kwh': 1.5, 'cdr_token': {JSONOfCDRToken(EMSPId)}, 'auth_method': 'WHITELIST', " +
                             $"'location_id': 'LOC1', 'evse_uid': 'E1', 'connector_id': '1', 'currency': 'EUR', 'status': 'ACTIVE', 'last_updated': '{LastUpdated.ToISO8601()}' }}",
                             Session.TryParse);

        private static CDR ACDR(String Id, Party_Idv3 EMSPId, DateTimeOffset LastUpdated, Decimal kWh = 20)
            => Read<CDR>($"{{ 'country_code': 'DE', 'party_id': 'GEF', 'id': '{Id}', 'start_date_time': '{At(-60).ToISO8601()}', 'end_date_time': '{At(0).ToISO8601()}', 'session_id': 'S1', 'cdr_token': {JSONOfCDRToken(EMSPId)}, " +
                         $"'auth_method': 'WHITELIST', 'cdr_location': {{ 'id': 'LOC1', 'address': 'Biberweg 18', 'city': 'Jena', 'postal_code': '07749', 'country': 'DEU', 'coordinates': {{ 'latitude': '50.929', 'longitude': '11.584' }}, " +
                         $"'evse_uid': 'E1', 'evse_id': 'DE*GEF*E1*1', 'connector_id': '1', 'connector_standard': 'IEC_62196_T2_COMBO', 'connector_format': 'CABLE', 'connector_power_type': 'DC' }}, 'currency': 'EUR', " +
                         $"'charging_periods': [ {{ 'start_date_time': '{At(-60).ToISO8601()}', 'dimensions': [ {{ 'type': 'ENERGY', 'volume': {kWh.ToString(System.Globalization.CultureInfo.InvariantCulture)} }} ] }} ], " +
                         $"'total_cost': {{ 'before_taxes': 9.8, 'taxes': [ {{ 'name': 'VAT', 'percentage': 19, 'amount': 1.86 }} ] }}, 'total_energy': {kWh.ToString(System.Globalization.CultureInfo.InvariantCulture)}, 'total_time': 1, 'last_updated': '{LastUpdated.ToISO8601()}' }}",
                         CDR.TryParse);

        private static Tariff ATariff(String Id, DateTimeOffset LastUpdated, Decimal Price = 0.49M)
            => Read<Tariff>($"{{ 'country_code': 'DE', 'party_id': 'GEF', 'id': '{Id}', 'currency': 'EUR', 'tax_included': 'NO', " +
                            $"'elements': [ {{ 'price_components': [ {{ 'type': 'ENERGY', 'price': {Price.ToString(System.Globalization.CultureInfo.InvariantCulture)}, 'vat': 19, 'step_size': 1 }} ] }} ], 'last_updated': '{LastUpdated.ToISO8601()}' }}",
                            Tariff.TryParse);

        private static Token AToken(Party_Idv3 EMSPId, DateTimeOffset LastUpdated)
            => Read<Token>($"{{ 'country_code': '{EMSPId.CountryCode}', 'party_id': '{EMSPId.PartyId}', 'uid': '{tokenId}', 'type': 'RFID', 'contract_id': 'DE-GDF-C12345678-X', 'issuer': 'An EMSP', 'valid': true, 'whitelist': 'ALLOWED', 'last_updated': '{LastUpdated.ToISO8601()}' }}",
                           Token.TryParse);

        #endregion

        #region (private) What is stored at EMSP #1

        private Location TheLocation()
        {
            Assert.That(emsp1CommonAPI!.TryGetLocation(cpoId, locationId, out var location), Is.True, "EMSP #1 does not have the location.");
            return location!;
        }

        private EVSE TheEVSE(String UId)
        {
            Assert.That(TheLocation().TryGetEVSE(EVSE_UId.Parse(UId), out var evse), Is.True, $"EMSP #1 does not have the EVSE '{UId}'.");
            return evse!;
        }

        #endregion

        #region (private) Good(...) / Refused(...) / Wrong(...) / NotKnown(...)

        private static void Good(OCPIMessageResult Result)
            => Assert.That(Result.ErrorCode, Is.Null, $"{Result.ErrorCode}: {Result.Description}");

        private static T Good<T>(OCPIMessageResult<T> Result)
        {
            Assert.That(Result.ErrorCode, Is.Null, $"{Result.ErrorCode}: {Result.Description}");
            return Result.Data!;
        }

        private static void Good<T>(AddResult<T> Result)
            => Assert.That(Result.IsSuccess, Is.True, Result.ErrorResponse);

        private static void Refused   (OCPIMessageResult    Result, String Code = OCPIFrameErrors.SecurityError)
            => Assert.That(Result.ErrorCode, Is.EqualTo(Code), Result.Description);

        private static void Refused<T>(OCPIMessageResult<T> Result, String Code = OCPIFrameErrors.SecurityError)
            => Assert.That(Result.ErrorCode, Is.EqualTo(Code), Result.Description);

        private static void Wrong     (OCPIMessageResult    Result)
        {
            Refused(Result, OCPIFrameErrors.FormationViolation);
            Assert.That(Result.Details?["status_code"]?.Value<Int32>(), Is.EqualTo(2001));
        }

        private static void Wrong<T>  (OCPIMessageResult<T> Result)
        {
            Refused(Result, OCPIFrameErrors.FormationViolation);
            Assert.That(Result.Details?["status_code"]?.Value<Int32>(), Is.EqualTo(2001));
        }

        private static void NotKnown   (OCPIMessageResult    Result, Int32 StatusCode)
        {
            Refused(Result, OCPIFrameErrors.NotFound);
            Assert.That(Result.Details?["status_code"]?.Value<Int32>(), Is.EqualTo(StatusCode));
        }

        private static void NotKnown<T>(OCPIMessageResult<T> Result, Int32 StatusCode)
        {
            Refused(Result, OCPIFrameErrors.NotFound);
            Assert.That(Result.Details?["status_code"]?.Value<Int32>(), Is.EqualTo(StatusCode));
        }

        #endregion

        #region (private) Listen() / Connect(Node, NodeId)

        /// <summary>
        /// The node of the CPO listens, for WebSockets or for SSH.
        /// </summary>
        private async Task Listen()
        {

            for (var attempt = 1; ; attempt++)
            {

                port = FreePort();

                try
                {

                    if (OverSSH)
                    {

                        var subsystem  = cpoNode.AttachSshServer("2.3.0");

                        var sshServer  = new SshServer(new SshServerOptions {
                                             HostKeys       = [ hostKey ],
                                             Authenticator  = SshUserAuthenticator.ForAuthorizedKeys(clientKey.PublicKeyBlob),
                                             Subsystems     = (session, name, ct) => ValueTask.FromResult(name == OCPIWireNames.SshSubsystem ? subsystem.Handler : null)
                                         });

                        await sshServer.StartAsync(new IPSocket(IPv4Address.Localhost, port), CancellationToken.None);

                        stops.Add(async () => await sshServer.DisposeAsync());

                    }
                    else
                    {

                        var webSocketServer = cpoNode.AttachWebSocketServer(
                                                  IPAddress:              IPv4Address.Localhost,
                                                  TCPPort:                port,
                                                  RequireAuthentication:  false,
                                                  SecWebSocketProtocols:  OCPIWireNames.SubprotocolsOf("2.3.0")
                                              );

                        await webSocketServer.Start();

                        stops.Add(() => webSocketServer.Stop());

                    }

                    return;

                }
                catch (Exception) when (attempt < 5)
                { }

            }

        }

        /// <summary>
        /// Connect the node of an EMSP to that of the CPO.
        /// </summary>
        private async Task Connect(OCPINetworkingNode  Node,
                                   NetworkingNode_Id   NodeId)
        {

            if (OverSSH)
            {

                var sshClient = new WWCPSshClient(
                                    Node,
                                    new SshMessageClientOptions {
                                        Host          = "127.0.0.1",
                                        Port          = port,
                                        Ssh           = new SSHClientOptions {
                                                            Username       = User_Id.Parse(NodeId.ToString()),
                                                            VerifyHostKey  = blob => blob.AsSpan().SequenceEqual(hostKey.PublicKeyBlob),
                                                            Credentials    = [ clientKey ]
                                                        },
                                        Subsystem     = OCPIWireNames.SshSubsystem,
                                        Subprotocols  = [ Subprotocol ]
                                    }
                                );

                stops.Add(() => sshClient.Close(MessageCloseCode.NormalClosure, "The test is over."));

                await Node.ConnectSshClient(sshClient, cpoNodeId);

            }
            else
            {

                var webSocketClient = new WWCPWebSocketClient(
                                          Node,
                                          URL.Parse($"ws://127.0.0.1:{port}/{NodeId}"),
                                          SecWebSocketProtocols:  [ Subprotocol ],
                                          DisableWebSocketPings:  true
                                      );

                stops.Add(() => webSocketClient.Close());

                var connected = await Node.ConnectWebSocketClient(webSocketClient, cpoNodeId);

                Assert.That(connected.HTTPStatusCode.Code, Is.EqualTo(101), $"{NodeId} could not connect to the node of the CPO.");

            }

            await Until(() => cpoNode.Messaging.LineTo(NodeId) is not null, $"The node of the CPO routing the line of {NodeId}");

            Assert.That(cpoNode.Messaging.LineTo(NodeId)!.Subprotocol, Is.EqualTo(Subprotocol), "The line speaks something else than this test is about.");

        }

        #endregion

        #region (private) FreePort() / Until(Condition, What)

        private static IPPort FreePort()
        {

            var listener = new TcpListener(System.Net.IPAddress.Loopback, 0);

            listener.Start();

            var freePort = IPPort.Parse((UInt16) ((IPEndPoint) listener.LocalEndpoint).Port);

            listener.Stop();

            return freePort;

        }

        private static async Task Until(Func<Boolean> Condition, String What)
        {

            var until = DateTimeOffset.UtcNow + TimeSpan.FromSeconds(10);

            while (DateTimeOffset.UtcNow < until)
            {
                if (Condition())
                    return;
                await Task.Delay(20);
            }

            Assert.That(Condition(), Is.True, $"{What} did not happen within 10 s.");

        }

        #endregion

    }

}
