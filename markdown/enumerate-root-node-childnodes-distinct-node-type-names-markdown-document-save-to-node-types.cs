// For a supplied Markdown document, enumerate root node ChildNodes() to list distinct node type names and save the list to node_types.txt.

using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.md";
            string outputPath = "node_types.txt";

            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "# Sample Title\n\nThis is a sample paragraph.");
            }

            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(inputPath);

            Aspose.Html.Collections.NodeList rootChildren = document.ChildNodes;
            HashSet<string> typeNames = new HashSet<string>();
            for (int i = 0; i < rootChildren.Length; i++)
            {
                Aspose.Html.Dom.Node node = rootChildren[i];
                typeNames.Add(node.GetType().Name);
            }

            File.WriteAllLines(outputPath, typeNames);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}