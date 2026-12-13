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
using Terminaux.Shell.Arguments;
using Terminaux.Shell.Shells;

namespace Terminaux.Shell.Commands.BuiltinCommands
{
    internal class UndefinedCommand : BaseCommand, ICommand
    {
        public override string Command => throw new NotImplementedException();

        public override string HelpDefinition => throw new NotImplementedException();

        public override CommandArgumentInfo[] CommandArgumentInfo => throw new NotImplementedException();

        public override CommandFlags Flags => throw new NotImplementedException();

        public override int Execute(IShell? shell, CommandParameters parameters, ref string variableValue)
        {
            throw new NotImplementedException(LanguageTools.GetLocalized("T_SHELL_BASE_COMMAND_UNDEFINED"));
        }
    }
}
