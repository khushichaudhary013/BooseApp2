using BOOSE;
using System;

namespace ASE_Assessment_Khushi_Chaudhary
{
    /// <summary>
    /// Represents the "else" conditional command in the BOOSE framework.
    /// This command provides an alternative block of code to execute when the "if" condition evaluates to false.
    /// </summary>
    public class AppElse : Else
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AppElse"/> class.
        /// Reduces restrictions to allow flexible use of the "else" command.
        /// </summary>
        public AppElse()
        {
            ReduceRestrictions();
        }

        /// <summary>
        /// Overrides the restriction method to bypass any restrictions on the "else" command.
        /// This ensures unrestricted creation and execution of "else" blocks.
        /// </summary>
        public override void Restrictions()
        {
            // Intentionally left blank to bypass restrictions.
        }
    }
}
