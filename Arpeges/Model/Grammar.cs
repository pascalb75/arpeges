using System;
using System.Collections.Generic;
using System.Text;
using Arpeges.Collections;

namespace Arpeges.Model
{
    /// <summary>
    /// A Parsing Expression Grammar (PEG) is a collection of named definitions.
    /// </summary>
    public class Grammar : ModelElement
    {
        readonly List<Definition> _definitions = new List<Definition>();

        public ReadOnlyList<Definition> Definitions
        {
            get
            {
                return new ReadOnlyList<Definition>(_definitions);
            }
        }

        public Grammar()
            : base()
        {
        }

        public Grammar Add(Definition definition)
        {
            if (definition == null) throw new ArgumentNullException("definition");

            // Check if name is not already used.
            Identifier name = definition.Name;
            Definition existingDef = GetDefinitionFromName(name);
            if (existingDef != null) throw new ModelException(ErrorId.DefinitionNameAlreadyUsed, name);
            
            // Add and attach the definition.
            _definitions.Add(definition);
            definition.Parent = this;

            return this;
        }

        public Definition GetDefinitionFromName(Identifier name)
        {
            if (name == null) return null;
            foreach (Definition def in _definitions)
                if (def.Name == name) return def;
            return null;
        }

        public override Integrity Check()
        {
            foreach (Definition def in _definitions)
                if (def.Check() != Integrity.Ok)
                    return Integrity.Ko;
            return Integrity.Ok;
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            foreach (Definition def in _definitions)
                sb.AppendLine(def.ToString());
            return sb.ToString();
        }
    }
}
