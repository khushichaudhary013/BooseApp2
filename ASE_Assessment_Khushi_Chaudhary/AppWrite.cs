using BOOSE;
using System;

namespace ASE_Assessment_Khushi_Chaudhary
{
    /// <summary>
    /// Represents a write command in the BOOSE framework, allowing text or evaluated expressions to be written on a canvas.
    /// Supports text concatenation and evaluation of expressions.
    /// </summary>
    public class AppWrite : CommandOneParameter
    {
        private string text;

        /// <summary>
        /// Initializes a new instance of the <see cref="AppWrite"/> class with default values.
        /// </summary>
        public AppWrite() { }

        /// <summary>
        /// Initializes a new instance of the <see cref="AppWrite"/> class with the specified canvas and text to be written.
        /// </summary>
        /// <param name="c">The canvas on which the text will be written.</param>
        /// <param name="text">The text to be written on the canvas. Defaults to an empty string.</param>
        public AppWrite(Canvas c, string text = "") : base(c)
        {
            this.text = text;
        }

        /// <summary>
        /// Executes the command to write the specified text on the canvas.
        /// Handles string concatenation and evaluates expressions when applicable.
        /// </summary>
        public override void Execute()
        {
            this.text = base.parameterList;

            // Process the text to handle concatenation and evaluation.
            string result = ProcessText(text);

            // Write the processed text to the canvas.
            base.Canvas.WriteText(result);
        }

        /// <summary>
        /// Processes the input text, handling concatenation of strings and evaluation of expressions.
        /// </summary>
        /// <param name="text">The input text to process.</param>
        /// <returns>The processed string after concatenation and evaluation.</returns>
        private string ProcessText(string text)
        {
            string result = "";

            if (text.Contains("+"))
            {
                // Split the input text into parts using the '+' operator.
                var parts = text.Split('+');
                foreach (var part in parts)
                {
                    string trimmedPart = part.Trim();

                    // If the part is not enclosed in quotes, evaluate it as an expression.
                    if (!trimmedPart.Contains("\""))
                    {
                        trimmedPart = Program.EvaluateExpression(trimmedPart); // Assuming Program has EvaluateExpression.
                    }

                    // If the part is a quoted string, remove the quotes and concatenate.
                    if (trimmedPart.StartsWith("\"") && trimmedPart.EndsWith("\""))
                    {
                        result += trimmedPart.Trim('"'); // Remove quotes and concatenate.
                    }
                    else if (double.TryParse(trimmedPart, out double numericValue))
                    {
                        result += numericValue.ToString(); // Concatenate numeric values.
                    }
                    else
                    {
                        result += "?"; // Default output for unhandled cases.
                    }
                }
            }
            else
            {
                // If no '+' operator is present, evaluate the entire text as a single expression.
                result = Program.EvaluateExpression(text);
            }

            return result;
        }
    }
}
