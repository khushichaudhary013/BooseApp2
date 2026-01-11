using BOOSE;

namespace ASE_Assessment_Khushi_Chaudhary
{
    /// <summary>
    /// Represents a command to clear the canvas in the BOOSE framework.
    /// This command removes all drawings and resets the canvas to its blank state.
    /// </summary>
    public class AppClear : CanvasCommand
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AppClear"/> class.
        /// </summary>
        public AppClear() { }

        /// <summary>
        /// Initializes a new instance of the <see cref="AppClear"/> class with the specified canvas.
        /// </summary>
        /// <param name="c">The canvas to be cleared.</param>
        public AppClear(Canvas c) : base(c) { }

        /// <summary>
        /// Validates the parameters passed to the clear command.
        /// Ensures that the clear command does not accept any parameters.
        /// </summary>
        /// <param name="parameter">An array of parameters passed to the command.</param>
        /// <exception cref="CommandException">
        /// Thrown when the parameter list is not empty, as the clear command does not require any parameters.
        /// </exception>
        public override void CheckParameters(string[] parameter)
        {
            if (parameter.Length > 0)
            {
                throw new CommandException("Invalid number of parameters in Clear " + string.Join(", ", parameter));
            }
        }

        /// <summary>
        /// Executes the clear command to remove all content from the canvas.
        /// Invokes the <see cref="Canvas.Clear"/> method to reset the canvas to its default state.
        /// </summary>
        public override void Execute()
        {
            base.Execute();
            base.Canvas.Clear();
        }
    }
}
