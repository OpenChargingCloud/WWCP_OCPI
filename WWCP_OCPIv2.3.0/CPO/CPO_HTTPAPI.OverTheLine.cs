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

using System.Collections.Concurrent;

using Newtonsoft.Json.Linq;

using org.GraphDefined.Vanaheimr.Illias;

using cloud.charging.open.protocols.OCPI;
using cloud.charging.open.protocols.OCPI.Transport;
using cloud.charging.open.protocols.WWCP.NetworkingNode;

#endregion

namespace cloud.charging.open.protocols.OCPIv2_3_0
{

    /// <summary>
    /// What this CPO answers over the lines of a node, over a WebSocket or SSH.
    /// </summary>
    public partial class CPO_HTTPAPI
    {

        #region AnswerOverTheLine(Messaging)

        /// <summary>
        /// Answer everything EMSPs - and payment terminal providers - ask a CPO
        /// over the lines of a node: its locations, sessions, charge detail
        /// records and tariffs, their tokens, and their commands.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        public void AnswerOverTheLine(OCPIMessaging Messaging)
        {
            AnswerLocationsOverTheLine(Messaging);
            AnswerSessionsOverTheLine (Messaging);
            AnswerCDRsOverTheLine     (Messaging);
            AnswerTariffsOverTheLine  (Messaging);
            AnswerTokensOverTheLine   (Messaging);
            AnswerCommandsOverTheLine (Messaging);
        }

        #endregion


        #region AnswerLocationsOverTheLine(Messaging)

        /// <summary>
        /// Answer the EMSPs that ask for the locations of this CPO.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        public void AnswerLocationsOverTheLine(OCPIMessaging Messaging)
        {

            Messaging.OnGetLocations(
                (request, cancellationToken) => Task.FromResult(CommonAPI.GetLocations(location => CommonAPI.IsOneOfOurs(location.CountryCode, location.PartyId))),
                (request, location)          => CommonAPI.JSONOf(location, RemoteParty_Id.From(request.Party!.Id, request.Party.Role))
            );

            CommonAPI.AnswerSingleLocationsOverTheLine(Messaging);

        }

        #endregion

        #region AnswerSessionsOverTheLine(Messaging)

        /// <summary>
        /// How a driver wants to charge in a session of this CPO.
        /// </summary>
        /// <param name="RemotePartyId">The EMSP of the driver.</param>
        /// <param name="Session">The session.</param>
        /// <param name="ChargingPreferences">How the driver wants to charge.</param>
        /// <returns>Whether the EVSE will try to do so, or why not.</returns>
        public delegate Task<ChargingPreferencesResponses> OnSetChargingPreferencesDelegate(RemoteParty_Id       RemotePartyId,
                                                                                            Session              Session,
                                                                                            ChargingPreferences  ChargingPreferences);

        /// <summary>
        /// Asked whenever an EMSP says how a driver wants to charge. Where
        /// nobody is, the message is one this CPO does not have.
        /// </summary>
        public event OnSetChargingPreferencesDelegate? OnSetChargingPreferences;


        /// <summary>
        /// Answer the EMSPs that ask for the sessions of their tokens at this
        /// CPO, and that say how a driver wants to charge in one of them.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        public void AnswerSessionsOverTheLine(OCPIMessaging Messaging)
        {

            Messaging.OnGetSessions(
                (request, cancellationToken) => Task.FromResult(CommonAPI.GetSessions(session => MayBeGiven(request.Party, session))),
                (request, session)           => CommonAPI.JSONOf(session)
            );

            Messaging.OnSetChargingPreferences(async (request, asked, cancellationToken) => {

                // Somebody else's session is as unknown as one that is none.
                if (!CommonAPI.TryGetSession(asked.Party, asked.SessionId, out var session) ||
                    !MayBeGiven(request.Party, session))
                {
                    return CommonAPI.UnknownSession(asked.Party, asked.SessionId);
                }

                var onSetChargingPreferences = OnSetChargingPreferences;

                if (onSetChargingPreferences is null)
                    return OCPIReply.Error(OCPIFrameErrors.NotImplemented,
                                           "This CPO takes no charging preferences!");

                return OCPIReply.Answer(
                           new ChargingPreferencesResult(
                               await onSetChargingPreferences.Invoke(
                                         RemoteParty_Id.From(request.Party!.Id, request.Party.Role),
                                         session,
                                         asked.ChargingPreferences
                                     ).ConfigureAwait(false)
                           ).ToJSON()
                       );

            });

        }

        #endregion

        #region AnswerCDRsOverTheLine(Messaging)

        /// <summary>
        /// Answer the EMSPs that ask for the charge detail records of their
        /// tokens at this CPO.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        public void AnswerCDRsOverTheLine(OCPIMessaging Messaging)

            => Messaging.OnGetCDRs(
                   (request, cancellationToken) => Task.FromResult(CommonAPI.GetCDRs(cdr => MayBeGiven(request.Party, cdr))),
                   (request, cdr)               => CommonAPI.JSONOf(cdr)
               );

        #endregion

        #region AnswerTariffsOverTheLine(Messaging)

        /// <summary>
        /// Answer the EMSPs and payment terminal providers that ask for the
        /// tariffs of this CPO.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        public void AnswerTariffsOverTheLine(OCPIMessaging Messaging)

            => Messaging.OnGetTariffs(
                   (request, cancellationToken) => Task.FromResult(CommonAPI.GetTariffs(tariff => CommonAPI.IsOneOfOurs(tariff.CountryCode, tariff.PartyId))),
                   (request, tariff)            => CommonAPI.JSONOf(tariff)
               );

        #endregion

        #region AnswerTokensOverTheLine(Messaging)

        /// <summary>
        /// Take the tokens EMSPs send over the lines of a node - the messages
        /// PutToken and PatchToken - as those PUT and PATCHed over HTTP, from an
        /// EMSP this CPO is peered with alone; and answer what is stored of them.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        public void AnswerTokensOverTheLine(OCPIMessaging Messaging)
        {

            Messaging.OnGetToken((request, asked, cancellationToken) =>

                Task.FromResult(
                    CommonAPI.TryGetTokenStatus(asked.Party, asked.TokenId, out var stored) &&
                    stored.Token.Type == asked.TokenType
                        ? OCPIReply.Answer(CommonAPI.JSONOf(stored.Token))
                        : CommonAPI.UnknownToken(asked.Party, asked.TokenId)
                ));


            Messaging.OnPutToken((request, token, cancellationToken) => {

                var party = Party_Idv3.From(token.CountryCode, token.PartyId);

                return CommonAPI.OneAfterAnother(("token", party, token.Id.ToString()), async () => {

                    if (NoEMSPPeeredWith(party) is { } notPeered)
                        return notPeered;

                    CommonAPI.TryGetTokenStatus(party, token.Id, out var stored);

                    if (MessageParts.AnswerToOldNews(
                            CommonAPI.AllowsDowngrades(AllowDowngrades),
                            token.LastUpdated,
                            stored?.Token.LastUpdated,
                            () => MessageParts.SaysTheSame(CommonAPI.JSONOf(token), CommonAPI.JSONOf(stored!.Token)),
                            $"The token '{token.Id}' of '{party}'"
                        ) is { } oldNews)
                    {
                        return oldNews;
                    }

                    var result = await CommonAPI.AddOrUpdateToken(
                                           token,
                                           AllowDowngrades:    AllowDowngrades,
                                           EventTrackingId:    request.EventTrackingId,
                                           CancellationToken:  cancellationToken
                                       ).ConfigureAwait(false);

                    return result.IsSuccess
                               ? OCPIReply.Answer()
                               : MessageParts.NotAsItMustBe(result.ErrorResponse ?? $"The token '{token.Id}' was not taken.");

                }, cancellationToken);

            });


            Messaging.OnPatchToken((request, change, cancellationToken) =>

                CommonAPI.OneAfterAnother(("token", change.Party, change.TokenId.ToString()), async () => {

                    if (NoEMSPPeeredWith(change.Party) is { } notPeered)
                        return notPeered;

                    if (!CommonAPI.TryGetTokenStatus(change.Party, change.TokenId, out var stored) ||
                        stored.Token.Type != change.TokenType)
                    {
                        return CommonAPI.UnknownToken(change.Party, change.TokenId);
                    }

                    if (MessageParts.AnswerToOldNews(
                            CommonAPI.AllowsDowngrades(AllowDowngrades),
                            change.Patch.LastUpdatedOfPatch(),
                            stored.Token.LastUpdated,
                            () => stored.Token.TryPatch((JObject) change.Patch.DeepClone(), true).IsSuccessAndDataNotNull(out var same) &&
                                  MessageParts.SaysTheSame(CommonAPI.JSONOf(same), CommonAPI.JSONOf(stored.Token)),
                            $"The token '{change.TokenId}' of '{change.Party}'"
                        ) is { } oldNews)
                    {
                        return oldNews;
                    }

                    var result = await CommonAPI.TryPatchToken(
                                           change.Party,
                                           change.TokenId,
                                           change.Patch,
                                           AllowDowngrades,
                                           EventTrackingId:    request.EventTrackingId,
                                           CancellationToken:  cancellationToken
                                       ).ConfigureAwait(false);

                    return result.IsSuccess
                               ? OCPIReply.Answer()
                               : MessageParts.NotAsItMustBe(result.ErrorResponse ?? $"The token '{change.TokenId}' was not patched.");

                }, cancellationToken)

            );

        }

        /// <summary>
        /// Refused, where the given party is no EMSP this CPO is peered with.
        /// </summary>
        private OCPIReply? NoEMSPPeeredWith(Party_Idv3 Party)

            => CommonAPI.GetRemoteParty(RemoteParty_Id.From(Party, Role.EMSP)) is null

                   ? OCPIReply.Error(OCPIFrameErrors.SecurityError,
                                     $"'{Party}' is no EMSP this CPO is peered with!")

                   : null;

        #endregion


        #region AnswerCommandsOverTheLine(Messaging)

        /// <summary>
        /// Answer the commands EMSPs send over the lines of a node as those
        /// POSTed over HTTP: by OnStartSessionCommand, OnStopSessionCommand,
        /// OnReserveNowCommand, OnCancelReservationCommand and
        /// OnUnlockConnectorCommand, which are asked after the command was
        /// answered with ACCEPTED, and whose result goes back over the line as
        /// the message CommandResult. Without a handler a command is
        /// NOT_SUPPORTED.
        /// </summary>
        /// <remarks>
        /// <para>
        /// A command may be for the asker's own drivers alone: a token of another
        /// party is refused, a session of another party is as unknown as one
        /// that is none, and a connector another party's driver charges at is
        /// not unlocked. Whose a reservation is this CPO does not know: a handler
        /// is told who asks, and sees to it.
        /// </para>
        /// <para>
        /// A command that comes twice under the same id - as its answer was lost -
        /// is answered as the first one was, and not carried out again.
        /// </para>
        /// </remarks>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        public void AnswerCommandsOverTheLine(OCPIMessaging Messaging)
        {

            Messaging.OnStartSession((request, command, cancellationToken) => {

                var onStartSessionCommand = OnStartSessionCommand;

                return Task.FromResult(
                           AnswerCommand(
                               Messaging,
                               request,
                               command,
                               CommandMessages.StartSession,
                               "Command accepted, starting session...",
                               onStartSessionCommand is null
                                   ? null
                                   : (asker, emsp) => onStartSessionCommand.Invoke(asker, emsp, null, command),
                               () => RefuseTokenOfAnother(request, command.Token)
                           )
                       );

            });

            Messaging.OnStopSession((request, command, cancellationToken) => {

                var onStopSessionCommand = OnStopSessionCommand;

                return Task.FromResult(
                           AnswerCommand(
                               Messaging,
                               request,
                               command,
                               CommandMessages.StopSession,
                               "Command accepted, stopping session...",
                               onStopSessionCommand is null
                                   ? null
                                   : (asker, emsp) => onStopSessionCommand.Invoke(asker, emsp, null, command),
                               () => !CommonAPI.GetSessions(session => session.Id == command.SessionId && MayBeGiven(request.Party, session)).Any()
                                         ? CommandAnswer(CommandResponse.UNKNOWN_SESSION(TimeSpan.FromSeconds(15), DisplayTexts.Create("Unknown session!")))
                                         : null
                           )
                       );

            });

            Messaging.OnReserveNow((request, command, cancellationToken) => {

                var onReserveNowCommand = OnReserveNowCommand;

                return Task.FromResult(
                           AnswerCommand(
                               Messaging,
                               request,
                               command,
                               CommandMessages.ReserveNow,
                               "Command accepted, reserving...",
                               onReserveNowCommand is null
                                   ? null
                                   : (asker, emsp) => onReserveNowCommand.Invoke(asker, emsp, null, command),
                               () => RefuseTokenOfAnother(request, command.Token)
                           )
                       );

            });

            Messaging.OnCancelReservation((request, command, cancellationToken) => {

                var onCancelReservationCommand = OnCancelReservationCommand;

                return Task.FromResult(
                           AnswerCommand(
                               Messaging,
                               request,
                               command,
                               CommandMessages.CancelReservation,
                               "Command accepted, cancelling reservation...",
                               onCancelReservationCommand is null
                                   ? null
                                   : (asker, emsp) => onCancelReservationCommand.Invoke(asker, emsp, null, command),
                               () => null
                           )
                       );

            });

            Messaging.OnUnlockConnector((request, command, cancellationToken) => {

                var onUnlockConnectorCommand = OnUnlockConnectorCommand;

                return Task.FromResult(
                           AnswerCommand(
                               Messaging,
                               request,
                               command,
                               CommandMessages.UnlockConnector,
                               "Command accepted, unlocking connector...",
                               onUnlockConnectorCommand is null
                                   ? null
                                   : (asker, emsp) => onUnlockConnectorCommand.Invoke(asker, emsp, null, command),
                               () => CommonAPI.GetSessions(session => session.LocationId  == command.LocationId  &&
                                                                      session.EVSEUId     == command.EVSEUId     &&
                                                                      session.ConnectorId == command.ConnectorId &&
                                                                      session.Status      == SessionStatusType.ACTIVE &&
                                                                      CommonAPI.IsOneOfOurs(session.CountryCode, session.PartyId) &&
                                                                     !MayBeGiven(request.Party, session)).Any()
                                         ? CommandAnswer(CommandResponse.REJECTED(TimeSpan.FromSeconds(15), DisplayTexts.Create("Somebody else is charging here!")))
                                         : null
                           )
                       );

            });

        }

        #endregion

        #region (private) AnswerCommand(Messaging, Request, Command, Action, AcceptedText, Run, Refuse)

        /// <summary>
        /// How long the id of a command is remembered.
        /// </summary>
        private static readonly TimeSpan commandIdsAreRememberedFor = TimeSpan.FromHours(25);

        /// <summary>
        /// How long an EMSP is told to wait for the result of a command.
        /// </summary>
        private static readonly TimeSpan commandTimeout = TimeSpan.FromSeconds(120);

        private sealed record RememberedCommand(JObject          Payload,
                                                String           Action,
                                                DateTimeOffset   At,
                                                Lazy<OCPIReply>  Reply);

        private readonly ConcurrentDictionary<(OCPIParty, Command_Id), RememberedCommand> rememberedCommands = [];

        private DateTimeOffset rememberedCommandsCleanedAt;


        /// <summary>
        /// Answer a command, and carry it out where it is accepted - once,
        /// however often it comes.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Request">The request.</param>
        /// <param name="Command">The command.</param>
        /// <param name="Action">Its action.</param>
        /// <param name="AcceptedText">What is told where it is accepted.</param>
        /// <param name="Run">What carries it out; null where nothing does.</param>
        /// <param name="Refuse">Why it is not carried out for the party that asks, or null.</param>
        private OCPIReply AnswerCommand(OCPIMessaging                                      Messaging,
                                        OCPIIncomingRequest                                Request,
                                        IOCPICommand                                       Command,
                                        String                                             Action,
                                        String                                             AcceptedText,
                                        Func<RemoteParty_Id, EMSP_Id?, Task<CommandResult>>?  Run,
                                        Func<OCPIReply?>                                   Refuse)
        {

            var asker  = Request.Party!;
            var now    = Timestamp.Now;

            #region Forget the commands of long ago

            if (now - rememberedCommandsCleanedAt > TimeSpan.FromMinutes(10))
            {

                rememberedCommandsCleanedAt = now;

                foreach (var old in rememberedCommands.Where(command => now - command.Value.At > commandIdsAreRememberedFor).ToArray())
                    rememberedCommands.TryRemove(old);

            }

            #endregion

            var command = rememberedCommands.GetOrAdd(
                              (asker, Command.Id),
                              key => new RememberedCommand(
                                       Request.Payload,
                                       Action,
                                       now,
                                       new Lazy<OCPIReply>(() => {

                                           if (Run is null)
                                               return CommandAnswer(CommandResponse.NOT_SUPPORTED(TimeSpan.FromSeconds(15), DisplayTexts.Create("Not supported!")));

                                           if (Refuse() is { } refused)
                                               return refused;

                                           _ = Task.Run(() => RunCommand(Messaging, Request, Command, Run));

                                           return CommandAnswer(CommandResponse.ACCEPTED(commandTimeout, DisplayTexts.Create(AcceptedText)));

                                       })
                                   )
                          );

            return command.Action == Action && JToken.DeepEquals(command.Payload, Request.Payload)
                       ? command.Reply.Value
                       : MessageParts.NotAsItMustBe($"There was another command with the id '{Command.Id}'!");

        }

        #endregion

        #region (private) RunCommand(Messaging, Request, Command, Run)

        /// <summary>
        /// Carry a command out, and tell the party that sent it how it went:
        /// over whatever line there is to it then, and where there is none, over
        /// the next one, until the time it was told to wait for is over.
        /// </summary>
        private static async Task RunCommand(OCPIMessaging                                        Messaging,
                                             OCPIIncomingRequest                                  Request,
                                             IOCPICommand                                         Command,
                                             Func<RemoteParty_Id, EMSP_Id?, Task<CommandResult>>  Run)
        {

            var asker    = Request.Party!;
            var farEnd   = Request.Line.FarEnd;
            var waited   = System.Diagnostics.Stopwatch.StartNew();

            CommandResult result;

            try
            {
                result = await Run(
                                   RemoteParty_Id.From(asker.Id, asker.Role),
                                   asker.Role == Role.EMSP
                                       ? asker.Id.AsEMSPId()
                                       : null
                               ).ConfigureAwait(false);
            }
            catch (Exception e)
            {
                DebugX.LogException(e, $"The command '{Command.Id}' of '{asker}' failed");
                result = new CommandResult(CommandResultTypes.FAILED, DisplayTexts.Create("The command failed!"));
            }

            while (true)
            {

                try
                {

                    var sent = await Messaging.SendCommandResult(
                                         farEnd,
                                         Command.Id,
                                         result,
                                         EventTrackingId: Request.EventTrackingId
                                     ).ConfigureAwait(false);

                    if (sent.ErrorCode is not (OCPIFrameErrors.Unreachable or
                                               OCPIFrameErrors.TransmissionFailed or
                                               OCPIFrameErrors.Timeout))
                    {
                        return;
                    }

                }
                catch (Exception e)
                {
                    DebugX.LogException(e, $"The result of the command '{Command.Id}' could not be sent to '{farEnd}'");
                }

                if (waited.Elapsed > commandTimeout)
                    return;

                await Task.Delay(TimeSpan.FromSeconds(1)).ConfigureAwait(false);

            }

        }

        #endregion

        #region (private) CommandAnswer(CommandResponse) / RefuseTokenOfAnother(Request, Token)

        private OCPIReply CommandAnswer(CommandResponse CommandResponse)

            => OCPIReply.Answer(
                   CommandResponse.ToJSON(
                       CustomCommandResponseSerializer,
                       CustomDisplayTextSerializer
                   )
               );

        /// <summary>
        /// Refused, where a command is for a token of another party than the
        /// one that asks: its driver would pay for it.
        /// </summary>
        private static OCPIReply? RefuseTokenOfAnother(OCPIIncomingRequest  Request,
                                                       Token                Token)

            => Party_Idv3.From(Token.CountryCode, Token.PartyId) != Request.Party!.Id

                   ? OCPIReply.Error(OCPIFrameErrors.SecurityError,
                                     $"The line is of '{Request.Party.Id}', and the token of '{Party_Idv3.From(Token.CountryCode, Token.PartyId)}'!")

                   : null;

        #endregion


        #region (private) MayBeGiven(Party, Session) / MayBeGiven(Party, CDR)

        /// <summary>
        /// Whether a session may be given to the party that asks: one of this
        /// CPO's own, of a token of the party's own.
        /// </summary>
        private Boolean MayBeGiven(OCPIParty?  Party,
                                   Session     Session)

            => CommonAPI.IsOneOfOurs(Session.CountryCode, Session.PartyId) &&
               Party?.Id == Party_Idv3.From(Session.CDRToken.CountryCode, Session.CDRToken.PartyId);

        /// <summary>
        /// Whether a charge detail record may be given to the party that asks:
        /// one of this CPO's own, of a token of the party's own.
        /// </summary>
        private Boolean MayBeGiven(OCPIParty?  Party,
                                   CDR         CDR)

            => CommonAPI.IsOneOfOurs(CDR.CountryCode, CDR.PartyId) &&
               Party?.Id == Party_Idv3.From(CDR.CDRToken.CountryCode, CDR.CDRToken.PartyId);

        #endregion

    }

}
