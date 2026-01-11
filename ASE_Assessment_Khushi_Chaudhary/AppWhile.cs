using BOOSE;
using System;

namespace ASE_Assessment_Khushi_Chaudhary
{
    /// <summary>
    /// Represents a "while" loop command in the BOOSE framework.
    /// This command allows for iterative execution of a block of commands while a specified condition evaluates to true.
    /// </summary>
    public class AppWhile : While
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AppWhile"/> class.
        /// Removes restrictions on instance creation to allow flexible usage of the "while" loop in the application.
        /// </summary>
        public AppWhile()
        {
            ReduceRestrictions();
        }

        /// <summary>
        /// Overrides the restriction method to bypass any restrictions on instance creation or execution.
        /// This method is intentionally left blank to provide unrestricted functionality.
        /// </summary>
        public override void Restrictions()
        {
            // Intentionally left blank to bypass restrictions.
        }
    }
}
