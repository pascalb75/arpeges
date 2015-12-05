using System;
using System.Collections.Generic;
using System.Text;

namespace Arpeges.Model
{
    public class CharAny : ModelElement
    {
        public CharAny()
            : base()
        {
        }

        public override Integrity Check()
        {
            return Integrity.Ok;
        }

        public override string ToString()
        {
            return ".";
        }
    }
}
