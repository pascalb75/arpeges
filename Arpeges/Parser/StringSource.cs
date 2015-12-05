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
        readonly String source;

        /// <summary>
        /// Current position in the string source.
        /// </summary>
        int position = 0;

        /// <summary>
        /// Initialize a StringSource instance with the source source
        /// </summary>
        /// <param name="source">the source</param>
        public StringSource(String source)
        {
            if (source == null) throw new ArgumentNullException("source");
            this.source = source;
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
                if (value < 0 || value > source.Length) throw new ArgumentOutOfRangeException("position");
                position = value;
            }
        }

        public override bool HasNext()
        {
            return hasNext();
        }

        bool hasNext()
        {
            int length = source.Length;
            return (this.position < length) && (length >= 0);
        }

        public override bool IsNext(char c)
        {
            if (hasNext() == true)
                if (source[position] == c)
                    return true;
            return false;
        }

        public override bool IsNext(CharRange range)
        {
            if (hasNext() == true)
                if (source[position] >= range.First
                    && source[position] <= range.Last)
                    return true;
            return false;
        }

        public override bool IsNext(string s)
        {
            if (position + s.Length <= source.Length)
                if (string.CompareOrdinal(source.Substring(position, s.Length), s) == 0) // devrait suffire et c'est plus rapide.
                    return true;
            return false;
        }

        public override string ReadAndForward(int length)
        {
            if (position + length > source.Length) throw new InvalidOperationException("source is not long enough");
            string ret = source.Substring(position, length);
            position += length;
            return ret;
        }
    }
}
