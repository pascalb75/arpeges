using System;
using System.Collections.Generic;
using Arpeges.Collections;

namespace Arpeges.Parser
{
    /// <summary>
    /// An instance of this class hold a parse error tree. Each child of a ParseErrorInstance
    /// </summary>
    public class ParseError
    {
        #region Values
        /// <summary>
        /// Position in source stream.
        /// </summary>
        readonly int _position;

        /// <summary>
        /// Description of the error.
        /// </summary>
        readonly string _description;
        #endregion

        #region Associations
        /// <summary>
        /// When an error occurs on a rule, it can be the result of failure of sub rules and their
        /// alternatives. This list contains thoses parse errors.
        /// </summary>
        List<ParseError> _children;
        #endregion

        #region Construction
        /// <summary>
        /// Initialize a new ParseError instance.
        /// </summary>
        /// <param name="position">Position in the source stream.</param>
        /// <param name="description">Description of the parse error.</param>
        /// 
        public ParseError(int position, string description)
        {
            _position = position;
            _description = description;
        }

        /// <summary>
        /// Add to this instance a child ParseError instance.
        /// </summary>
        /// <param name="error">The child ParseError instance to add.</param>
        /// <returns>This instance.</returns>
        public ParseError AddChild(ParseError error)
        {
            if (error == null) return this;
            if (_children == null) _children = new List<ParseError>();
            _children.Add(error);
            return this;
        }

        /// <summary>
        /// Add to this instance children ParserError instances.
        /// </summary>
        /// <param name="errors">An array of ParserError instances to add.</param>
        /// <returns>This instance.</returns>
        public ParseError AddChildren(IEnumerable<ParseError> errors)
        {
            if (errors == null) return this;
            foreach (ParseError parseError in errors)
                this.AddChild(parseError);
            return this;
        }
        #endregion

        #region Properties and accessors
        /// <summary>
        /// Position in the source stream.
        /// </summary>
        public int Position
        {
            get { return _position; }
        }

        /// <summary>
        /// Description of the parse error.
        /// </summary>
        public string Description
        {
            get { return _description; }
        }

        /// <summary>
        /// Indexer on children parse errors of this instance.
        /// </summary>
        /// <param name="index">Index of the child parse error.</param>
        /// <returns>The indexed child parse error of this instance.</returns>
        public ReadOnlyList<ParseError> ChildErrors
        {
            get
            {
                return new ReadOnlyList<ParseError>(_children);
            }
        }
        #endregion

        #region Conversion into string
        /// <summary>
        /// Convert this instance value into string.
        /// </summary>
        /// <returns>A string that is corresponding to this instance value.</returns>
        public override string ToString()
        {
            return String.Format("Parse error at {0}: {1}", _position, _description);
        }

        /// <summary>
        /// Convert this instance value and all its children parse error values into string (with line return).
        /// </summary>
        /// <param name="definitionErrorOnly">Flag force only the definition parse error are written in the string.</param>
        /// <returns></returns>
        public string ToStringRecursive()
        {
            return ToStringRecursive(0);
        }

        /// <summary>
        /// Convert this instance value and all its children parse error values into string (with line return).
        /// </summary>
        /// <param name="offset">Number of space that begins the line.</param>
        /// <param name="definitionErrorOnly">Flag force only the definition parse error are written in the string.</param>
        /// <returns></returns>
        private string ToStringRecursive(int offset)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();

            for (int i = 0; i < offset; i++)
                sb.Append(" ");
            sb.AppendLine(this.ToString());
            offset++;
            if (_children != null)
                foreach (ParseError error in _children)
                    sb.Append(error.ToStringRecursive(offset));
            return sb.ToString();
        }
        #endregion
    }
}
