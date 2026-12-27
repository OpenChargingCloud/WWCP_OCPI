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

using System.Collections.Concurrent;

using org.GraphDefined.Vanaheimr.Hermod.Messaging;

using cloud.charging.open.protocols.WWCP.NetworkingNode;
using cloud.charging.open.protocols.OCPI.Transport;

#endregion

namespace cloud.charging.open.protocols.OCPI.Node
{

    /// <summary>
    /// Tells the partners of a node, once their line of OCPI is up, what they
    /// have not taken yet: what changed while there was no line, and what a
    /// line that is up did not bring them.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Over HTTP a partner is told everything when it registers. A line knows no
    /// registration: it is there, or it is not, and whoever is reached over a
    /// line alone would never hear of what was before it.
    /// </para>
    /// <para>
    /// What a partner has taken is remembered by its last_updated, and until
    /// the node ends: after a start every partner is told everything once more,
    /// which does no harm, as what it has already is no news to it.
    /// </para>
    /// <para>
    /// The lines are looked at once a second, whatever they go over: a WebSocket
    /// or SSH, made here or let in.
    /// </para>
    /// </remarks>
    public sealed class OCPICatchUp : IDisposable
    {

        #region (private class) Partner

        private sealed class Partner
        {
            public IMessageConnection?                           Connection;
            public DateTimeOffset?                               Due;
            public Int32                                         Attempts;
            public Boolean                                       Running;
            public Boolean                                       Again;
            public ConcurrentDictionary<String, DateTimeOffset>  Taken   = new ();
        }

        #endregion

        #region Data

        /// <summary>
        /// How often the lines are looked at.
        /// </summary>
        public static readonly TimeSpan                 LookEvery     = TimeSpan.FromSeconds(1);

        /// <summary>
        /// How long after one try that did not bring a partner everything the
        /// next one is: the last of them from then on.
        /// </summary>
        public static readonly IReadOnlyList<TimeSpan>  RetryDelays   = [
                                                                            TimeSpan.FromSeconds(3),
                                                                            TimeSpan.FromSeconds(15),
                                                                            TimeSpan.FromMinutes(1),
                                                                            TimeSpan.FromMinutes(10)
                                                                        ];

        private readonly Func<IEnumerable<(String Partner, OCPIMessageLine Line)>>  lines;
        private readonly Func<String, OCPIMessageLine, Task<Boolean>>               tell;
        private readonly Action<String, Exception>                                  onProblem;
        private readonly TimeProvider                                               timeProvider;
        private readonly ConcurrentDictionary<String, Partner>                      partners   = new (StringComparer.Ordinal);
        private readonly ITimer                                                     timer;
        private readonly Lock                                                       sync       = new ();
        private          Int32                                                      looking;
        private volatile Boolean                                                    disposed;

        #endregion

        #region Constructor(s)

        /// <summary>
        /// Look at the lines of a node from now on.
        /// </summary>
        /// <param name="Lines">The lines to partners that are up now, each with the name of its partner here.</param>
        /// <param name="Tell">Tell a partner what it has not taken yet: whether it has everything now. Never asked twice at a time for one partner.</param>
        /// <param name="OnProblem">Told what went wrong with a partner, or with none ("").</param>
        /// <param name="TimeProvider">The clock.</param>
        public OCPICatchUp(Func<IEnumerable<(String Partner, OCPIMessageLine Line)>>  Lines,
                           Func<String, OCPIMessageLine, Task<Boolean>>               Tell,
                           Action<String, Exception>                                  OnProblem,
                           TimeProvider                                               TimeProvider)
        {

            this.lines         = Lines;
            this.tell          = Tell;
            this.onProblem     = OnProblem;
            this.timeProvider  = TimeProvider;
            this.timer         = TimeProvider.CreateTimer(_ => Look(), null, LookEvery, LookEvery);

        }

        #endregion


        #region HasTaken(Partner, What, LastUpdated) / Taken(Partner, What, LastUpdated)

        /// <summary>
        /// Whether a partner has taken an object as it was then, or as it was
        /// later.
        /// </summary>
        /// <param name="Partner">The name of the partner here.</param>
        /// <param name="What">The object: "tariff AC1".</param>
        /// <param name="LastUpdated">When the object changed last.</param>
        public Boolean HasTaken(String          Partner,
                                String          What,
                                DateTimeOffset  LastUpdated)

            => partners.TryGetValue(Partner, out var partner) &&
               partner.Taken.TryGetValue(What, out var taken) &&
               taken >= LastUpdated;

        /// <summary>
        /// A partner has taken an object as it was then.
        /// </summary>
        /// <param name="Partner">The name of the partner here.</param>
        /// <param name="What">The object: "tariff AC1".</param>
        /// <param name="LastUpdated">When the object changed last.</param>
        public void Taken(String          Partner,
                          String          What,
                          DateTimeOffset  LastUpdated)

            => partners.GetOrAdd(Partner, _ => new Partner()).
                        Taken.AddOrUpdate(What, LastUpdated, (_, before) => before > LastUpdated ? before : LastUpdated);

        #endregion

        #region Forget(What)

        /// <summary>
        /// No partner has taken an object: what is known by that name from now
        /// on is another one.
        /// </summary>
        /// <param name="What">The object: "tariff AC1".</param>
        public void Forget(String What)
        {
            foreach (var partner in partners.Values)
                partner.Taken.TryRemove(What, out _);
        }

        #endregion

        #region Missed(Partner)

        /// <summary>
        /// A partner did not take something it was told over its line: it is told
        /// again what it has not taken, a little later.
        /// </summary>
        /// <param name="Partner">The name of the partner here.</param>
        public void Missed(String Partner)
        {

            var partner = partners.GetOrAdd(Partner, _ => new Partner());

            lock (sync)
            {
                if (partner.Running)
                    partner.Again = true;
                else
                    partner.Due ??= timeProvider.GetUtcNow() + RetryDelays[0];
            }

        }

        #endregion

        #region (static) IsWorthAnotherTry(Result)

        /// <summary>
        /// Whether what was sent may be taken another time as it is: where it did
        /// not arrive, where the far end refused this node - it may not have it as
        /// its partner yet -, and where something failed there. What the far end
        /// read and did not want, it will not want again.
        /// </summary>
        /// <param name="Result">What came of a request.</param>
        public static Boolean IsWorthAnotherTry(OCPIMessageResult Result)

            => !Result.IsAnswer &&
                Result.ErrorCode is OCPIFrameErrors.Unreachable        or
                                    OCPIFrameErrors.TransmissionFailed or
                                    OCPIFrameErrors.Timeout            or
                                    OCPIFrameErrors.SecurityError      or
                                    OCPIFrameErrors.InternalError;

        #endregion


        #region (private) Look()

        /// <summary>
        /// Every line that is new, and every partner whose next try is due.
        /// </summary>
        private void Look()
        {

            if (disposed || Interlocked.Exchange(ref looking, 1) == 1)
                return;

            try
            {

                var now = timeProvider.GetUtcNow();

                foreach (var (name, line) in lines())
                {

                    var partner = partners.GetOrAdd(name, _ => new Partner());

                    lock (sync)
                    {

                        if (!ReferenceEquals(partner.Connection, line.Connection))
                        {
                            partner.Connection  = line.Connection;
                            partner.Attempts    = 0;
                            partner.Due         = now;
                        }

                        if (partner.Running || partner.Due is not DateTimeOffset due || due > now)
                            continue;

                        partner.Running  = true;
                        partner.Again    = false;
                        partner.Due      = null;

                    }

                    _ = Task.Run(() => CatchUp(name, partner, line));

                }

            }
            catch (Exception e)
            {
                Problem("", e);
            }
            finally
            {
                Interlocked.Exchange(ref looking, 0);
            }

        }

        #endregion

        #region (private) CatchUp(Name, Partner, Line)

        private async Task CatchUp(String           Name,
                                   Partner          Partner,
                                   OCPIMessageLine  Line)
        {

            var everything = false;

            try
            {
                everything = await tell(Name, Line).ConfigureAwait(false);
            }
            catch (Exception e)
            {
                Problem(Name, e);
            }

            lock (sync)
            {

                Partner.Running = false;

                if (everything && !Partner.Again)
                    Partner.Attempts = 0;

                // A line that is new by now is due already.
                else
                    Partner.Due ??= timeProvider.GetUtcNow() + RetryDelays[Math.Min(Partner.Attempts++, RetryDelays.Count - 1)];

            }

        }

        #endregion

        #region (private) Problem(Partner, Exception)

        private void Problem(String     Partner,
                             Exception  Exception)
        {

            if (disposed)
                return;

            try
            {
                onProblem(Partner, Exception);
            }
            catch
            {
                // Whoever is told of problems has one: nobody is left to be told.
            }

        }

        #endregion


        #region Dispose()

        /// <summary>
        /// Look at the lines no more.
        /// </summary>
        public void Dispose()
        {
            disposed = true;
            timer.Dispose();
        }

        #endregion

    }

}
