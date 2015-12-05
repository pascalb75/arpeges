using System;
using System.Collections.Generic;
using System.Text;

namespace Arpeges.Parser
{
    internal class ArpegesParser : ConcreteParser
    {
        public ArpegesParser()
        {
            DefinitionParseNode grammar = new DefinitionParseNode((Identifier)"Grammar");
            DefinitionParseNode definition = new DefinitionParseNode((Identifier)"Definition");
            DefinitionParseNode expression = new DefinitionParseNode((Identifier)"Expression");
            DefinitionParseNode sequence = new DefinitionParseNode((Identifier)"Sequence");
            DefinitionParseNode item = new DefinitionParseNode((Identifier)"Item");
            DefinitionParseNode primary = new DefinitionParseNode((Identifier)"Primary");
            DefinitionParseNode identifier = new DefinitionParseNode((Identifier)"Identifier");
            DefinitionParseNode identStart = new DefinitionParseNode((Identifier)"IdentStart");
            DefinitionParseNode identCont = new DefinitionParseNode((Identifier)"IdentCont");
            DefinitionParseNode literal = new DefinitionParseNode((Identifier)"Literal");
            DefinitionParseNode class_ = new DefinitionParseNode((Identifier)"Class");
            DefinitionParseNode range = new DefinitionParseNode((Identifier)"Range");
            DefinitionParseNode char_ = new DefinitionParseNode((Identifier)"Char");
            DefinitionParseNode charEscape = new DefinitionParseNode((Identifier)"CharEscape");
            DefinitionParseNode charUnicode = new DefinitionParseNode((Identifier)"CharUnicode");
            DefinitionParseNode charSimple = new DefinitionParseNode((Identifier)"CharSimple");
            DefinitionParseNode leftArrow = new DefinitionParseNode((Identifier)"LeftArrow");
            DefinitionParseNode slash = new DefinitionParseNode((Identifier)"Slash");
            DefinitionParseNode and = new DefinitionParseNode((Identifier)"And");
            DefinitionParseNode not = new DefinitionParseNode((Identifier)"Not");
            DefinitionParseNode question = new DefinitionParseNode((Identifier)"Question");
            DefinitionParseNode star = new DefinitionParseNode((Identifier)"Star");
            DefinitionParseNode plus = new DefinitionParseNode((Identifier)"Plus");
            DefinitionParseNode open = new DefinitionParseNode((Identifier)"Open");
            DefinitionParseNode close = new DefinitionParseNode((Identifier)"Close");
            DefinitionParseNode dot = new DefinitionParseNode((Identifier)"Dot");
            DefinitionParseNode spacing = new DefinitionParseNode((Identifier)"Spacing");
            DefinitionParseNode comment = new DefinitionParseNode((Identifier)"Comment");
            DefinitionParseNode space = new DefinitionParseNode((Identifier)"Space");
            DefinitionParseNode endOfLine = new DefinitionParseNode((Identifier)"EndOfLine");
            DefinitionParseNode endOfFile = new DefinitionParseNode((Identifier)"EndOfFile");

            Add(grammar);
            Add(definition);
            Add(expression);
            Add(sequence);
            Add(item);
            Add(primary);
            Add(identifier);
            Add(identStart);
            Add(identCont);
            Add(literal);
            Add(class_);
            Add(range);
            Add(char_);
            Add(charEscape);
            Add(charUnicode);
            Add(charSimple);
            Add(leftArrow);
            Add(slash);
            Add(and);
            Add(not);
            Add(question);
            Add(star);
            Add(plus);
            Add(open);
            Add(close);
            Add(dot);
            Add(spacing);
            Add(comment);
            Add(space);
            Add(endOfLine);
            Add(endOfFile);

            //  Grammar <- Spacing Definition+ EndOfFile
            grammar.Set(new SequenceParseNode()
                    .Add(spacing)
                    .Add(new OneOrMoreParseNode()
                        .Set(definition))
                    .Add(endOfFile));
            //  Definition <- Identifier LEFTARROW Expression
            definition.Set(new SequenceParseNode()
                    .Add(identifier)
                    .Add(leftArrow)
                    .Add(expression));
            //  Expression <- Sequence (SLASH Sequence)*
            expression.Set(new SequenceParseNode()
                    .Add(sequence)
                    .Add(new ZeroOrMoreParseNode()
                        .Set(new SequenceParseNode()
                            .Add(slash)
                            .Add(sequence))));
            //  Sequence <- Prefix*
            sequence.Set(new ZeroOrMoreParseNode()
                        .Set(item));
            //  Item <- (AND / NOT)? Primary (QUESTION / STAR / PLUS)?
            item.Set(new SequenceParseNode()
                    .Add(new ZeroOrOneParseNode()
                        .Set(new ExpressionParseNode()
                            .Add(and)
                            .Add(not)))
                    .Add(primary)
                    .Add(new ZeroOrOneParseNode()
                        .Set(new ExpressionParseNode()
                            .Add(question)
                            .Add(star)
                            .Add(plus))));
            //  Primary <- Identifier !LEFTARROW
            //      / OPEN Expression CLOSE
            //      / Literal / Class / DOT
            primary.Set(new ExpressionParseNode()
                    .Add(new SequenceParseNode()
                        .Add(identifier)
                        .Add(new NotPredicateParseNode()
                            .Set(leftArrow)))
                    .Add(new SequenceParseNode()
                        .Add(open)
                        .Add(expression)
                        .Add(close))
                    .Add(literal)
                    .Add(class_)
                    .Add(dot));
            //  # Lexical syntax
            //  Identifier <- IdentStart IdentCont* Spacing
            identifier.Set(new SequenceParseNode()
                    .Add(identStart)
                    .Add(new ZeroOrMoreParseNode()
                        .Set(identCont))
                    .Add(spacing));
            //  IdentStart <- [a-zA-Z_]
            identStart.Set(new CharClassParseNode().Add('a', 'z').Add('A', 'Z').Add('_'));
            //  IdentCont <- IdentStart / [0-9]
            identCont.Set(new ExpressionParseNode()
                    .Add(identStart)
                    .Add(new CharClassParseNode().Add('0', '9')));
            //  Literal <- [’] (![’] Char)* [’] Spacing
            //      / ["] (!["] Char)* ["] Spacing
            literal.Set(new ExpressionParseNode()
                    .Add(new SequenceParseNode()
                        .Add(new CharClassParseNode().Add('\''))
                        .Add(new ZeroOrMoreParseNode()
                            .Set(new SequenceParseNode()
                                .Add(new NotPredicateParseNode()
                                    .Set(new CharClassParseNode().Add('\'')))
                                .Add(char_)))
                        .Add(new CharClassParseNode().Add('\''))
                        .Add(spacing))
                    .Add(new SequenceParseNode()
                        .Add(new CharClassParseNode().Add('\"'))
                        .Add(new ZeroOrMoreParseNode()
                            .Set(new SequenceParseNode()
                                .Add(new NotPredicateParseNode()
                                    .Set(new CharClassParseNode().Add('\"')))
                                .Add(char_)))
                        .Add(new CharClassParseNode().Add('\"'))
                        .Add(spacing)));
            //  Class <- ’[’ (!’]’ Range)* ’]’ Spacing
            class_.Set(new SequenceParseNode()
                        .Add(new LiteralParseNode().Set("["))
                        .Add(new ZeroOrMoreParseNode()
                            .Set(new SequenceParseNode()
                                .Add(new NotPredicateParseNode()
                                    .Set(new LiteralParseNode().Set("]")))
                                .Add(range)))
                        .Add(new LiteralParseNode().Set("]"))
                        .Add(spacing));
            //  Range <- Char ’-’ Char / Char
            range.Set(new ExpressionParseNode()
                        .Add(new SequenceParseNode()
                            .Add(char_)
                            .Add(new LiteralParseNode().Set("-"))
                            .Add(char_))
                        .Add(char_));
            //  Char <- ’\\’ [nrt’"\[\]\\]
            //      / ’\\’ [0-2][0-7][0-7]
            //      / ’\\’ [0-7][0-7]?
            //      / !’\\’ .
            char_.Set(new ExpressionParseNode()
                        .Add(charEscape)
                        .Add(charUnicode)
                        .Add(charSimple));
            charEscape.Set(new SequenceParseNode()
                    .Add(new LiteralParseNode().Set("\\"))
                    .Add(new CharClassParseNode().Add('n').Add('r').Add('t').Add('\'').Add('\"').Add('[').Add(']').Add('\\')));
            charUnicode.Set(new ExpressionParseNode()
                    .Add(new SequenceParseNode()
                        .Add(new LiteralParseNode().Set("\\"))
                        .Add(new CharClassParseNode().Add('0', '2'))
                        .Add(new CharClassParseNode().Add('0', '7'))
                        .Add(new CharClassParseNode().Add('0', '7')))
                    .Add(new SequenceParseNode()
                        .Add(new LiteralParseNode().Set("\\"))
                        .Add(new CharClassParseNode().Add('0', '7'))
                        .Add(new ZeroOrOneParseNode()
                            .Set(new CharClassParseNode().Add('0', '7')))));
            charSimple.Set(new SequenceParseNode()
                        .Add(new NotPredicateParseNode()
                            .Set(new LiteralParseNode().Set("\\")))
                        .Add(new AnyCharParseNode()));
            //  LEFTARROW <- ’<-’ Spacing
            leftArrow.Set(new SequenceParseNode()
                        .Add(new LiteralParseNode().Set("<-"))
                        .Add(spacing));
            //  SLASH <- ’/’ Spacing
            slash.Set(new SequenceParseNode()
                        .Add(new LiteralParseNode().Set("/"))
                        .Add(spacing));
            //  AND <- ’&’ Spacing
            and.Set(new SequenceParseNode()
                        .Add(new LiteralParseNode().Set("&"))
                        .Add(spacing));
            //  NOT <- ’!’ Spacing
            not.Set(new SequenceParseNode()
                        .Add(new LiteralParseNode().Set("!"))
                        .Add(spacing));
            //  QUESTION <- ’?’ Spacing
            question.Set(new SequenceParseNode()
                        .Add(new LiteralParseNode().Set("?"))
                        .Add(spacing));
            //  STAR <- ’*’ Spacing
            star.Set(new SequenceParseNode()
                        .Add(new LiteralParseNode().Set("*"))
                        .Add(spacing));
            //  PLUS <- ’+’ Spacing
            plus.Set(new SequenceParseNode()
                        .Add(new LiteralParseNode().Set("+"))
                        .Add(spacing));
            //  OPEN <- ’(’ Spacing
            open.Set(
                new SequenceParseNode()
                        .Add(new LiteralParseNode().Set("("))
                        .Add(spacing));
            //  CLOSE <- ’)’ Spacing
            close.Set(new SequenceParseNode()
                        .Add(new LiteralParseNode().Set(")"))
                        .Add(spacing));
            //  DOT <- ’.’ Spacing
            dot.Set(new SequenceParseNode()
                        .Add(new LiteralParseNode().Set("."))
                        .Add(spacing));
            //  Spacing <- (Space / Comment)*
            spacing.Set(new ZeroOrMoreParseNode()
                        .Set(new ExpressionParseNode()
                            .Add(space)
                            .Add(comment)));
            //  Comment <- ’#’ (!EndOfLine .)* EndOfLine
            comment.Set(new SequenceParseNode()
                        .Add(new LiteralParseNode().Set("#"))
                        .Add(new ZeroOrMoreParseNode()
                            .Set(new SequenceParseNode()
                                .Add(new NotPredicateParseNode()
                                    .Set(endOfLine))
                                .Add(new AnyCharParseNode())))
                        .Add(endOfLine));
            //  Space <- ’ ’ / ’\t’ / EndOfLine
            space.Set(new ExpressionParseNode()
                        .Add(new LiteralParseNode().Set(" "))
                        .Add(new LiteralParseNode().Set("\t"))
                        .Add(endOfLine));
            //  EndOfLine <- ’\r\n’ / ’\n’ / ’\r’
            endOfLine.Set(new ExpressionParseNode()
                        .Add(new LiteralParseNode().Set("\r\n"))
                        .Add(new LiteralParseNode().Set("\n"))
                        .Add(new LiteralParseNode().Set("\r")));
            //  EndOfFile <- !.
            endOfFile.Set(new NotPredicateParseNode()
                        .Set(new AnyCharParseNode()));
        }

        public static string Grammar
        {
            get { return Resources.ArpegesGrammar; }
        }
    }
}
