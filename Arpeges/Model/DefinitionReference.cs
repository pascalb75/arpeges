using System;
using System.Collections.Generic;
using System.Text;

namespace Arpeges.Model
{
    public class DefinitionReference : ModelElement
    {
        Definition _definition;

        public DefinitionReference(Definition definition)
            : base()
        {
            Definition = definition;
        }

        public Definition Definition
        {
            get
            {
                return _definition;
            }
            private set
            {
                if (value == null) throw new ArgumentNullException("Definition");
                _definition = value;
            }
        }

        public override Integrity Check()
        {
            if (_definition == null) return Integrity.Ko;
            if (RootGrammar() != _definition.RootGrammar()) return Integrity.Ko;
            return Integrity.Ok;
        }

        public override string ToString()
        {
            return _definition.Name.ToString();
        }
    }
}
