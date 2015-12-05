using System;
using System.Collections.Generic;
using System.Text;

namespace Arpeges.Model
{
    public class Definition : Expression
    {
        Identifier _name;

        public Identifier Name
        {
            get
            {
                return _name;
            }
            private set
            {
                if (value == null) throw new ArgumentNullException("Name");
                _name = value;
            }
        }

        public Definition(Identifier name)
            : base()
        {
            Name = name;
        }

        public DefinitionReference GetReference()
        {
            return new DefinitionReference(this);
        }

        public override Integrity Check()
        {
            if (_name == null) return Integrity.Ko;
            else return base.Check();
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(Name);
            sb.Append(" <- ");
            bool isFirst = true;
            foreach (Sequence seq in Sequences)
            {
                if (!isFirst) sb.Append(" / ");
                isFirst = false;
                sb.Append(seq.ToString());
            }            
            return sb.ToString();
        }
    }
}
