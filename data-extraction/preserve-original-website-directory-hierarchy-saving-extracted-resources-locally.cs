// Preserve the original website directory hierarchy when saving extracted resources locally.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Input URL of the website to extract
            string inputUrl = "https://example.com";

            // Output folder where HTML and resources will be saved
            string outputFolder = "output";

            // Ensure the output directory exists
            Directory.CreateDirectory(outputFolder);

            // Load the HTML document from the URL
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputUrl);

            // Configure save options to preserve resource hierarchy
            Aspose.Html.Saving.HTMLSaveOptions options = new Aspose.Html.Saving.HTMLSaveOptions();
            options.ResourceHandlingOptions.MaxHandlingDepth = 10;
            options.ResourceHandlingOptions.PageUrlRestriction = Aspose.Html.Saving.UrlRestriction.SameHost;

            // Use FileSystemResourceHandler to save resources preserving original hierarchy
            Aspose.Html.Saving.ResourceHandlers.FileSystemResourceHandler handler =
                new Aspose.Html.Saving.ResourceHandlers.FileSystemResourceHandler(outputFolder);

            // Save the document and its resources
            document.Save(handler, options);

            Console.WriteLine("Website saved successfully to: " + Path.GetFullPath(outputFolder));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}