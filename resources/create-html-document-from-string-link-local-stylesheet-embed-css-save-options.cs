// Create an HTMLDocument from a string, link a local stylesheet, embed CSS via SaveOptions, and save as localCssEmbedded.html.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML with a link to a local stylesheet
            string htmlContent = "<!DOCTYPE html><html><head><link rel=\"stylesheet\" href=\"style.css\"></head><body><p>Hello World</p></body></html>";

            // Sample CSS to be saved as a local file
            string cssContent = "p { color: red; }";

            // Determine working directory and paths
            string workingDir = Path.GetFullPath(".");
            string cssPath = Path.Combine(workingDir, "style.css");
            string outputPath = Path.Combine(workingDir, "localCssEmbedded.html");

            // Write the CSS file
            File.WriteAllText(cssPath, cssContent);

            // Create HTMLDocument from the string (using a dummy base URI)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Configure save options to embed linked resources (including CSS)
            var saveOptions = new Aspose.Html.Saving.HTMLSaveOptions();
            saveOptions.ResourceHandlingOptions.Default = Aspose.Html.Saving.ResourceHandling.Embed;

            // Save the document with embedded CSS
            document.Save(outputPath, saveOptions);

            Console.WriteLine("HTML saved at " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}