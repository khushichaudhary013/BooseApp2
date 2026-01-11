using System.Drawing;

namespace BOOSE
{
    /// <summary>
    /// Provides functionality for drawing shapes, writing text, and manipulating a canvas in the BOOSE framework.
    /// </summary>
    public class AppCanvas : ICanvas
    {
        private static AppCanvas instance; // Singleton instance
        private int xPos, yPos; // Pen position when drawing
        private int XCanvasSize, YCanvasSize;
        private Color penColour;
        private int penSize = 5;
        private Pen Pen;
        private Bitmap bm;
        private Graphics g;

        private const int XSIZE = 640; // Default width of the canvas
        private const int YSIZE = 480; // Default height of the canvas

        /// <summary>
        /// Initializes a new instance of the <see cref="AppCanvas"/> class with default dimensions and settings.
        /// </summary>
        public AppCanvas()
        {
            Set(XSIZE, YSIZE);
            penColour = Color.Black;
            Pen = new Pen(penColour, penSize);
        }
        /// <summary>
        /// Provides a global access point to the single instance of the <see cref="AppCanvas"/> class.
        /// </summary>
        /// <returns>The singleton instance of <see cref="AppCanvas"/>.</returns>
        public static AppCanvas GetInstance()
        {
            if (instance == null)
            {
                instance = new AppCanvas();
            }
            return instance;
        }
        /// <summary>
        /// Gets or sets the current x-coordinate of the pen.
        /// </summary>
        public int Xpos
        {
            get { return xPos; }
            set { xPos = value; }
        }

        /// <summary>
        /// Gets or sets the current y-coordinate of the pen.
        /// </summary>
        public int Ypos
        {
            get { return yPos; }
            set { yPos = value; }
        }

        /// <summary>
        /// Gets or sets the current color of the pen.
        /// </summary>
        public object PenColour
        {
            get { return penColour; }
            set { penColour = (Color)value; }
        }

        /// <summary>
        /// Sets the canvas size and initializes the graphics object.
        /// </summary>
        /// <param name="width">The width of the canvas. Must be positive.</param>
        /// <param name="height">The height of the canvas. Must be positive.</param>
        /// <exception cref="CanvasException">Thrown if the width or height is less than or equal to zero.</exception>
        public void Set(int width, int height)
        {
            if (width <= 0 || height <= 0)
                throw new CanvasException("Invalid canvas size. Width and height must be positive.");

            XCanvasSize = width;
            YCanvasSize = height;
            bm = new Bitmap(width, height);
            g = Graphics.FromImage(bm);
            Clear();
        }

        /// <summary>
        /// Sets the color of the pen using RGB values.
        /// </summary>
        /// <param name="red">The red component (0-255).</param>
        /// <param name="green">The green component (0-255).</param>
        /// <param name="blue">The blue component (0-255).</param>
        /// <exception cref="CanvasException">Thrown if any color component is outside the range 0-255.</exception>
        public void SetColour(int red, int green, int blue)
        {
            if (red < 0 || red > 255 || green < 0 || green > 255 || blue < 0 || blue > 255)
                throw new CanvasException($"Invalid colour values: ({red}, {green}, {blue})");

            penColour = Color.FromArgb(red, green, blue);
            Pen = new Pen(penColour, penSize);
        }

        /// <summary>
        /// Moves the pen to the specified position on the canvas.
        /// </summary>
        /// <param name="x">The x-coordinate to move to. Must be within canvas boundaries.</param>
        /// <param name="y">The y-coordinate to move to. Must be within canvas boundaries.</param>
        /// <exception cref="CanvasException">Thrown if the position is outside the canvas boundaries.</exception>
        public void MoveTo(int x, int y)
        {
            if (x < 0 || x > XCanvasSize || y < 0 || y > YCanvasSize)
                throw new CanvasException($"Invalid position: ({x}, {y})");

            xPos = x;
            yPos = y;
        }

        /// <summary>
        /// Draws a line from the current pen position to the specified position.
        /// </summary>
        /// <param name="x">The x-coordinate of the end position. Must be within canvas boundaries.</param>
        /// <param name="y">The y-coordinate of the end position. Must be within canvas boundaries.</param>
        /// <exception cref="CanvasException">Thrown if the position is outside the canvas boundaries.</exception>
        public void DrawTo(int x, int y)
        {
            if (x < 0 || x > XCanvasSize || y < 0 || y > YCanvasSize)
                throw new CanvasException($"Invalid position: ({x}, {y})");

            if (g != null)
            {
                g.DrawLine(Pen, xPos, yPos, x, y);
                xPos = x;
                yPos = y;
            }
        }

        /// <summary>
        /// Clears the canvas, resetting it to a white background.
        /// </summary>
        public void Clear()
        {
            if (g != null)
                g.Clear(Color.White);
        }

        /// <summary>
        /// Resets the canvas to its default size and settings.
        /// </summary>
        public void Reset()
        {
            Set(XSIZE, YSIZE);
            penColour = Color.Black;
            Pen = new Pen(penColour, penSize);
            xPos = yPos = 0;
        }

        /// <summary>
        /// Draws a circle at the current pen position.
        /// </summary>
        /// <param name="radius">The radius of the circle. Must be positive.</param>
        /// <param name="filled">Whether the circle should be filled.</param>
        /// <exception cref="CanvasException">Thrown if the radius is less than or equal to zero.</exception>
        public void Circle(int radius, bool filled)
        {
            if (radius <= 0)
                throw new CanvasException($"Invalid radius: {radius}");

            if (g != null)
            {
                if (filled)
                {
                    using var brush = new SolidBrush(penColour);
                    g.FillEllipse(brush, xPos - radius, yPos - radius, radius * 2, radius * 2);
                }
                else
                {
                    g.DrawEllipse(Pen, xPos - radius, yPos - radius, radius * 2, radius * 2);
                }
            }
        }

        /// <summary>
        /// Draws a rectangle at the current pen position.
        /// </summary>
        /// <param name="width">The width of the rectangle. Must be positive.</param>
        /// <param name="height">The height of the rectangle. Must be positive.</param>
        /// <param name="filled">Whether the rectangle should be filled.</param>
        /// <exception cref="CanvasException">Thrown if the width or height is less than or equal to zero.</exception>
        public void Rect(int width, int height, bool filled)
        {
            if (width <= 0 || height <= 0)
                throw new CanvasException($"Invalid rectangle dimensions: ({width}, {height})");

            if (g != null)
            {
                if (filled)
                {
                    using var brush = new SolidBrush(penColour);
                    g.FillRectangle(brush, xPos, yPos, width, height);
                }
                else
                {
                    g.DrawRectangle(Pen, xPos, yPos, width, height);
                }
            }
        }

        /// <summary>
        /// Draws a triangle at the current pen position.
        /// </summary>
        /// <param name="width">The width of the triangle. Must be positive.</param>
        /// <param name="height">The height of the triangle. Must be positive.</param>
        /// <param name="fill">Whether the triangle should be filled.</param>
        /// <exception cref="CanvasException">Thrown if the width or height is less than or equal to zero.</exception>
        public void Tri(int width, int height, bool fill)
        {
            if (width <= 0 || height <= 0)
                throw new CanvasException($"Invalid triangle dimensions: ({width}, {height})");

            if (g != null)
            {
                var points = new[]
                {
                    new Point(xPos, yPos),
                    new Point(xPos + width, yPos),
                    new Point(xPos + (width / 2), yPos + height)
                };
                g.DrawPolygon(Pen, points);
            }
        }

        /// <summary>
        /// Writes the specified text on the canvas at the current pen position.
        /// </summary>
        /// <param name="text">The text to write.</param>
        public void WriteText(string text)
        {
            if (g != null)
            {
                using var font = new Font("Arial", 10);
                using var brush = new SolidBrush(penColour);
                g.DrawString(text, font, brush, new Point(xPos, yPos));
            }
        }

        /// <summary>
        /// Retrieves the current bitmap of the canvas.
        /// </summary>
        /// <returns>A <see cref="Bitmap"/> representing the current state of the canvas.</returns>
        public object getBitmap()
        {
            return bm;
        }

        /// <summary>
        /// Draws a triangle at the current pen position. Not implemented in this version.
        /// </summary>
        /// <param name="width">The width of the triangle.</param>
        /// <param name="height">The height of the triangle.</param>
        /// <exception cref="NotImplementedException">Thrown because this method is not implemented.</exception>
        public void Tri(int width, int height)
        {
            throw new NotImplementedException();
        }
    }
}
