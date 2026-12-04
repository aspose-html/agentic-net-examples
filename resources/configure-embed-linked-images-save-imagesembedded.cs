// Configure SaveOptions.ResourceHandlingOptions to embed linked images, then save as imagesEmbedded.html.

using System;
using Aspose.Html;
using Aspose.Html.Saving;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML with a linked image
            string htmlContent = "<html><body><h1>Embedded Image Example</h1><img src=\"https://example.com/image.png\" alt=\"Sample Image\" /></body></html>";

            // Create HTML document from inline content
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Configure save options to embed linked resources (images)
            Aspose.Html.Saving.HTMLSaveOptions options = new Aspose.Html.Saving.HTMLSaveOptions();
            options.ResourceHandlingOptions.Default = Aspose.Html.Saving.ResourceHandling.Embed;

            // Save the document with embedded resources
            string outputPath = "imagesEmbedded.html";
            document.Save(outputPath, options);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}