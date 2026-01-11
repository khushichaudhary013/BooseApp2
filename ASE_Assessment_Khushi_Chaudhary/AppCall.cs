using BOOSE;

namespace ASE_Assessment_Khushi_Chaudhary
{
    /// <summary>
    /// Represents a command to call a method or another command within the BOOSE framework.
    /// This class extends the <see cref="Call"/> class and removes restrictions for greater flexibility.
    /// </summary>
    public class AppCall : Call
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AppCall"/> class.
        /// Reduces restrictions to allow unrestricted usage of the call command.
        /// </summary>
        public AppCall() : base()
        {
            ReduceRestrictions();
            // No additional implementation required.
        }

        /// <summary>
        /// Overrides the restriction method to bypass restrictions on the call command.
        /// This ensures that the call command can be used without limitations.
        /// </summary>
        public override void Restrictions()
        {
            // Intentionally left blank to bypass restrictions.
        }
    }
}
