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

using System.Text.RegularExpressions;

#endregion

namespace cloud.charging.open.protocols.OCPI.Transport
{

    /// <summary>
    /// The name of an action as a frame says it: "PutLocation", and where the
    /// sender wants to be exact, "PutLocation.v2.3.0" or
    /// "ocpi.PutLocation.v2.3.0" (OCPI over WebSocket and SSH, section 5.3).
    /// </summary>
    /// <param name="Namespace">Whose action it is: "ocpi", or a vendor's - or null, where the name says none, and it is one of OCPI.</param>
    /// <param name="Action">The action: "PutLocation".</param>
    /// <param name="Version">The version of its namespace: "2.3.0" - or null, where the name says none.</param>
    public sealed partial record OCPIActionName(String?  Namespace,
                                                String   Action,
                                                String?  Version)
    {

        #region Data

        /// <summary>
        /// The namespace of the actions of OCPI.
        /// </summary>
        public const String OCPINamespace = "ocpi";

        /// <summary>
        /// ".v" and a number at the end is a version.
        /// </summary>
        [GeneratedRegex(@"\.v([0-9]+(?:\.[0-9]+)*)\z", RegexOptions.CultureInvariant)]
        private static partial Regex VersionAtTheEnd();

        #endregion

        #region Properties

        /// <summary>
        /// Whether it is an action of OCPI. Upper and lower case matter.
        /// </summary>
        public Boolean IsOfOCPI
            => Namespace is null or OCPINamespace;

        #endregion


        #region (static) Parse(Text)

        /// <summary>
        /// Read the name of an action. Every text is one: what is before the last
        /// dot is the namespace, which may have dots itself, as a version at the
        /// end was taken off.
        /// </summary>
        /// <param name="Text">The action, as the frame says it.</param>
        public static OCPIActionName Parse(String Text)
        {

            var version  = VersionAtTheEnd().Match(Text);
            var rest     = version.Success
                               ? Text[..version.Index]
                               : Text;
            var dot      = rest.LastIndexOf('.');

            return new (dot < 0
                            ? null
                            : rest[..dot],
                        rest[(dot + 1)..],
                        version.Success
                            ? version.Groups[1].Value
                            : null);

        }

        #endregion

        #region (override) ToString()

        /// <summary>
        /// The name, as a frame says it.
        /// </summary>
        public override String ToString()

            => $"{(Namespace is null ? "" : $"{Namespace}.")}{Action}{(Version is null ? "" : $".v{Version}")}";

        #endregion

    }

}
