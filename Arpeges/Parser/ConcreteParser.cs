using System;
using System.Collections.Generic;
using System.Text;

namespace Arpeges.Parser
{
    internal class ConcreteParser : Parser
    {
        List<DefinitionParseNode> definitions = new List<DefinitionParseNode>();

        /// <summary>
        /// Add a new definition parse node to the parser.
        /// </summary>
        /// <param name="definition">the definition parse node to add.</param>
        /// <returns>this instance.</returns>
        public ConcreteParser Add(DefinitionParseNode definition)
        {
            Identifier name = definition.Name;
            if (GetDefinition(name) != null)
                throw new InvalidOperationException(string.Format("'{0}' is already used as definition name.", name));
            this.definitions.Add(definition);
            return this;
        }

        /// <summary>
        /// Get a definition parse node from it's identifier.
        /// </summary>
        /// <param name="name">Must not be null.</param>
        /// <returns>the parse node corresponding to the definition identified by name.</returns>
        public DefinitionParseNode GetDefinition(Identifier name)
        {
            if (name == null) throw new ArgumentNullException("name");
            foreach (DefinitionParseNode def in this.definitions)
                if (def.Name == name) return def; // Found.
            return null; // Not found.
        }

#if DEBUG
        public override string GetGrammarAsText()
        {
            StringBuilder sb = new StringBuilder();
            foreach (DefinitionParseNode definition in definitions)
                sb.AppendLine(definition.GetDefinitionAsText());
            return sb.ToString();
        }
#endif

        public override Result Parse(Identifier rootDefinitionIdentifier, Source source)
        {
            if (rootDefinitionIdentifier == null) throw new ArgumentNullException("rootDefinitionIdentifier");
            if (source == null) throw new ArgumentNullException("source");
            DefinitionParseNode root = GetDefinition(rootDefinitionIdentifier);
            // FIXME: not returning null anymore, exception instead.
            if (root == null) throw new InvalidOperationException(string.Format("Definition {0} not found in parser", rootDefinitionIdentifier));
            Result result = parse(root, source);
            return result;
        }

        /// <summary>
        /// Parse.
        /// </summary>
        /// <param name="rootParseContext">The context corresponding to the root definition of the parsing expression grammar.</param>
        /// <param name="source">The source to be parsed.</param>
        /// <returns>The parse result.</returns>
        Result parse(DefinitionParseNode root, Source source)
        {
            if (root == null) throw new ArgumentNullException("root");
            if (source == null) throw new ArgumentNullException("source");
            Result result = null;
            // Start iteration.
            ParseContext context = root.StartParse(source, (res) => result = res );
            while (context != null)
            {
                // Continue iteration using the top context.
                context = context.ContinueParse();
            }
            System.Diagnostics.Debug.Assert(result != null);
            return result;
        }
    }
}