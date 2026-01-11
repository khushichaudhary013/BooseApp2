using BOOSE;
using System;

namespace ASE_Assessment_Khushi_Chaudhary
{
    /// <summary>
    /// Represents a real number variable command in the BOOSE framework.
    /// This command allows defining and managing variables with real (double) values.
    /// </summary>
    public class AppReal : Real
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AppReal"/> class with the specified variable name and value.
        /// </summary>
        /// <param name="varName">The name of the real variable to be created.</param>
        /// <param name="value">The initial value assigned to the real variable.</param>
        public AppReal(string varName, double value)
        {
            Restrictions();
            this.VarName = varName;
            this.Value = value;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AppReal"/> class without parameters.
        /// Used for creating instances where variable details are assigned later.
        /// </summary>
        public AppReal()
        {
            Restrictions();
        }

        /// <summary>
        /// Applies any restrictions or validations on the instance.
        /// This method is intentionally left blank to bypass restrictions on real variable creation.
        /// </summary>
        public override void Restrictions()
        {
            // Intentionally left blank to bypass restrictions.
        }
    }
}
