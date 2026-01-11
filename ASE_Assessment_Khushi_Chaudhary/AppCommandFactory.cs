using BOOSE;

namespace ASE_Assessment_Khushi_Chaudhary
{
    /// <summary>
    /// Factory class that creates instances of commands in the BOOSE framework.
    /// This class extends the <see cref="CommandFactory"/> and provides support for creating custom commands.
    /// </summary>
    public class AppCommandFactory : CommandFactory
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AppCommandFactory"/> class.
        /// </summary>
        public AppCommandFactory() { }

        /// <summary>
        /// Creates and returns an instance of the class related to the specified command type.
        /// If the command type does not match the specified commands, the base implementation of 
        /// <see cref="CommandFactory.MakeCommand"/> is called.
        /// </summary>
        /// <param name="commandType">The type of command to be created.</param>
        /// <returns>An instance of the class related to the given command type.</returns>
        /// <remarks>
        /// Supported command types include:
        /// <list type="bullet">
        /// <item><description>"tri" - Creates an instance of <see cref="AppTriangle"/>.</description></item>
        /// <item><description>"write" - Creates an instance of <see cref="AppWrite"/>.</description></item>
        /// <item><description>"clear" - Creates an instance of <see cref="AppClear"/>.</description></item>
        /// <item><description>"reset" - Creates an instance of <see cref="AppReset"/>.</description></item>
        /// <item><description>"circle" - Creates an instance of <see cref="AppCircle"/>.</description></item>
        /// <item><description>"rect" - Creates an instance of <see cref="AppRect"/>.</description></item>
        /// <item><description>"about" - Creates an instance of <see cref="AppAboutBOOSE"/>.</description></item>
        /// <item><description>"int" - Creates an instance of <see cref="AppInt"/>.</description></item>
        /// <item><description>"real" - Creates an instance of <see cref="AppReal"/>.</description></item>
        /// <item><description>"array" - Creates an instance of <see cref="AppArray"/>.</description></item>
        /// <item><description>"if" - Creates an instance of <see cref="AppIf"/>.</description></item>
        /// <item><description>"else" - Creates an instance of <see cref="AppElse"/>.</description></item>
        /// <item><description>"end" - Creates an instance of <see cref="AppEnd"/>.</description></item>
        /// <item><description>"while" - Creates an instance of <see cref="AppWhile"/>.</description></item>
        /// <item><description>"for" - Creates an instance of <see cref="AppFor"/>.</description></item>
        /// <item><description>"method" - Creates an instance of <see cref="AppMethod"/>.</description></item>
        /// <item><description>"call" - Creates an instance of <see cref="AppCall"/>.</description></item>
        /// </list>
        /// </remarks>
        public override ICommand MakeCommand(string commandType)
        {
            commandType = commandType.ToLower().Trim();
            if (commandType.Equals("tri"))
            {
                return new AppTriangle();
            }
            if (commandType.Equals("write"))
            {
                return new AppWrite();
            }
            if (commandType.Equals("clear"))
            {
                return new AppClear();
            }
            if (commandType.Equals("reset"))
            {
                return new AppReset();
            }
            if (commandType.Equals("circle"))
            {
                return new AppCircle();
            }
            if (commandType.Equals("rect"))
            {
                return new AppRect();
            }
            if (commandType.Equals("about"))
            {
                return new AppAboutBOOSE();
            }
            if (commandType.Equals("int"))
            {
                return new AppInt();
            }
            if (commandType.Equals("real"))
            {
                return new AppReal();
            }
            if (commandType.Equals("array"))
            {
                return new AppArray();
            }
            if (commandType.Equals("if"))
            {
                return new AppIf();
            }
            if (commandType.Equals("else"))
            {
                return new AppElse();
            }
            if (commandType.Equals("end"))
            {
                return new AppEnd();
            }
            if (commandType.Equals("while"))
            {
                return new AppWhile();
            }
            if (commandType.Equals("for"))
            {
                return new AppFor();
            }
            if (commandType.Equals("method"))
            {
                return new AppMethod();
            }
            if (commandType.Equals("call"))
            {
                return new AppCall();
            }
            return base.MakeCommand(commandType);
        }
    }
}
