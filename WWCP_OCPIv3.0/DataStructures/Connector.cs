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

using System.Security.Cryptography;
using System.Diagnostics.CodeAnalysis;

using Newtonsoft.Json.Linq;

using org.GraphDefined.Vanaheimr.Illias;
using org.GraphDefined.Vanaheimr.Hermod.HTTP;

using cloud.charging.open.protocols.OCPI;
using org.GraphDefined.Vanaheimr.MetrologicalCBOR;

#endregion

namespace cloud.charging.open.protocols.OCPIv3_0
{

    /// <summary>
    /// A connector is the socket or cable available for the electric vehicle to make use of.
    /// </summary>
    public class Connector : APartyIssuedObject3<Connector_Id, EVSE>, //PartyIssuedObjectReference<Connector_Id>,
                             IEquatable<Connector>,
                             IComparable<Connector>,
                             IComparable
    {

        #region Data

        private readonly Lock patchLock = new();

        #endregion

        #region Properties

        /// <summary>
        /// The parent EVSE of this connector.
        /// </summary>
        public EVSE?                             ParentEVSE
        {
            get
            {
                return Parent;
            }
            internal set
            {
                Parent = value;
            }
        }

        /// <summary>
        /// The standard of the installed connector.
        /// </summary>
        [Mandatory]
        public ConnectorType                     Standard              { get; }

        /// <summary>
        /// The format (socket/cable) of the installed connector.
        /// </summary>
        [Mandatory]
        public ConnectorFormats                  Format                { get; }

        /// <summary>
        /// The length of the attached cable in centimeters.
        /// Only applicable if the value of the format field is CABLE.
        /// </summary>
        [Optional]
        public Meter?                            CableLength           { get; }

        /// <summary>
        /// The type of power at the connector.
        /// </summary>
        [Mandatory]
        public PowerTypes                        PowerType             { get; }

        /// <summary>
        /// The maximum voltage of the connector (line to neutral for AC_3_PHASE).
        /// </summary>
        [Mandatory]
        public Volt                              MaxVoltage            { get; }

        /// <summary>
        /// The maximum amperage of the connector.
        /// </summary>
        [Mandatory]
        public Ampere                            MaxAmperage           { get; }

        /// <summary>
        /// The maximum electric power that can be delivered by this connector.
        /// When the maximum electric power is lower than the calculated value from voltage
        /// and amperage, this value should be set.
        /// </summary>
        [Optional]
        public Watt?                             MaxElectricPower      { get; }

        /// <summary>
        /// The optional URL to the operator's terms and conditions.
        /// </summary>
        [Optional]
        public URL?                              TermsAndConditions    { get; }

        /// <summary>
        /// The enumeration of functionalities that the ChargingStation is capable of.
        /// </summary>
        [Optional]
        public IEnumerable<ConnectorCapability>  Capabilities          { get; }

        /// <summary>
        /// The effective handling weight of the charging cable, in kilograms, considering
        /// its length, its stiffness and a cable management system, if there is one
        /// (OCPI Accessibility Extension 1.0.0).
        /// </summary>
        [Optional]
        public Kilogram?                         CableWeight           { get; }

        /// <summary>
        /// Whether a system is present to assist with storing, lifting or organizing the cable
        /// (OCPI Accessibility Extension 1.0.0).
        /// </summary>
        [Optional]
        public Boolean?                          CableManagementSystem { get; }

        /// <summary>
        /// Images related to the connector, e.g. photos of it (OCPI Accessibility Extension 1.0.0).
        /// </summary>
        [Optional]
        public IEnumerable<Image>                Images                { get; }

        /// <summary>
        /// The standards the connector conforms to (OCPI Accessibility Extension 1.0.0).
        /// </summary>
        [Optional]
        public IEnumerable<Standard>             Standards             { get; }


        /// <summary>
        /// The timestamp when this EVSE was created.
        /// </summary>
        [Mandatory, VendorExtension(VE.GraphDefined, VE.Pagination)]
        public DateTimeOffset                    Created               { get; }

        /// <summary>
        /// The timestamp when this connector was last updated (or created).
        /// </summary>
        [Mandatory]
        public DateTimeOffset                    LastUpdated           { get; }

        /// <summary>
        /// The SHA256 hash of the JSON representation of this connector.
        /// </summary>
        public String                            ETag                  { get; }

        #endregion

        #region Constructor(s)

        #region Connector(...)

        /// <summary>
        /// A connector is the socket or cable available for the electric vehicle to make use of.
        /// </summary>
        /// <param name="Id">Identifier of the connector within the EVSE.</param>
        /// <param name="Standard">The standard of the installed connector.</param>
        /// <param name="Format">The format (socket/cable) of the installed connector.</param>
        /// <param name="PowerType">The type of power at the connector.</param>
        /// <param name="MaxVoltage">The maximum voltage of the connector (line to neutral for AC_3_PHASE).</param>
        /// <param name="MaxAmperage">The maximum amperage of the connector.</param>
        /// <param name="CableLength">The length of the attached cable in centimeters. Only applicable if the value of the format field is CABLE.</param>
        /// <param name="MaxElectricPower">The maximum electric power that can be delivered by this connector.</param>
        /// <param name="TermsAndConditions">An optional URL to the operator's terms and conditions.</param>
        /// 
        /// <param name="Created">The optional timestamp when this connector was created.</param>
        /// <param name="LastUpdated">A timestamp when this connector was last updated (or created).</param>
        /// <param name="CustomConnectorSerializer">A delegate to serialize custom connector JSON objects.</param>
        /// <param name="CableWeight">The effective handling weight of the charging cable (OCPI Accessibility Extension 1.0.0).</param>
        /// <param name="CableManagementSystem">Whether a system is present to assist with storing, lifting or organizing the cable (OCPI Accessibility Extension 1.0.0).</param>
        /// <param name="Images">Images related to the connector (OCPI Accessibility Extension 1.0.0).</param>
        /// <param name="Standards">The standards the connector conforms to (OCPI Accessibility Extension 1.0.0).</param>
        public Connector(Connector_Id                                 Id,
                         ConnectorType                                Standard,
                         ConnectorFormats                             Format,
                         PowerTypes                                   PowerType,
                         Volt                                         MaxVoltage,
                         Ampere                                       MaxAmperage,
                         Meter?                                       CableLength                 = null,
                         Watt?                                        MaxElectricPower            = null,
                         URL?                                         TermsAndConditions          = null,
                         IEnumerable<ConnectorCapability>?            Capabilities                = null,

                         DateTimeOffset?                              Created                     = null,
                         DateTimeOffset?                              LastUpdated                 = null,
                         CustomJObjectSerializerDelegate<Connector>?  CustomConnectorSerializer   = null,

                         Kilogram?                                    CableWeight                 = null,
                         Boolean?                                     CableManagementSystem       = null,
                         IEnumerable<Image>?                          Images                      = null,
                         IEnumerable<Standard>?                       Standards                   = null)

            : this(null,

                   Id,
                   Standard,
                   Format,
                   PowerType,
                   MaxVoltage,
                   MaxAmperage,
                   CableLength,
                   MaxElectricPower,
                   TermsAndConditions,
                   Capabilities,

                   Created,
                   LastUpdated,
                   CustomConnectorSerializer,

                   CableWeight,
                   CableManagementSystem,
                   Images,
                   Standards)

        { }

        #endregion

        #region (internal) Connector(ParentEVSE, ... )

        /// <summary>
        /// A connector is the socket or cable available for the electric vehicle to make use of.
        /// </summary>
        /// <param name="ParentEVSE">The parent EVSE of this connector.</param>
        /// 
        /// <param name="Id">Identifier of the connector within the EVSE.</param>
        /// <param name="Standard">The standard of the installed connector.</param>
        /// <param name="Format">The format (socket/cable) of the installed connector.</param>
        /// <param name="PowerType">The type of power at the connector.</param>
        /// <param name="MaxVoltage">The maximum voltage of the connector (line to neutral for AC_3_PHASE).</param>
        /// <param name="MaxAmperage">The maximum amperage of the connector.</param>
        /// <param name="CableLength">The length of the attached cable in centimeters. Only applicable if the value of the format field is CABLE.</param>
        /// <param name="MaxElectricPower">The maximum electric power that can be delivered by this connector.</param>
        /// <param name="TermsAndConditions">An optional URL to the operator's terms and conditions.</param>
        /// 
        /// <param name="Created">The optional timestamp when this connector was created.</param>
        /// <param name="LastUpdated">A timestamp when this connector was last updated (or created).</param>
        /// <param name="CustomConnectorSerializer">A delegate to serialize custom connector JSON objects.</param>
        /// <param name="CableWeight">The effective handling weight of the charging cable (OCPI Accessibility Extension 1.0.0).</param>
        /// <param name="CableManagementSystem">Whether a system is present to assist with storing, lifting or organizing the cable (OCPI Accessibility Extension 1.0.0).</param>
        /// <param name="Images">Images related to the connector (OCPI Accessibility Extension 1.0.0).</param>
        /// <param name="Standards">The standards the connector conforms to (OCPI Accessibility Extension 1.0.0).</param>
        internal Connector(EVSE?                                        ParentEVSE,
                           Connector_Id                                 Id,

                           ConnectorType                                Standard,
                           ConnectorFormats                             Format,
                           PowerTypes                                   PowerType,
                           Volt                                         MaxVoltage,
                           Ampere                                       MaxAmperage,
                           Meter?                                       CableLength                 = null,
                           Watt?                                        MaxElectricPower            = null,
                           URL?                                         TermsAndConditions          = null,
                           IEnumerable<ConnectorCapability>?            Capabilities                = null,

                           DateTimeOffset?                              Created                     = null,
                           DateTimeOffset?                              LastUpdated                 = null,
                           CustomJObjectSerializerDelegate<Connector>?  CustomConnectorSerializer   = null,

                           Kilogram?                                    CableWeight                 = null,
                           Boolean?                                     CableManagementSystem       = null,
                           IEnumerable<Image>?                          Images                      = null,
                           IEnumerable<Standard>?                       Standards                   = null)

            : base(ParentEVSE,
                   Id)

        {

            this.ParentEVSE          = ParentEVSE;

            this.Standard            = Standard;
            this.Format              = Format;
            this.PowerType           = PowerType;
            this.MaxVoltage          = MaxVoltage;
            this.MaxAmperage         = MaxAmperage;
            this.CableLength         = CableLength;
            this.MaxElectricPower    = MaxElectricPower;
            this.TermsAndConditions  = TermsAndConditions;
            this.Capabilities        = Capabilities?.Distinct() ?? [];
            this.CableWeight         = CableWeight;
            this.CableManagementSystem = CableManagementSystem;
            this.Images              = Images?.      Distinct() ?? [];
            this.Standards           = Standards?.   Distinct() ?? [];

            this.Created             = Created                  ?? LastUpdated ?? Timestamp.Now;
            this.LastUpdated         = LastUpdated              ?? Created     ?? Timestamp.Now;

            this.ETag                = SHA256.HashData(
                                           ToJSON(
                                               true,
                                               true,
                                               CustomConnectorSerializer
                                           ).ToUTF8Bytes()
                                       ).ToBase64();

            unchecked
            {

                hashCode = this.Id.                 GetHashCode()       * 31 ^
                           this.Standard.           GetHashCode()       * 29 ^
                           this.Format.             GetHashCode()       * 23 ^
                           this.PowerType.          GetHashCode()       * 19 ^
                           this.MaxVoltage.         GetHashCode()       * 17 ^
                           this.MaxAmperage.        GetHashCode()       * 13 ^
                          (this.CableLength?.       GetHashCode() ?? 0) * 11 ^
                          (this.MaxElectricPower?.  GetHashCode() ?? 0) *  7 ^
                          (this.TermsAndConditions?.GetHashCode() ?? 0) *  5 ^
                           this.Capabilities.       CalcHashCode()      *  3 ^
                           this.LastUpdated.        GetHashCode()       ^
                          (this.CableWeight?.       GetHashCode() ?? 0) * 37 ^
                          (this.CableManagementSystem?.GetHashCode() ?? 0) * 41 ^
                           this.Images.             CalcHashCode()      * 43 ^
                           this.Standards.          CalcHashCode()      * 47;

            }

        }

        #endregion

        #endregion


        #region (static) Parse   (JSON, ConnectorIdURL = null, CustomConnectorParser = null)

        /// <summary>
        /// Parse the given JSON representation of a connector.
        /// </summary>
        /// <param name="JSON">The JSON to parse.</param>
        /// <param name="ConnectorIdURL">An optional connector identification, e.g. from the HTTP URL.</param>
        /// <param name="CustomConnectorParser">A delegate to parse custom connector JSON objects.</param>
        public static Connector Parse(JObject                                  JSON,
                                      Connector_Id?                            ConnectorIdURL          = null,
                                      CustomJObjectParserDelegate<Connector>?  CustomConnectorParser   = null)
        {

            if (TryParse(JSON,
                         out var connector,
                         out var errorResponse,
                         ConnectorIdURL,
                         CustomConnectorParser))
            {
                return connector;
            }

            throw new ArgumentException("The given JSON representation of a connector is invalid: " + errorResponse,
                                        nameof(JSON));

        }

        #endregion

        #region (static) TryParse(JSON, out Connector, out ErrorResponse, ConnectorIdURL = null, CustomConnectorParser = null)

        /// <summary>
        /// Try to parse the given JSON representation of a connector.
        /// </summary>
        /// <param name="JSON">The JSON to parse.</param>
        /// <param name="Connector">The parsed connector.</param>
        /// <param name="ErrorResponse">An optional error response.</param>
        /// <param name="ConnectorIdURL">An optional connector identification, e.g. from the HTTP URL.</param>
        /// <param name="CustomConnectorParser">A delegate to parse custom connector JSON objects.</param>
        public static Boolean TryParse(JObject                                  JSON,
                                       [NotNullWhen(true)]  out Connector?      Connector,
                                       [NotNullWhen(false)] out String?         ErrorResponse,
                                       Connector_Id?                            ConnectorIdURL          = null,
                                       CustomJObjectParserDelegate<Connector>?  CustomConnectorParser   = null)
        {

            try
            {

                Connector = default;

                if (JSON?.HasValues != true)
                {
                    ErrorResponse = "The given JSON object must not be null or empty!";
                    return false;
                }

                #region Parse Id                  [mandatory]

                if (JSON.ParseOptional("id",
                                       "connector identification",
                                       Connector_Id.TryParse,
                                       out Connector_Id? ConnectorIdBody,
                                       out ErrorResponse))
                {

                    if (ErrorResponse is not null)
                        return false;

                }

                if (!ConnectorIdURL.HasValue && !ConnectorIdBody.HasValue)
                {
                    ErrorResponse = "The connector identification is missing!";
                    return false;
                }

                if (ConnectorIdURL.HasValue && ConnectorIdBody.HasValue && ConnectorIdURL.Value != ConnectorIdBody.Value)
                {
                    ErrorResponse = "The optional connector identification given within the JSON body does not match the one given in the URL!";
                    return false;
                }

                #endregion

                #region Parse Standard            [mandatory]

                if (!JSON.ParseMandatory("standard",
                                         "connector standard",
                                         ConnectorType.TryParse,
                                         out ConnectorType Standard,
                                         out ErrorResponse))
                {
                    return false;
                }

                #endregion

                #region Parse Format              [mandatory]

                if (!JSON.ParseMandatory("format",
                                         "connector format",
                                         ConnectorFormatsExtensions.TryParse,
                                         out ConnectorFormats Format,
                                         out ErrorResponse))
                {
                    return false;
                }

                #endregion

                #region Parse PowerType           [mandatory]

                if (!JSON.ParseMandatory("power_type",
                                         "power type",
                                         PowerTypesExtensions.TryParse,
                                         out PowerTypes PowerType,
                                         out ErrorResponse))
                {
                    return false;
                }

                #endregion

                #region Parse MaxVoltage          [mandatory]

                if (!JSON.ParseMandatory("max_voltage",
                                         "max voltage",
                                         Volt.TryParse,
                                         out Volt MaxVoltage,
                                         out ErrorResponse))
                {
                    return false;
                }

                #endregion

                #region Parse MaxAmperage         [mandatory]

                if (!JSON.ParseMandatory("max_amperage",
                                         "max amperage",
                                         Ampere.TryParse,
                                         out Ampere MaxAmperage,
                                         out ErrorResponse))
                {
                    return false;
                }

                #endregion

                #region Parse CableLength         [optional]

                if (JSON.ParseOptional("cable_length",
                                       "cable length",
                                       Meter.TryParse,
                                       out Meter? CableLength,
                                       out ErrorResponse))
                {
                    if (ErrorResponse is not null)
                        return false;
                }

                #endregion

                #region Parse MaxElectricPower    [optional]

                if (JSON.ParseOptional("max_electric_power",
                                       "max electric power",
                                       Watt.TryParse,
                                       out Watt? MaxElectricPower,
                                       out ErrorResponse))
                {
                    if (ErrorResponse is not null)
                        return false;
                }

                #endregion

                #region TermsAndConditionsURL     [optional]

                if (JSON.ParseOptionalURL("terms_and_conditions",
                                          "terms and conditions",
                                          out URL? TermsAndConditionsURL,
                                          out ErrorResponse))
                {
                    if (ErrorResponse is not null)
                        return false;
                }

                #endregion

                #region Capabilities              [optional]

                if (JSON.ParseOptionalHashSet("capabilities",
                                              "connector capabilities",
                                              ConnectorCapability.TryParse,
                                              out HashSet<ConnectorCapability> Capabilities,
                                              out ErrorResponse))
                {
                    if (ErrorResponse is not null)
                        return false;
                }

                #endregion

                #region Parse CableWeight         [optional]

                if (JSON.ParseOptional("cable_weight",
                                       "cable weight",
                                       Kilogram.TryParseKG,
                                       out Kilogram? CableWeight,
                                       out ErrorResponse))
                {
                    if (ErrorResponse is not null)
                        return false;
                }

                #endregion

                #region Parse CableManagementSystem [optional]

                if (JSON.ParseOptional("cable_management_system",
                                       "cable management system",
                                       out Boolean? CableManagementSystem,
                                       out ErrorResponse))
                {
                    if (ErrorResponse is not null)
                        return false;
                }

                #endregion

                #region Parse Images              [optional]

                if (JSON.ParseOptionalHashSet("images",
                                              "images",
                                              Image.TryParse,
                                              out HashSet<Image> Images,
                                              out ErrorResponse))
                {
                    if (ErrorResponse is not null)
                        return false;
                }

                #endregion

                #region Parse Standards           [optional]

                if (JSON.ParseOptionalHashSet("standards",
                                              "standards",
                                              OCPIv3_0.Standard.TryParse,
                                              out HashSet<Standard> Standards,
                                              out ErrorResponse))
                {
                    if (ErrorResponse is not null)
                        return false;
                }

                #endregion


                #region Parse Created             [optional, NonStandard]

                if (JSON.ParseOptional("created",
                                       "created",
                                       out DateTimeOffset? Created,
                                       out ErrorResponse))
                {
                    if (ErrorResponse is not null)
                        return false;
                }

                #endregion

                #region Parse LastUpdated         [mandatory]

                if (!JSON.ParseMandatory("last_updated",
                                         "last updated",
                                         out DateTimeOffset LastUpdated,
                                         out ErrorResponse))
                {
                    return false;
                }

                #endregion


                Connector = new Connector(

                                ConnectorIdBody ?? ConnectorIdURL!.Value,
                                Standard,
                                Format,
                                PowerType,
                                MaxVoltage,
                                MaxAmperage,
                                CableLength,
                                MaxElectricPower,
                                TermsAndConditionsURL,
                                Capabilities,

                                Created,
                                LastUpdated,

                                CableWeight:            CableWeight,
                                CableManagementSystem:  CableManagementSystem,
                                Images:                 Images,
                                Standards:              Standards

                            );


                if (CustomConnectorParser is not null)
                    Connector = CustomConnectorParser(JSON,
                                                      Connector);

                return true;

            }
            catch (Exception e)
            {
                Connector      = default;
                ErrorResponse  = "The given JSON representation of a connector is invalid: " + e.Message;
                return false;
            }

        }

        #endregion

        #region ToJSON(CustomConnectorSerializer = null)

        /// <summary>
        /// Return a JSON representation of this object.
        /// </summary>
        /// <param name="IncludeCreatedTimestamp">Whether to include the created timestamp in the JSON representation.</param>
        /// <param name="IncludeExtensions">Whether to include optional data model extensions.</param>
        /// <param name="CustomConnectorSerializer">A delegate to serialize custom connector JSON objects.</param>
        public JObject ToJSON(Boolean                                      IncludeCreatedTimestamp     = true,
                              Boolean                                      IncludeExtensions           = true,
                              CustomJObjectSerializerDelegate<Connector>?  CustomConnectorSerializer   = null)
        {

            var json = JSONObject.Create(

                                 new JProperty("id",                     Id.                ToString()),
                                 new JProperty("standard",               Standard.          ToString()),
                                 new JProperty("format",                 Format.            AsText()),
                                 new JProperty("power_type",             PowerType.         AsText()),
                                 new JProperty("max_voltage",            MaxVoltage.        RoundedIntegerValue),
                                 new JProperty("max_amperage",           MaxAmperage.       RoundedIntegerValue),

                           CableLength.HasValue
                               ? new JProperty("cable_length",           CableLength.       Value.RoundedIntegerValue)
                               : null,

                           MaxElectricPower.HasValue
                               ? new JProperty("max_electric_power",     MaxElectricPower.  Value.RoundedIntegerValue)
                               : null,

                           TermsAndConditions.HasValue
                               ? new JProperty("terms_and_conditions",   TermsAndConditions.ToString())
                               : null,

                           CableWeight.HasValue
                               ? new JProperty("cable_weight",           CableWeight.       Value.Value)
                               : null,

                           CableManagementSystem.HasValue
                               ? new JProperty("cable_management_system", CableManagementSystem.Value)
                               : null,

                           Images.Any()
                               ? new JProperty("images",                 new JArray(Images.   Select(image    => image.   ToJSON())))
                               : null,

                           Standards.Any()
                               ? new JProperty("standards",              new JArray(Standards.Select(standard => standard.ToString())))
                               : null,

                           IncludeCreatedTimestamp
                               ? new JProperty("created",                Created.           ToISO8601())
                               : null,

                                 new JProperty("last_updated",           LastUpdated.       ToISO8601())

                       );

            return CustomConnectorSerializer is not null
                       ? CustomConnectorSerializer(this, json)
                       : json;

        }

        #endregion

        #region Clone()

        /// <summary>
        /// Clone this object.
        /// </summary>
        public Connector Clone()

            => new (

                   ParentEVSE,

                   Id.                 Clone(),
                   Standard.           Clone(),
                   Format,
                   PowerType,
                   MaxVoltage,
                   MaxAmperage,
                   CableLength,
                   MaxElectricPower,
                   TermsAndConditions?.Clone(),
                   Capabilities.Select(capability => capability.Clone()),

                   Created,
                   LastUpdated,
                   null,

                   CableWeight,
                   CableManagementSystem,
                   Images.      Select(image      => image.     Clone()),
                   Standards.   Select(standard   => standard.  Clone())

               );

        #endregion


        #region (private) TryPrivatePatch(JSON, Patch)

        private PatchResult<JObject> TryPrivatePatch(JObject           JSON,
                                                     JObject           Patch,
                                                     EventTracking_Id  EventTrackingId)
        {

            foreach (var property in Patch)
            {

                if (property.Key == "id")
                    return PatchResult<JObject>.Failed(EventTrackingId, JSON,
                                                       "Patching the 'identification' of a connector is not allowed!");

                else if (property.Value is null)
                    JSON.Remove(property.Key);

                else if (property.Value is JObject subObject)
                {

                    if (JSON.ContainsKey(property.Key))
                    {

                        if (JSON[property.Key] is JObject oldSubObject)
                        {

                            //ToDo: Perhaps use a more generic JSON patch here!
                            // PatchObject.Apply(ToJSON(), EVSEPatch),
                            var patchResult = TryPrivatePatch(oldSubObject, subObject, EventTrackingId);

                            if (patchResult.IsSuccess)
                                JSON[property.Key] = patchResult.PatchedData;

                        }

                        else
                            JSON[property.Key] = subObject;

                    }

                    else
                        JSON.Add(property.Key, subObject);

                }

                //else if (property.Value is JArray subArray)
                //{
                //}

                else
                    JSON[property.Key] = property.Value;

            }

            return PatchResult<JObject>.Success(EventTrackingId, JSON);

        }

        #endregion

        #region TryPatch(ConnectorPatch, AllowDowngrades = false))

        /// <summary>
        /// Try to patch the JSON representation of this connector.
        /// </summary>
        /// <param name="ConnectorPatch">The JSON merge patch.</param>
        /// <param name="AllowDowngrades">Allow to set the 'lastUpdated' timestamp to an earlier value.</param>
        public PatchResult<Connector> TryPatch(JObject           ConnectorPatch,
                                               Boolean           AllowDowngrades   = false,
                                               EventTracking_Id? EventTrackingId   = null)
        {

            EventTrackingId ??= EventTracking_Id.New;

            if (ConnectorPatch is null)
                return PatchResult<Connector>.Failed(EventTrackingId, this,
                                                     "The given connector patch must not be null!");

            lock (patchLock)
            {

                if (ConnectorPatch["last_updated"] is null)
                    ConnectorPatch["last_updated"] = Timestamp.Now.ToISO8601();

                else if (AllowDowngrades == false &&
                        ConnectorPatch["last_updated"].Type == JTokenType.Date &&
                       (ConnectorPatch["last_updated"].Value<DateTime>().ToISO8601().CompareTo(LastUpdated.ToISO8601()) < 1))
                {
                    return PatchResult<Connector>.Failed(EventTrackingId, this,
                                                         "The 'lastUpdated' timestamp of the connector patch must be newer then the timestamp of the existing connector!");
                }


                var patchResult = TryPrivatePatch(ToJSON(), ConnectorPatch, EventTrackingId);


                if (patchResult.IsFailed)
                    return PatchResult<Connector>.Failed(EventTrackingId,
                                                         this,
                                                         patchResult.ErrorResponse);

                if (TryParse(patchResult.PatchedData,
                             out var patchedConnector,
                             out var errorResponse))
                {

                    return PatchResult<Connector>.Success(EventTrackingId,
                                                          patchedConnector,
                                                          errorResponse);

                }

                else
                    return PatchResult<Connector>.Failed(EventTrackingId, this,
                                                         "Invalid JSON merge patch of a connector: " + errorResponse);

            }

        }

        #endregion


        #region Operator overloading

        #region Operator == (Connector1, Connector2)

        /// <summary>
        /// Compares two instances of this object.
        /// </summary>
        /// <param name="Connector1">A connector.</param>
        /// <param name="Connector2">Another connector.</param>
        /// <returns>true|false</returns>
        public static Boolean operator == (Connector? Connector1,
                                           Connector? Connector2)
        {

            if (Object.ReferenceEquals(Connector1, Connector2))
                return true;

            if (Connector1 is null || Connector2 is null)
                return false;

            return Connector1.Equals(Connector2);

        }

        #endregion

        #region Operator != (Connector1, Connector2)

        /// <summary>
        /// Compares two instances of this object.
        /// </summary>
        /// <param name="Connector1">A connector.</param>
        /// <param name="Connector2">Another connector.</param>
        /// <returns>true|false</returns>
        public static Boolean operator != (Connector? Connector1,
                                           Connector? Connector2)

            => !(Connector1 == Connector2);

        #endregion

        #region Operator <  (Connector1, Connector2)

        /// <summary>
        /// Compares two instances of this object.
        /// </summary>
        /// <param name="Connector1">A connector.</param>
        /// <param name="Connector2">Another connector.</param>
        /// <returns>true|false</returns>
        public static Boolean operator < (Connector? Connector1,
                                          Connector? Connector2)

            => Connector1 is null
                   ? throw new ArgumentNullException(nameof(Connector1), "The given connector must not be null!")
                   : Connector1.CompareTo(Connector2) < 0;

        #endregion

        #region Operator <= (Connector1, Connector2)

        /// <summary>
        /// Compares two instances of this object.
        /// </summary>
        /// <param name="Connector1">A connector.</param>
        /// <param name="Connector2">Another connector.</param>
        /// <returns>true|false</returns>
        public static Boolean operator <= (Connector? Connector1,
                                           Connector? Connector2)

            => !(Connector1 > Connector2);

        #endregion

        #region Operator >  (Connector1, Connector2)

        /// <summary>
        /// Compares two instances of this object.
        /// </summary>
        /// <param name="Connector1">A connector.</param>
        /// <param name="Connector2">Another connector.</param>
        /// <returns>true|false</returns>
        public static Boolean operator > (Connector? Connector1,
                                          Connector? Connector2)

            => Connector1 is null
                   ? throw new ArgumentNullException(nameof(Connector1), "The given connector must not be null!")
                   : Connector1.CompareTo(Connector2) > 0;

        #endregion

        #region Operator >= (Connector1, Connector2)

        /// <summary>
        /// Compares two instances of this object.
        /// </summary>
        /// <param name="Connector1">A connector.</param>
        /// <param name="Connector2">Another connector.</param>
        /// <returns>true|false</returns>
        public static Boolean operator >= (Connector? Connector1,
                                           Connector? Connector2)

            => !(Connector1 < Connector2);

        #endregion

        #endregion

        #region IComparable<Connector> Members

        #region CompareTo(Object)

        /// <summary>
        /// Compares two connectors.
        /// </summary>
        /// <param name="Object">An connector to compare with.</param>
        public Int32 CompareTo(Object? Object)

            => Object is Connector connector
                   ? CompareTo(connector)
                   : throw new ArgumentException("The given object is not a connector!",
                                                 nameof(Object));

        #endregion

        #region CompareTo(Connector)

        /// <summary>
        /// Compares two connectors.
        /// </summary>
        /// <param name="Object">An connector to compare with.</param>
        public Int32 CompareTo(Connector? Connector)
        {

            if (Connector is null)
                throw new ArgumentNullException(nameof(Connector), "The given connector must not be null!");

            var c = Id.                 CompareTo(Connector.Id);

            if (c == 0)
                c = Standard.           CompareTo(Connector.Standard);

            if (c == 0)
                c = Format.             CompareTo(Connector.Format);

            if (c == 0)
                c = CableLength?.       CompareTo(Connector.CableLength)        ?? (Connector.CableLength        is null ? 0 : -1);

            if (c == 0)
                c = PowerType.          CompareTo(Connector.PowerType);

            if (c == 0)
                c = MaxVoltage.         CompareTo(Connector.MaxVoltage);

            if (c == 0)
                c = MaxAmperage.        CompareTo(Connector.MaxAmperage);

            if (c == 0)
                c = MaxElectricPower?.  CompareTo(Connector.MaxElectricPower)   ?? (Connector.MaxElectricPower   is null ? 0 : -1);

            if (c == 0)
                c = TermsAndConditions?.CompareTo(Connector.TermsAndConditions) ?? (Connector.TermsAndConditions is null ? 0 : -1);

            if (c == 0)
                c = Capabilities?.SequenceEqual(Connector.Capabilities) == true ? 0 : -1;

            if (c == 0)
                c = LastUpdated.        CompareTo(Connector.LastUpdated);

            if (c == 0)
                c = ETag.               CompareTo(Connector.ETag);

            return c;

        }

        #endregion

        #endregion

        #region IEquatable<Connector> Members

        #region Equals(Object)

        /// <summary>
        /// Compares two connectors for equality.
        /// </summary>
        /// <param name="Object">An connector to compare with.</param>
        public override Boolean Equals(Object? Object)

            => Object is Connector connector &&
                   Equals(connector);

        #endregion

        #region Equals(Connector)

        /// <summary>
        /// Compares two connectors for equality.
        /// </summary>
        /// <param name="Connector">An connector to compare with.</param>
        public Boolean Equals(Connector? Connector)

            => Connector is not null &&

               Id.                     Equals(Connector.Id)                      &&
               Standard.               Equals(Connector.Standard)                &&
               Format.                 Equals(Connector.Format)                  &&
               PowerType.              Equals(Connector.PowerType)               &&
               MaxVoltage.             Equals(Connector.MaxVoltage)              &&
               MaxAmperage.            Equals(Connector.MaxAmperage)             &&
               MaxElectricPower.       Equals(Connector.MaxElectricPower)        &&
               LastUpdated.ToISO8601().Equals(Connector.LastUpdated.ToISO8601()) &&

            ((!TermsAndConditions.HasValue   &&  !Connector.TermsAndConditions.HasValue) ||
              (TermsAndConditions.HasValue   &&   Connector.TermsAndConditions.HasValue   && TermsAndConditions.Value.Equals(Connector.TermsAndConditions.Value))) &&

            ((!Capabilities?.Any() ?? true)  && (!Connector.Capabilities?.Any() ?? true) ||
              (Capabilities?.Any() ?? false) &&  (Connector.Capabilities?.Any() ?? false) && Capabilities.SequenceEqual(Connector.Capabilities)) &&

            ((!CableWeight.          HasValue && !Connector.CableWeight.          HasValue) ||
              (CableWeight.          HasValue &&  Connector.CableWeight.          HasValue && CableWeight.          Value.Equals(Connector.CableWeight.          Value))) &&

            ((!CableManagementSystem.HasValue && !Connector.CableManagementSystem.HasValue) ||
              (CableManagementSystem.HasValue &&  Connector.CableManagementSystem.HasValue && CableManagementSystem.Value.Equals(Connector.CableManagementSystem.Value))) &&

               Images.   Count().Equals(Connector.Images.   Count()) &&
               Images.   All(image    => Connector.Images.   Contains(image)) &&

               Standards.Count().Equals(Connector.Standards.Count()) &&
               Standards.All(standard => Connector.Standards.Contains(standard));

        #endregion

        #endregion

        #region (override) GetHashCode()

        private readonly Int32 hashCode;

        /// <summary>
        /// Return the hash code of this object.
        /// </summary>
        public override Int32 GetHashCode()
            => hashCode;

        #endregion

        #region (override) ToString()

        /// <summary>
        /// Return a text representation of this object.
        /// </summary>
        public override String ToString()

            => String.Concat(

                   Id,
                   " (",
                   Standard,           ", ",
                   Format.   AsText(), ", ",
                   PowerType.AsText(), ", ",
                   MaxVoltage,         " V, ",
                   MaxAmperage,        " A",

                   MaxElectricPower.HasValue
                       ? ", " + MaxElectricPower.Value + " W"
                       : "",

                   CableLength.HasValue
                       ? ", " + CableLength.Value + " m"
                       : "",

                   Capabilities.Any()
                       ? ", capabilities: " + Capabilities.AggregateWith(", ")
                       : "",

                   ")"

               );

        #endregion


    }

}
