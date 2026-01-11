using BOOSE;
using System;

namespace ASE_Assessment_Khushi_Chaudhary
{
    /// <summary>
    /// Represents a command to draw a rectangle on the canvas in the BOOSE framework.
    /// The rectangle can be drawn with specified dimensions and an optional fill state.
    /// </summary>
    public class AppRect : Rect
    {
        private int height;
        private int width;
        private bool fill = false;

        /// <summary>
        /// Initializes a new instance of the <see cref="AppRect"/> class with default values.
        /// </summary>
        public AppRect() { }

        /// <summary>
        /// Validates the number of parameters passed to the rectangle command.
        /// Ensures that the correct number of parameters (2 or 3) is provided.
        /// </summary>
        /// <param name="parameterList">An array of parameters passed to the command.</param>
        /// <exception cref="CommandException">
        /// Thrown when the number of parameters is not 2 or 3.
        /// </exception>
        public override void CheckParameters(string[] parameterList)
        {
            if (parameterList.Length < 2 || parameterList.Length > 3)
            {
                throw new CommandException("Invalid number of parameters in Rect " + this.parameterList);
            }
        }

        /// <summary>
        /// Executes the command to draw a rectangle on the canvas with the specified width, height, and optional fill state.
        /// Parses parameters and invokes the <see cref="Canvas.Rect"/> method to render the rectangle.
        /// </summary>
        public override void Execute()
        {
            base.Execute();
            this.width = base.Paramsint[0];
            this.height = base.Paramsint[1];

            // Check if the fill parameter is provided.
            if (base.parameters.Length == 3)
            {
                this.fill = bool.Parse(Convert.ToString(base.Parameters[2]));
            }

            // Draw the rectangle on the canvas.
            base.Canvas.Rect(this.width, this.height, this.fill);
        }
    }
}
