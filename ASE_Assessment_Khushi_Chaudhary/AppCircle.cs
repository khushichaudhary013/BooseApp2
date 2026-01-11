using BOOSE;
using System;
using System.Diagnostics;

namespace ASE_Assessment_Khushi_Chaudhary
{
    /// <summary>
    /// Represents a command to draw a circle on a canvas within the BOOSE framework.
    /// This command allows specifying the radius of the circle and an optional fill state.
    /// </summary>
    public class AppCircle : Circle
    {
        private int radius;
        private bool fill = false;

        /// <summary>
        /// Initializes a new instance of the <see cref="AppCircle"/> class.
        /// </summary>
        public AppCircle() { }

        /// <summary>
        /// Validates the parameters passed to the circle command.
        /// Ensures that the number of parameters is either 1 (radius) or 2 (radius and fill state).
        /// </summary>
        /// <param name="parameterList">An array of parameters passed to the command.</param>
        /// <exception cref="CommandException">Thrown when the number of parameters is not 1 or 2.</exception>
        public override void CheckParameters(string[] parameterList)
        {
            Debug.Write(Paramsint);
            if (parameterList.Length < 1 || parameterList.Length > 2)
            {
                throw new CommandException("Invalid number of parameters in Circle " + this.parameterList);
            }
        }

        /// <summary>
        /// Executes the command to draw a circle on the canvas with the specified radius and fill state.
        /// If the fill parameter is provided, it determines whether the circle should be filled.
        /// </summary>
        public override void Execute()
        {
            base.Execute();
            this.radius = base.Paramsint[0];

            if (base.parameters.Length == 2)
            {
                this.fill = bool.Parse(Convert.ToString(base.Parameters[1]));
            }

            base.Canvas.Circle(this.radius, this.fill);
        }
    }
}
