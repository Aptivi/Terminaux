//
// Terminaux  Copyright (C) 2023-2026  Aptivi
//
// This file is part of Terminaux
//
// Terminaux is free software: you can redistribute it and/or modify
// it under the terms of the GNU General Public License as published by
// the Free Software Foundation, either version 3 of the License, or
// (at your option) any later version.
//
// Terminaux is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY, without even the implied warranty of
// MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
// GNU General Public License for more details.
//
// You should have received a copy of the GNU General Public License
// along with this program.  If not, see <https://www.gnu.org/licenses/>.
//

using System;
using Terminaux.Base;
using Terminaux.Shell.Commands;

namespace Terminaux.Shell.Arguments.Base
{
    /// <summary>
    /// Base argument class
    /// </summary>
    public abstract class BaseArgument : IArgument
    {
        /// <summary>
        /// The argument
        /// </summary>
        public abstract string Argument { get; }

        /// <summary>
        /// The help definition of command.
        /// </summary>
        public abstract string HelpDefinition { get; }

        /// <summary>
        /// Argument info
        /// </summary>
        public virtual CommandArgumentInfo[] ArgArgumentInfo =>
            [];

        /// <summary>
        /// Command properties
        /// </summary>
        public virtual CommandFlags Flags =>
            CommandFlags.None;

        /// <summary>
        /// Executes the argument
        /// </summary>
        /// <param name="parameters">Argument parameters including passed arguments and switches information</param>
        /// <exception cref="InvalidOperationException"></exception>
        public abstract void Execute(ArgumentParameters parameters);

        /// <summary>
        /// The help helper
        /// </summary>
        public virtual void HelpHelper() =>
            ConsoleLogger.Debug("No additional information found.");

    }
}
