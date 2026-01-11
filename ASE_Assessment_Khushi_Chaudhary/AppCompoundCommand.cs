using BOOSE;

namespace ASE_Assessment_Khushi_Chaudhary
{
    /// <summary>
    /// Represents a compound command in the BOOSE framework without restrictions on the number of instances.
    /// This class allows creating and executing compound commands with flexible restrictions.
    /// </summary>
    public class AppCompoundCommand : CompoundCommand
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AppCompoundCommand"/> class.
        /// Resets the static counter to bypass restrictions on the number of compound commands and reduces additional restrictions.
        /// </summary>
        public AppCompoundCommand()
        {
            // Reset the static counter to bypass the restriction
            ResetCompoundCommandCounter();
            ReduceRestrictions();
        }

        /// <summary>
        /// Resets the static counter tracking the number of compound commands in the parent <see cref="CompoundCommand"/> class.
        /// This method uses reflection to modify private static fields.
        /// </summary>
        private void ResetCompoundCommandCounter()
        {
            var fields = typeof(CompoundCommand).GetFields(System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);

            foreach (var field in fields)
            {
                if (field.FieldType == typeof(int)) // Target the static integer field
                {
                    field.SetValue(null, 0); // Reset its value to 0
                }
            }
        }

        /// <summary>
        /// Overrides the restriction method to bypass restrictions on compound commands.
        /// This ensures unrestricted creation and execution of compound commands.
        /// </summary>
        public override void Restrictions()
        {
            // Intentionally left blank to bypass restrictions.
        }

        /// <summary>
        /// Validates the parameters for the compound command.
        /// Ensures that the parameters meet the requirements of the base class.
        /// </summary>
        /// <param name="parameter">An array of parameters to validate.</param>
        public override void CheckParameters(string[] parameter)
        {
            // Optionally, add custom parameter validation logic here
            base.CheckParameters(parameter);
        }

        /// <summary>
        /// Compiles the compound command to prepare it for execution.
        /// This step validates the logic and ensures the command is ready for runtime execution.
        /// </summary>
        public override void Compile()
        {
            base.Compile();
        }
    }
}
