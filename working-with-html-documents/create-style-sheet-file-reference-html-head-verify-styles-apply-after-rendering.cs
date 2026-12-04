// Create a style sheet file, reference it in the HTML head, and verify styles apply after rendering.

using System;
using System.IO;

public class Program
{
    public static void Main()
    {
        try
        {
            // Prepare working directory
            string workDir = Path.Combine(Path.GetTempPath(), "AsposeHtmlStyleExample");
            Directory.CreateDirectory(workDir);

            // Paths for CSS, HTML and output image
            string cssPath = Path.Combine(workDir, "style.css");
            string htmlPath = Path.Combine(workDir, "index.html");
            string outputImagePath = Path.Combine(workDir, "output.png");

            // Write a simple style sheet
            File.WriteAllText(cssPath, "body { background-color: rgb(229, 243, 253); }");

            // Write HTML that references the style sheet
            string htmlContent = "<!DOCTYPE html><html><head><link rel=\"stylesheet\" href=\"style.css\" /></head><body><p>Hello, Aspose.HTML!</p></body></html>";
            File.WriteAllText(htmlPath, htmlContent);

            // Base URI for the document (folder containing the CSS file)
            string baseUri = "file:///" + workDir.Replace("\\", "/") + "/";

            // Load the HTML document with the base URI so the stylesheet can be resolved
            var document = new Aspose.Html.HTMLDocument(htmlContent, baseUri);

            // Render the document to a PNG image
            var imageOptions = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);
            Aspose.Html.Converters.Converter.ConvertHTML(htmlContent, baseUri, imageOptions, outputImagePath);

            Console.WriteLine("Rendered image saved to: " + outputImagePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}