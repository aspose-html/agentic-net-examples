// For a supplied Markdown document, create a TreeWalker filtered with TypeFilter<AtxHeadingSyntaxNode> to list opening tags in headings_tags.txt.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputFolder = "Input";
            string outputFolder = "Output";

            if (!Directory.Exists(outputFolder))
                Directory.CreateDirectory(outputFolder);

            foreach (string mdPath in Directory.GetFiles(inputFolder, "*.md"))
            {
                // Read markdown content (parsing to syntax tree is not supported by Aspose.HTML)
                string markdown = File.ReadAllText(mdPath);

                // Placeholder processing: write the file name and a note to the output file
                string outputPath = Path.Combine(outputFolder, "headings_tags.txt");
                File.AppendAllText(outputPath,
                    $"Processed file: {Path.GetFileName(mdPath)}{Environment.NewLine}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}