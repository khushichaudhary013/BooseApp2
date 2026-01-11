using BOOSE;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;

namespace ASE_Assessment_Khushi_Chaudhary
{
    /// <summary>
    /// Represents a stored program with an extended size limit and additional functionalities.
    /// This class manages the execution and lifecycle of commands in the BOOSE framework.
    /// </summary>
    public class AppStoredProgram : StoredProgram
    {
        private const int ExtendedProgramSizeLimit = 10000; // New program size limit
        private Stack commandStack = new Stack();

        /// <summary>
        /// Initializes a new instance of the <see cref="AppStoredProgram"/> class with the specified canvas.
        /// </summary>
        /// <param name="canvas">The canvas on which the program operates.</param>
        public AppStoredProgram(ICanvas canvas) : base(canvas) { }

        /// <summary>
        /// Executes the stored program, iterating through all commands and handling an extended program size limit.
        /// Logs successful execution or errors for each command.
        /// </summary>
        /// <exception cref="StoredProgramException">
        /// Thrown when a command fails to execute, the program exceeds the size limit, or there is a stack error.
        /// </exception>
        public override void Run()
        {
            int num = 0;
            while (CommandsLeft())
            {
                ICommand command = (ICommand)NextCommand();
                try
                {
                    num++;
                    command.Execute();
                    Form1.WriteLog($"Command '{command}' executed successfully on line {PC}.");
                }
                catch (BOOSEException ex)
                {
                    SyntaxOk = false;
                    Form1.WriteLog($"Error: Command '{command}' on line {PC}.");
                    throw new StoredProgramException(ex.Message + " Error at line " + PC);
                }

                if (num > ExtendedProgramSizeLimit)
                {
                    Form1.WriteLog("Error: Program has exceeded the extended size limit.");
                    throw new StoredProgramException($"Program exceeded the allowed size limit of {ExtendedProgramSizeLimit} commands.");
                }
            }

            if (commandStack.Count != 0)
            {
                Pop();
                SyntaxOk = false;
                throw new StoredProgramException("Error popping.");
            }
        }

        /// <summary>
        /// Resets the stored program to its initial state.
        /// Clears all dynamically allocated <see cref="ArrayList"/> fields in the base class.
        /// </summary>
        public override void ResetProgram()
        {
            base.ResetProgram(); // Calls the base implementation

            // Clear all ArrayList fields dynamically
            FieldInfo[] fields = typeof(StoredProgram).GetFields(BindingFlags.NonPublic | BindingFlags.Instance);

            foreach (var field in fields)
            {
                if (field.FieldType == typeof(ArrayList))
                {
                    var arrayList = (ArrayList)field.GetValue(this);
                    arrayList?.Clear();
                }
            }
        }

        /// <summary>
        /// Pushes a conditional command onto the command stack for execution tracking.
        /// </summary>
        /// <param name="command">The conditional command to be pushed onto the stack.</param>
        public virtual void Push(ConditionalCommand command)
        {
            commandStack.Push(command);
        }

        /// <summary>
        /// Pops a conditional command from the command stack.
        /// </summary>
        /// <returns>The conditional command popped from the stack.</returns>
        /// <exception cref="StoredProgramException">Thrown when the stack is empty.</exception>
        public virtual ConditionalCommand Pop()
        {
            try
            {
                return (ConditionalCommand)commandStack.Pop();
            }
            catch (InvalidOperationException)
            {
                throw new StoredProgramException("Error while popping.");
            }
        }
        
        /// <summary>
        /// Determines whether there are commands left to execute in the program.
        /// </summary>
        /// <returns><c>true</c> if there are commands left to execute; otherwise, <c>false</c>.</returns>
        public virtual bool CommandsLeft()
        {
            return PC < Count;
        }
    }
}
