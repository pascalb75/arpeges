using System;
using System.Collections.Generic;
using System.Text;

namespace Arpeges.Parser
{
    public class ParseException : Exception
    {
        readonly ParseError _error;

        public ParseError Error
        {
            get
            {
                return _error;
            }
        }

        public ParseException(ParseError error)
            : base("Parse error.")
        {
            if (error == null) throw new ArgumentNullException("error");
            _error = error;
        }

        public override string ToString()
        {
            return _error.ToStringRecursive();
        }
    }
}
