// Load all .md files from a directory and parse each into separate syntax trees.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputFolder = "MarkdownFiles";

            // Ensure the input folder exists; create a minimal sample file if needed.
            if (!System.IO.Directory.Exists(inputFolder))
            {
                System.IO.Directory.CreateDirectory(inputFolder);
                string samplePath = System.IO.Path.Combine(inputFolder, "sample.md");
                System.IO.File.WriteAllText(samplePath, "# Sample Markdown\nThis is a sample markdown file.");
            }

            // Load all .md files from the directory.
            foreach (string mdPath in System.IO.Directory.GetFiles(inputFolder, "*.md"))
            {
                string content = System.IO.File.ReadAllText(mdPath);

                // Aspose.HTML does not provide a direct parser to convert Markdown text
                // into a MarkdownSyntaxTree. Parsing into separate syntax trees is therefore
                // not supported by the current API. The content can be processed or
                // converted using other Aspose.HTML features if required.

                System.Console.WriteLine($"Loaded markdown file: {mdPath}");
                System.Console.WriteLine($"Content length: {content.Length}");
            }
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}