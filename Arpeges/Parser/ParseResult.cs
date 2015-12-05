
using System;
using System.Text;
using System.Collections.Generic;
using Arpeges.Collections;

using Arpeges.Syntax;

namespace Arpeges.Parser
{
    /// <summary>
    /// Base classe of parse result of the parser and the parser rules.
    /// </summary>
    public abstract class Result
    {
        /// <summary>
        /// Check is the result is parse match.
        /// </summary>
        /// <returns>True if parse result is match.</returns>
        public abstract bool IsMatching
        {
            get;
        }
    }
}
