using BOOSE;
using System;
using System.Reflection;

namespace ASE_Assessment_Khushi_Chaudhary
{
    /// <summary>
    /// Represents a method command in the BOOSE framework with no variable limit restriction.
    /// This class enables defining, compiling, and executing methods while bypassing variable count restrictions.
    /// </summary>
    public class AppMethod : Method
    {
        private string _type;
        private string _methodName;
        private string[] _localVariables;

        /// <summary>
        /// Initializes a new instance of the <see cref="AppMethod"/> class.
        /// Resets the static variable counter to remove variable count restrictions and reduces additional restrictions.
        /// </summary>
        public AppMethod()
        {
            // Reset the static variable counter to bypass the restriction
            ResetVariableCount();
            ReduceRestrictions();
        }

        /// <summary>
        /// Resets the static counter that tracks the variable limit in the parent <see cref="Method"/> class.
        /// This allows for unlimited variable definitions.
        /// </summary>
        private void ResetVariableCount()
        {
            // Use reflection to reset the static variable count in the parent Method class
            var fields = typeof(Method).GetFields(BindingFlags.NonPublic | BindingFlags.Static);

            foreach (var field in fields)
            {
                if (field.FieldType == typeof(int)) // Target the integer field
                {
                    field.SetValue(null, 0); // Reset its value
                }
            }
        }

        /// <summary>
        /// Applies restrictions or validations on the method.
        /// This method is intentionally left blank to bypass restrictions.
        /// </summary>
        public override void Restrictions()
        {
            // Intentionally left blank
        }

        /// <summary>
        /// Compiles the method and parses its parameters and local variable definitions.
        /// Validates the method's syntax and prepares it for execution.
        /// </summary>
        /// <exception cref="CommandException">
        /// Thrown when the method definition has insufficient parameters or invalid variable definitions.
        /// </exception>
        public override void Compile()
        {
            base.Compile();

            string[] parameterList = base.ParameterList.Split(' ');
            if (parameterList.Length < 3)
            {
                throw new CommandException("Invalid method definition: Not enough parameters.");
            }

            _type = parameterList[0];
            _methodName = parameterList[1];
            string concatenatedParameters = "";

            for (int i = 2; i < parameterList.Length; i++)
            {
                concatenatedParameters += parameterList[i] + " ";
            }

            string[] variables = concatenatedParameters.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            _localVariables = new string[variables.Length];

            for (int i = 0; i < variables.Length; i++)
            {
                _localVariables[i] = variables[i].Trim();

                string[] variableParts = _localVariables[i].Split(' ');
                if (variableParts.Length < 2)
                {
                    throw new CommandException("Invalid variable definition: Each variable must have a type and name.");
                }

                _localVariables[i] = variableParts[0] + " " + variableParts[1];
            }
        }

        /// <summary>
        /// Executes the method by updating the program counter and adding the compiled method to the stored program.
        /// </summary>
        public override void Execute()
        {
            base.Program.PC = endLineNumber; // Set the program counter to the end of the method
            base.Program.AddMethod(this);    // Add the compiled method to the program
        }

        /// <summary>
        /// Gets the type of the method (e.g., return type).
        /// </summary>
        /// <returns>The type of the method as a string.</returns>
        public string GetType() => _type;

        /// <summary>
        /// Gets the name of the method.
        /// </summary>
        /// <returns>The name of the method as a string.</returns>
        public string GetMethodName() => _methodName;

        /// <summary>
        /// Gets the local variables defined within the method.
        /// </summary>
        /// <returns>An array of strings representing the local variables.</returns>
        public string[] GetLocalVariables() => _localVariables;
    }
}
