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

using System.Diagnostics.CodeAnalysis;

using Newtonsoft.Json.Linq;

#endregion

namespace cloud.charging.open.protocols.OCPI.Transport
{

    /// <summary>
    /// What a frame of OCPI over a WebSocket or over SSH is, by the number it
    /// starts with - as OCPP-J numbers its own.
    /// </summary>
    public enum OCPIFrameTypes : Byte
    {

        /// <summary>
        /// A request: [2, id, action, payload].
        /// </summary>
        Request   = 2,

        /// <summary>
        /// The answer to a request: [3, id, payload].
        /// </summary>
        Response  = 3,

        /// <summary>
        /// A request that could not be answered: [4, id, error code, description, details].
        /// </summary>
        Error     = 4

    }


    /// <summary>
    /// Why a request of OCPI over a WebSocket or over SSH was not answered: the
    /// error codes of an error frame, and those a sender gives itself where no
    /// frame came back.
    /// </summary>
    public static class OCPIFrameErrors
    {

        /// <summary>
        /// The far end knows no such action in the version of OCPI the line speaks.
        /// </summary>
        public const String NotImplemented      = "NotImplemented";

        /// <summary>
        /// The action names a namespace and no version, and the far end has it in
        /// several: which ones, "versions" in the details says.
        /// </summary>
        public const String AmbiguousAction     = "AmbiguousAction";

        /// <summary>
        /// The frame, or the payload of its action, is not as it must be.
        /// </summary>
        public const String FormationViolation  = "FormationViolation";

        /// <summary>
        /// The far end is no party this node speaks OCPI with, or not one that may
        /// say this.
        /// </summary>
        public const String SecurityError       = "SecurityError";

        /// <summary>
        /// What was asked for is not there: an object of the module that is not known.
        /// </summary>
        public const String NotFound            = "NotFound";

        /// <summary>
        /// The far end failed while answering.
        /// </summary>
        public const String InternalError       = "InternalError";

        /// <summary>
        /// Said by the sender itself: nothing of OCPI is connected under that name.
        /// </summary>
        public const String Unreachable         = "Unreachable";

        /// <summary>
        /// Said by the sender itself: the request could not be sent.
        /// </summary>
        public const String TransmissionFailed  = "TransmissionFailed";

        /// <summary>
        /// Said by the sender itself: no answer came in time.
        /// </summary>
        public const String Timeout             = "Timeout";

        /// <summary>
        /// Said by the sender itself: the line speaks another version of OCPI than
        /// the request is of.
        /// </summary>
        public const String WrongVersion        = "WrongVersion";

    }


    /// <summary>
    /// A frame of OCPI over a WebSocket or over SSH: an array, as OCPP-J writes
    /// its own, whose first element says what it is and whose second is the id
    /// that pairs a request with its answer.
    /// </summary>
    /// <param name="Id">The id of the request, which its answer repeats.</param>
    public abstract record OCPIFrame(String Id)
    {

        /// <summary>
        /// The frame as it goes over the line.
        /// </summary>
        public abstract JArray ToJSON();


        #region TryParse(JSON, out Frame, out Id, out Error)

        /// <summary>
        /// Read a frame. Where it can not be read, the id is still given where
        /// the frame has one, so that a request can be told why.
        /// </summary>
        /// <param name="JSON">The frame as it came over the line.</param>
        /// <param name="Frame">The frame.</param>
        /// <param name="Id">The id of the frame, where it has one - read or not.</param>
        /// <param name="Error">Why it could not be read.</param>
        public static Boolean TryParse(JArray                                JSON,
                                       [NotNullWhen(true)]  out OCPIFrame?   Frame,
                                       out String?                           Id,
                                       [NotNullWhen(false)] out String?      Error)
        {

            Frame  = null;
            Id     = null;
            Error  = null;

            if (JSON.Count < 3 ||
                JSON[0].Type != JTokenType.Integer)
            {
                Error = "A frame is an array of at least three elements, the first of them its type!";
                return false;
            }

            if (JSON[1].Type == JTokenType.String)
                Id = JSON[1].Value<String>();

            if (Id is null || Id.Length == 0)
            {
                Error = "The second element of a frame is its id, a text that is not empty!";
                return false;
            }

            switch (JSON[0].Value<Int32>())
            {

                case (Int32) OCPIFrameTypes.Request:

                    if (JSON.Count != 4                       ||
                        JSON[2].Type != JTokenType.String     ||
                        JSON[2].Value<String>() is not String action ||
                        action.Length == 0                    ||
                        JSON[3] is not JObject requestPayload)
                    {
                        Error = "A request is [2, id, action, payload], the payload an object!";
                        return false;
                    }

                    Frame = new OCPIRequestFrame(Id, action, requestPayload);
                    return true;


                case (Int32) OCPIFrameTypes.Response:

                    if (JSON.Count != 3 ||
                        JSON[2] is not JObject responsePayload)
                    {
                        Error = "A response is [3, id, payload], the payload an object!";
                        return false;
                    }

                    Frame = new OCPIResponseFrame(Id, responsePayload);
                    return true;


                case (Int32) OCPIFrameTypes.Error:

                    if (JSON.Count != 5                         ||
                        JSON[2].Type != JTokenType.String       ||
                        JSON[3].Type != JTokenType.String       ||
                        JSON[4] is not JObject details)
                    {
                        Error = "An error is [4, id, error code, description, details], the details an object!";
                        return false;
                    }

                    Frame = new OCPIErrorFrame(Id, JSON[2].Value<String>()!, JSON[3].Value<String>()!, details);
                    return true;


                default:
                    Error = $"There is no frame of the type {JSON[0]}!";
                    return false;

            }

        }

        #endregion

    }


    /// <summary>
    /// A request: [2, id, action, payload].
    /// </summary>
    /// <param name="Id">The id its answer repeats.</param>
    /// <param name="Action">What is asked for: "PutClientInfo".</param>
    /// <param name="Payload">What the action is asked with.</param>
    public sealed record OCPIRequestFrame(String   Id,
                                          String   Action,
                                          JObject  Payload) : OCPIFrame(Id)
    {

        /// <inheritdoc/>
        public override JArray ToJSON()

            => new ((Int32) OCPIFrameTypes.Request, Id, Action, Payload);

    }


    /// <summary>
    /// The answer to a request: [3, id, payload].
    /// </summary>
    /// <param name="Id">The id of the request.</param>
    /// <param name="Payload">The answer.</param>
    public sealed record OCPIResponseFrame(String   Id,
                                           JObject  Payload) : OCPIFrame(Id)
    {

        /// <inheritdoc/>
        public override JArray ToJSON()

            => new ((Int32) OCPIFrameTypes.Response, Id, Payload);

    }


    /// <summary>
    /// A request that could not be answered: [4, id, error code, description, details].
    /// </summary>
    /// <param name="Id">The id of the request.</param>
    /// <param name="ErrorCode">Why, as one of <see cref="OCPIFrameErrors"/>.</param>
    /// <param name="Description">Why, in words.</param>
    /// <param name="Details">What else there is to say, as an object - empty, where nothing.</param>
    public sealed record OCPIErrorFrame(String   Id,
                                        String   ErrorCode,
                                        String   Description,
                                        JObject  Details) : OCPIFrame(Id)
    {

        /// <inheritdoc/>
        public override JArray ToJSON()

            => new ((Int32) OCPIFrameTypes.Error, Id, ErrorCode, Description, Details);

    }

}
