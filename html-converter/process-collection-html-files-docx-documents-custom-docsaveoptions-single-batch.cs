// Process a collection of HTML files into DOCX documents with custom DocSaveOptions in a single batch.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define a collection of HTML file paths
            string[] inputFiles = new string[] { "sample1.html", "sample2.html" };

            // Create minimal sample HTML files if they do not exist
            foreach (string path in inputFiles)
            {
                if (!System.IO.File.Exists(path))
                {
                    System.IO.File.WriteAllText(path, "<html><body><h1>Sample Content</h1></body></html>");
                }
            }

            // Process each HTML file and convert it to DOCX
            foreach (string inputPath in inputFiles)
            {
                // Load the HTML document from file
                Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

                // Configure custom DocSaveOptions
                Aspose.Html.Saving.DocSaveOptions options = new Aspose.Html.Saving.DocSaveOptions();
                options.DocumentFormat = Aspose.Html.Rendering.Doc.DocumentFormat.DOCX;

                // Determine the output DOCX file path
                string outputPath = System.IO.Path.ChangeExtension(inputPath, ".docx");

                // Perform the conversion
                Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

                System.Console.WriteLine($"Converted '{inputPath}' to '{outputPath}'.");
            }
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}