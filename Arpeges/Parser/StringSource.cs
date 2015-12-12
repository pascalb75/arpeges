using System;
using System.IO;
using System.Collections.Generic;

namespace Arpeges.Parser
{
    /// <summary>
    /// A StringSource instance manages a source as a string.
    /// </summary>
    public class StringSource : Source
    {
        /// <summary>
        /// String containing the source.
        /// </summary>
        readonly String _source;

        /// <summary>
        /// Length of the source.
        /// </summary>
        readonly int _length;

        /// <summary>
        /// Current position in the string source.
        /// </summary>
        int position = 0;

        readonly List<int> _linesStartPosition;

        /// <summary>
        /// Initialize a StringSource instance with the source source
        /// </summary>
        /// <param name="source">the source</param>
        public StringSource(String source)
        {
            if (source == null) throw new ArgumentNullException("source");
            this._source = source;
            this._length = source.Length;
            // compute all the positions of the line starts
            this._linesStartPosition = this.computeLinesStartPosition();
        }

        /// <summary>
        /// Read the filename filename create a new string source with file content considered as utf-8.
        /// </summary>
        /// <param name="filename">source filename</param>
        /// <returns>A new instance of StringSource.</returns>
        // TODO ajouter les exceptions de lecture de fichier.
        public static StringSource CreateFromFile(string filename)
        {
            StreamReader sr = new StreamReader(filename, System.Text.Encoding.UTF8);
            string text = sr.ReadToEnd();
            text = text.Normalize();
            StringSource source = new StringSource(text);
            return source;
        }

        public override int Position
        {
            get
            {
                return position;
            }
            set
            {
                if (value < 0 || value > _length) throw new ArgumentOutOfRangeException("position");
                position = value;
            }
        }

        public override LineDescription LineDescription(int position)
        {
            LineDescription desc = new LineDescription { lineNumber = 0, startPosition = 0 };
            // TODO optimiser par dichotomie
            int l;
            for (l = 0; l < _linesStartPosition.Count; l++)
            {
                if (position < _linesStartPosition[l]) return new LineDescription { lineNumber = l, startPosition = _linesStartPosition[l - 1] };
            }
            return new LineDescription { lineNumber = l, startPosition = _linesStartPosition[l - 1] };
        }

        public override bool HasNext()
        {
            return hasNext();
        }

        bool hasNext()
        {
            return (this.position < _length) && (_length >= 0);
        }

        public override bool IsNext(char c)
        {
            if (hasNext())
                return _source[position] == c;
            return false;
        }

        public override bool IsNext(CharRange range)
        {
            if (hasNext())
                return _source[position] >= range.First && _source[position] <= range.Last;
            return false;
        }

        public override bool IsNext(string s)
        {
            if (position + s.Length <= _length)
                return string.CompareOrdinal(_source.Substring(position, s.Length), s) == 0; // devrait suffire et c'est plus rapide si on garantit qu'on travaille en unicode FormC
            return false;
        }

        public override string ReadAndForward(int length)
        {
            if (position + length > _length) throw new InvalidOperationException("source is not long enough");
            string ret = _source.Substring(position, length);
            position += length;
            return ret;
        }

        private List<int> computeLinesStartPosition()
        {
            List<int> linesStartPosition = new List<int>(0);
            linesStartPosition.Add(0);
            for (int pos = 0; pos < _length; pos++)
            {
                if (pos > 0) // Not first position
                {
                    if ((_source[pos - 1] == '\n') || // after \n or \r\n
                        (_source[pos - 1] == '\r' && _source[pos] != '\n')) // after \r not followed by \n
                    {
                        linesStartPosition.Add(pos);
                    }
                }
            }
            return linesStartPosition;
        }
    }
}
