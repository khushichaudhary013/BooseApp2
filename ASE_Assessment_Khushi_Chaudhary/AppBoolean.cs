using BOOSE;
using System;

namespace ASE_Assessment_Khushi_Chaudhary
{
    /// <summary>
    /// Represents a specialized boolean class that integrates with the BOOSE framework.
    /// This class extends the <see cref="BOOSE.Boolean"/> class and removes restrictions on instance creation.
    /// </summary>
    public class AppBoolean : BOOSE.Boolean
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AppBoolean"/> class with the specified variable name and initial value.
        /// </summary>
        /// <param name="varName">The name of the boolean variable.</param>
        /// <param name="value">The initial value assigned to the boolean variable.</param>
        public AppBoolean(string varName, bool value)
        {
            this.VarName = varName;
            this.BoolValue = value;
        }

        /// <summary>
        /// Overrides the restriction method to bypass restrictions on instance creation.
        /// This ensures that <see cref="AppBoolean"/> instances can be created without limitations.
        /// </summary>
        public override void Restrictions()
        {
            // Intentionally left blank to bypass restriction logic
        }
    }
}
