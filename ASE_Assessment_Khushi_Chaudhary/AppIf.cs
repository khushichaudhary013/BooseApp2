using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BOOSE;

namespace ASE_Assessment_Khushi_Chaudhary
{
    /// <summary>
    /// Represents the "if" conditional command in the BOOSE framework.
    /// This command allows conditional execution of code blocks based on boolean expressions.
    /// </summary>
    public class AppIf : If
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AppIf"/> class.
        /// Removes restrictions to allow flexible creation and usage of "if" commands.
        /// </summary>
        public AppIf()
        {
            ReduceRestrictions();
        }

        /// <summary>
        /// Overrides the restriction method to bypass any restrictions on the "if" command.
        /// This allows unrestricted creation and execution of "if" conditions.
        /// </summary>
        public override void Restrictions()
        {
            // Intentionally left blank to bypass restrictions.
        }
    }
}
