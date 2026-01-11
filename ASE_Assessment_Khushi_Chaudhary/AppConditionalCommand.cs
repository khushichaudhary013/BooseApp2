using System;
using BOOSE;

namespace ASE_Assessment_Khushi_Chaudhary
{
    /// <summary>
    /// Represents a conditional command in the BOOSE framework.
    /// This command validates, compiles, and manages execution flow for conditional constructs like "if", "while", "for", and methods.
    /// </summary>
    public class AppConditionalCommand : ConditionalCommand
    {
        // Field to store the corresponding conditional command.
        private ConditionalCommand correspondingCommand;

        /// <summary>
        /// Gets or sets the corresponding conditional command associated with this instance.
        /// </summary>
        public ConditionalCommand CorrespondingCommand
        {
            get { return correspondingCommand; }
            set { correspondingCommand = value; }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AppConditionalCommand"/> class without instance restrictions.
        /// </summary>
        public AppConditionalCommand()
        {
            // No restriction logic here. The instance count check is removed.
        }

        /// <summary>
        /// Validates the parameters passed to the conditional command.
        /// Ensures that the correct number of parameters is provided and that they contain valid keywords.
        /// </summary>
        /// <param name="parameters">An array of parameters to validate.</param>
        /// <exception cref="CommandException">
        /// Thrown when the number of parameters is not exactly one or when the parameter content is invalid.
        /// </exception>
        public override void CheckParameters(string[] parameters)
        {
            if (parameters.Length != 1) // Ensure only one parameter is passed.
            {
                throw new CommandException("Invalid number of parameters. Exactly one parameter is required.");
            }

            string parameter = parameters[0];

            // Validate the parameter content to ensure it contains an expected keyword.
            if (!parameter.Contains("ifEnd") &&
                !parameter.Contains("whileEnd") &&
                !parameter.Contains("forEnd") &&
                !parameter.Contains("methodEnd"))
            {
                throw new CommandException("Invalid parameter content. Expected an 'end' marker for a corresponding command.");
            }
        }

        /// <summary>
        /// Compiles the conditional command to prepare it for execution.
        /// This step validates the logic and ensures the command is ready for runtime execution.
        /// </summary>
        public override void Compile()
        {
            base.Compile();
        }
    }
}
