using BOOSE;
using System;

namespace ASE_Assessment_Khushi_Chaudhary
{
    /// <summary>
    /// Represents an integer variable command in the BOOSE framework.
    /// This command allows defining and managing variables with integer values.
    /// </summary>
    public class AppInt : Int
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AppInt"/> class with the specified variable name and initial value.
        /// </summary>
        /// <param name="varName">The name of the integer variable to be created.</param>
        /// <param name="value">The initial value assigned to the integer variable.</param>
        public AppInt(string varName, int value)
        {
            Restrictions();
            this.VarName = varName;
            this.Value = value;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AppInt"/> class without parameters.
        /// Used for creating instances where variable details are assigned later.
        /// </summary>
        public AppInt()
        {
            Restrictions();
        }

        /// <summary>
        /// Applies any restrictions or validations on the integer variable.
        /// This method is intentionally left blank to bypass restrictions on integer variable creation.
        /// </summary>
        public override void Restrictions()
        {
            // Intentionally left blank to bypass restrictions.
        }
    }
}
