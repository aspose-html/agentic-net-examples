// Load a website URL and convert it to a single HTML file with embedded resources.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string url = "https://example.com";
            string outputPath = "output.html";

            var document = new Aspose.Html.HTMLDocument(url);
            var options = new Aspose.Html.Saving.HTMLSaveOptions();

            // Embed all resources (CSS, images, fonts, etc.)
            options.ResourceHandlingOptions.Default = Aspose.Html.Saving.ResourceHandling.Embed;
            // Specifically embed JavaScript as well
            options.ResourceHandlingOptions.JavaScript = Aspose.Html.Saving.ResourceHandling.Embed;
            // Limit handling depth and restrict to same host
            options.ResourceHandlingOptions.MaxHandlingDepth = 5;
            options.ResourceHandlingOptions.PageUrlRestriction = Aspose.Html.Saving.UrlRestriction.SameHost;

            document.Save(outputPath, options);
            Console.WriteLine("HTML saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}