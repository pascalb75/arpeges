using System;
using System.IO;
using System.Collections.Generic;

// TODO déplacer le fichier
namespace Arpeges
{
    public struct LineDescription
    {
        public int lineNumber;
        public int startPosition;
    };

    /// <summary>
    /// Interface of an object that can be parsed by a Parser instance.
    /// </summary>
    public abstract class Source
    {
        /// <summary>
        /// Get or Set current position in the source.
        /// Set is used for backtracking.
        /// </summary>
        public abstract int Position
        {
            get;
            set;
        }

        /// <summary>
        /// From the position in the source, get the description of the line.
        /// </summary>
        public abstract LineDescription LineDescription(int position);

        /// <summary>
        /// Check if a character is available next to the current position.
        /// </summary>
        /// <returns>true if a utf-16 code point can be read in the source.</returns>
        public abstract bool HasNext();

        /// <summary>
        /// Check if the next character is c.
        /// </summary>
        /// <param name="c">The character to check</param>
        /// <returns>true if c is next.</returns>
        public abstract bool IsNext(char c);

        /// <summary>
        /// Check if the next character is one of cs.
        /// </summary>
        /// <param name="range"></param>
        /// <returns>true if range is next.</returns>
        public abstract bool IsNext(CharRange range);

        /// <summary>
        /// Check is the text following the current position in the source is s.
        /// </summary>
        /// <param name="s">the text to check.</param>
        /// <returns>true if it's true.</returns>
        public abstract bool IsNext(string s);

        /// <summary>
        /// Get length characters in the source, and update the current position.
        /// </summary>
        /// <param name="length">number of character to get.</param>
        /// <returns>the text read in the source.</returns>
        /// <exception cref="System.ArgumentOutOfRangeException">Not enough char to read in source.</exception>
        public abstract string ReadAndForward(int length);
    }
}