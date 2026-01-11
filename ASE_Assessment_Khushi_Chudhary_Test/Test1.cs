using ASE_Assessment_Khushi_Chaudhary;
using System.Windows.Forms;

/// <summary>
/// Test class for validating the functionalities of the Form1 application.
/// </summary>
[TestClass]
public class Form1Tests
{
    private Form1 form;

    /// <summary>
    /// Initializes the Form1 instance and its components before each test.
    /// </summary>
    [TestInitialize]
    public void TestInitialize()
    {
        try
        {
            form = new Form1();
            form.ProgramWindow = new TextBox();
            Form1.LogWindow = new TextBox();
            Console.WriteLine("TestInitialize completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"TestInitialize failed: {ex.Message}");
            throw;
        }
    }

    /// <summary>
    /// Tests the execution of drawing-related commands.
    /// </summary>
    [TestMethod]
    public void TestDrawingMethodsProgram()
    {
        try
        {
            string programTextDrawing = @"moveto 100,150
pen 0,0,255
circle 150
pen 255,0,0
moveto 150,50
rect 150,100
moveto 150,200
pen 0,0,255
circle 150
pen 255,0,0
moveto 150,50
rect 150,100";
            form.ProgramWindow.Text = programTextDrawing;
            form.RunBut_Click(null, null);
            string logOutputDrawing = Form1.LogWindow.Text;
            Assert.IsTrue(logOutputDrawing.Contains("Program executed successfully"),
                $"Expected 'Program executed successfully' in log. Actual log: {logOutputDrawing}");
        }
        catch (Exception ex)
        {
            Assert.Fail($"TestDrawingMethodsProgram failed: {ex.Message}");
        }
    }

    /// <summary>
    /// Tests the execution of programs with integer variables.
    /// </summary>
    [TestMethod]
    public void TestIntValuesProgram()
    {
        try
        {
            string programTextInt = @"int rad = 50
int wid
int num
wid = 2*rad
int ht = 100
int rColor = 255
int gColor = 128
pen rColor,0,0
moveto 100, 100
circle rad
rect wid, ht
pen rColor,0,0
moveto 150, 150
circle rad";
            form.ProgramWindow.Text = programTextInt;
            form.RunBut_Click(null, null);
            string logOutputInt = Form1.LogWindow.Text;
            Assert.IsTrue(logOutputInt.Contains("Program executed successfully"),
                $"Expected 'Program executed successfully' in log. Actual log: {logOutputInt}");
        }
        catch (Exception ex)
        {
            Assert.Fail($"TestIntValuesProgram failed: {ex.Message}");
        }
    }

    /// <summary>
    /// Tests the execution of programs with real (floating-point) variables.
    /// </summary>
    [TestMethod]
    public void TestRealValuesProgram()
    {
        try
        {
            string programTextReal = @"pen 0,0,255
real len = 15.5
real wdth = 10.0
real pVal = 3.14159
real radVal = 27.7
real circVal = 2 * pVal * radVal
real anotherReal
real moreReal
moveto 100,100
write len * wdth
moveto 100,125
write circVal";
            form.ProgramWindow.Text = programTextReal;
            form.RunBut_Click(null, null);
            string logOutputReal = Form1.LogWindow.Text;
            Assert.IsTrue(logOutputReal.Contains("Program executed successfully"),
                $"Expected 'Program executed successfully' in log. Actual log: {logOutputReal}");
        }
        catch (Exception ex)
        {
            Assert.Fail($"TestRealValuesProgram failed: {ex.Message}");
        }
    }

    /// <summary>
    /// Tests the execution of programs with array manipulation.
    /// </summary>
    [TestMethod]
    public void TestArrayProgram()
    {
        try
        {
            string programTextArray = @"int xVal
real yVal
array int numArr 10
array real priceArr 10
array real logArr 10
poke numArr 5 = 99
peek xVal = numArr 5
circle xVal
poke priceArr 5 = 99.99
peek yVal = priceArr 5
write yVal";
            form.ProgramWindow.Text = programTextArray;
            form.RunBut_Click(null, null);
            string logOutputArray = Form1.LogWindow.Text;
            Assert.IsTrue(logOutputArray.Contains("Program executed successfully"),
                $"Expected 'Program executed successfully' in log. Actual log: {logOutputArray}");
        }
        catch (Exception ex)
        {
            Assert.Fail($"TestArrayProgram failed: {ex.Message}");
        }
    }

    /// <summary>
    /// Tests the execution of programs with if-else statements.
    /// </summary>
    [TestMethod]
    public void TestIfStatementProgram()
    {
        try
        {
            string programTextIf = @"int controlVar = 5
if controlVar < 10
	if controlVar < 5
		pen 255,0,0
	else
		pen 0,0,255
	end if
	circle 20
	rect 20,20
else
	pen 0,255,0
	circle 100
	rect 100,100
end if";
            form.ProgramWindow.Text = programTextIf;
            form.RunBut_Click(null, null);
            string logOutputIf = Form1.LogWindow.Text;
            Assert.IsTrue(logOutputIf.Contains("Program executed successfully"),
                $"Expected 'Program executed successfully' in log. Actual log: {logOutputIf}");
        }
        catch (Exception ex)
        {
            Assert.Fail($"TestIfStatementProgram failed: {ex.Message}");
        }
    }

    /// <summary>
    /// Tests the execution of programs with while loop statements.
    /// </summary>
    [TestMethod]
    public void TestWhileStatementProgram()
    {
        try
        {
            string programTextWhile = @"moveto 100,100
int widthVar = 9
int heightVar = 150
pen 255,128,128
while heightVar > 50
	circle heightVar
	heightVar = heightVar - 15
	if heightVar < 100
		pen 0,128,255
	end if
end while
pen 0,255,0
moveto 50,50
heightVar = 50
while heightVar > 10
	rect heightVar, heightVar
	heightVar = heightVar - 10
end while";
            form.ProgramWindow.Text = programTextWhile;
            form.RunBut_Click(null, null);
            string logOutputWhile = Form1.LogWindow.Text;
            Assert.IsTrue(logOutputWhile.Contains("Program executed successfully"),
                $"Expected 'Program executed successfully' in log. Actual log: {logOutputWhile}");
        }
        catch (Exception ex)
        {
            Assert.Fail($"TestWhileStatementProgram failed: {ex.Message}");
        }
    }

    /// <summary>
    /// Tests the execution of programs with for loop statements.
    /// </summary>
    [TestMethod]
    public void TestForStatementProgram()
    {
        try
        {
            string programTextFor = @"pen 255,0,0
moveto 200,200
for countVar = 1 to 20 step 2
	circle countVar * 10
end for
pen 0,255,0
moveto 150,150
for countVar = 20 to 1 step -2
	circle countVar * 10
end for
pen 0,0,255
for countVar2 = 30 to 10 step -1
	circle countVar2 * 20
end for";
            form.ProgramWindow.Text = programTextFor;
            form.RunBut_Click(null, null);
            string logOutputFor = Form1.LogWindow.Text;
            Assert.IsTrue(logOutputFor.Contains("Program executed successfully"),
                $"Expected 'Program executed successfully' in log. Actual log: {logOutputFor}");
        }
        catch (Exception ex)
        {
            Assert.Fail($"TestForStatementProgram failed: {ex.Message}");
        }
    }

    /// <summary>
    /// Tests the execution of programs with method definitions and calls.
    /// </summary>
    [TestMethod]
    public void TestMethodProgram()
    {
        try
        {
            string programTextMethod = @"method int testMethod int one, int two
  testMethod = one * two
end method
int globalVar = 55
call testMethod 10 15
moveto 200,200
write testMethod
circle testMethod
rect globalVar, globalVar";
            form.ProgramWindow.Text = programTextMethod;
            form.RunBut_Click(null, null);
            string logOutputMethod = Form1.LogWindow.Text;
            Assert.IsTrue(logOutputMethod.Contains("Program executed successfully"),
                $"Expected 'Program executed successfully' in log. Actual log: {logOutputMethod}");
        }
        catch (Exception ex)
        {
            Assert.Fail($"TestMethodProgram failed: {ex.Message}");
        }
    }

    /// <summary>
    /// Tests the execution of large programs with multiple drawing commands.
    /// </summary>
    [TestMethod]
    public void TestProgramSize()
    {
        try
        {
            string programTextSize = @"circle 100
circle 50
circle 100
circle 50
circle 100
circle 50
circle 100
circle 50
circle 100
circle 50
rect 100,100
rect 200,200";
            form.ProgramWindow.Text = programTextSize;
            form.RunBut_Click(null, null);
            string logOutputSize = Form1.LogWindow.Text;
            Assert.IsTrue(logOutputSize.Contains("Program executed successfully"),
                $"Expected 'Program executed successfully' in log. Actual log: {logOutputSize}");
        }
        catch (Exception ex)
        {
            Assert.Fail($"TestProgramSize failed: {ex.Message}");
        }
    }
}
