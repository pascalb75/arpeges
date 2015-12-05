using System;
using System.Collections.Generic;
using System.Text;

using Arpeges.Model;
using Arpeges.Syntax;

namespace Arpeges.Parser
{
    public static class ParserBuilder
    {
        public static Parser CreateParser(string definition)
        {
            Source source = new StringSource(definition);
            Parser parser = CreateParser(source);
            return parser;
        }

        public static Parser CreateParser(Source definition)
        {
            Parser pegParser = CreateArpegesParser();
            Result result = pegParser.Parse((Identifier)"Grammar", definition);
            if (!result.IsMatching)
            {
                ParseError error = ((DontMatchResult)result).ParseErrors[0];
                throw new ParseException(error);
            }
            SyntaxNode parseTree = ((MatchResult)result).ParseTrees[0];
            Parser parser = CreateParser(parseTree);
            return parser;
        }

        static Parser CreateParser(SyntaxNode parseTree)
        {
            Grammar grammar = ModelBuilder.GrammarFromArpegesParseTree(parseTree);
            Integrity grammarIntegrity = grammar.Check();
            if (grammarIntegrity != Integrity.Ok) throw new ParseException(new ParseError(0, "grammar integrity check failure."));
            Parser parser = CreateParser(grammar);
            return parser;
        }

        public static Parser CreateParser(Grammar grammar)
        {
            if (grammar == null) throw new ArgumentNullException("grammar");
            ConcreteParser parser = new ConcreteParser();
            foreach (Definition definition in grammar.Definitions)
            {
                DefinitionParseNode definitionParseNode = new DefinitionParseNode(definition.Name);
                parser.Add(definitionParseNode);
            }
            foreach (Definition definition in grammar.Definitions)
            {
                DefinitionParseNode definitionParseNode = parser.GetDefinition(definition.Name);
                definitionParseNode.Set(createParseNode(parser, definition));
            }
            return parser;
        }

        public static Parser CreateArpegesParser()
        {
            Grammar arpegesGrammar = ModelBuilder.ArpegesGrammar;
            Parser arpegesParser = ParserBuilder.CreateParser(arpegesGrammar);
            return arpegesParser;
        }

        public static Parser CreateBootStrapArpegesParser()
        {
            Parser parser1 = CreateArpegesParser();
            Result result = parser1.Parse((Identifier)"Grammar", ArpegesGrammarText);
            if (!result.IsMatching) throw new InvalidOperationException("Impossible bootstrap");
            SyntaxNode arpegesParseTree = ((result as MatchResult).ParseTrees[0]);
            Parser parser2 = ParserBuilder.CreateParser(arpegesParseTree);
            return parser2;
        }

        static ParseNode createParseNode(ConcreteParser parser, Expression expression)
        {
            if (expression == null) throw new ArgumentNullException("expression");
            ParseNode parseNode;
            if (expression.Sequences.Count == 1)
            {
                // Optimisation when expression has only one child
                parseNode = createParseNode(parser, expression.Sequences[0]);
            }
            else
            {
                ExpressionParseNode prioritizedChoiceParseNode = new ExpressionParseNode();
                foreach (Sequence sequence in expression.Sequences)
                {
                    ParseNode childParseNode = createParseNode(parser, sequence);
                    prioritizedChoiceParseNode.Add(childParseNode);
                }
                parseNode = prioritizedChoiceParseNode;
            }
            return parseNode;
        }

        static ParseNode createParseNode(ConcreteParser parser, Sequence sequence)
        {
            if (sequence == null) throw new ArgumentNullException("sequence");
            ParseNode parseNode;
            if (sequence.Items.Count == 1)
            {
                // Optimisation when sequence has only one child
                parseNode = createParseNode(parser, sequence.Items[0]);
            }
            else
            {
                SequenceParseNode sequenceParseNode = new SequenceParseNode();
                foreach (SequenceItem item in sequence.Items)
                {
                    ParseNode childParseNode = createParseNode(parser, item);
                    sequenceParseNode.Add(childParseNode);
                }
                parseNode = sequenceParseNode;
            }
            return parseNode;
        }

        static ParseNode createParseNode(ConcreteParser parser, SequenceItem item)
        {
            if (item == null) throw new ArgumentNullException("item");
            ModelElement primary = item.Primary;
            ParseNode parseNode;
            if (primary is DefinitionReference)
            {
                if (parser == null) throw new ArgumentNullException("parser");
                DefinitionReference definitionReference = primary as DefinitionReference;
                Identifier definitionName = definitionReference.Definition.Name;
                DefinitionParseNode definitionParseNode = parser.GetDefinition(definitionName);
                parseNode = definitionParseNode;
            }
            else if (primary is Expression) parseNode = createParseNode(parser, primary as Expression);
            else if (primary is Literal) parseNode = createParseNode(parser, primary as Literal);
            else if (primary is CharClass) parseNode = createParseNode(parser, primary as CharClass);
            else if (primary is CharAny) parseNode = new AnyCharParseNode();
            else throw new ArgumentException("Bad type", "item");

            if (item.Cardinality == Cardinality.OneOrMore)
                parseNode = new OneOrMoreParseNode().Set(parseNode);
            else if (item.Cardinality == Cardinality.ZeroOrMore)
                parseNode = new ZeroOrMoreParseNode().Set(parseNode);
            else if (item.Cardinality == Cardinality.ZeroOrOne)
                parseNode = new ZeroOrOneParseNode().Set(parseNode);

            if (item.Predicate == Predicate.Not)
                parseNode = new NotPredicateParseNode().Set(parseNode);
            else if (item.Predicate == Predicate.And)
                parseNode = new AndPredicateParseNode().Set(parseNode);

            return parseNode;
        }

        static ParseNode createParseNode(ConcreteParser parser, Literal literal)
        {
            if (literal == null) throw new ArgumentNullException("literal");
            LiteralParseNode parseNode = new LiteralParseNode();
            parseNode.Set(literal.Text);
            return parseNode;
        }

        static ParseNode createParseNode(ConcreteParser parser, CharClass charClass)
        {
            if (charClass == null) throw new ArgumentNullException("charClass");
            CharClassParseNode parseNode = new CharClassParseNode();
            parseNode.Add(charClass.Ranges);
            return parseNode;
        }

        public static string ArpegesGrammarText
        {
            get
            {
                return Resources.ArpegesGrammar;
            }
        }
    }
}
