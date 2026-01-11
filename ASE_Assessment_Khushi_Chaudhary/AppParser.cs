using BOOSE;

namespace ASE_Assessment_Khushi_Chaudhary
{
    /// <summary>
    /// Custom parser to handle extended functionality in the BOOSE framework.
    /// This parser provides enhanced command parsing, variable management, and error handling while bypassing program size restrictions.
    /// </summary>
    public class AppParser : IParser
    {
        private AppCommandFactory commandFactory;
        private AppStoredProgram storedProgram;

        /// <summary>
        /// Initializes a new instance of the <see cref="AppParser"/> class with a command factory and a stored program.
        /// </summary>
        /// <param name="factory">The command factory used to create commands.</param>
        /// <param name="program">The stored program to be parsed and executed.</param>
        public AppParser(AppCommandFactory factory, AppStoredProgram program)
        {
            storedProgram = program;
            commandFactory = factory;
        }

        /// <summary>
        /// Parses a single command line and converts it into an <see cref="ICommand"/> object.
        /// Handles variable evaluation, type checking, and compilation of the command.
        /// </summary>
        /// <param name="line">The command line to parse.</param>
        /// <returns>An <see cref="ICommand"/> object representing the parsed command.</returns>
        /// <exception cref="ParserException">Thrown when a variable does not exist or an unsupported variable type is encountered.</exception>
        public virtual ICommand ParseCommand(string line)
        {
            if (line[0] == '*')
            {
                return null; // Ignore comments starting with '*'
            }

            line = CleanLine(line);
            string[] tokens = line.Split(' ');
            string commandName = tokens[0];
            string parameters = string.Join(" ", tokens.Skip(1));

            // Handle variable assignment and type checking
            if (tokens.Length > 1 && tokens[1].Trim().Equals("=") && !commandName.Equals("int") && !commandName.Equals("real") && !commandName.Equals("bool"))
            {
                if (!storedProgram.VariableExists(commandName))
                {
                    throw new ParserException("Variable does not exist: " + commandName);
                }

                parameters = commandName + " " + parameters.Trim();
                Evaluation variable = storedProgram.GetVariable(commandName);

                if (variable is Int)
                {
                    commandName = "int";
                }
                else if (variable is Real)
                {
                    commandName = "real";
                }
                else if (variable is BOOSE.Boolean)
                {
                    commandName = "bool";
                }
                else
                {
                    throw new ParserException("Unsupported variable type.");
                }
            }

            // Create and compile the command
            ICommand command = commandFactory.MakeCommand(commandName);
            command.Set(storedProgram, parameters);
            command.Compile();
            return command;
        }

        /// <summary>
        /// Parses a program consisting of multiple command lines.
        /// Converts each line into an <see cref="ICommand"/> and stores it for execution.
        /// </summary>
        /// <param name="program">The program as a single string containing multiple lines.</param>
        /// <exception cref="ParserException">Thrown when syntax errors are encountered during parsing.</exception>
        public virtual void ParseProgram(string program)
        {
            program = program + "\nint endofprogram = 0"; // Append an end marker to the program

            string errorMessages = "";
            string[] lines = program.Split('\n');
            storedProgram.SyntaxOk = false;

            for (int i = 0; i < lines.Length; i++)
            {
                lines[i] = lines[i].Trim();
                if (string.IsNullOrEmpty(lines[i]))
                {
                    continue; // Skip empty lines
                }

                try
                {
                    ICommand command = ParseCommand(lines[i]);
                    if (command is Method method)
                    {
                        string methodName = method.MethodName;
                        command = ParseCommand(method.Type + " " + methodName);
                        storedProgram.Remove(command);

                        foreach (string localVariable in method.LocalVariables)
                        {
                            command = ParseCommand(localVariable);
                            ((Evaluation)command).Local = true;
                            storedProgram.Remove(command);
                        }
                    }
                }
                catch (BOOSEException ex)
                {
                    if (!string.IsNullOrEmpty(ex.Message))
                    {
                        string errorMessage = ex.Message + " on line " + (i + 1) + ".";
                        errorMessages += errorMessage + "\n";
                        storedProgram.SyntaxOk = false;
                    }
                }
            }

            errorMessages = errorMessages.Trim();
            if (!string.IsNullOrEmpty(errorMessages))
            {
                throw new ParserException(errorMessages);
            }
        }

        /// <summary>
        /// Cleans a command line by removing unnecessary whitespace and formatting operators.
        /// </summary>
        /// <param name="line">The command line to clean.</param>
        /// <returns>A cleaned and formatted version of the command line.</returns>
        private string CleanLine(string line)
        {
            line = line.Trim();
            line = line.Replace("\t", "");
            line = line.Replace("\r", "");
            line = line.Replace("=", "=");
            line = line.Replace("+", "+");
            line = line.Replace("-", "-");

            string[] operators = { "*" };
            foreach (var op in operators)
            {
                line = line.Replace(op, $" {op} ");
            }

            line = line.Replace("/", "/");
            return line;
        }
    }
}
