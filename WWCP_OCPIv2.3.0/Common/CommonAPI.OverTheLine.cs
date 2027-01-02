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

using Newtonsoft.Json.Linq;

using org.GraphDefined.Vanaheimr.Illias;

using cloud.charging.open.protocols.OCPI;
using cloud.charging.open.protocols.OCPI.Transport;

#endregion

namespace cloud.charging.open.protocols.OCPIv2_3_0
{

    /// <summary>
    /// What a CPO and an EMSP have in common where they answer over the lines
    /// of a node, over a WebSocket or SSH.
    /// </summary>
    public partial class CommonAPI
    {

        #region (internal) JSONOf(...)

        // The objects as the HTTP API writes them, by the serializers set here.

        internal JObject JSONOf(Location Location, RemoteParty_Id? RemotePartyId = null)

            => Location.ToJSON(
                   RemotePartyId,
                   CustomLocationSerializer,
                   CustomPublishTokenSerializer,
                   CustomAdditionalGeoLocationSerializer,
                   CustomEVSESerializer,
                   CustomStatusScheduleSerializer,
                   CustomConnectorSerializer,
                   CustomLocationEnergyMeterSerializer,
                   CustomEVSEEnergyMeterSerializer,
                   CustomTransparencySoftwareStatusSerializer,
                   CustomTransparencySoftwareSerializer,
                   CustomParkingSerializer,
                   CustomDisplayTextSerializer,
                   CustomBusinessDetailsSerializer,
                   CustomHoursSerializer,
                   CustomEVSEParkingSerializer,
                   CustomImageSerializer,
                   CustomEnergyMixSerializer,
                   CustomEnergySourceSerializer,
                   CustomEnvironmentalImpactSerializer
               );

        internal JObject JSONOf(EVSE EVSE, RemoteParty_Id? RemotePartyId = null)

            => EVSE.ToJSON(
                   true,
                   true,
                   true,
                   RemotePartyId,
                   CustomEVSESerializer,
                   CustomStatusScheduleSerializer,
                   CustomConnectorSerializer,
                   CustomEVSEEnergyMeterSerializer,
                   CustomTransparencySoftwareStatusSerializer,
                   CustomTransparencySoftwareSerializer,
                   CustomDisplayTextSerializer,
                   CustomEVSEParkingSerializer,
                   CustomImageSerializer
               );

        internal JObject JSONOf(Connector Connector, RemoteParty_Id? RemotePartyId = null)

            => Connector.ToJSON(
                   true,
                   true,
                   RemotePartyId,
                   CustomConnectorSerializer
               );

        internal JObject JSONOf(Session Session)

            => Session.ToJSON(
                   CustomSessionSerializer,
                   CustomCDRTokenSerializer,
                   CustomChargingPeriodSerializer,
                   CustomCDRDimensionSerializer,
                   CustomPriceSerializer,
                   CustomTaxAmountSerializer
               );

        internal JObject JSONOf(CDR CDR)

            => CDR.ToJSON(
                   CustomCDRSerializer,
                   CustomCDRTokenSerializer,
                   CustomCDRLocationSerializer,
                   CustomEVSEEnergyMeterSerializer,
                   CustomTransparencySoftwareSerializer,
                   CustomTariffSerializer,
                   CustomDisplayTextSerializer,
                   CustomPriceSerializer,
                   CustomPriceLimitSerializer,
                   CustomTariffElementSerializer,
                   CustomPriceComponentSerializer,
                   CustomTaxAmountSerializer,
                   CustomTariffRestrictionsSerializer,
                   CustomEnergyMixSerializer,
                   CustomEnergySourceSerializer,
                   CustomEnvironmentalImpactSerializer,
                   CustomChargingPeriodSerializer,
                   CustomCDRDimensionSerializer,
                   CustomSignedDataSerializer,
                   CustomSignedValueSerializer
               );

        internal JObject JSONOf(Tariff Tariff)

            => Tariff.ToJSON(
                   true,
                   true,
                   CustomTariffSerializer,
                   CustomDisplayTextSerializer,
                   CustomPriceLimitSerializer,
                   CustomTariffElementSerializer,
                   CustomPriceComponentSerializer,
                   CustomTariffRestrictionsSerializer,
                   CustomEnergyMixSerializer,
                   CustomEnergySourceSerializer,
                   CustomEnvironmentalImpactSerializer
               );

        internal JObject JSONOf(Token Token)

            => Token.ToJSON(
                   CustomTokenSerializer,
                   CustomEnergyContractSerializer
               );

        #endregion


        #region (internal) AllowsDowngrades(AllowDowngrades)

        /// <summary>
        /// Whether an older object may replace a newer one: as the API of the
        /// CPO or EMSP says, or else as this one does.
        /// </summary>
        internal Boolean AllowsDowngrades(Boolean? AllowDowngrades)

            => AllowDowngrades ?? this.AllowDowngrades ?? false;

        #endregion

        #region (internal) IsOneOfOurs(Party) / IsOneOfOurs(CountryCode, PartyId)

        /// <summary>
        /// Whether the given party is one of this node.
        /// </summary>
        internal Boolean IsOneOfOurs(Party_Idv3 Party)

            => HasParty(Party);

        /// <summary>
        /// Whether the given party is one of this node.
        /// </summary>
        internal Boolean IsOneOfOurs(CountryCode  CountryCode,
                                     Party_Id     PartyId)

            => HasParty(Party_Idv3.From(CountryCode, PartyId));

        #endregion

        #region (internal) OneAfterAnother(Key, Change, CancellationToken)

        private readonly SemaphoreSlim[] changesOverTheLine = [.. Enumerable.Range(0, 64).Select(_ => new SemaphoreSlim(1, 1))];

        /// <summary>
        /// Make changes of the same object one after another: messages are
        /// answered side by side, and a change reads what is stored, changes a
        /// copy, and stores that - of two EVSEs of one location, changed at the
        /// same moment, one would be lost.
        /// </summary>
        /// <param name="Key">What is changed: the kind of the object, its owner and its id.</param>
        /// <param name="Change">The change.</param>
        /// <param name="CancellationToken">A token to cancel waiting.</param>
        internal async Task<OCPIReply> OneAfterAnother((String, Party_Idv3, String)  Key,
                                                       Func<Task<OCPIReply>>         Change,
                                                       CancellationToken             CancellationToken)
        {

            var turn = changesOverTheLine[(Key.GetHashCode() & Int32.MaxValue) % changesOverTheLine.Length];

            await turn.WaitAsync(CancellationToken).ConfigureAwait(false);

            try
            {
                return await Change().ConfigureAwait(false);
            }
            finally
            {
                turn.Release();
            }

        }

        #endregion


        #region (internal) AnswerSingleLocationsOverTheLine(Messaging)

        /// <summary>
        /// Answer who asks for one location, one EVSE or one connector over the
        /// lines of a node: an EMSP is given the original of a CPO of this node,
        /// a CPO the copy of its own that is stored here.
        /// </summary>
        /// <remarks>
        /// One message each for both interfaces of OCPI, and a node has one
        /// handler for each message: it is the same for a CPO and an EMSP.
        /// </remarks>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        internal void AnswerSingleLocationsOverTheLine(OCPIMessaging Messaging)
        {

            Messaging.OnGetLocation((request, asked, cancellationToken) =>

                Task.FromResult(
                    FindLocation(request, asked.Party, asked.LocationId, out var location) is { } notKnown
                        ? notKnown
                        : OCPIReply.Answer(JSONOf(location!, AskerOf(request)))
                ));

            Messaging.OnGetEVSE((request, asked, cancellationToken) => {

                if (FindLocation(request, asked.Party, asked.LocationId, out var location) is { } notKnown)
                    return Task.FromResult(notKnown);

                return Task.FromResult(
                           location!.TryGetEVSE(asked.EVSEUId, out var evse) && evse is not null
                               ? OCPIReply.Answer(JSONOf(evse, AskerOf(request)))
                               : UnknownEVSE(asked.Party, asked.LocationId, asked.EVSEUId)
                       );

            });

            Messaging.OnGetConnector((request, asked, cancellationToken) => {

                if (FindLocation(request, asked.Party, asked.LocationId, out var location) is { } notKnown)
                    return Task.FromResult(notKnown);

                if (!location!.TryGetEVSE(asked.EVSEUId, out var evse) || evse is null)
                    return Task.FromResult(UnknownEVSE(asked.Party, asked.LocationId, asked.EVSEUId));

                return Task.FromResult(
                           evse.TryGetConnector(asked.ConnectorId, out var connector) && connector is not null
                               ? OCPIReply.Answer(JSONOf(connector, AskerOf(request)))
                               : UnknownConnector(asked.Party, asked.LocationId, asked.EVSEUId, asked.ConnectorId)
                       );

            });

        }

        private static RemoteParty_Id? AskerOf(OCPIIncomingRequest Request)

            => Request.Party is null
                   ? null
                   : RemoteParty_Id.From(Request.Party.Id, Request.Party.Role);

        private OCPIReply? FindLocation(OCPIIncomingRequest  Request,
                                        Party_Idv3           Party,
                                        Location_Id          LocationId,
                                        out Location?        Location)
        {

            Location = null;

            // A CPO asks for its own alone, which the message sees to.
            return (Request.Party?.Role == Role.CPO || IsOneOfOurs(Party)) &&
                   TryGetLocation(Party, LocationId, out Location)
                       ? null
                       : UnknownLocation(Party, LocationId);

        }

        #endregion

        #region (internal, static) UnknownLocation / -EVSE / -Connector / -Session / -Tariff / -Token (...)

        internal static OCPIReply UnknownLocation(Party_Idv3 Party, Location_Id LocationId)

            => MessageParts.NotKnown(
                   $"Unknown location '{LocationId}' of '{Party}'!",
                   StatusCode.ClientErrors.UnknownLocation
               );

        internal static OCPIReply UnknownEVSE(Party_Idv3 Party, Location_Id LocationId, EVSE_UId EVSEUId)

            => MessageParts.NotKnown(
                   $"Unknown EVSE '{EVSEUId}' at location '{LocationId}' of '{Party}'!",
                   StatusCode.ClientErrors.UnknownLocation
               );

        internal static OCPIReply UnknownConnector(Party_Idv3 Party, Location_Id LocationId, EVSE_UId EVSEUId, Connector_Id ConnectorId)

            => MessageParts.NotKnown(
                   $"Unknown connector '{ConnectorId}' of EVSE '{EVSEUId}' at location '{LocationId}' of '{Party}'!",
                   StatusCode.ClientErrors.UnknownLocation
               );

        internal static OCPIReply UnknownSession(Party_Idv3 Party, Session_Id SessionId)

            => MessageParts.NotKnown(
                   $"Unknown session '{SessionId}' of '{Party}'!",
                   StatusCode.ClientErrors.UnknownSession
               );

        internal static OCPIReply UnknownTariff(Party_Idv3 Party, Tariff_Id TariffId)

            => MessageParts.NotKnown(
                   $"Unknown tariff '{TariffId}' of '{Party}'!",
                   StatusCode.ClientErrors.UnknownTariff
               );

        internal static OCPIReply UnknownToken(Party_Idv3 Party, Token_Id TokenId)

            => MessageParts.NotKnown(
                   $"Unknown token '{TokenId}' of '{Party}'!",
                   StatusCode.ClientErrors.UnknownToken
               );

        #endregion

    }

}
