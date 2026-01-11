using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;
using BOOSE;

namespace ASE_Assessment_Khushi_Chaudhary
{
    /// <summary>
    /// Main form of the application, provides the user interface for interacting with the canvas and executing drawing commands.
    /// </summary>
    public partial class Form1 : Form
    {
        private ICanvas myCanvas; // Singleton instance
        private AppCommandFactory Factory;
        private AppStoredProgram Program;
        private AppParser AppParser;

        /// <summary>
        /// Initializes a new instance of the <see cref="Form1"/> class.
        /// Sets up the canvas, command factory, stored program, and parser for application functionalities.
        /// </summary>
        public Form1()
        {
            InitializeComponent();
            Debug.Write(AboutBOOSE.about());
            WriteLog("BOOSE Library Information:");
            WriteLog(AboutBOOSE.about());

            // Retrieve the Singleton instance of AppCanvas
            myCanvas = AppCanvas.GetInstance();
            WriteLog("Canvas initialized using Singleton.");

            Factory = new AppCommandFactory();
            Program = new AppStoredProgram(myCanvas);
            AppParser = new AppParser(Factory, Program);
            WriteLog("Form is ready with default status.");
        }

        /// <summary>
        /// Logs a message to the debug console and appends it to the LogWindow.
        /// </summary>
        /// <param name="message">The message to be logged.</param>
        public static void WriteLog(string message)
        {
            if (LogWindow.InvokeRequired)
            {
                LogWindow.Invoke(new Action(() =>
                {
                    LogWindow.AppendText(message + Environment.NewLine);
                }));
            }
            else
            {
                LogWindow.AppendText(message + Environment.NewLine);
            }

            Debug.WriteLine(message);
        }

        /// <summary>
        /// Handles the <see cref="Paint"/> event of the OutputWindow.
        /// This method refreshes and redraws the canvas display.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="PaintEventArgs"/> instance containing event data.</param>
        private void OutputWindow_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Bitmap b = (Bitmap)myCanvas.getBitmap();
            g.DrawImageUnscaled(b, 0, 0);
            WriteLog("Canvas output refreshed.");
        }

        /// <summary>
        /// Executes the program provided in the ProgramWindow text when the Run button is clicked.
        /// Parses the commands, updates the canvas, and handles any errors encountered during execution.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        public void RunBut_Click(object sender, EventArgs e)
        {
            WriteLog("Run button clicked. Executing program...");
            string runtimeError = "";
            string syntaxError = "";
            string ProgramText = ProgramWindow.Text;
            WriteLog($"Program Text: \n{ProgramText}");

            try
            {
                Program.ResetProgram();

                AppParser.ParseProgram(ProgramText);
                Program.Run();
                myCanvas.PenColour = Color.Black;
                WriteLog("Program executed successfully.");
                Refresh();
            }
            catch (Exception ex) when (
                ex is CanvasException
                || ex is StoredProgramException
                || ex is FactoryException
                || ex is ParserException
                || ex is CommandException
                || ex is BOOSEException)
            {
                WriteLog("Parser Error: " + ex.Message);
            }
            catch (Exception ex) when (
                ex is RestrictionException ||
                ex is VarException ||
                ex is FormatException)
            {
                WriteLog("Restriction Error: " + ex.Message);
            }
            catch (Exception ex)
            {
                WriteLog("Unhandled Error: " + ex.Message);
            }

            string error = "";

            if (!string.IsNullOrEmpty(runtimeError))
            {
                error += runtimeError;
            }
            if (!string.IsNullOrEmpty(syntaxError))
            {
                error += syntaxError;
            }

            if (!string.IsNullOrEmpty(error))
            {
                LogWindow.Text = error;
            }
        }

        /// <summary>
        /// Allows the user to load an image file onto the canvas using an OpenFileDialog.
        /// </summary>
        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog { Filter = "Image Files|*.jpeg;*.jpg;*.png;*.bmp" })
            {
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        Bitmap loadedBitmap = new Bitmap(openFileDialog.FileName);
                        Bitmap canvasBitmap = (Bitmap)myCanvas.getBitmap();

                        using (Graphics g = Graphics.FromImage(canvasBitmap))
                        {
                            g.DrawImage(loadedBitmap, 0, 0, canvasBitmap.Width, canvasBitmap.Height);
                        }
                        OutputWindow.Image = canvasBitmap;

                        MessageBox.Show("Image loaded successfully onto the canvas!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        LogWindow.Text = $"Failed to load or display image: {ex.Message}";
                    }
                }
            }
        }

        /// <summary>
        /// Allows the user to save the current canvas as an image file using a SaveFileDialog.
        /// </summary>
        private void saveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Bitmap bitmap = (Bitmap)myCanvas.getBitmap();

            using (SaveFileDialog saveFileDialog = new SaveFileDialog { Filter = "JPEG Image|*.jpeg|PNG Image|*.png" })
            {
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        ImageFormat format;

                        if (saveFileDialog.FilterIndex == 1)
                        {
                            format = ImageFormat.Jpeg;
                        }
                        else
                        {
                            format = ImageFormat.Png;
                        }

                        bitmap.Save(saveFileDialog.FileName, format);
                        MessageBox.Show("Image saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        LogWindow.Text = $"Failed to save image: {ex.Message}";
                    }
                }
            }
        }

        /// <summary>
        /// Displays a help dialog box with available drawing commands for user guidance.
        /// </summary>
        private void helpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string help = "Drawing Commands \n\n" +
                "Circle: circle 50 / circle 50,true\n" +
                "Rectangle: rect 20,40 / rect 20,40,true\n" +
                "Triangle: tri 80,90 / tri 80,90,true\n" +
                "Write text: write hello world!";
            MessageBox.Show(help, "Help", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
        }

        /// <summary>
        /// Prompts the user with a confirmation dialog before closing the application.
        /// </summary>
        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult dialog = MessageBox.Show("Are you sure you want to close the window?", "Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Stop);
            if (dialog == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
