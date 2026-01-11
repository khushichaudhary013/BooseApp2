using BOOSE;
using System;

namespace ASE_Assessment_Khushi_Chaudhary
{
    /// <summary>
    /// Represents the "for" loop command in the BOOSE framework.
    /// This command facilitates iteration over a range or a set of values, enabling repetitive execution of code blocks.
    /// </summary>
    public class AppFor : For
    {
        /// <summary>
        /// Overrides the restriction method to bypass any restrictions on the "for" loop command.
        /// This allows unrestricted creation and usage of "for" loops.
        /// </summary>
        public override void Restrictions()
        {
            // Intentionally left blank to bypass restrictions.
        }
    }
}
