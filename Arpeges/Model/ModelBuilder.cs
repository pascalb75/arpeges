using System;
using System.Collections.Generic;
using System.Text;

using Arpeges.Syntax;
using System.Diagnostics;
using Arpeges.Collections;

namespace Arpeges.Model
{
    /// <summary>
    /// This class is used to transform a grammar parse tree into a grammar model.
    /// </summary>
    public static class ModelBuilder // TODO a mettre private
    {
        public static Identifier GrammarLabel = (Identifier)"Grammar";
        public static Identifier SpacingLabel = (Identifier)"Spacing";
        public static Identifier EndOfFileLabel = (Identifier)"EndOfFile";
        public static Identifier LiteralLabel = (Identifier)"Literal";
        public static Identifier IdentifierLabel = (Identifier)"Identifier";
        public static Identifier DotLabel = (Identifier)"Dot";
        public static Identifier CloseLabel = (Identifier)"Close";
        public static Identifier OpenLabel = (Identifier)"Open";
        public static Identifier PlusLabel = (Identifier)"Plus";
        public static Identifier StarLabel = (Identifier)"Star";
        public static Identifier QuestionLabel = (Identifier)"Question";
        public static Identifier NotLabel = (Identifier)"Not";
        public static Identifier AndLabel = (Identifier)"And";
        public static Identifier SlashLabel = (Identifier)"Slash";
        public static Identifier LeftArrowLabel = (Identifier)"LeftArrow";
        public static Identifier CharLabel = (Identifier)"Char";
        public static Identifier CharEscapeLabel = (Identifier)"CharEscape";
        public static Identifier CharUnicodeLabel = (Identifier)"CharUnicode";
        public static Identifier CharSimpleLabel = (Identifier)"CharSimple";
        public static Identifier DefinitionLabel = (Identifier)"Definition";
        public static Identifier ExpressionLabel = (Identifier)"Expression";
        public static Identifier RangeLabel = (Identifier)"Range";
        public static Identifier ClassLabel = (Identifier)"Class";
        public static Identifier SequenceLabel = (Identifier)"Sequence";
        public static Identifier ItemLabel = (Identifier)"Item";
        public static Identifier PrimaryLabel = (Identifier)"Primary";
        public static Identifier IdentStartLabel = (Identifier)"IdentStart";
        public static Identifier IdentContLabel = (Identifier)"IdentCont";
        public static Identifier CommentLabel = (Identifier)"Comment";
        public static Identifier SpaceLabel = (Identifier)"Space";
        public static Identifier EndOfLineLabel = (Identifier)"EndOfLine";

        public static Grammar ArpegesGrammar // TODO a remettre internal
        {
            get
            {
                // If grammar already created, return it.
                if (_arpegesGrammar != null) return _arpegesGrammar;

                // Else build the static arpeges grammar.
                _arpegesGrammar = new Grammar();

                // First, add "empty" definitions.
                Definition grammar = new Definition(GrammarLabel);
                Definition definition = new Definition(DefinitionLabel);
                Definition expression = new Definition(ExpressionLabel);
                Definition sequence = new Definition(SequenceLabel);
                Definition item = new Definition(ItemLabel);
                Definition primary = new Definition(PrimaryLabel);
                Definition identifier = new Definition(IdentifierLabel);
                Definition identStart = new Definition(IdentStartLabel);
                Definition identCont = new Definition(IdentContLabel);
                Definition literal = new Definition(LiteralLabel);
                Definition class_ = new Definition(ClassLabel);
                Definition range = new Definition(RangeLabel);
                Definition char_ = new Definition(CharLabel);
                Definition charEscape = new Definition(CharEscapeLabel);
                Definition charUnicode = new Definition(CharUnicodeLabel);
                Definition charSimple = new Definition(CharSimpleLabel);
                Definition leftArrow = new Definition(LeftArrowLabel);
                Definition slash = new Definition(SlashLabel);
                Definition and = new Definition(AndLabel);
                Definition not = new Definition(NotLabel);
                Definition question = new Definition(QuestionLabel);
                Definition star = new Definition(StarLabel);
                Definition plus = new Definition(PlusLabel);
                Definition open = new Definition(OpenLabel);
                Definition close = new Definition(CloseLabel);
                Definition dot = new Definition(DotLabel);
                Definition spacing = new Definition(SpacingLabel);
                Definition comment = new Definition(CommentLabel);
                Definition space = new Definition(SpaceLabel);
                Definition endOfLine = new Definition(EndOfLineLabel);
                Definition endOfFile = new Definition(EndOfFileLabel);

                // Add the created definition to the grammar.
                _arpegesGrammar
                    .Add(grammar)
                    .Add(definition)
                    .Add(expression)
                    .Add(sequence)
                    .Add(item)
                    .Add(primary)
                    .Add(identifier)
                    .Add(identStart)
                    .Add(identCont)
                    .Add(literal)
                    .Add(class_)
                    .Add(range)
                    .Add(char_)
                    .Add(charEscape)
                    .Add(charUnicode)
                    .Add(charSimple)
                    .Add(leftArrow)
                    .Add(slash)
                    .Add(and)
                    .Add(not)
                    .Add(question)
                    .Add(star)
                    .Add(plus)
                    .Add(open)
                    .Add(close)
                    .Add(dot)
                    .Add(spacing)
                    .Add(comment)
                    .Add(space)
                    .Add(endOfLine)
                    .Add(endOfFile);


                //  Grammar <- Spacing Definition+ EndOfFile
                grammar
                    .Add(new Sequence()
                        .Add(new SequenceItem()
                            .Set(new DefinitionReference(spacing)))
                        .Add(new SequenceItem()
                            .SetCardinality(Cardinality.OneOrMore)
                            .Set(new DefinitionReference(definition)))
                        .Add(new SequenceItem()
                            .Set(new DefinitionReference(spacing))));

                //  Definition <- Identifier LEFTARROW Expression
                definition
                    .Add(new Sequence()
                        .Add(new SequenceItem()
                            .Set(new DefinitionReference(identifier)))
                        .Add(new SequenceItem()
                            .Set(new DefinitionReference(leftArrow)))
                        .Add(new SequenceItem()
                            .Set(new DefinitionReference(expression))));

                //  Expression <- Sequence (SLASH Sequence)*
                expression
                    .Add(new Sequence()
                        .Add(new SequenceItem()
                            .Set(new DefinitionReference(sequence)))
                        .Add(new SequenceItem()
                            .SetCardinality(Cardinality.ZeroOrMore)
                            .Set(new Expression()
                                .Add(new Sequence()
                                    .Add(new SequenceItem()
                                        .Set(new DefinitionReference(slash)))
                                    .Add(new SequenceItem()
                                        .Set(new DefinitionReference(sequence)))))));

                //  Sequence <- Item*
                sequence.Add(new Sequence()
                    .Add(new SequenceItem()
                        .SetCardinality(Cardinality.ZeroOrMore)
                        .Set(new DefinitionReference(item))));

                //  Item <- (AND / NOT)? Primary (QUESTION / STAR / PLUS)?
                item
                    .Add(new Sequence()
                        .Add(new SequenceItem()
                            .SetCardinality(Cardinality.ZeroOrOne)
                            .Set(new Expression()
                                .Add(new Sequence()
                                    .Add(new SequenceItem()
                                        .Set(new DefinitionReference(and))))
                                .Add(new Sequence()
                                    .Add(new SequenceItem()
                                        .Set(new DefinitionReference(not))))))
                        .Add(new SequenceItem()
                            .Set(new DefinitionReference(primary)))
                        .Add(new SequenceItem()
                            .SetCardinality(Cardinality.ZeroOrOne)
                            .Set(new Expression()
                                .Add(new Sequence()
                                    .Add(new SequenceItem()
                                        .Set(new DefinitionReference(question))))
                                .Add(new Sequence()
                                    .Add(new SequenceItem()
                                        .Set(new DefinitionReference(star))))
                                .Add(new Sequence()
                                    .Add(new SequenceItem()
                                        .Set(new DefinitionReference(plus)))))));

                //  Primary <- Identifier !LEFTARROW
                //      / OPEN Expression CLOSE
                //      / Literal / Class / DOT
                primary
                    .Add(new Sequence()
                        .Add(new SequenceItem()
                            .Set(new DefinitionReference(identifier)))
                        .Add(new SequenceItem()
                            .SetPredicate(Predicate.Not)
                            .Set(new DefinitionReference(leftArrow))))
                    .Add(new Sequence()
                        .Add(new SequenceItem()
                            .Set(new DefinitionReference(open)))
                        .Add(new SequenceItem()
                            .Set(new DefinitionReference(expression)))
                        .Add(new SequenceItem()
                            .Set(new DefinitionReference(close))))
                    .Add(new Sequence()
                         .Add(new SequenceItem()
                            .Set(new DefinitionReference(literal))))
                    .Add(new Sequence()
                         .Add(new SequenceItem()
                            .Set(new DefinitionReference(class_))))
                    .Add(new Sequence()
                         .Add(new SequenceItem()
                            .Set(new DefinitionReference(dot))));

                //  # Lexical syntax
                //  Identifier <- IdentStart IdentCont* Spacing
                identifier
                    .Add(new Sequence()
                        .Add(new SequenceItem()
                            .Set(new DefinitionReference(identStart)))
                        .Add(new SequenceItem()
                            .SetCardinality(Cardinality.ZeroOrMore)
                            .Set(new DefinitionReference(identCont)))
                        .Add(new SequenceItem()
                            .Set(new DefinitionReference(spacing))));

                //  IdentStart <- [a-zA-Z_]
                identStart
                    .Add(new Sequence()
                        .Add(new SequenceItem()
                            .Set(new CharClass()
                                .Add(new CharRange('a', 'z'))
                                .Add(new CharRange('A', 'Z'))
                                .Add(new CharRange('_')))));

                //  IdentCont <- IdentStart / [0-9]
                identCont
                    .Add(new Sequence()
                        .Add(new SequenceItem()
                            .Set(new DefinitionReference(identStart))))
                    .Add(new Sequence()
                        .Add(new SequenceItem()
                            .Set(new CharClass()
                                .Add(new CharRange('0', '9')))));

                //  Literal <- [’] (![’] Char)* [’] Spacing
                //      / ["] (!["] Char)* ["] Spacing
                literal
                        .Add(new Sequence()
                            .Add(new SequenceItem()
                                .Set(new CharClass()
                                    .Add(new CharRange('\''))))
                            .Add(new SequenceItem()
                                .SetCardinality(Cardinality.ZeroOrMore)
                                .Set(new Expression()
                                    .Add(new Sequence()
                                        .Add(new SequenceItem()
                                            .SetPredicate(Predicate.Not)
                                            .Set(new CharClass()
                                                .Add(new CharRange('\''))))
                                        .Add(new SequenceItem()
                                            .Set(new DefinitionReference(char_))))))
                            .Add(new SequenceItem()
                                .Set(new CharClass()
                                    .Add(new CharRange('\''))))
                            .Add(new SequenceItem()
                                .Set(new DefinitionReference(spacing))))
                        .Add(new Sequence()
                            .Add(new SequenceItem()
                                .Set(new CharClass()
                                    .Add(new CharRange('\"'))))
                            .Add(new SequenceItem()
                                .SetCardinality(Cardinality.ZeroOrMore)
                                .Set(new Expression()
                                    .Add(new Sequence()
                                        .Add(new SequenceItem()
                                            .SetPredicate(Predicate.Not)
                                            .Set(new CharClass()
                                                .Add(new CharRange('\"'))))
                                        .Add(new SequenceItem()
                                            .Set(new DefinitionReference(char_))))))
                            .Add(new SequenceItem()
                                .Set(new CharClass()
                                    .Add(new CharRange('\"'))))
                            .Add(new SequenceItem()
                                .Set(new DefinitionReference(spacing))));

                //  Class <- ’[’ (!’]’ Range)* ’]’ Spacing
                class_
                    .Add(new Sequence()
                            .Add(new SequenceItem()
                                .Set(new Literal("[")))
                            .Add(new SequenceItem()
                                .SetCardinality(Cardinality.ZeroOrMore)
                                .Set(new Expression()
                                    .Add(new Sequence()
                                        .Add(new SequenceItem()
                                            .SetPredicate(Predicate.Not)
                                            .Set(new Literal("]")))
                                        .Add(new SequenceItem()
                                            .Set(new DefinitionReference(range))))))
                            .Add(new SequenceItem()
                                .Set(new Literal("]")))
                            .Add(new SequenceItem()
                                .Set(new DefinitionReference(spacing))));

                //  Range <- Char ’-’ Char / Char
                range
                    .Add(new Sequence()
                        .Add(new SequenceItem()
                            .Set(new DefinitionReference(char_)))
                        .Add(new SequenceItem()
                            .Set(new Literal("-")))
                        .Add(new SequenceItem()
                            .Set(new DefinitionReference(char_))))
                    .Add(new Sequence()
                        .Add(new SequenceItem()
                            .Set(new DefinitionReference(char_))));

                // Char <- CharEscape / CharUnicode / CharSimple
                char_
                    .Add(new Sequence().Add(new SequenceItem().Set(new DefinitionReference(charEscape))))
                    .Add(new Sequence().Add(new SequenceItem().Set(new DefinitionReference(charUnicode))))
                    .Add(new Sequence().Add(new SequenceItem().Set(new DefinitionReference(charSimple))));

                // CharEscape <- '\\' [nrt'"\[\]\\]
                charEscape
                    .Add(new Sequence()
                        .Add(new SequenceItem()
                            .Set(new Literal("\\")))
                        .Add(new SequenceItem()
                            .Set(new CharClass()
                                .Add(new CharRange('n'))
                                .Add(new CharRange('r'))
                                .Add(new CharRange('t'))
                                .Add(new CharRange('\''))
                                .Add(new CharRange('\"'))
                                .Add(new CharRange('['))
                                .Add(new CharRange(']'))
                                .Add(new CharRange('\\')))));


                // CharUnicode <- '\\x' [0-9A-Fa-f][0-9A-Fa-f][0-9A-Fa-f][0-9A-Fa-f]
                charUnicode
                    .Add(new Sequence()
                        .Add(new SequenceItem()
                            .Set(new Literal("\\x")))
                        .Add(new SequenceItem()
                            .Set(new CharClass()
                                .Add(new CharRange('0', '9'))
                                .Add(new CharRange('A', 'F'))
                                .Add(new CharRange('a', 'f'))))
                        .Add(new SequenceItem()
                            .Set(new CharClass()
                                .Add(new CharRange('0', '9'))
                                .Add(new CharRange('A', 'F'))
                                .Add(new CharRange('a', 'f'))))
                        .Add(new SequenceItem()
                            .Set(new CharClass()
                                .Add(new CharRange('0', '9'))
                                .Add(new CharRange('A', 'F'))
                                .Add(new CharRange('a', 'f'))))
                        .Add(new SequenceItem()
                            .Set(new CharClass()
                                .Add(new CharRange('0', '9'))
                                .Add(new CharRange('A', 'F'))
                                .Add(new CharRange('a', 'f')))));

                // CharSimple <- !'\\' .
                charSimple
                   .Add(new Sequence()
                       .Add(new SequenceItem()
                           .SetPredicate(Predicate.Not)
                           .Set(new Literal("\\")))
                       .Add(new SequenceItem()
                           .Set(new CharAny())));

                //  LEFTARROW <- ’<-’ Spacing
                leftArrow
                    .Add(new Sequence()
                        .Add(new SequenceItem()
                            .Set(new Literal("<-")))
                        .Add(new SequenceItem()
                            .Set(new DefinitionReference(spacing))));

                //  SLASH <- ’/’ Spacing
                slash
                    .Add(new Sequence()
                        .Add(new SequenceItem()
                            .Set(new Literal("/")))
                        .Add(new SequenceItem()
                            .Set(new DefinitionReference(spacing))));

                //  AND <- ’&’ Spacing
                and
                    .Add(new Sequence()
                        .Add(new SequenceItem()
                            .Set(new Literal("&")))
                        .Add(new SequenceItem()
                            .Set(new DefinitionReference(spacing))));

                //  NOT <- ’!’ Spacing
                not
                    .Add(new Sequence()
                        .Add(new SequenceItem()
                            .Set(new Literal("!")))
                        .Add(new SequenceItem()
                            .Set(new DefinitionReference(spacing))));

                //  QUESTION <- ’?’ Spacing
                question
                    .Add(new Sequence()
                        .Add(new SequenceItem()
                            .Set(new Literal("?")))
                        .Add(new SequenceItem()
                            .Set(new DefinitionReference(spacing))));

                //  STAR <- ’*’ Spacing
                star
                    .Add(new Sequence()
                        .Add(new SequenceItem()
                            .Set(new Literal("*")))
                        .Add(new SequenceItem()
                            .Set(new DefinitionReference(spacing))));

                //  PLUS <- ’+’ Spacing
                plus
                    .Add(new Sequence()
                        .Add(new SequenceItem()
                            .Set(new Literal("+")))
                        .Add(new SequenceItem()
                            .Set(new DefinitionReference(spacing))));

                //  OPEN <- ’(’ Spacing
                open
                    .Add(new Sequence()
                        .Add(new SequenceItem()
                            .Set(new Literal("(")))
                        .Add(new SequenceItem()
                            .Set(new DefinitionReference(spacing))));

                //  CLOSE <- ’)’ Spacing
                close
                    .Add(new Sequence()
                        .Add(new SequenceItem()
                            .Set(new Literal(")")))
                        .Add(new SequenceItem()
                            .Set(new DefinitionReference(spacing))));

                //  DOT <- ’.’ Spacing
                dot
                    .Add(new Sequence()
                        .Add(new SequenceItem()
                            .Set(new Literal(".")))
                        .Add(new SequenceItem()
                            .Set(new DefinitionReference(spacing))));

                //  Spacing <- (Space / Comment)*
                spacing
                    .Add(new Sequence()
                        .Add(new SequenceItem()
                            .SetCardinality(Cardinality.ZeroOrMore)
                            .Set(new Expression()
                                .Add(new Sequence()
                                    .Add(new SequenceItem()
                                        .Set(new DefinitionReference(space))))
                                .Add(new Sequence()
                                    .Add(new SequenceItem()
                                        .Set(new DefinitionReference(comment)))))));

                //  Comment <- ’#’ (!EndOfLine .)* EndOfLine
                comment
                    .Add(new Sequence()
                        .Add(new SequenceItem()
                            .Set(new Literal("#")))
                        .Add(new SequenceItem()
                            .SetCardinality(Cardinality.ZeroOrMore)
                            .Set(new Expression()
                                .Add(new Sequence()
                                    .Add(new SequenceItem()
                                        .SetPredicate(Predicate.Not)
                                        .Set(new DefinitionReference(endOfLine)))
                                    .Add(new SequenceItem()
                                        .Set(new CharAny())))))
                        .Add(new SequenceItem()
                            .Set(new DefinitionReference(endOfLine))));

                //  Space <- ’ ’ / ’\t’ / EndOfLine
                space
                    .Add(new Sequence()
                        .Add(new SequenceItem()
                            .Set(new Literal(" "))))
                    .Add(new Sequence()
                        .Add(new SequenceItem()
                            .Set(new Literal("\t"))))
                    .Add(new Sequence()
                        .Add(new SequenceItem()
                            .Set(new DefinitionReference(endOfLine))));

                //  EndOfLine <- ’\r\n’ / ’\n’ / ’\r’
                endOfLine
                    .Add(new Sequence()
                        .Add(new SequenceItem()
                            .Set(new Literal("\r\n"))))
                    .Add(new Sequence()
                        .Add(new SequenceItem()
                            .Set(new Literal("\n"))))
                    .Add(new Sequence()
                        .Add(new SequenceItem()
                            .Set(new Literal("\r"))));

                //  EndOfFile <- !.
                endOfFile
                    .Add(new Sequence()
                        .Add(new SequenceItem()
                            .SetPredicate(Predicate.Not)
                            .Set(new CharAny())));

                if (_arpegesGrammar.Check() != Integrity.Ok) throw new InvalidOperationException("Bad formed grammar");
                return _arpegesGrammar;
            }
        }

        public static Grammar GrammarFromArpegesParseTree(SyntaxNode parseTree) // TODO remettre en internal ou en prive
        {
            Debug.Assert(parseTree != null);
            parseTree = ModelBuilder.transformToAst(parseTree);
            Debug.Assert(parseTree != null);
            if (parseTree.Label != GrammarLabel) throw new InvalidOperationException("0000");


            Grammar grammar = grammarFromSyntaxNode(parseTree);

            Console.WriteLine(grammar.ToString());

            return grammar;
        }

        private static Grammar grammarFromSyntaxNode(SyntaxNode node)
        {
            Debug.Assert(node != null);
            Grammar grammar = new Grammar();

            foreach (SyntaxNode subNode in node.Children)
            {
                if (subNode.Label != DefinitionLabel) throw new InvalidOperationException("0001");
                Definition definition = definitionFromSyntaxNode(grammar, subNode);
                grammar.Add(definition);
            }

            foreach (SyntaxNode subNode in node.Children)
            {
                fillDefinitionFromSyntaxNode(grammar, subNode);
            }

            return grammar;
        }

        private static Definition definitionFromSyntaxNode(Grammar grammar, SyntaxNode node)
        {
            Debug.Assert(node != null);
            ReadOnlyList<SyntaxNode> subNodes = node.Children;
            if (subNodes.Count != 2) throw new InvalidOperationException("1001");
            if (subNodes[0].Label != IdentifierLabel) throw new InvalidOperationException("1002");
            if (subNodes[1].Label != ExpressionLabel) throw new InvalidOperationException("1003");
            //foreach (SyntaxNode subNode in node.Children)
            //{
            //    Console.WriteLine(subNode.Label);
            //}
            Definition definition = new Definition((Identifier)(subNodes[0].ToString()));
            return definition;
        }

        private static void fillDefinitionFromSyntaxNode(Grammar grammar, SyntaxNode node)
        {
            Debug.Assert(node != null);
            ReadOnlyList<SyntaxNode> subNodes = node.Children;
            if (subNodes.Count != 2) throw new InvalidOperationException("1001");
            if (subNodes[0].Label != IdentifierLabel) throw new InvalidOperationException("1002");
            if (subNodes[1].Label != ExpressionLabel) throw new InvalidOperationException("1003");

            // Get definition from grammar
            Definition definition = grammar.GetDefinitionFromName((Identifier)(subNodes[0].ToString()));

            // Get the sequences of the expression
            foreach (SyntaxNode subSubNode in subNodes[1].Children)
            {
                if (subSubNode.Label != SequenceLabel) throw new InvalidOperationException("1004");
                Sequence sequence = sequenceFromSyntaxNode(grammar, subSubNode);
                definition.Add(sequence);
            }
        }

        private static Sequence sequenceFromSyntaxNode(Grammar grammar, SyntaxNode node)
        {
            Debug.Assert(node != null);

            Sequence sequence = new Sequence();
            foreach (SyntaxNode subNode in node.Children)
            {
                if (subNode.Label != ItemLabel) throw new InvalidOperationException("2001");
                SequenceItem item = itemFromSyntaxNode(grammar, subNode);
                sequence.Add(item);
            }
            return sequence;
        }

        private static SequenceItem itemFromSyntaxNode(Grammar grammar, SyntaxNode node)
        {
            Debug.Assert(node != null);
            SequenceItem item = new SequenceItem();
            foreach (SyntaxNode subNode in node.Children)
            {
                if (subNode.Label == NotLabel) item.SetPredicate(Predicate.Not);
                if (subNode.Label == AndLabel) item.SetPredicate(Predicate.And);

                if (subNode.Label == QuestionLabel) item.SetCardinality(Cardinality.ZeroOrOne);
                if (subNode.Label == StarLabel) item.SetCardinality(Cardinality.ZeroOrMore);
                if (subNode.Label == PlusLabel) item.SetCardinality(Cardinality.OneOrMore);

                // TODO on ne doit affecter qu'une fois primary
                if (subNode.Label == PrimaryLabel)
                {
                    // TODO mieux gérer l'aiguillage
                    SyntaxNode next = subNode.Children[0];
                    if (next.Label == IdentifierLabel)
                        item.Set(definitionReferenceFromSyntaxNode(grammar, next));
                    else if (next.Label == ExpressionLabel)
                        item.Set(expressionFromSyntaxNode(grammar, next));
                    else if (next.Label == LiteralLabel)
                        item.Set(literalFromSyntaxNode(grammar, next));
                    else if (next.Label == ClassLabel)
                        item.Set(classFromSyntaxNode(grammar, next));
                    else if (next.Label == DotLabel)
                        item.Set(dotFromSyntaxNode(grammar, next));
                    else 
                        throw new InvalidOperationException("3001");
                }

                //Console.WriteLine(subNode.Label);
            }
            return item;
        }

        private static DefinitionReference definitionReferenceFromSyntaxNode(Grammar grammar, SyntaxNode node)
        {
            return new DefinitionReference(grammar.GetDefinitionFromName((Identifier)node.ToString()));
        }

        private static Expression expressionFromSyntaxNode(Grammar grammar, SyntaxNode node)
        {
            Debug.Assert(node != null);
            Expression expression = new Expression();
            foreach (SyntaxNode subNode in node.Children)
            {
                if (subNode.Label != SequenceLabel) throw new InvalidOperationException("0000");
                expression.Add(sequenceFromSyntaxNode(grammar, subNode));
            }


            return expression;
        }

        private static Literal literalFromSyntaxNode(Grammar grammar, SyntaxNode node)
        {
            return new Literal(node.ToString());
        }

        private static CharClass classFromSyntaxNode(Grammar grammar, SyntaxNode node)
        {
            Debug.Assert(node != null);
            CharClass charClass = new CharClass();
            foreach (SyntaxNode subNode in node.Children)
            {
                ReadOnlyList<SyntaxNode> subSubNodes = subNode.Children;
                if (subSubNodes.Count == 1)
                {
                    charClass.Add(new CharRange(subSubNodes[0].ToString()[0]));
                }
                if (subSubNodes.Count == 2)
                {
                    charClass.Add(new CharRange(subSubNodes[0].ToString()[0], subSubNodes[1].ToString()[0]));
                }

            }
            return charClass;
        
        }

        private static CharAny dotFromSyntaxNode(Grammar grammar, SyntaxNode node)
        {
            return new CharAny();
        }

        public static SyntaxNode transformToAst(SyntaxNode parseTree) // TODO remettre en privé
        {
            SyntaxNode result = parseTree.Transform(
                delegate(SyntaxNode node)
                {
                    // To nothing during preprocessing of the node.
                    return node;
                },
                delegate(SyntaxNode node)
                {
                    Identifier label = node.Label;
                    // Suppress syntaxic elements: white spaces, comments and lines feeds.
                    if (label == SpacingLabel) return null;
                    else if (label == EndOfFileLabel) return null;
                    else if (label == LiteralLabel)
                    {
                        node.RemoveFirst();
                        node.RemoveLast();
                        return node.GetCompacted();
                    }
                    else if (label == IdentifierLabel) return node.GetCompacted();
                    else if (label == DotLabel) return node.GetCompacted();
                    else if (label == CloseLabel) return null;
                    else if (label == OpenLabel) return null;
                    else if (label == PlusLabel) return node.GetCompacted();
                    else if (label == StarLabel) return node.GetCompacted();
                    else if (label == QuestionLabel) return node.GetCompacted();
                    else if (label == NotLabel) return node.GetCompacted();
                    else if (label == AndLabel) return node.GetCompacted();
                    else if (label == SlashLabel) return node.GetCompacted();
                    else if (label == LeftArrowLabel) return node.GetCompacted();
                    else if (label == CharLabel) return node.GetCompacted();
                    else if (label == CharEscapeLabel)
                    {
                        SyntaxTerminalNode replacement = null;
                        if (node.ToString() == "\\n") replacement = new SyntaxTerminalNode("\n", node.Position);
                        else if (node.ToString() == "\\r") replacement = new SyntaxTerminalNode("\r", node.Position);
                        else if (node.ToString() == "\\t") replacement = new SyntaxTerminalNode("\t", node.Position);
                        else if (node.ToString() == "\\'") replacement = new SyntaxTerminalNode("\'", node.Position);
                        else if (node.ToString() == "\"") replacement = new SyntaxTerminalNode("\"", node.Position);
                        else if (node.ToString() == "\\[") replacement = new SyntaxTerminalNode("[", node.Position);
                        else if (node.ToString() == "\\]") replacement = new SyntaxTerminalNode("]", node.Position);
                        else if (node.ToString() == "\\\\") replacement = new SyntaxTerminalNode("\\", node.Position);

                        if (replacement != null)
                        {
                            replacement.Label = CharEscapeLabel;
                            return replacement;
                        }
                    }
                    else if (label == CharUnicodeLabel)
                    {
                        throw new NotImplementedException("Unicode format is not yet supported.");
                        //return new AstTerminal(" ", node.Position).Labelize(node.Label);
                    }
                    else if (label == DefinitionLabel) node.RemoveAllLabel(LeftArrowLabel);
                    else if (label == ExpressionLabel) node.RemoveAllLabel(SlashLabel);
                    else if (label == RangeLabel)
                    {
                        node.RemoveAllLabel(null);
                        //ReadOnlyList<SyntaxNode> subNodes = node.Children;
                        //if (subNodes.Count == 2)
                        //{
                        //    char deb = subNodes[0].ToString()[0];
                        //    char fin = subNodes[1].ToString()[0];
                        //    if (deb > fin)
                        //        throw new InvalidOperationException("Range est mal défini");
                        //    else if (deb == fin)
                        //    {
                        //        SyntaxTerminalNode replacement = new SyntaxTerminalNode(deb.ToString(), node.Position);
                        //        replacement.Label = node.Label;
                        //        return replacement;
                        //    }
                        //    else
                        //    {
                        //        StringBuilder sb = new StringBuilder();
                        //        char cur = deb;
                        //        do
                        //        {
                        //            sb.Append(cur);
                        //            cur++;
                        //        }
                        //        while (cur <= fin);
                        //        SyntaxTerminalNode replacement = new SyntaxTerminalNode(sb.ToString(), node.Position);
                        //        replacement.Label = node.Label;
                        //        return replacement;
                        //    }
                        //}
                    }
                    else if (label == ClassLabel)
                    {
                        node.RemoveFirst();
                        node.RemoveLast();
                        //return node.GetCompacted();
                    }
                    return node;
                });
            return result;
        }

        private static Grammar _arpegesGrammar;
    }
}
