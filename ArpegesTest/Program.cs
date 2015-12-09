using System;
using System.Collections.Generic;
using System.Text;
using System.Diagnostics;
using System.IO;

using Arpeges;
using Arpeges.Model;
using Arpeges.Parser;
using Arpeges.Syntax;

namespace ArpegesTest
{
    class Program
    {
        static void Main(string[] args)
        {
            Stopwatch sw = new Stopwatch();
            Parser arpegesParser = ParserBuilder.CreateBootStrapArpegesParser();
            String toBeParsed = ParserBuilder.ArpegesGrammarText;

            Result result = arpegesParser.Parse((Identifier)"Grammar", toBeParsed);
            result = arpegesParser.Parse((Identifier)"Grammar", toBeParsed);
            result = arpegesParser.Parse((Identifier)"Grammar", toBeParsed);

            sw.Start();
            result = arpegesParser.Parse((Identifier)"Grammar", toBeParsed);
            sw.Stop();

            if (result.IsMatching)
            {
                MatchResult matchResult = (MatchResult)result;
                SyntaxNode syntaxParseTree = matchResult.ParseTrees[0];
                //Console.WriteLine(parseSyntaxTree.ToStringRecursive());
                SyntaxNode abstractSyntaxTree = ModelBuilder.transformToAst(syntaxParseTree);
                Console.WriteLine(syntaxParseTree.ToStringRecursive());
                Console.WriteLine(string.Format("Durée: {0}", sw.ElapsedMilliseconds));
                Console.ReadKey(true);
            }
            else
            {
                DontMatchResult dontMatchResult = (DontMatchResult)result;
                Console.WriteLine(dontMatchResult.ParseErrors.ToString());
            }

            //
            // Test a simple grammar
            //

            string calcGrammar =
@"Grammar <- Spacing Expression EndOfFile
Expression <- Int (Operator Int)*
Operator <- Plus / Minus
Plus <- '+' Spacing
Minus <- '-' Spacing
Digit <- [1234567890]
Int <- Digit+ Spacing
Spacing <- (Space / Comment)*
Comment <- '#' (!EndOfLine .)* EndOfLine
Space <- ' ' / '\t' / EndOfLine
EndOfLine <- '\r\n' / '\n' / '\r'
EndOfFile <- !.
";

            string calc =
@"    235 + 785-69 +7    ";

            Console.WriteLine("**************************************************");
            // Build parser from grammar.
            Parser calcParser = ParserBuilder.CreateParser(new StringSource(calcGrammar));
            // Parse text
            Result calcResult = calcParser.Parse((Identifier)"Grammar", new StringSource(calc));

            SyntaxNode tree = ((MatchResult)calcResult).ParseTrees[0];
            // Concrete Syntax tree to AST
            tree.Transform(
                delegate(SyntaxNode node)
                {
                    // To nothing during preprocessing of the node.
                    return node;
                },
                delegate(SyntaxNode node)
                {
                    Identifier label = node.Label;
                    if (label == (Identifier)"Spacing") return null;
                    if (label == (Identifier)"EndOfFile") return null;
                    if (label == (Identifier)"Int") return node.GetCompacted();
                    if (label == (Identifier)"Plus") return node.GetCompacted();
                    if (label == (Identifier)"Minus") return node.GetCompacted();
                    return node;
                });
            // Show results.
            Console.Write(tree.ToStringRecursive());

            Console.ReadKey(true);

        }
    }
}
