using BOOSE;

namespace ASE_Assessment_Khushi_Chaudhary
{
    /// <summary>
    /// Represents a command to write the AboutBOOSE text on the canvas.
    /// This command uses the BOOSE framework's <see cref="AboutBOOSE.about"/> method to generate the text.
    /// </summary>
    public class AppAboutBOOSE : CanvasCommand
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AppAboutBOOSE"/> class with default values.
        /// </summary>
        public AppAboutBOOSE() { }

        /// <summary>
        /// Initializes a new instance of the <see cref="AppAboutBOOSE"/> class with the specified canvas.
        /// </summary>
        /// <param name="c">The canvas where the AboutBOOSE text will be written.</param>
        public AppAboutBOOSE(Canvas c) : base(c) { }

        /// <summary>
        /// Validates the parameters passed to the About BOOSE command.
        /// Ensures that the command does not accept any parameters.
        /// </summary>
        /// <param name="parameterList">An array of parameters passed to the command.</param>
        /// <exception cref="CommandException">Thrown when the number of parameters is not 0.</exception>
        public override void CheckParameters(string[] parameterList)
        {
            if (parameterList.Length != 0)
            {
                throw new CommandException("Invalid number of parameters in About BOOSE command: " + string.Join(", ", parameterList));
            }
        }

        /// <summary>
        /// Executes the command to write the AboutBOOSE text on the specified canvas.
        /// Calls the <see cref="AboutBOOSE.about"/> method to retrieve the text and writes it using the canvas.
        /// </summary>
        public override void Execute()
        {
            base.Execute();
            base.canvas.WriteText(AboutBOOSE.about());
        }
    }
}
