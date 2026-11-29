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

using Microsoft.VisualStudio.TestTools.UnitTesting;
using Shouldly;
using Terminaux.Shell.Arguments.Base;
using Terminaux.Shell.Arguments;

namespace Terminaux.Tests.Arguments
{
    [TestClass]
    public class ArgumentInfoTests
    {
        private static BaseArgument? ArgumentInstance;

        /// <summary>
        /// Tests initializing the argument instance from base
        /// </summary>
        [TestMethod]
        [Description("Initialization")]
        public void TestInitializeArgumentFromBase()
        {
            // Create instance
            ArgumentInstance = new ArgumentTest();

            // Check for null
            ArgumentInstance.ShouldNotBeNull();
        }
    }
}
