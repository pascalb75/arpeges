using System.Collections.Generic;
using Arpeges.Collections;

namespace Arpeges.Parser
{
    /// <summary>
    /// An instance of this class is return by a Parser instance when the source does not
    /// match the parser grammar. This instance is associated to a ParseError tree instance that 
    /// explain where and why the source doesn't match the grammar.
    /// </summary>
    public class DontMatchResult : Result
    {
        #region Associations
        /// <summary>
        /// Parse error tree that describe the reason why the source
        /// doesn't match the parser grammar.
        /// </summary>
        List<ParseError> _errors = new List<ParseError>();
        #endregion
        #region Construction
        /// <summary>
        /// Initialize an new instance of ParseDontMatch.
        /// </summary>
        /// <param name="error">Parse error tree that explains why the source doesn't match the grammar. This parameter can not be null.</param>
        public DontMatchResult()
        {
        }

        public DontMatchResult AddError(ParseError error)
        {
            if (error == null) return this;
            _errors.Add(error);
            return this;
        }

        public DontMatchResult AddErrors(IEnumerable<ParseError> errors)
        {
            if (errors == null) return this;
            foreach (ParseError error in errors)
                this.AddError(error);
            return this;
        }
        #endregion
        #region Properties
        /// <summary>
        /// Get the associated parse error tree. The getter cannot return a null reference.
        /// </summary>
        public ReadOnlyList<ParseError> ParseErrors
        {
            get
            {
                return new ReadOnlyList<ParseError>(_errors);
            }
        }
        /// <summary>
        /// Always return false.
        /// </summary>
        /// <returns>false</returns>
        public override bool IsMatching
        {
            get
            {
                return false;
            }
        }
        #endregion
    }
}
