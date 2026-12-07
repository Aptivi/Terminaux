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
using System.Collections.Generic;
using System.Linq;
using Terminaux.Reader.Bindings.BaseBindings;

namespace Terminaux.Reader.Bindings
{
    /// <summary>
    /// Terminal reader binding tools
    /// </summary>
    public static class BindingsTools
    {
        internal static List<BaseBinding> baseBindings =
        [
            new GoRight(),
            new GoLeft(),
            new Home(),
            new End(),
            new Rubout(),
            new Return(),
            new ReturnNothing(),
            new PreviousHistory(),
            new NextHistory(),
            new FirstHistory(),
            new LastHistory(),
            new Delete(),
            new BackwardOneWord(),
            new ForwardOneWord(),
            new NextSuggestion(),
            new PreviousSuggestion(),
            new CutToStart(),
            new CutToEnd(),
            new CutBackwardOneWord(),
            new CutForwardOneWord(),
            new Yank(),
            new UppercaseOneWord(),
            new LowercaseOneWord(),
            new UppercaseAll(),
            new LowercaseAll(),
            new UpAndForwardOneWord(),
            new LowAndForwardOneWord(),
            new ShowSuggestions(),
            new Refresh(),
            new InsertMode(),
            new RefreshClear(),
            new CutHorizontalLine(),
            new SubstituteChars(),
            new SubstituteWords(),
            new Commentize(),
            new Conceal(),
            new UndoChange(),
            new UndoChanges(),
            new ProcessArgDigit(),

#if DEBUG
            new DebugPos()
#endif
        ];

        internal static List<BaseBinding> customBindings = [];

        internal static List<BaseBinding> AllBindings =>
            [.. baseBindings, .. customBindings];

        internal static BaseBinding fallbackBinding = new InsertSelf();

        /// <summary>
        /// Binds the key to the custom bindings list to be executed on press
        /// </summary>
        /// <param name="binding">Base containing information about key binding</param>
        public static void Bind(BaseBinding binding)
        {
            // If we have the key in the bound keys list (either built-in or custom), don't add the key to the list.
            bool found = false;
            foreach (var baseBinding in AllBindings)
            {
                foreach (var baseKey in baseBinding.BoundKeys)
                    if (binding.BoundKeys.Contains(baseKey))
                        found = true;
                foreach (var baseKey in baseBinding.CustomKeys ?? [])
                    if (binding.CustomKeys?.Contains(baseKey) ?? false)
                        found = true;
            }

            // Else, just add it.
            if (!found)
                customBindings.Add(binding);
        }

        /// <summary>
        /// Unbinds the key from the custom bindings list
        /// </summary>
        /// <param name="cki">Key information to remove the binding</param>
        public static void Unbind(ConsoleKeyInfo cki)
        {
            // Get the chosen bindings
            var chosenBindings = AllBindings.Where((bindingInfo) => bindingInfo.BindMatched(cki));

            // Unbind a custom binding
            foreach (var chosenBinding in chosenBindings)
                customBindings.Remove(chosenBinding);
        }

        /// <summary>
        /// Overrides the binding using a console key info instance
        /// </summary>
        /// <param name="sourceCki">Source console key info to search for</param>
        /// <param name="targetCki">Target console key info to override the base bindings defined by <see cref="BaseBinding.CustomKeys"/></param>
        public static void Override(ConsoleKeyInfo sourceCki, ConsoleKeyInfo targetCki)
        {
            // Check to see if the target key is already used
            var chosenBindings = AllBindings.Where((bindingInfo) => bindingInfo.BindMatched(targetCki));
            if (chosenBindings.Any())
                return;

            // Override the binding
            foreach (var binding in AllBindings)
            {
                // Use the base bind matching to detect a binding
                if (!binding.BaseBindMatched(sourceCki))
                    continue;

                // Add this key to the override list
                if (binding.CustomKeys is not null && binding.IsBindingOverridable)
                    binding.CustomKeys.Add(targetCki);
            }
        }

        /// <summary>
        /// Removes the binding override using a console key info instance
        /// </summary>
        /// <param name="sourceCki">Source console key info to search for</param>
        /// <param name="targetCki">Target console key info to remove an override as defined in <see cref="BaseBinding.CustomKeys"/></param>
        public static void RemoveOverride(ConsoleKeyInfo sourceCki, ConsoleKeyInfo targetCki)
        {
            // Check to see if the target key is already used
            var chosenBindings = AllBindings.Where((bindingInfo) => bindingInfo.BindMatched(targetCki));
            if (!chosenBindings.Any())
                return;

            // Override the binding
            foreach (var binding in AllBindings)
            {
                // Use the base bind matching to detect a binding
                if (!binding.BaseBindMatched(sourceCki))
                    continue;

                // Add this key to the override list
                if (binding.CustomKeys is not null && binding.IsBindingOverridable)
                    binding.CustomKeys.Remove(targetCki);
            }
        }

        internal static void Execute(TermReaderState state)
        {
            // Some variables
            string oldInput = state.CurrentText.ToString();
            bool addToUndo = false;

            // Get the chosen bindings
            var chosenBindings = AllBindings.Where((bindingInfo) => bindingInfo.BindMatched(state.pressedKey));
            bool clearArgumentNumber = false;

            // Execute the commands based on them
            foreach (var chosenBinding in chosenBindings)
            {
                addToUndo = chosenBinding.AppendsChangesList;
                clearArgumentNumber = chosenBinding is not ProcessArgDigit;
                int repetitions = chosenBinding.ArgumentNumberIsRepetition ? state.ArgumentNumber : 1;
                for (int i = 0; i < repetitions; i++)
                    chosenBinding.DoAction(state);
                if (chosenBinding.ResetSuggestionsTextPos)
                    state.currentSuggestionsTextPos = -1;
                ChangeChangesList(state, oldInput, state.CurrentText.ToString(), addToUndo);
            }

            // If there are no bindings, select the "print character" action
            if (!chosenBindings.Any())
            {
                addToUndo = true;
                clearArgumentNumber = true;
                for (int i = 0; i < state.ArgumentNumber; i++)
                    fallbackBinding.DoAction(state);
                state.currentSuggestionsTextPos = -1;
                ChangeChangesList(state, oldInput, state.CurrentText.ToString(), addToUndo);
            }

            // Clear the argument number if needed
            if (clearArgumentNumber)
                state.argNumbers.Clear();
        }

        private static void ChangeChangesList(TermReaderState state, string oldInput, string newInput, bool add)
        {
            // Determine whether this execution results in a change of input and add this change to the undo list,
            // if necessary.
            if (newInput != oldInput && add)
                state.changes.Add(newInput);
        }

        internal static bool IsTerminate(ConsoleKeyInfo cki)
        {
            // Get the chosen bindings
            var chosenBindings = AllBindings.Where((bindingInfo) => bindingInfo.BindMatched(cki));

            // Return exit value in one of the bindings
            foreach (var chosenBinding in chosenBindings)
                return chosenBinding.IsExit;

            return false;
        }
    }
}
