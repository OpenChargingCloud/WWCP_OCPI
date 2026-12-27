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
using org.GraphDefined.Vanaheimr.Hermod.HTTP;

using cloud.charging.open.protocols.OCPI;
using cloud.charging.open.protocols.OCPI.Transport;
using cloud.charging.open.protocols.WWCP.NetworkingNode;

#endregion

namespace cloud.charging.open.protocols.OCPIv2_3_0
{

    /// <summary>
    /// The commands module of OCPI over a WebSocket or SSH: what an EMSP POSTs
    /// to the commands of a CPO over HTTP - START_SESSION, STOP_SESSION,
    /// RESERVE_NOW, CANCEL_RESERVATION and UNLOCK_CONNECTOR -, each as a
    /// message, answered by the CPO's CommandResponse - and what the CPO POSTs
    /// to the response_url of the command once it knows how it went, as the
    /// message CommandResult back over the line.
    /// </summary>
    /// <remarks>
    /// The command is the command of OCPI with its id as "id", by which the
    /// CommandResult names the command it is the result of. It has no
    /// "response_url": the result comes over the line, and nobody calls a URL
    /// somebody else chose. Where one is there all the same, it is ignored.
    /// A payment terminal provider starts and stops sessions as well.
    /// </remarks>
    public static class CommandMessages
    {

        #region Data

        /// <summary>
        /// An EMSP asks a CPO to start a session.
        /// </summary>
        public const String StartSession       = "StartSession";

        /// <summary>
        /// An EMSP asks a CPO to stop a session.
        /// </summary>
        public const String StopSession        = "StopSession";

        /// <summary>
        /// An EMSP asks a CPO to reserve a place to charge.
        /// </summary>
        public const String ReserveNow         = "ReserveNow";

        /// <summary>
        /// An EMSP asks a CPO to cancel a reservation.
        /// </summary>
        public const String CancelReservation  = "CancelReservation";

        /// <summary>
        /// An EMSP asks a CPO to unlock a connector.
        /// </summary>
        public const String UnlockConnector    = "UnlockConnector";

        /// <summary>
        /// A CPO tells an EMSP how a command of it went.
        /// </summary>
        public const String CommandResult      = "CommandResult";

        /// <summary>
        /// The version of OCPI these messages are of.
        /// </summary>
        public static String VersionLabel
            => Version.Id.ToString();

        /// <summary>
        /// What a command that came over a line says as its response_url: a URL
        /// nobody can call (RFC 2606), as a command has one - and as what the
        /// far end wrote there is not to be called.
        /// </summary>
        public static readonly URL NoResponseURL = URL.Parse("https://over-the-line.invalid/");

        #endregion


        #region (private) SendCommand(Messaging, Destination, Action, Command, Payload, ...)

        private static Task<OCPIMessageResult<CommandResponse>> SendCommand(this OCPIMessaging  Messaging,
                                                                            NetworkingNode_Id   Destination,
                                                                            String              Action,
                                                                            IOCPICommand        Command,
                                                                            JObject             Payload,
                                                                            TimeSpan?           RequestTimeout,
                                                                            EventTracking_Id?   EventTrackingId,
                                                                            CancellationToken   CancellationToken)
        {

            Payload.Remove("response_url");
            Payload["id"] = Command.Id.ToString();

            return Messaging.Ask(
                       Destination,
                       Action,
                       Payload,
                       (JObject answer, out CommandResponse? commandResponse, out String? errorResponse)
                           => CommandResponse.TryParse(Command, answer, out commandResponse, out errorResponse),
                       RequestTimeout,
                       EventTrackingId,
                       CancellationToken
                   );

        }

        #endregion

        #region SendStartSession(Messaging, Destination, Command, ...)

        /// <summary>
        /// Ask the CPO at the far end of a line to start a session: whether
        /// it takes the command - its CommandResponse -, or why there is none.
        /// How it went comes later, as the message CommandResult.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Destination">The CPO, as the line names it.</param>
        /// <param name="Command">The command, with its id.</param>
        /// <param name="CustomStartSessionCommandSerializer">What else is said beside the command.</param>
        /// <param name="CustomTokenSerializer">What else is said of the token.</param>
        /// <param name="CustomEnergyContractSerializer">What else is said of its energy contract.</param>
        /// <param name="RequestTimeout">How long the CPO is given to answer.</param>
        /// <param name="EventTrackingId">An event tracking identification.</param>
        /// <param name="CancellationToken">A token to cancel the request.</param>
        public static Task<OCPIMessageResult<CommandResponse>> SendStartSession(this OCPIMessaging                                     Messaging,
                                                                                NetworkingNode_Id                                      Destination,
                                                                                StartSessionCommand                                    Command,
                                                                                CustomJObjectSerializerDelegate<StartSessionCommand>?  CustomStartSessionCommandSerializer   = null,
                                                                                CustomJObjectSerializerDelegate<Token>?                CustomTokenSerializer                 = null,
                                                                                CustomJObjectSerializerDelegate<EnergyContract>?       CustomEnergyContractSerializer        = null,
                                                                                TimeSpan?                                              RequestTimeout                        = null,
                                                                                EventTracking_Id?                                      EventTrackingId                       = null,
                                                                                CancellationToken                                      CancellationToken                     = default)

            => Messaging.SendCommand(
                   Destination,
                   StartSession,
                   Command,
                   Command.ToJSON(CustomStartSessionCommandSerializer, CustomTokenSerializer, CustomEnergyContractSerializer),
                   RequestTimeout,
                   EventTrackingId,
                   CancellationToken
               );

        #endregion

        #region SendStopSession(Messaging, Destination, Command, ...)

        /// <summary>
        /// Ask the CPO at the far end of a line to stop a session: whether
        /// it takes the command - its CommandResponse -, or why there is none.
        /// How it went comes later, as the message CommandResult.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Destination">The CPO, as the line names it.</param>
        /// <param name="Command">The command, with its id.</param>
        /// <param name="CustomStopSessionCommandSerializer">What else is said beside the command.</param>
        /// <param name="RequestTimeout">How long the CPO is given to answer.</param>
        /// <param name="EventTrackingId">An event tracking identification.</param>
        /// <param name="CancellationToken">A token to cancel the request.</param>
        public static Task<OCPIMessageResult<CommandResponse>> SendStopSession(this OCPIMessaging                                    Messaging,
                                                                               NetworkingNode_Id                                     Destination,
                                                                               StopSessionCommand                                    Command,
                                                                               CustomJObjectSerializerDelegate<StopSessionCommand>?  CustomStopSessionCommandSerializer   = null,
                                                                               TimeSpan?                                             RequestTimeout                       = null,
                                                                               EventTracking_Id?                                     EventTrackingId                      = null,
                                                                               CancellationToken                                     CancellationToken                    = default)

            => Messaging.SendCommand(
                   Destination,
                   StopSession,
                   Command,
                   Command.ToJSON(CustomStopSessionCommandSerializer),
                   RequestTimeout,
                   EventTrackingId,
                   CancellationToken
               );

        #endregion

        #region SendReserveNow(Messaging, Destination, Command, ...)

        /// <summary>
        /// Ask the CPO at the far end of a line to reserve a place to charge: whether
        /// it takes the command - its CommandResponse -, or why there is none.
        /// How it went comes later, as the message CommandResult.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Destination">The CPO, as the line names it.</param>
        /// <param name="Command">The command, with its id.</param>
        /// <param name="CustomReserveNowCommandSerializer">What else is said beside the command.</param>
        /// <param name="CustomTokenSerializer">What else is said of the token.</param>
        /// <param name="CustomEnergyContractSerializer">What else is said of its energy contract.</param>
        /// <param name="RequestTimeout">How long the CPO is given to answer.</param>
        /// <param name="EventTrackingId">An event tracking identification.</param>
        /// <param name="CancellationToken">A token to cancel the request.</param>
        public static Task<OCPIMessageResult<CommandResponse>> SendReserveNow(this OCPIMessaging                                   Messaging,
                                                                              NetworkingNode_Id                                    Destination,
                                                                              ReserveNowCommand                                    Command,
                                                                              CustomJObjectSerializerDelegate<ReserveNowCommand>?  CustomReserveNowCommandSerializer   = null,
                                                                              CustomJObjectSerializerDelegate<Token>?              CustomTokenSerializer               = null,
                                                                              CustomJObjectSerializerDelegate<EnergyContract>?     CustomEnergyContractSerializer      = null,
                                                                              TimeSpan?                                            RequestTimeout                      = null,
                                                                              EventTracking_Id?                                    EventTrackingId                     = null,
                                                                              CancellationToken                                    CancellationToken                   = default)

            => Messaging.SendCommand(
                   Destination,
                   ReserveNow,
                   Command,
                   Command.ToJSON(CustomReserveNowCommandSerializer, CustomTokenSerializer, CustomEnergyContractSerializer),
                   RequestTimeout,
                   EventTrackingId,
                   CancellationToken
               );

        #endregion

        #region SendCancelReservation(Messaging, Destination, Command, ...)

        /// <summary>
        /// Ask the CPO at the far end of a line to cancel a reservation: whether
        /// it takes the command - its CommandResponse -, or why there is none.
        /// How it went comes later, as the message CommandResult.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Destination">The CPO, as the line names it.</param>
        /// <param name="Command">The command, with its id.</param>
        /// <param name="CustomCancelReservationCommandSerializer">What else is said beside the command.</param>
        /// <param name="RequestTimeout">How long the CPO is given to answer.</param>
        /// <param name="EventTrackingId">An event tracking identification.</param>
        /// <param name="CancellationToken">A token to cancel the request.</param>
        public static Task<OCPIMessageResult<CommandResponse>> SendCancelReservation(this OCPIMessaging                                          Messaging,
                                                                                     NetworkingNode_Id                                           Destination,
                                                                                     CancelReservationCommand                                    Command,
                                                                                     CustomJObjectSerializerDelegate<CancelReservationCommand>?  CustomCancelReservationCommandSerializer   = null,
                                                                                     TimeSpan?                                                   RequestTimeout                             = null,
                                                                                     EventTracking_Id?                                           EventTrackingId                            = null,
                                                                                     CancellationToken                                           CancellationToken                          = default)

            => Messaging.SendCommand(
                   Destination,
                   CancelReservation,
                   Command,
                   Command.ToJSON(CustomCancelReservationCommandSerializer),
                   RequestTimeout,
                   EventTrackingId,
                   CancellationToken
               );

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
        /// <param name="CustomUnlockConnectorCommandSerializer">What else is said beside the command.</param>
        /// <param name="RequestTimeout">How long the CPO is given to answer.</param>
        /// <param name="EventTrackingId">An event tracking identification.</param>
        /// <param name="CancellationToken">A token to cancel the request.</param>
        public static Task<OCPIMessageResult<CommandResponse>> SendUnlockConnector(this OCPIMessaging                                        Messaging,
                                                                                   NetworkingNode_Id                                         Destination,
                                                                                   UnlockConnectorCommand                                    Command,
                                                                                   CustomJObjectSerializerDelegate<UnlockConnectorCommand>?  CustomUnlockConnectorCommandSerializer   = null,
                                                                                   TimeSpan?                                                 RequestTimeout                           = null,
                                                                                   EventTracking_Id?                                         EventTrackingId                          = null,
                                                                                   CancellationToken                                         CancellationToken                        = default)

            => Messaging.SendCommand(
                   Destination,
                   UnlockConnector,
                   Command,
                   Command.ToJSON(CustomUnlockConnectorCommandSerializer),
                   RequestTimeout,
                   EventTrackingId,
                   CancellationToken
               );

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


        #region (private) TryReadCommand(JSON, Parser, out Command, out ErrorResponse)

        /// <summary>
        /// Read a command as it is over a line: with an id, and without a
        /// response_url.
        /// </summary>
        private static Boolean TryReadCommand<TCommand>(JObject                            JSON,
                                                        PayloadParser<TCommand>            Parser,
                                                        [NotNullWhen(true)]  out TCommand?  Command,
                                                        [NotNullWhen(false)] out String?    ErrorResponse)

            where TCommand : class

        {

            Command = null;

            if (!JSON.TryReadId("id", Command_Id.TryParse, out Command_Id _, out ErrorResponse))
            {
                ErrorResponse += " Its result could name no command.";
                return false;
            }

            var json = (JObject) JSON.DeepClone();
            json["response_url"] = NoResponseURL.ToString();

            return Parser(json, out Command, out ErrorResponse);

        }

        #endregion

        #region OnStartSession(Messaging, Handler)

        /// <summary>
        /// Answer the commands to start a session that come over the lines of
        /// a node: sent to a CPO, by an EMSP or a payment terminal provider - any other party
        /// is refused, and so is a command that cannot be read, or has no id.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Handler">What is answered: the CommandResponse, or an error.</param>
        public static void OnStartSession(this OCPIMessaging                                                                  Messaging,
                                          Func<OCPIIncomingRequest, StartSessionCommand, CancellationToken, Task<OCPIReply>>  Handler)

            => Messaging.Take(
                   StartSession,
                   [ Role.EMSP, Role.PTP ],
                   OwnedBy:      Role.CPO,
                   MustBeKnown:  true,
                   (JObject json, [NotNullWhen(true)] out StartSessionCommand? data, [NotNullWhen(false)] out String? error)
                       => TryReadCommand(json, StartSessionCommand.TryParse, out data, out error),
                   OwnerOf:      null,
                   Handler
               );

        #endregion

        #region OnStopSession(Messaging, Handler)

        /// <summary>
        /// Answer the commands to stop a session that come over the lines of
        /// a node: sent to a CPO, by an EMSP or a payment terminal provider - any other party
        /// is refused, and so is a command that cannot be read, or has no id.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Handler">What is answered: the CommandResponse, or an error.</param>
        public static void OnStopSession(this OCPIMessaging                                                                 Messaging,
                                         Func<OCPIIncomingRequest, StopSessionCommand, CancellationToken, Task<OCPIReply>>  Handler)

            => Messaging.Take(
                   StopSession,
                   [ Role.EMSP, Role.PTP ],
                   OwnedBy:      Role.CPO,
                   MustBeKnown:  true,
                   (JObject json, [NotNullWhen(true)] out StopSessionCommand? data, [NotNullWhen(false)] out String? error)
                       => TryReadCommand(json, StopSessionCommand.TryParse, out data, out error),
                   OwnerOf:      null,
                   Handler
               );

        #endregion

        #region OnReserveNow(Messaging, Handler)

        /// <summary>
        /// Answer the commands to reserve a place to charge that come over the lines of
        /// a node: sent to a CPO, by an EMSP - any other party
        /// is refused, and so is a command that cannot be read, or has no id.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Handler">What is answered: the CommandResponse, or an error.</param>
        public static void OnReserveNow(this OCPIMessaging                                                                Messaging,
                                        Func<OCPIIncomingRequest, ReserveNowCommand, CancellationToken, Task<OCPIReply>>  Handler)

            => Messaging.Take(
                   ReserveNow,
                   [ Role.EMSP ],
                   OwnedBy:      Role.CPO,
                   MustBeKnown:  true,
                   (JObject json, [NotNullWhen(true)] out ReserveNowCommand? data, [NotNullWhen(false)] out String? error)
                       => TryReadCommand(json, ReserveNowCommand.TryParse, out data, out error),
                   OwnerOf:      null,
                   Handler
               );

        #endregion

        #region OnCancelReservation(Messaging, Handler)

        /// <summary>
        /// Answer the commands to cancel a reservation that come over the lines of
        /// a node: sent to a CPO, by an EMSP - any other party
        /// is refused, and so is a command that cannot be read, or has no id.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Handler">What is answered: the CommandResponse, or an error.</param>
        public static void OnCancelReservation(this OCPIMessaging                                                                       Messaging,
                                               Func<OCPIIncomingRequest, CancelReservationCommand, CancellationToken, Task<OCPIReply>>  Handler)

            => Messaging.Take(
                   CancelReservation,
                   [ Role.EMSP ],
                   OwnedBy:      Role.CPO,
                   MustBeKnown:  true,
                   (JObject json, [NotNullWhen(true)] out CancelReservationCommand? data, [NotNullWhen(false)] out String? error)
                       => TryReadCommand(json, CancelReservationCommand.TryParse, out data, out error),
                   OwnerOf:      null,
                   Handler
               );

        #endregion

        #region OnUnlockConnector(Messaging, Handler)

        /// <summary>
        /// Answer the commands to unlock a connector that come over the lines of
        /// a node: sent to a CPO, by an EMSP - any other party
        /// is refused, and so is a command that cannot be read, or has no id.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Handler">What is answered: the CommandResponse, or an error.</param>
        public static void OnUnlockConnector(this OCPIMessaging                                                                     Messaging,
                                             Func<OCPIIncomingRequest, UnlockConnectorCommand, CancellationToken, Task<OCPIReply>>  Handler)

            => Messaging.Take(
                   UnlockConnector,
                   [ Role.EMSP ],
                   OwnedBy:      Role.CPO,
                   MustBeKnown:  true,
                   (JObject json, [NotNullWhen(true)] out UnlockConnectorCommand? data, [NotNullWhen(false)] out String? error)
                       => TryReadCommand(json, UnlockConnectorCommand.TryParse, out data, out error),
                   OwnerOf:      null,
                   Handler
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
