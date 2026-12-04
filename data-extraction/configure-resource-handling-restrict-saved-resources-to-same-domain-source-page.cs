// Configure ResourceHandlingOptions to restrict saved resources to the same domain as the source page.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Source page URL
            string sourceUrl = "https://example.com";

            // Load the HTML document from the URL
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(sourceUrl);

            // Configure save options with resource handling restrictions
            Aspose.Html.Saving.HTMLSaveOptions options = new Aspose.Html.Saving.HTMLSaveOptions();
            options.ResourceHandlingOptions.PageUrlRestriction = Aspose.Html.Saving.UrlRestriction.SameHost;
            options.ResourceHandlingOptions.MaxHandlingDepth = 5; // optional depth limit

            // Output file path
            string outputPath = "output.html";

            // Save the document with the configured options
            document.Save(outputPath, options);

            System.Console.WriteLine("Document saved successfully to: " + outputPath);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}