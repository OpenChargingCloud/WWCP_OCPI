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
using org.GraphDefined.Vanaheimr.Hermod.HTTP;

using cloud.charging.open.protocols.OCPI;
using cloud.charging.open.protocols.OCPI.Transport;
using cloud.charging.open.protocols.WWCP.NetworkingNode;

#endregion

namespace cloud.charging.open.protocols.OCPIv2_3_0
{

    /// <summary>
    /// What this EMSP answers, and asks a CPO to do, over the lines of a node,
    /// over a WebSocket or SSH.
    /// </summary>
    public partial class EMSP_HTTPAPI
    {

        #region AnswerOverTheLine(Messaging)

        /// <summary>
        /// Answer everything CPOs ask an EMSP, and send it, over the lines of a
        /// node: their locations, sessions, charge detail records and tariffs,
        /// its tokens, real-time authorizations, and how its commands went.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        public void AnswerOverTheLine(OCPIMessaging Messaging)
        {
            AnswerLocationsOverTheLine     (Messaging);
            AnswerSessionsOverTheLine      (Messaging);
            AnswerCDRsOverTheLine          (Messaging);
            AnswerTariffsOverTheLine       (Messaging);
            AnswerTokensOverTheLine        (Messaging);
            AnswerAuthorizationsOverTheLine(Messaging);
            AnswerCommandResultsOverTheLine(Messaging);
        }

        #endregion


        #region AnswerLocationsOverTheLine(Messaging)

        /// <summary>
        /// Take the locations CPOs send over the lines of a node, and what
        /// changed at them, as those PUT and PATCHed over HTTP: into the
        /// locations of this EMSP, from a CPO it is peered with alone; and answer
        /// a CPO what is stored of its own.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        public void AnswerLocationsOverTheLine(OCPIMessaging Messaging)
        {

            Messaging.OnPutLocation((request, location, cancellationToken) => {

                var party = Party_Idv3.From(location.CountryCode, location.PartyId);

                return CommonAPI.OneAfterAnother(("location", party, location.Id.ToString()), async () => {

                    if (NotPeeredWith(party) is { } notPeered)
                        return notPeered;

                    CommonAPI.TryGetLocation(party, location.Id, out var stored);

                    if (MessageParts.AnswerToOldNews(
                            CommonAPI.AllowsDowngrades(AllowDowngrades),
                            location.LastUpdated,
                            stored?.LastUpdated,
                            () => MessageParts.SaysTheSame(CommonAPI.JSONOf(location), CommonAPI.JSONOf(stored!)),
                            $"The location '{location.Id}' of '{party}'"
                        ) is { } oldNews)
                    {
                        return oldNews;
                    }

                    var result = await CommonAPI.AddOrUpdateLocation(
                                           location,
                                           AllowDowngrades:    AllowDowngrades,
                                           EventTrackingId:    request.EventTrackingId,
                                           CancellationToken:  cancellationToken
                                       ).ConfigureAwait(false);

                    return result.IsSuccess
                               ? OCPIReply.Answer()
                               : MessageParts.NotAsItMustBe(result.ErrorResponse ?? $"The location '{location.Id}' was not taken.");

                }, cancellationToken);

            });

            Messaging.OnPutEVSE((request, change, cancellationToken) => {

                var party = change.Party;

                return CommonAPI.OneAfterAnother(("location", party, change.LocationId.ToString()), async () => {

                    if (NotPeeredWith(party) is { } notPeered)
                        return notPeered;

                    if (!CommonAPI.TryGetLocation(party, change.LocationId, out var location))
                        return CommonAPI.UnknownLocation(party, change.LocationId);

                    location.TryGetEVSE(change.EVSE.UId, out var stored);

                    if (MessageParts.AnswerToOldNews(
                            CommonAPI.AllowsDowngrades(AllowDowngrades),
                            change.EVSE.LastUpdated,
                            stored?.LastUpdated,
                            () => MessageParts.SaysTheSame(CommonAPI.JSONOf(change.EVSE), CommonAPI.JSONOf(stored!)),
                            $"The EVSE '{change.EVSE.UId}' at location '{change.LocationId}' of '{party}'"
                        ) is { } oldNews)
                    {
                        return oldNews;
                    }

                    var result = await CommonAPI.AddOrUpdateEVSE(
                                           location,
                                           change.EVSE,
                                           AllowDowngrades:    AllowDowngrades,
                                           EventTrackingId:    request.EventTrackingId,
                                           CancellationToken:  cancellationToken
                                       ).ConfigureAwait(false);

                    return result.IsSuccess
                               ? OCPIReply.Answer()
                               : MessageParts.NotAsItMustBe(result.ErrorResponse ?? $"The EVSE '{change.EVSE.UId}' was not taken.");

                }, cancellationToken);

            });

            Messaging.OnPutConnector((request, change, cancellationToken) => {

                var party = change.Party;

                return CommonAPI.OneAfterAnother(("location", party, change.LocationId.ToString()), async () => {

                    if (NotPeeredWith(party) is { } notPeered)
                        return notPeered;

                    if (!CommonAPI.TryGetLocation(party, change.LocationId, out var location))
                        return CommonAPI.UnknownLocation(party, change.LocationId);

                    if (!location.TryGetEVSE(change.EVSEUId, out var evse) || evse is null)
                        return CommonAPI.UnknownEVSE(party, change.LocationId, change.EVSEUId);

                    evse.TryGetConnector(change.Connector.Id, out var stored);

                    if (MessageParts.AnswerToOldNews(
                            CommonAPI.AllowsDowngrades(AllowDowngrades),
                            change.Connector.LastUpdated,
                            stored?.LastUpdated,
                            () => MessageParts.SaysTheSame(CommonAPI.JSONOf(change.Connector), CommonAPI.JSONOf(stored!)),
                            $"The connector '{change.Connector.Id}' of EVSE '{change.EVSEUId}' of '{party}'"
                        ) is { } oldNews)
                    {
                        return oldNews;
                    }

                    var result = await CommonAPI.AddOrUpdateConnector(
                                           location,
                                           evse,
                                           change.Connector,
                                           AllowDowngrades:    AllowDowngrades,
                                           EventTrackingId:    request.EventTrackingId,
                                           CancellationToken:  cancellationToken
                                       ).ConfigureAwait(false);

                    return result.IsSuccess
                               ? OCPIReply.Answer()
                               : MessageParts.NotAsItMustBe(result.ErrorResponse ?? $"The connector '{change.Connector.Id}' was not taken.");

                }, cancellationToken);

            });

            Messaging.OnPatchLocation((request, change, cancellationToken) => {

                var party = change.Party;

                return CommonAPI.OneAfterAnother(("location", party, change.LocationId.ToString()), async () => {

                    if (NotPeeredWith(party) is { } notPeered)
                        return notPeered;

                    if (!CommonAPI.TryGetLocation(party, change.LocationId, out var location))
                        return CommonAPI.UnknownLocation(party, change.LocationId);

                    if (MessageParts.AnswerToOldNews(
                            CommonAPI.AllowsDowngrades(AllowDowngrades),
                            change.Patch.LastUpdatedOfPatch(),
                            location.LastUpdated,
                            () => location.TryPatch((JObject) change.Patch.DeepClone(), true).IsSuccessAndDataNotNull(out var same) &&
                                  MessageParts.SaysTheSame(CommonAPI.JSONOf(same), CommonAPI.JSONOf(location)),
                            $"The location '{change.LocationId}' of '{party}'"
                        ) is { } oldNews)
                    {
                        return oldNews;
                    }

                    var result = await CommonAPI.TryPatchLocation(
                                           party,
                                           change.LocationId,
                                           change.Patch,
                                           AllowDowngrades:    AllowDowngrades,
                                           EventTrackingId:    request.EventTrackingId,
                                           CancellationToken:  cancellationToken
                                       ).ConfigureAwait(false);

                    return result.IsSuccess
                               ? OCPIReply.Answer()
                               : MessageParts.NotAsItMustBe(result.ErrorResponse ?? $"The location '{change.LocationId}' was not patched.");

                }, cancellationToken);

            });

            Messaging.OnPatchEVSE((request, change, cancellationToken) => {

                var party = change.Party;

                return CommonAPI.OneAfterAnother(("location", party, change.LocationId.ToString()), async () => {

                    if (NotPeeredWith(party) is { } notPeered)
                        return notPeered;

                    if (!CommonAPI.TryGetLocation(party, change.LocationId, out var location))
                        return CommonAPI.UnknownLocation(party, change.LocationId);

                    if (!location.TryGetEVSE(change.EVSEUId, out var evse) || evse is null)
                        return CommonAPI.UnknownEVSE(party, change.LocationId, change.EVSEUId);

                    if (MessageParts.AnswerToOldNews(
                            CommonAPI.AllowsDowngrades(AllowDowngrades),
                            change.Patch.LastUpdatedOfPatch(),
                            evse.LastUpdated,
                            () => evse.TryPatch((JObject) change.Patch.DeepClone(), true).IsSuccessAndDataNotNull(out var same) &&
                                  MessageParts.SaysTheSame(CommonAPI.JSONOf(same), CommonAPI.JSONOf(evse)),
                            $"The EVSE '{change.EVSEUId}' at location '{change.LocationId}' of '{party}'"
                        ) is { } oldNews)
                    {
                        return oldNews;
                    }

                    var result = await CommonAPI.TryPatchEVSE(
                                           location,
                                           evse,
                                           change.Patch,
                                           AllowDowngrades:    AllowDowngrades,
                                           EventTrackingId:    request.EventTrackingId,
                                           CancellationToken:  cancellationToken
                                       ).ConfigureAwait(false);

                    return result.IsSuccess
                               ? OCPIReply.Answer()
                               : MessageParts.NotAsItMustBe(result.ErrorResponse ?? $"The EVSE '{change.EVSEUId}' was not patched.");

                }, cancellationToken);

            });

            Messaging.OnPatchConnector((request, change, cancellationToken) => {

                var party = change.Party;

                return CommonAPI.OneAfterAnother(("location", party, change.LocationId.ToString()), async () => {

                    if (NotPeeredWith(party) is { } notPeered)
                        return notPeered;

                    if (!CommonAPI.TryGetLocation(party, change.LocationId, out var location))
                        return CommonAPI.UnknownLocation(party, change.LocationId);

                    if (!location.TryGetEVSE(change.EVSEUId, out var evse) || evse is null)
                        return CommonAPI.UnknownEVSE(party, change.LocationId, change.EVSEUId);

                    if (!evse.TryGetConnector(change.ConnectorId, out var connector) || connector is null)
                        return CommonAPI.UnknownConnector(party, change.LocationId, change.EVSEUId, change.ConnectorId);

                    if (MessageParts.AnswerToOldNews(
                            CommonAPI.AllowsDowngrades(AllowDowngrades),
                            change.Patch.LastUpdatedOfPatch(),
                            connector.LastUpdated,
                            () => connector.TryPatch((JObject) change.Patch.DeepClone(), true).IsSuccessAndDataNotNull(out var same) &&
                                  MessageParts.SaysTheSame(CommonAPI.JSONOf(same), CommonAPI.JSONOf(connector)),
                            $"The connector '{change.ConnectorId}' of EVSE '{change.EVSEUId}' of '{party}'"
                        ) is { } oldNews)
                    {
                        return oldNews;
                    }

                    var result = await CommonAPI.TryPatchConnector(
                                           location,
                                           evse,
                                           connector,
                                           change.Patch,
                                           AllowDowngrades:    AllowDowngrades,
                                           EventTrackingId:    request.EventTrackingId,
                                           CancellationToken:  cancellationToken
                                       ).ConfigureAwait(false);

                    return result.IsSuccess
                               ? OCPIReply.Answer()
                               : MessageParts.NotAsItMustBe(result.ErrorResponse ?? $"The connector '{change.ConnectorId}' was not patched.");

                }, cancellationToken);

            });

            CommonAPI.AnswerSingleLocationsOverTheLine(Messaging);

        }

        /// <summary>
        /// Refused, where the given party is no CPO this EMSP is peered with.
        /// </summary>
        private OCPIReply? NotPeeredWith(Party_Idv3 Party)

            => CommonAPI.GetRemoteParty(RemoteParty_Id.From(Party, Role.CPO)) is null

                   ? OCPIReply.Error(OCPIFrameErrors.SecurityError,
                                     $"'{Party}' is no CPO this EMSP is peered with!")

                   : null;

        /// <summary>
        /// Not known here, where a session or a charge detail record is of a
        /// token of another EMSP.
        /// </summary>
        private OCPIReply? TokenOfAnother(CDRToken CDRToken)

            => CommonAPI.IsOneOfOurs(CDRToken.CountryCode, CDRToken.PartyId)

                   ? null

                   : MessageParts.NotKnown(
                         $"The token is of '{Party_Idv3.From(CDRToken.CountryCode, CDRToken.PartyId)}', and not of this EMSP!",
                         StatusCode.ClientErrors.UnknownToken
                     );

        #endregion

        #region AnswerSessionsOverTheLine(Messaging)

        /// <summary>
        /// Take the sessions CPOs send over the lines of a node, and what
        /// changed at them, as those PUT and PATCHed over HTTP: of tokens of
        /// this EMSP, from a CPO it is peered with alone; and answer a CPO what
        /// is stored of its own.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        public void AnswerSessionsOverTheLine(OCPIMessaging Messaging)
        {

            Messaging.OnGetSession((request, asked, cancellationToken) =>

                Task.FromResult(
                    CommonAPI.TryGetSession(asked.Party, asked.SessionId, out var session)
                        ? OCPIReply.Answer(CommonAPI.JSONOf(session))
                        : CommonAPI.UnknownSession(asked.Party, asked.SessionId)
                ));

            Messaging.OnPutSession((request, session, cancellationToken) => {

                var party = Party_Idv3.From(session.CountryCode, session.PartyId);

                return CommonAPI.OneAfterAnother(("session", party, session.Id.ToString()), async () => {

                    if (NotPeeredWith(party) is { } notPeered)
                        return notPeered;

                    if (TokenOfAnother(session.CDRToken) is { } notOurs)
                        return notOurs;

                    CommonAPI.TryGetSession(party, session.Id, out var stored);

                    if (MessageParts.AnswerToOldNews(
                            CommonAPI.AllowsDowngrades(AllowDowngrades),
                            session.LastUpdated,
                            stored?.LastUpdated,
                            () => MessageParts.SaysTheSame(CommonAPI.JSONOf(session), CommonAPI.JSONOf(stored!)),
                            $"The session '{session.Id}' of '{party}'"
                        ) is { } oldNews)
                    {
                        return oldNews;
                    }

                    var result = await CommonAPI.AddOrUpdateSession(
                                           session,
                                           AllowDowngrades:    AllowDowngrades,
                                           EventTrackingId:    request.EventTrackingId,
                                           CancellationToken:  cancellationToken
                                       ).ConfigureAwait(false);

                    return result.IsSuccess
                               ? OCPIReply.Answer()
                               : MessageParts.NotAsItMustBe(result.ErrorResponse ?? $"The session '{session.Id}' was not taken.");

                }, cancellationToken);

            });

            Messaging.OnPatchSession((request, change, cancellationToken) => {

                var party = change.Party;

                return CommonAPI.OneAfterAnother(("session", party, change.SessionId.ToString()), async () => {

                    if (NotPeeredWith(party) is { } notPeered)
                        return notPeered;

                    if (!CommonAPI.TryGetSession(party, change.SessionId, out var session))
                        return CommonAPI.UnknownSession(party, change.SessionId);

                    // A session does not move to a token of somebody else.
                    if (change.Patch["cdr_token"] is not null &&
                        session.TryPatch((JObject) change.Patch.DeepClone(), true).IsSuccessAndDataNotNull(out var patched) &&
                        TokenOfAnother(patched.CDRToken) is { } notOurs)
                    {
                        return notOurs;
                    }

                    if (MessageParts.AnswerToOldNews(
                            CommonAPI.AllowsDowngrades(AllowDowngrades),
                            change.Patch.LastUpdatedOfPatch(),
                            session.LastUpdated,
                            () => session.TryPatch((JObject) change.Patch.DeepClone(), true).IsSuccessAndDataNotNull(out var same) &&
                                  MessageParts.SaysTheSame(CommonAPI.JSONOf(same), CommonAPI.JSONOf(session)),
                            $"The session '{change.SessionId}' of '{party}'"
                        ) is { } oldNews)
                    {
                        return oldNews;
                    }

                    var result = await CommonAPI.TryPatchSession(
                                           party,
                                           change.SessionId,
                                           change.Patch,
                                           AllowDowngrades:    AllowDowngrades,
                                           EventTrackingId:    request.EventTrackingId,
                                           CancellationToken:  cancellationToken
                                       ).ConfigureAwait(false);

                    return result.IsSuccess
                               ? OCPIReply.Answer()
                               : MessageParts.NotAsItMustBe(result.ErrorResponse ?? $"The session '{change.SessionId}' was not patched.");

                }, cancellationToken);

            });

        }

        #endregion

        #region AnswerCDRsOverTheLine(Messaging)

        /// <summary>
        /// Take the charge detail records CPOs send over the lines of a node, as
        /// those POSTed over HTTP: of tokens of this EMSP, from a CPO it is
        /// peered with alone, and each once, however often it comes; and answer a
        /// CPO what is stored of its own.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        public void AnswerCDRsOverTheLine(OCPIMessaging Messaging)
        {

            Messaging.OnGetCDR((request, asked, cancellationToken) =>

                Task.FromResult(
                    FindCDR(asked.Party, asked.CDRId) is { } cdr
                        ? OCPIReply.Answer(CommonAPI.JSONOf(cdr))
                        : MessageParts.NotKnown(
                              $"Unknown charge detail record '{asked.CDRId}' of '{asked.Party}'!",
                              StatusCode.ClientErrors.UnknownCDR
                          )
                ));

            Messaging.OnPostCDR((request, cdr, cancellationToken) => {

                var party = Party_Idv3.From(cdr.CountryCode, cdr.PartyId);

                return CommonAPI.OneAfterAnother(("cdr", party, cdr.Id.ToString()), async () => {

                    if (NotPeeredWith(party) is { } notPeered)
                        return notPeered;

                    if (TokenOfAnother(cdr.CDRToken) is { } notOurs)
                        return notOurs;

                    if (FindCDR(party, cdr.Id) is { } stored)
                        return MessageParts.SaysTheSame(CommonAPI.JSONOf(cdr), CommonAPI.JSONOf(stored))
                                   ? OCPIReply.Answer()
                                   : MessageParts.NotAsItMustBe($"There is another charge detail record '{cdr.Id}' of '{party}', and one is never changed!");

                    var result = await CommonAPI.AddCDR(
                                           cdr,
                                           EventTrackingId:    request.EventTrackingId,
                                           CancellationToken:  cancellationToken
                                       ).ConfigureAwait(false);

                    // Not the CPO's fault: records are kept here by their id
                    // alone, and another CPO may have used the same.
                    return result.IsSuccess
                               ? OCPIReply.Answer()
                               : OCPIReply.Error(OCPIFrameErrors.InternalError,
                                                 result.ErrorResponse ?? $"The charge detail record '{cdr.Id}' was not taken.");

                }, cancellationToken);

            });

        }

        /// <summary>
        /// The charge detail record of the given CPO: they are stored under the
        /// party of their token.
        /// </summary>
        private CDR? FindCDR(Party_Idv3  Party,
                             CDR_Id      CDRId)

            => CommonAPI.GetCDRs(cdr => cdr.Id == CDRId &&
                                        Party_Idv3.From(cdr.CountryCode, cdr.PartyId) == Party).
                         FirstOrDefault();

        #endregion

        #region AnswerTariffsOverTheLine(Messaging)

        /// <summary>
        /// Take the tariffs CPOs send over the lines of a node, and which are no
        /// more, as those PUT and DELETEd over HTTP: from a CPO this EMSP is
        /// peered with alone; and answer a CPO what is stored of its own.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        public void AnswerTariffsOverTheLine(OCPIMessaging Messaging)
        {

            Messaging.OnGetTariff((request, asked, cancellationToken) =>

                Task.FromResult(
                    CommonAPI.TryGetTariff(asked.Party, asked.TariffId, out var tariff)
                        ? OCPIReply.Answer(CommonAPI.JSONOf(tariff))
                        : CommonAPI.UnknownTariff(asked.Party, asked.TariffId)
                ));

            Messaging.OnPutTariff((request, tariff, cancellationToken) => {

                var party = Party_Idv3.From(tariff.CountryCode, tariff.PartyId);

                return CommonAPI.OneAfterAnother(("tariff", party, tariff.Id.ToString()), async () => {

                    if (NotPeeredWith(party) is { } notPeered)
                        return notPeered;

                    CommonAPI.TryGetTariff(party, tariff.Id, out var stored);

                    if (MessageParts.AnswerToOldNews(
                            CommonAPI.AllowsDowngrades(AllowDowngrades),
                            tariff.LastUpdated,
                            stored?.LastUpdated,
                            () => MessageParts.SaysTheSame(CommonAPI.JSONOf(tariff), CommonAPI.JSONOf(stored!)),
                            $"The tariff '{tariff.Id}' of '{party}'"
                        ) is { } oldNews)
                    {
                        return oldNews;
                    }

                    var result = await CommonAPI.AddOrUpdateTariff(
                                           tariff,
                                           AllowDowngrades:    AllowDowngrades,
                                           EventTrackingId:    request.EventTrackingId,
                                           CancellationToken:  cancellationToken
                                       ).ConfigureAwait(false);

                    return result.IsSuccess
                               ? OCPIReply.Answer()
                               : MessageParts.NotAsItMustBe(result.ErrorResponse ?? $"The tariff '{tariff.Id}' was not taken.");

                }, cancellationToken);

            });

            Messaging.OnDeleteTariff((request, asked, cancellationToken) => {

                var party = asked.Party;

                return CommonAPI.OneAfterAnother(("tariff", party, asked.TariffId.ToString()), async () => {

                    if (NotPeeredWith(party) is { } notPeered)
                        return notPeered;

                    // One that is not here is no more, and may have been deleted by the
                    // same message before, whose answer was lost.
                    if (!CommonAPI.GetTariffs(tariff => tariff.Id == asked.TariffId &&
                                                        Party_Idv3.From(tariff.CountryCode, tariff.PartyId) == party).Any())
                    {
                        return OCPIReply.Answer();
                    }

                    var result = await CommonAPI.RemoveTariff(
                                           party,
                                           asked.TariffId,
                                           EventTrackingId:    request.EventTrackingId,
                                           CancellationToken:  cancellationToken
                                       ).ConfigureAwait(false);

                    return result.IsSuccess
                               ? OCPIReply.Answer()
                               : OCPIReply.Error(OCPIFrameErrors.InternalError,
                                                 result.ErrorResponse ?? $"The tariff '{asked.TariffId}' was not deleted.");

                }, cancellationToken);

            });

        }

        #endregion

        #region AnswerTokensOverTheLine(Messaging)

        /// <summary>
        /// Answer the CPOs that ask for the tokens of this EMSP.
        /// </summary>
        /// <remarks>
        /// A CPO this EMSP is peered with alone: whoever else learns the number
        /// of a card may use it.
        /// </remarks>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        public void AnswerTokensOverTheLine(OCPIMessaging Messaging)

            => Messaging.OnGetTokens(
                   (request, cancellationToken) => Task.FromResult(
                                                       NotPeeredWith(request.Party!.Id) is null
                                                           ? CommonAPI.GetTokenStatus(status => CommonAPI.IsOneOfOurs(status.Token.CountryCode, status.Token.PartyId)).
                                                                       Select        (status => status.Token)
                                                           : []
                                                   ),
                   (request, token)             => CommonAPI.JSONOf(token)
               );

        #endregion


        #region (private) CommandOverTheLine(Destination, Name, CommandId, CommandOf, Send)

        /// <summary>
        /// Send a command over a line, and keep it under its id, with what is
        /// said to it.
        /// </summary>
        private async Task<OCPIMessageResult<CommandResponse>> CommandOverTheLine<TCommand>(NetworkingNode_Id                                          Destination,
                                                                                            String                                                     Name,
                                                                                            Command_Id?                                                CommandId,
                                                                                            Func<URL, Command_Id, TCommand>                            CommandOf,
                                                                                            Func<TCommand, Task<OCPIMessageResult<CommandResponse>>>  Send)

            where TCommand : IOCPICommand

        {

            // OCPI has ids of commands of at most 36 characters.
            var commandId  = CommandId ?? Command_Id.NewRandom(36);

            var command    = CommandOf(
                                 CommonAPI.GetModuleURL(
                                     Module_Id.Commands,
                                     $"v{Version.Id}/emsp"
                                 ) + $"{Name}/{commandId}",
                                 commandId
                             );

            // Its result is taken from the node it is sent to alone.
            CommonAPI.CommandValueStore[commandId] = CommandValues.FromCommandOverTheLine(command, Destination);

            var result = await Send(command).ConfigureAwait(false);

            if (result.Data is not null &&
                CommonAPI.CommandValueStore.TryGetValue(commandId, out var commandValues))
            {
                commandValues.Response = result.Data;
            }

            return result;

        }

        #endregion

        #region StartSessionOverTheLine(Messaging, Destination, Token, LocationId, EVSEUId = null, ConnectorId = null, AuthorizationReference = null, CommandId = null, ...)

        /// <summary>
        /// Ask the CPO at the far end of a line to start a session - the
        /// message StartSession -, as a POST to its commands/START_SESSION
        /// over HTTP would: the command is kept under its id, and so are the
        /// CPO's CommandResponse and, once it sends it, its CommandResult.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Destination">The CPO, as the line names it.</param>
        /// <param name="Token">The token of the driver, whole: the CPO need not know it.</param>
        /// <param name="LocationId">The location.</param>
        /// <param name="EVSEUId">The EVSE, where the driver chose one.</param>
        /// <param name="ConnectorId">The connector, where the driver chose one.</param>
        /// <param name="AuthorizationReference">What the session and its charge detail record refer to.</param>
        /// <param name="CommandId">The id of the command - a new one where none is given.</param>
        /// <param name="EventTrackingId">An event tracking identification.</param>
        /// <param name="CancellationToken">A token to cancel the request.</param>
        public Task<OCPIMessageResult<CommandResponse>> StartSessionOverTheLine(OCPIMessaging            Messaging,
                                                                                NetworkingNode_Id        Destination,
                                                                                Token                    Token,
                                                                                Location_Id              LocationId,
                                                                                EVSE_UId?                EVSEUId                  = null,
                                                                                Connector_Id?            ConnectorId              = null,
                                                                                AuthorizationReference?  AuthorizationReference   = null,
                                                                                Command_Id?              CommandId                = null,
                                                                                EventTracking_Id?        EventTrackingId          = null,
                                                                                CancellationToken        CancellationToken        = default)

            => CommandOverTheLine(
                   Destination,
                   "START_SESSION",
                   CommandId,
                   (responseURL, commandId) => new StartSessionCommand(
                                                Token,
                                                LocationId,
                                                responseURL,
                                                EVSEUId,
                                                ConnectorId,
                                                AuthorizationReference,
                                                commandId
                                            ),
                   command => Messaging.SendStartSession(
                                  Destination,
                                  command,
                                  CommonAPI.CustomStartSessionCommandSerializer,
                                  CommonAPI.CustomTokenSerializer,
                                  CommonAPI.CustomEnergyContractSerializer,
                                  EventTrackingId:    EventTrackingId,
                                  CancellationToken:  CancellationToken
                              )
               );

        #endregion

        #region StopSessionOverTheLine(Messaging, Destination, SessionId, CommandId = null, ...)

        /// <summary>
        /// Ask the CPO at the far end of a line to stop a session - the
        /// message StopSession -, as a POST to its commands/STOP_SESSION
        /// over HTTP would: the command is kept under its id, and so are the
        /// CPO's CommandResponse and, once it sends it, its CommandResult.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Destination">The CPO, as the line names it.</param>
        /// <param name="SessionId">The session.</param>
        /// <param name="CommandId">The id of the command - a new one where none is given.</param>
        /// <param name="EventTrackingId">An event tracking identification.</param>
        /// <param name="CancellationToken">A token to cancel the request.</param>
        public Task<OCPIMessageResult<CommandResponse>> StopSessionOverTheLine(OCPIMessaging      Messaging,
                                                                               NetworkingNode_Id  Destination,
                                                                               Session_Id         SessionId,
                                                                               Command_Id?        CommandId           = null,
                                                                               EventTracking_Id?  EventTrackingId     = null,
                                                                               CancellationToken  CancellationToken   = default)

            => CommandOverTheLine(
                   Destination,
                   "STOP_SESSION",
                   CommandId,
                   (responseURL, commandId) => new StopSessionCommand(
                                                SessionId,
                                                responseURL,
                                                commandId
                                            ),
                   command => Messaging.SendStopSession(
                                  Destination,
                                  command,
                                  CommonAPI.CustomStopSessionCommandSerializer,
                                  EventTrackingId:    EventTrackingId,
                                  CancellationToken:  CancellationToken
                              )
               );

        #endregion

        #region ReserveNowOverTheLine(Messaging, Destination, Token, ExpiryDate, ReservationId, LocationId, EVSEUId = null, AuthorizationReference = null, CommandId = null, ...)

        /// <summary>
        /// Ask the CPO at the far end of a line to reserve a place to charge - the
        /// message ReserveNow -, as a POST to its commands/RESERVE_NOW
        /// over HTTP would: the command is kept under its id, and so are the
        /// CPO's CommandResponse and, once it sends it, its CommandResult.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Destination">The CPO, as the line names it.</param>
        /// <param name="Token">The token of the driver, whole: the CPO need not know it.</param>
        /// <param name="ExpiryDate">When the reservation ends.</param>
        /// <param name="ReservationId">The reservation: one that is there already is replaced.</param>
        /// <param name="LocationId">The location.</param>
        /// <param name="EVSEUId">The EVSE, where the driver chose one.</param>
        /// <param name="AuthorizationReference">What the session and its charge detail record refer to.</param>
        /// <param name="CommandId">The id of the command - a new one where none is given.</param>
        /// <param name="EventTrackingId">An event tracking identification.</param>
        /// <param name="CancellationToken">A token to cancel the request.</param>
        public Task<OCPIMessageResult<CommandResponse>> ReserveNowOverTheLine(OCPIMessaging            Messaging,
                                                                              NetworkingNode_Id        Destination,
                                                                              Token                    Token,
                                                                              DateTimeOffset           ExpiryDate,
                                                                              Reservation_Id           ReservationId,
                                                                              Location_Id              LocationId,
                                                                              EVSE_UId?                EVSEUId                  = null,
                                                                              AuthorizationReference?  AuthorizationReference   = null,
                                                                              Command_Id?              CommandId                = null,
                                                                              EventTracking_Id?        EventTrackingId          = null,
                                                                              CancellationToken        CancellationToken        = default)

            => CommandOverTheLine(
                   Destination,
                   "RESERVE_NOW",
                   CommandId,
                   (responseURL, commandId) => new ReserveNowCommand(
                                                Token,
                                                ExpiryDate,
                                                ReservationId,
                                                LocationId,
                                                responseURL,
                                                EVSEUId,
                                                AuthorizationReference,
                                                commandId
                                            ),
                   command => Messaging.SendReserveNow(
                                  Destination,
                                  command,
                                  CommonAPI.CustomReserveNowCommandSerializer,
                                  CommonAPI.CustomTokenSerializer,
                                  CommonAPI.CustomEnergyContractSerializer,
                                  EventTrackingId:    EventTrackingId,
                                  CancellationToken:  CancellationToken
                              )
               );

        #endregion

        #region CancelReservationOverTheLine(Messaging, Destination, ReservationId, CommandId = null, ...)

        /// <summary>
        /// Ask the CPO at the far end of a line to cancel a reservation - the
        /// message CancelReservation -, as a POST to its commands/CANCEL_RESERVATION
        /// over HTTP would: the command is kept under its id, and so are the
        /// CPO's CommandResponse and, once it sends it, its CommandResult.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Destination">The CPO, as the line names it.</param>
        /// <param name="ReservationId">The reservation.</param>
        /// <param name="CommandId">The id of the command - a new one where none is given.</param>
        /// <param name="EventTrackingId">An event tracking identification.</param>
        /// <param name="CancellationToken">A token to cancel the request.</param>
        public Task<OCPIMessageResult<CommandResponse>> CancelReservationOverTheLine(OCPIMessaging      Messaging,
                                                                                     NetworkingNode_Id  Destination,
                                                                                     Reservation_Id     ReservationId,
                                                                                     Command_Id?        CommandId           = null,
                                                                                     EventTracking_Id?  EventTrackingId     = null,
                                                                                     CancellationToken  CancellationToken   = default)

            => CommandOverTheLine(
                   Destination,
                   "CANCEL_RESERVATION",
                   CommandId,
                   (responseURL, commandId) => new CancelReservationCommand(
                                                ReservationId,
                                                responseURL,
                                                commandId
                                            ),
                   command => Messaging.SendCancelReservation(
                                  Destination,
                                  command,
                                  CommonAPI.CustomCancelReservationCommandSerializer,
                                  EventTrackingId:    EventTrackingId,
                                  CancellationToken:  CancellationToken
                              )
               );

        #endregion

        #region UnlockConnectorOverTheLine(Messaging, Destination, LocationId, EVSEUId, ConnectorId, CommandId = null, ...)

        /// <summary>
        /// Ask the CPO at the far end of a line to unlock a connector - the
        /// message UnlockConnector -, as a POST to its commands/UNLOCK_CONNECTOR
        /// over HTTP would: the command is kept under its id, and so are the
        /// CPO's CommandResponse and, once it sends it, its CommandResult.
        /// </summary>
        /// <param name="Messaging">OCPI as messages over the lines of a node.</param>
        /// <param name="Destination">The CPO, as the line names it.</param>
        /// <param name="LocationId">The location.</param>
        /// <param name="EVSEUId">The EVSE.</param>
        /// <param name="ConnectorId">The connector.</param>
        /// <param name="CommandId">The id of the command - a new one where none is given.</param>
        /// <param name="EventTrackingId">An event tracking identification.</param>
        /// <param name="CancellationToken">A token to cancel the request.</param>
        public Task<OCPIMessageResult<CommandResponse>> UnlockConnectorOverTheLine(OCPIMessaging      Messaging,
                                                                                   NetworkingNode_Id  Destination,
                                                                                   Location_Id        LocationId,
                                                                                   EVSE_UId           EVSEUId,
                                                                                   Connector_Id       ConnectorId,
                                                                                   Command_Id?        CommandId           = null,
                                                                                   EventTracking_Id?  EventTrackingId     = null,
                                                                                   CancellationToken  CancellationToken   = default)

            => CommandOverTheLine(
                   Destination,
                   "UNLOCK_CONNECTOR",
                   CommandId,
                   (responseURL, commandId) => new UnlockConnectorCommand(
                                                LocationId,
                                                EVSEUId,
                                                ConnectorId,
                                                responseURL,
                                                commandId
                                            ),
                   command => Messaging.SendUnlockConnector(
                                  Destination,
                                  command,
                                  CommonAPI.CustomUnlockConnectorCommandSerializer,
                                  EventTrackingId:    EventTrackingId,
                                  CancellationToken:  CancellationToken
                              )
               );

        #endregion

    }

}
