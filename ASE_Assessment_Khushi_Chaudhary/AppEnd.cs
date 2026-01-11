using BOOSE;
using System;

namespace ASE_Assessment_Khushi_Chaudhary
{
    /// <summary>
    /// Represents the "end" command in the BOOSE framework.
    /// This command marks the termination of conditional or loop constructs, such as "if", "while", and "for".
    /// It also manages corresponding logic for methods and ensures proper control flow.
    /// </summary>
    public class AppEnd : End
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AppEnd"/> class.
        /// Reduces restrictions to allow flexible use of the "end" command.
        /// </summary>
        public AppEnd()
        {
            ReduceRestrictions();
        }

        /// <summary>
        /// Overrides the restriction method to bypass restrictions on the "end" command.
        /// </summary>
        public override void Restrictions()
        {
            // Intentionally left blank to bypass restrictions.
        }

        /// <summary>
        /// Compiles the "end" command by associating it with its corresponding command (e.g., "if", "while", "for").
        /// Validates syntax and updates line numbers for proper execution.
        /// </summary>
        /// <exception cref="CommandException">
        /// Thrown when there is a mismatch between the "end" command and its corresponding construct.
        /// </exception>
        public override void Compile()
        {
            // Pop the corresponding command (e.g., If, While, For) from the program stack.
            base.CorrespondingCommand = base.Program.Pop();

            // Validate the corresponding command type and its parameters.
            if (base.CorrespondingCommand is AppIf && !base.ParameterList.Contains("if"))
            {
                throw new CommandException("Invalid syntax: Expected 'ifEnd' for If command.");
            }

            if (base.CorrespondingCommand is AppWhile && !base.ParameterList.Contains("while"))
            {
                throw new CommandException("Invalid syntax: Expected 'whileEnd' for While command.");
            }

            if (base.CorrespondingCommand is For && !base.ParameterList.Contains("for"))
            {
                throw new CommandException("Invalid syntax: Expected 'forEnd' for For command.");
            }

            // Set the current line number and update the end line number of the corresponding command.
            base.LineNumber = base.Program.Count;
            base.CorrespondingCommand.EndLineNumber = base.LineNumber;
        }

        /// <summary>
        /// Executes the "end" command during runtime.
        /// Handles control flow logic for loops ("while", "for") and methods.
        /// </summary>
        /// <exception cref="CommandException">
        /// Thrown when loop control variables are invalid or loop conditions are unsatisfiable.
        /// </exception>
        public override void Execute()
        {
            // Handle While loop: Jump back to the beginning of the loop.
            if (base.CorrespondingCommand is AppWhile)
            {
                base.Program.PC = base.CorrespondingCommand.LineNumber - 1;
            }
            // Handle For loop: Update the loop control variable and evaluate loop conditions.
            else if (base.CorrespondingCommand is For)
            {
                For forLoop = (For)base.CorrespondingCommand;
                Evaluation loopControlVariable = forLoop.LoopControlV;

                // Increment the loop control variable by the step value.
                int updatedValue = loopControlVariable.Value + forLoop.Step;

                // Ensure the loop control variable exists in the program.
                if (!base.Program.VariableExists(loopControlVariable.VarName))
                {
                    throw new CommandException("Loop control variable does not exist.");
                }

                // Update the loop control variable in the program.
                base.Program.UpdateVariable(loopControlVariable.VarName, updatedValue);

                // Validate loop conditions to prevent infinite loops.
                if ((forLoop.From > forLoop.To && forLoop.Step >= 0) ||
                    (forLoop.From < forLoop.To && forLoop.Step <= 0))
                {
                    throw new CommandException("Invalid loop step: Loop will not terminate.");
                }

                // Continue the loop if conditions are met.
                if ((updatedValue < forLoop.To && forLoop.Step > 0) ||
                    (updatedValue > forLoop.To && forLoop.Step < 0))
                {
                    base.Program.PC = base.CorrespondingCommand.LineNumber;
                }
            }
            // Handle Method: Return to the method's return line.
            else if (base.CorrespondingCommand is Method)
            {
                base.Program.PC = base.CorrespondingCommand.ReturnLineNumber;
            }
        }
    }
}
