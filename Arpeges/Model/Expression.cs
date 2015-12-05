using System;
using System.Collections.Generic;
using System.Text;
using Arpeges.Collections;

namespace Arpeges.Model
{
    public class Expression : ModelElement
    {
        readonly List<Sequence> _sequences = new List<Sequence>();

        public ReadOnlyList<Sequence> Sequences
        {
            get
            {
                return new ReadOnlyList<Sequence>(_sequences);
            }
        }

        public Expression()
            : base()
        {
        }

        public Expression Add(Sequence sequence)
        {
            if (sequence == null) throw new ArgumentNullException("sequence");            
            // Add and attach the sequence
            _sequences.Add(sequence);
            sequence.Parent = this;
            
            return this;
        }

        public override Integrity Check()
        {
            if (_sequences.Count < 1) return Integrity.Ko;
            foreach (Sequence seq in _sequences)
                if (seq.Check() != Integrity.Ok)
                    return Integrity.Ko;
            return Integrity.Ok;
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            bool isFirst = true;
            sb.Append("(");
            foreach (Sequence seq in _sequences)
            {
                if (!isFirst) sb.Append(" / ");
                isFirst = false;
                sb.Append(seq.ToString());
            }
            sb.Append(")");
            return sb.ToString();
        }
    }
}
