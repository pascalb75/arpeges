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
        }
    }
}
