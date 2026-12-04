// Load an HTML file with HTMLDocument, configure MHTMLSaveOptions to restrict resources, convert to MHTML, and write the archive.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "input.html";
            string outputPath = "output.mhtml";

            // Load the HTML document from file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(sourcePath);

            // Configure MHTML save options to limit resource handling depth
            Aspose.Html.Saving.MHTMLSaveOptions options = new Aspose.Html.Saving.MHTMLSaveOptions();
            options.ResourceHandlingOptions.MaxHandlingDepth = 2;

            // Convert the HTML document to MHTML and save the archive
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            System.Console.WriteLine("MHTML conversion completed successfully.");
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}