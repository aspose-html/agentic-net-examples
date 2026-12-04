// Set the maximum crawl depth for linked pages when converting an entire website to HTML.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Note: Aspose.HTML does not provide a built‑in website crawler.
            // The MaxHandlingDepth property limits how deep linked resources are processed
            // during a single document save operation.

            string sourceUrl = "https://example.com";
            string outputPath = "output.html";

            // Load the HTML document from the URL.
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(sourceUrl);

            // Configure save options with a maximum handling depth.
            Aspose.Html.Saving.HTMLSaveOptions options = new Aspose.Html.Saving.HTMLSaveOptions();
            options.ResourceHandlingOptions.MaxHandlingDepth = 2; // Set desired crawl depth.

            // Save the document (and its linked resources up to the specified depth) to a file.
            document.Save(outputPath, options);

            System.Console.WriteLine($"Document saved to '{outputPath}' with MaxHandlingDepth = {options.ResourceHandlingOptions.MaxHandlingDepth}.");
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}