using System;
using System.Collections.Generic;
using System.Text;

namespace Arpeges
{
    /// <summary>
    /// Value semantic class Identifier.
    /// <para>This class is an immutable class.</para>
    /// </summary>
    public sealed class Identifier
    {
        /// <summary>
        /// An identifier is a string with constrainsts.
        /// </summary>
        readonly String _identifier;

        /// <summary>
        /// Create a new Identifier value.
        /// </summary>
        /// <param name="identifier">The string form of the identifier.</param>
        /// <exception cref="ArgumentNullException">throw this exception if identifier is null.</exception>
        /// <exception cref="ArgumentException">throw this exception if the string is not a valid identifier.</exception>
        public Identifier(String identifier)
        {
            if (identifier == null) throw new ArgumentNullException("identifier");
            if (identifier.Length < 1) throw new ArgumentException("identifier is not an identifier");
            // Check each identifier character to be allowed.
            foreach (char c in identifier)
            {
                if (!isLetter(c) && !isDigit(c) && !isUnderscore(c))
                    throw new ArgumentException("identifier is not an identifier");
            }
            // Check the first identifier character.
            if (isDigit(identifier[0]))
                throw new ArgumentException("identifier is not an identifier");

            _identifier = identifier;
        }

        /// <summary>
        /// Compare with another Identifier instance.
        /// </summary>
        /// <param name="id">Another Identifier instance or null.</param>
        /// <returns>true if id is not null and id represents the same value as this instance. Sinon false. </returns>
        public bool Equals(Identifier id)
        {
            return (object)id != null && String.Equals(_identifier, id._identifier);
        }

        /// <summary>
        /// Compare with another Object instance.
        /// </summary>
        /// <param name="obj">Another Object instance or null.</param>
        /// <returns>true if id is Identifier and represents the same value as this instance. Sinon false.</returns>
        public override bool Equals(object obj)
        {
            return obj is Identifier && this.Equals((Identifier)obj);
        }

        /// <summary>
        /// Compares 2 Identifier instances.
        /// </summary>
        /// <param name="id1">An Identifier instance or null.</param>
        /// <param name="id2">An Identifier instance or null.</param>
        /// <returns>true if the 2 reference are null or if the 2 references are not null and represent the same values.</returns>
        public static bool Equals(Identifier id1, Identifier id2)
        {
            return ((object)id1 == null && (object)id2 == null)
                || ((object)id1 != null && id1.Equals(id2));
        }

        /// <summary>
        /// Get a hash code for the value represented by this instance.
        /// </summary>
        /// <returns>The hash code</returns>
        public override int GetHashCode()
        {
            return _identifier.GetHashCode();
        }

        /// <summary>
        /// Check if a character is a letter.
        /// </summary>
        /// <param name="c"></param>
        /// <returns></returns>
        bool isLetter(char c)
        {
            return c >= 'a' && c <= 'z'
                || c >= 'A' && c <= 'Z';
        }

        /// <summary>
        /// Check if a character is an underscore.
        /// </summary>
        /// <param name="c"></param>
        /// <returns></returns>
        bool isUnderscore(char c)
        {
            return c == '_';
        }

        /// <summary>
        /// Check if a character is a digit.
        /// </summary>
        /// <param name="c"></param>
        /// <returns></returns>
        bool isDigit(char c)
        {
            return c >= 0 && c <= 9;
        }

        /// <summary>
        /// Determine if 2 Identifier instances are equal.
        /// </summary>
        /// <param name="id1">An Identifier instance or null.</param>
        /// <param name="id2">An Identifier instance or null.</param>
        /// <returns>true if id1 and id2 are null; true if id1 and id2 are not null and represent the same value.</returns>
        public static bool operator ==(Identifier id1, Identifier id2)
        {
            return Equals(id1, id2);
        }

        /// <summary>
        /// Determine if 2 Identifier instances are different.
        /// </summary>
        /// <param name="id1">An Identifier instance or null.</param>
        /// <param name="id2">An Identifier instance or null.</param>
        /// <returns>true if exclusively id1 is null or id2 is null; true if id2 and id2 are not null and do not represent the same value.</returns>
        public static bool operator !=(Identifier id1, Identifier id2)
        {
            return !Equals(id1, id2);
        }

        public static explicit operator Identifier(string name)
        {
            return new Identifier(name);
        }

        /// <summary>
        /// Get the identifier in a String format.
        /// </summary>
        /// <returns>A string representing the identifier.</returns>
        public override String ToString()
        {
            return _identifier;
        }
    }
}
