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

using System.Text;
using System.Diagnostics.CodeAnalysis;

using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

using org.GraphDefined.Vanaheimr.Illias;

using cloud.charging.open.protocols.OCPI.Transport;

#endregion

namespace cloud.charging.open.protocols.OCPIv2_3_0
{

    #region ObjectsQuery

    /// <summary>
    /// What a message that asks for a list - GetLocations, GetSessions,
    /// GetCDRs, GetTariffs, GetTokens - asks for, all of it optional: what the
    /// query of the URL says over HTTP.
    /// </summary>
    /// <param name="From">Only objects changed at or after this moment.</param>
    /// <param name="To">Only objects changed before this moment.</param>
    /// <param name="Offset">How many to skip.</param>
    /// <param name="Limit">How many at most.</param>
    public sealed record ObjectsQuery(DateTimeOffset?  From     = null,
                                      DateTimeOffset?  To       = null,
                                      UInt64?          Offset   = null,
                                      UInt64?          Limit    = null)
    {

        #region ToJSON()

        /// <summary>
        /// The payload of the message.
        /// </summary>
        public JObject ToJSON()

            => JSONObject.Create(
                   From.  HasValue ? new JProperty("date_from",  From.  Value.ToISO8601()) : null,
                   To.    HasValue ? new JProperty("date_to",    To.    Value.ToISO8601()) : null,
                   Offset.HasValue ? new JProperty("offset",     Offset.Value)             : null,
                   Limit. HasValue ? new JProperty("limit",      Limit. Value)             : null
               );

        #endregion

        #region TryParse(JSON, out ObjectsQuery, out ErrorResponse)

        /// <summary>
        /// Read what is asked for. Names that are not known are ignored.
        /// </summary>
        /// <param name="JSON">The payload.</param>
        /// <param name="ObjectsQuery">What is asked for.</param>
        /// <param name="ErrorResponse">Why it could not be read.</param>
        public static Boolean TryParse(JObject                                JSON,
                                       [NotNullWhen(true)]  out ObjectsQuery?  ObjectsQuery,
                                       [NotNullWhen(false)] out String?        ErrorResponse)
        {

            ObjectsQuery   = null;
            ErrorResponse  = null;

            var moments    = new DateTimeOffset?[2];
            var numbers    = new UInt64?[2];

            foreach (var (name, index) in new[] { ("date_from", 0), ("date_to", 1) })
            {

                if (JSON[name] is null or { Type: JTokenType.Null })
                    continue;

                if (!JSON[name].IsAMoment(out var moment))
                {
                    ErrorResponse = $"'{name}' is no moment in time!";
                    return false;
                }

                moments[index] = moment;

            }

            foreach (var (name, index) in new[] { ("offset", 0), ("limit", 1) })
            {

                if (JSON[name] is null or { Type: JTokenType.Null })
                    continue;

                if (JSON[name]!.Type != JTokenType.Integer || JSON.Value<Decimal>(name) is < 0 or > Int64.MaxValue)
                {
                    ErrorResponse = $"'{name}' is no number that is not negative!";
                    return false;
                }

                numbers[index] = JSON.Value<UInt64>(name);

            }

            ObjectsQuery = new ObjectsQuery(moments[0], moments[1], numbers[0], numbers[1]);
            return true;

        }

        #endregion

    }

    #endregion

    #region ObjectList<T>

    /// <summary>
    /// The answer to a message that asks for a list: objects, the oldest
    /// first, and how many there are in the window asked for.
    /// </summary>
    /// <remarks>
    /// The answerer may send fewer than asked for. Whoever wants them all asks
    /// again with the offset raised by the number of objects received, until
    /// it reaches the total.
    /// </remarks>
    /// <typeparam name="T">The type of the objects.</typeparam>
    /// <param name="Items">The objects.</param>
    /// <param name="TotalCount">How many there are in the window asked for, before offset and limit.</param>
    public sealed record ObjectList<T>(IReadOnlyList<T>  Items,
                                       UInt64            TotalCount);

    #endregion

    #region (internal) ObjectLists

    /// <summary>
    /// Lists as messages have them.
    /// </summary>
    internal static class ObjectLists
    {

        #region Data

        /// <summary>
        /// How long the objects of one answer may be, as JSON: an answer stays
        /// below 1 MiB, so that other messages do not wait behind it.
        /// </summary>
        public const Int32 MaxPageSize = 1024 * 1024 - 4096;

        #endregion


        #region ReplyWith(Plural, Objects, Query, LastUpdated, Created, IdOf, ToJSON)

        /// <summary>
        /// The answer with those of the given objects that are asked for: the
        /// oldest first, and as many as one message may have.
        /// </summary>
        /// <remarks>
        /// The oldest by when it was made, not by when it was changed: an
        /// object that changes while somebody reads page after page would move
        /// to the end, and another one slip through the gap.
        /// </remarks>
        public static OCPIReply ReplyWith<T>(String                   Plural,
                                             IEnumerable<T>           Objects,
                                             ObjectsQuery             Query,
                                             Func<T, DateTimeOffset>  LastUpdated,
                                             Func<T, DateTimeOffset>  Created,
                                             Func<T, String>          IdOf,
                                             Func<T, JObject>         ToJSON)
        {

            var matching  = Objects.Where (item => (!Query.From.HasValue || LastUpdated(item) >= Query.From.Value) &&
                                                   (!Query.To.  HasValue || LastUpdated(item) <  Query.To.  Value)).
                                    OrderBy(Created).
                                    ThenBy (IdOf, StringComparer.Ordinal).
                                    ToArray();

            var page      = new JArray();
            var size      = 0;

            foreach (var item in matching.Skip((Int32) Math.Min(Query.Offset ?? 0,               Int32.MaxValue)).
                                          Take((Int32) Math.Min(Query.Limit  ?? Int32.MaxValue,  Int32.MaxValue)))
            {

                var json  = ToJSON(item);

                size     += Encoding.UTF8.GetByteCount(json.ToString(Formatting.None)) + 1;

                // One is sent however long it is: an answer without any before
                // the end would never come to it.
                if (size > MaxPageSize && page.Count > 0)
                    break;

                page.Add(json);

            }

            return OCPIReply.Answer(
                       new JObject(
                           new JProperty(Plural,         page),
                           new JProperty("total_count",  matching.Length)
                       )
                   );

        }

        #endregion

        #region ParserOf(Plural, Parser)

        /// <summary>
        /// What reads the answer with a list of the given name.
        /// </summary>
        public static OCPIAnswerParser<ObjectList<T>> ParserOf<T>(String            Plural,
                                                                  PayloadParser<T>  Parser)

            where T : class

            => (JObject JSON, out ObjectList<T>? list, out String? errorResponse) => {

                   list           = null;
                   errorResponse  = null;

                   if (JSON[Plural] is not JArray items)
                   {
                       errorResponse = $"'{Plural}' is missing, or no array!";
                       return false;
                   }

                   if (JSON["total_count"]?.Type != JTokenType.Integer || JSON.Value<Decimal>("total_count") is < 0 or > Int64.MaxValue)
                   {
                       errorResponse = "'total_count' is missing, or no number that is not negative!";
                       return false;
                   }

                   var objects = new List<T>();

                   foreach (var item in items)
                   {

                       if (item is not JObject json)
                       {
                           errorResponse = $"One of the '{Plural}' is no object!";
                           return false;
                       }

                       if (!Parser(json, out var data, out var itemError))
                       {
                           errorResponse = $"One of the '{Plural}' could not be read: {itemError}";
                           return false;
                       }

                       objects.Add(data);

                   }

                   list = new ObjectList<T>(objects, JSON.Value<UInt64>("total_count"));
                   return true;

               };

        #endregion

    }

    #endregion

}
