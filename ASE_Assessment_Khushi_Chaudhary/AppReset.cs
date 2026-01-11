using BOOSE;
using System;

namespace ASE_Assessment_Khushi_Chaudhary
{
    /// <summary>
    /// Represents a command to reset the canvas in the BOOSE framework.
    /// This command clears all drawings and resets the canvas to its initial state.
    /// </summary>
    public class AppReset : CanvasCommand
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AppReset"/> class with no associated canvas.
        /// </summary>
        public AppReset() { }

        /// <summary>
        /// Initializes a new instance of the <see cref="AppReset"/> class with the specified canvas.
        /// </summary>
        /// <param name="c">The canvas to be reset.</param>
        public AppReset(Canvas c) : base(c) { }

        /// <summary>
        /// Validates the number of parameters passed to the reset command.
        /// Ensures that the reset command does not accept any parameters.
        /// </summary>
        /// <param name="parameter">An array of parameters passed to the command.</param>
        /// <exception cref="CommandException">
        /// Thrown when the parameter list is not empty, as the reset command does not require any parameters.
        /// </exception>
        public override void CheckParameters(string[] parameter)
        {
            if (parameterList.Length > 0)
            {
                throw new CommandException("Invalid number of parameters in Reset " + this.parameterList);
            }
        }

        /// <summary>
        /// Executes the reset command to clear the canvas.
        /// Resets the canvas to its default state by invoking the <see cref="Canvas.Reset"/> method.
        /// </summary>
        public override void Execute()
        {
            base.Execute();
            base.Canvas.Reset();
        }
    }
}
