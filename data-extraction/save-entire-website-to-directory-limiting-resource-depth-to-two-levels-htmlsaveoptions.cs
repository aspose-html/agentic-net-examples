// Save an entire website to a directory while limiting resource depth to two levels using HTMLSaveOptions.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Saving;

class Program
{
    static void Main()
    {
        try
        {
            // URL of the website root page to save
            string siteUrl = "https://example.com";

            // Output directory where the website will be saved
            string outputPath = "SavedSite";

            // Ensure the output directory exists
            Directory.CreateDirectory(outputPath);

            // Load the website page
            HTMLDocument document = new HTMLDocument(siteUrl);

            // Configure save options with resource depth limit
            HTMLSaveOptions options = new HTMLSaveOptions();
            options.ResourceHandlingOptions.MaxHandlingDepth = 2;
            options.ResourceHandlingOptions.PageUrlRestriction = UrlRestriction.SameHost;

            // Save the page and its resources to the output directory
            document.Save(outputPath, options);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}