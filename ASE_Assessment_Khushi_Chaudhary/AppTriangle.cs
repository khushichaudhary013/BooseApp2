using BOOSE;
using System;

namespace ASE_Assessment_Khushi_Chaudhary
{
    /// <summary>
    /// Represents a command to draw a triangle on a canvas in the BOOSE framework.
    /// The triangle can be drawn with specified height, width, and an optional fill option.
    /// </summary>
    public class AppTriangle : CommandTwoParameters
    {
        private int height;
        private int width;
        private bool fill = false;

        /// <summary>
        /// Initializes a new instance of the <see cref="AppTriangle"/> class with default values.
        /// </summary>
        public AppTriangle() { }

        /// <summary>
        /// Initializes a new instance of the <see cref="AppTriangle"/> class with the specified canvas, height, and width.
        /// </summary>
        /// <param name="c">The canvas on which the triangle will be drawn.</param>
        /// <param name="height">The height of the triangle.</param>
        /// <param name="width">The width of the triangle.</param>
        public AppTriangle(Canvas c, int height, int width) : base(c)
        {
            this.height = height;
            this.width = width;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AppTriangle"/> class with the specified canvas, height, width, and fill option.
        /// </summary>
        /// <param name="c">The canvas on which the triangle will be drawn.</param>
        /// <param name="height">The height of the triangle.</param>
        /// <param name="width">The width of the triangle.</param>
        /// <param name="fill">A boolean value determining whether the triangle should be filled.</param>
        public AppTriangle(Canvas c, int height, int width, bool fill) : base(c)
        {
            this.height = height;
            this.width = width;
            this.fill = fill;
        }

        /// <summary>
        /// Validates the number of parameters passed to the triangle command.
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
                throw new CommandException("Invalid number of parameters in Tri " + this.parameterList);
            }
        }

        /// <summary>
        /// Executes the command to draw a triangle on the canvas with the specified dimensions and fill option.
        /// Retrieves and parses parameters, and invokes the appropriate triangle-drawing method on the canvas.
        /// </summary>
        public override void Execute()
        {
            base.Execute();

            this.height = base.Paramsint[0];
            this.width = base.Paramsint[1];
            if (base.parameters.Length == 3)
            {
                this.fill = bool.Parse(Convert.ToString(base.parameters[2]));
            }

            if (base.canvas is AppCanvas myCanvas)
            {
                // Uses the AppCanvas implementation to draw a triangle with fill support.
                myCanvas.Tri(this.width, this.height, this.fill);
            }
            else
            {
                // Fallback to the base canvas implementation without fill support.
                base.canvas.Tri(this.width, this.height);
            }
        }
    }
}
