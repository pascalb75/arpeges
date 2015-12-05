using System;
using System.Collections.Generic;
using System.Text;

using Arpeges.Syntax;

namespace Arpeges.Model
{
    public class SequenceItem : ModelElement
    {
        Cardinality _cardinality = Cardinality.One;

        Predicate _predicate = Predicate.None;

        ModelElement _primary;

        public Cardinality Cardinality
        {
            get
            {
                return _cardinality;
            }
            set
            {
                _cardinality = value;
            }
        }

        public Predicate Predicate
        {
            get
            {
                return _predicate;
            }
            set
            {
                _predicate = value;
            }
        }

        public ModelElement Primary
        {
            get
            {
                return _primary;
            }
            private set
            {
                if (value == null) throw new ArgumentNullException("Primary");
                _primary = value;
            }
        }

        public SequenceItem()
            : base()
        {
        }

        //public SequenceItem(CharAny charAny)
        //    : base()
        //{
        //    if (charAny == null) throw new ArgumentNullException("charAny");
        //    Primary = charAny;
        //}
        //
        //public SequenceItem(CharClass charClass)
        //    : base()
        //{
        //    if (charClass == null) throw new ArgumentNullException("charClass");
        //    Primary = charClass;
        //}
        //
        //public SequenceItem(Literal literal)
        //    : base()
        //{
        //    if (literal == null) throw new ArgumentNullException("literal");
        //    Primary = literal;
        //}
        //
        //public SequenceItem(Expression expression)
        //    : base()
        //{
        //    if (expression == null) throw new ArgumentNullException("expression");
        //    Primary = expression;
        //}
        //
        //public SequenceItem(DefinitionReference definitionReference)
        //    : base()
        //{
        //    if (definitionReference == null) throw new ArgumentNullException("definitionReference");
        //    Primary = definitionReference;
        //}

        public override Integrity Check()
        {
            if (_primary == null) return Integrity.Ko;
            else return _primary.Check();
        }

        public SequenceItem Set(CharAny charAny)
        {
            Primary = charAny;
            charAny.Parent = this;

            return this;
        }

        public SequenceItem Set(CharClass charClass)
        {
            Primary = charClass;
            charClass.Parent = this;

            return this;
        }

        public SequenceItem Set(Literal literal)
        {
            Primary = literal;
            literal.Parent = this;

            return this;
        }

        public SequenceItem Set(Expression expression)
        {
            Primary = expression;
            expression.Parent = this;

            return this;
        }

        public SequenceItem Set(DefinitionReference definitionReference)
        {
            Primary = definitionReference;
            definitionReference.Parent = this;

            return this;
        }

        public SequenceItem SetCardinality(Cardinality cardinality)
        {
            Cardinality = cardinality;
            return this;
        }

        public SequenceItem SetPredicate(Predicate predicate)
        {
            Predicate = predicate;
            return this;
        }

        //public SequenceItem PredNone()
        //{
        //    Predicate = Arpeges.Predicate.None;
        //    return this;
        //}
        //
        //public SequenceItem PredAnd()
        //{
        //    Predicate = Arpeges.Predicate.None;
        //    return this;
        //}
        //
        //public SequenceItem PredNot()
        //{
        //    Predicate = Arpeges.Predicate.Not;
        //    return this;
        //}
        //
        //public SequenceItem CardOne()
        //{
        //    Cardinality = Arpeges.Cardinality.One;
        //    return this;
        //}
        //
        //public SequenceItem CardOneOrMore()
        //{
        //    Cardinality = Arpeges.Cardinality.OneOrMore;
        //    return this;
        //}
        //
        //public SequenceItem CardZeroOrOne()
        //{
        //    Cardinality = Arpeges.Cardinality.ZeroOrOne;
        //    return this;
        //}
        //
        //public SequenceItem CardZeroOrMore()
        //{
        //    Cardinality = Arpeges.Cardinality.ZeroOrMore;
        //    return this;
        //}

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            switch (_predicate)
            {
                case Predicate.And:
                    sb.Append("&");
                    break;
                case Predicate.Not:
                    sb.Append("!");
                    break;
            }
            sb.Append(_primary.ToString());
            switch (_cardinality)
            {
                case Cardinality.ZeroOrOne:
                    sb.Append("?");
                    break;
                case Cardinality.ZeroOrMore:
                    sb.Append("*");
                    break;
                case Cardinality.OneOrMore:
                    sb.Append("+");
                    break;
            }
            return sb.ToString();
        }
    }
}
