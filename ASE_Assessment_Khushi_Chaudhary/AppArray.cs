using System;
using BOOSE;

namespace ASE_Assessment_Khushi_Chaudhary
{
    /// <summary>
    /// Represents a specialized array class that integrates with the BOOSE framework.
    /// This class extends the <see cref="BOOSE.Array"/> class and modifies restrictions for array usage.
    /// </summary>
    public class AppArray : BOOSE.Array
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AppArray"/> class.
        /// Reduces the restriction counter to allow unrestricted creation and usage of arrays.
        /// </summary>
        public AppArray()
        {
            ReduceRestrictionCounter();
        }
    }
}
