using System;
using System.Collections.Generic;
using System.Text;

namespace Arpeges.Model
{
    public class Literal : ModelElement
    {
        string _text;

        public string Text
        {
            get
            {
                return _text;
            }
            //set
            //{
            //    if (value == null) throw new ArgumentNullException("Text");
            //    _text = value;
            //}
        }

        public Literal(string text)
            : base()
        {
            if (text == null) throw new ArgumentNullException("text");
            _text = text;
        }

        public override Integrity Check()
        {
            if (_text == null) return Integrity.Ko;
            else return Integrity.Ok;
        }

        public override string ToString()
        {
            if (_text == null) return "";
            string t = _text
                .Replace("'", "\\'")
                .Replace("\"", "\\\"")
                .Replace("\\", "\\\\")
                .Replace("\n", "\\n")
                .Replace("\r", "\\r")
                .Replace("\t", "\\t");
            StringBuilder sb = new StringBuilder();
            sb.Append("'");
            sb.Append(t);
            sb.Append("'");
            return sb.ToString();
        }
    }
}
