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
using Terminaux.Shell.Arguments;
using Terminaux.Shell.Arguments.Base;

namespace Terminaux.Tests.Arguments
{
    class ArgumentTest : BaseArgument, IArgument
    {
        public override string Argument =>
            "lang";

        public override string HelpDefinition =>
            "Changes the language";

        public override CommandArgumentInfo[] ArgArgumentInfo =>
        [
            new CommandArgumentInfo(
            [
                new CommandArgumentPart(true, "lang")
            ])
        ];

        public override void Execute(ArgumentParameters parameters)
        {
            Console.WriteLine("We're on ArgumentTest with:");
            Console.WriteLine(format: "- StringArgs: {0}", parameters.ArgumentsText);
            Console.WriteLine(format: "- ListArgsOnly: {0}", string.Join(", ", parameters.ArgumentsList));
            Console.WriteLine(format: "- ListSwitchesOnly: {0}", string.Join(", ", parameters.SwitchesList));
        }
    }
}
