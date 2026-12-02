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

using org.GraphDefined.Vanaheimr.Illias;

using cloud.charging.open.protocols.OCPI;
using cloud.charging.open.protocols.OCPI.Transport;
using cloud.charging.open.protocols.WWCP.NetworkingNode;

#endregion

namespace cloud.charging.open.protocols.OCPIv2_3_0
{

    /// <summary>
    /// The commands module of OCPI over a WebSocket or SSH: what an EMSP POSTs
    /// to commands/UNLOCK_CONNECTOR of a CPO over HTTP, as the message
    /// UnlockConnector, answered by the CPO's CommandResponse - and what the
    /// CPO POSTs to the response_url of the command once it knows how it went,
    /// as the message CommandResult back over the line.
    /// </summary>
    /// <remarks>
    /// The command is the command of OCPI, its response_url as well - and the
    /// id of the command beside it as "id", by which the CommandResult names
    /// the command it is the result of.
    /// </remarks>
    public static class CommandMessages
    {

        #region Data

        /// <summary>
        /// An EMSP asks a CPO to unlock a connector.
        /// </summary>
        public const String UnlockConnector  = "UnlockConnector";

        /// <summary>
        /// A CPO tells an EMSP how a command of it went.
        /// </summary>
        public const String CommandResult    = "CommandResult";

        /// <summary>
        /// The version of OCPI these messages are of.
        /// </summary>
        public static String VersionLabel
            => Version.Id.ToString();

        #endregion


        #region SendUnlockConnector(Messaging, Destination, Command, ...)

        /// <summary>
        /// Ask the CPO at the far end of a line to unlock a connector: whether
        /// it takes the command - its CommandResponse -, or why there is none.
        /// How it went comes later, as the message CommandResult.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Destination">The CPO, as the line names it.</param>
        /// <param name="Command">The command, with its id.</param>
        /// <param name="RequestTimeout">How long the CPO is given to answer.</param>
        /// <param name="EventTrackingId">An event tracking identification.</param>
        /// <param name="CancellationToken">A token to cancel the request.</param>
        public static async Task<OCPIMessageResult<CommandResponse>> SendUnlockConnector(this OCPIMessaging      Messaging,
                                                                                         NetworkingNode_Id       Destination,
                                                                                         UnlockConnectorCommand  Command,
                                                                                         TimeSpan?               RequestTimeout      = null,
                                                                                         EventTracking_Id?       EventTrackingId     = null,
                                                                                         CancellationToken       CancellationToken   = default)
        {

            var payload = Command.ToJSON();
            payload["id"] = Command.Id.ToString();

            return OCPIMessageResult<CommandResponse>.Of(
                       await Messaging.SendRequest(
                                 Destination,
                                 VersionLabel,
                                 UnlockConnector,
                                 payload,
                                 RequestTimeout,
                                 EventTrackingId,
                                 CancellationToken
                             ).ConfigureAwait(false),
                       (JObject answer, out CommandResponse? commandResponse, out String? errorResponse)
                           => CommandResponse.TryParse(Command, answer, out commandResponse, out errorResponse)
                   );

        }

        #endregion

        #region SendCommandResult  (Messaging, Destination, CommandId, Result, ...)

        /// <summary>
        /// Tell the EMSP at the far end of a line how a command of it went.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Destination">The EMSP, as the line names it.</param>
        /// <param name="CommandId">The command, by the id it came with.</param>
        /// <param name="Result">How it went.</param>
        /// <param name="RequestTimeout">How long the EMSP is given to answer.</param>
        /// <param name="EventTrackingId">An event tracking identification.</param>
        /// <param name="CancellationToken">A token to cancel the request.</param>
        public static Task<OCPIMessageResult> SendCommandResult(this OCPIMessaging  Messaging,
                                                                NetworkingNode_Id   Destination,
                                                                Command_Id          CommandId,
                                                                CommandResult       Result,
                                                                TimeSpan?           RequestTimeout      = null,
                                                                EventTracking_Id?   EventTrackingId     = null,
                                                                CancellationToken   CancellationToken   = default)

            => Messaging.SendRequest(
                   Destination,
                   VersionLabel,
                   CommandResult,
                   new CommandResultRequest(CommandId, Result).ToJSON(),
                   RequestTimeout,
                   EventTrackingId,
                   CancellationToken
               );

        #endregion


        #region OnUnlockConnector(Messaging, Handler)

        /// <summary>
        /// Answer the commands to unlock a connector that come over the lines
        /// of a node: sent to a CPO, by an EMSP - a party the line says is no
        /// EMSP is refused, and so is a command that cannot be read, or has no
        /// id.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Handler">What is answered: the CommandResponse, or an error.</param>
        public static void OnUnlockConnector(this OCPIMessaging                                                                  Messaging,
                                             Func<OCPIIncomingRequest, UnlockConnectorCommand, CancellationToken, Task<OCPIReply>>  Handler)

            => Messaging.Handle(
                   VersionLabel,
                   UnlockConnector,
                   (request, cancellationToken) => {

                       if (request.Party is not null &&
                           request.Party.Role != Role.EMSP)
                       {
                           return Task.FromResult(OCPIReply.Error(OCPIFrameErrors.SecurityError,
                                                                  $"Only an EMSP sends commands, and {request.Party} is none!"));
                       }

                       if (!UnlockConnectorCommand.TryParse(request.Payload, out var command, out var errorResponse))
                           return Task.FromResult(OCPIReply.Error(OCPIFrameErrors.FormationViolation,
                                                                  $"The UnlockConnector could not be read: {errorResponse}"));

                       if (request.Payload["id"] is null)
                           return Task.FromResult(OCPIReply.Error(OCPIFrameErrors.FormationViolation,
                                                                  "The UnlockConnector has no 'id', and its result could name no command!"));

                       return Handler(request, command, cancellationToken);

                   }
               );

        #endregion

        #region OnCommandResult  (Messaging, Handler)

        /// <summary>
        /// Take how commands went, as CPOs send it over the lines of a node: a
        /// party the line says is no CPO is refused, and so is a result that
        /// cannot be read.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Handler">What is done with the result, and answered.</param>
        public static void OnCommandResult(this OCPIMessaging                                                                Messaging,
                                           Func<OCPIIncomingRequest, CommandResultRequest, CancellationToken, Task<OCPIReply>>  Handler)

            => Messaging.Handle(
                   VersionLabel,
                   CommandResult,
                   (request, cancellationToken) => {

                       if (request.Party is not null &&
                           request.Party.Role != Role.CPO)
                       {
                           return Task.FromResult(OCPIReply.Error(OCPIFrameErrors.SecurityError,
                                                                  $"Only a CPO says how a command went, and {request.Party} is none!"));
                       }

                       if (!CommandResultRequest.TryParse(request.Payload, out var commandResult, out var errorResponse))
                           return Task.FromResult(OCPIReply.Error(OCPIFrameErrors.FormationViolation,
                                                                  $"The CommandResult could not be read: {errorResponse}"));

                       return Handler(request, commandResult, cancellationToken);

                   }
               );

        #endregion

    }


    #region CommandResultRequest

    /// <summary>
    /// How a command went, as the message CommandResult says it.
    /// </summary>
    /// <param name="CommandId">The command, by the id it came with.</param>
    /// <param name="Result">How it went.</param>
    public sealed record CommandResultRequest(Command_Id     CommandId,
                                              CommandResult  Result)
    {

        #region ToJSON()

        /// <summary>
        /// The payload of the message CommandResult.
        /// </summary>
        public JObject ToJSON()

            => new (
                   new JProperty("id",      CommandId.ToString()),
                   new JProperty("result",  Result.   ToJSON())
               );

        #endregion

        #region TryParse(JSON, out CommandResultRequest, out ErrorResponse)

        /// <summary>
        /// Read the payload of the message CommandResult.
        /// </summary>
        /// <param name="JSON">The payload.</param>
        /// <param name="CommandResultRequest">How which command went.</param>
        /// <param name="ErrorResponse">Why it could not be read.</param>
        public static Boolean TryParse(JObject                                        JSON,
                                       [NotNullWhen(true)]  out CommandResultRequest?  CommandResultRequest,
                                       [NotNullWhen(false)] out String?                ErrorResponse)
        {

            CommandResultRequest = null;

            if (JSON["id"]?.Type != JTokenType.String ||
                !Command_Id.TryParse(JSON.Value<String>("id")!, out var commandId))
            {
                ErrorResponse = "'id' is missing, or no command identification!";
                return false;
            }

            if (JSON["result"] is not JObject resultJSON)
            {
                ErrorResponse = "'result' is missing, or no object!";
                return false;
            }

            if (!OCPIv2_3_0.CommandResult.TryParse(resultJSON, out var result, out var resultError))
            {
                ErrorResponse = $"'result' is no command result: {resultError}";
                return false;
            }

            CommandResultRequest  = new CommandResultRequest(commandId, result);
            ErrorResponse         = null;
            return true;

        }

        #endregion

    }

    #endregion

}
