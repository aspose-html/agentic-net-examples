// Create a document, add a link to external CSS, and ensure styles are applied after rendering.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare temporary folder for HTML and CSS files
            string currentDir = Directory.GetCurrentDirectory();
            string tempDir = Path.Combine(currentDir, "temp");
            Directory.CreateDirectory(tempDir);

            // Create external CSS file
            string cssPath = Path.Combine(tempDir, "style.css");
            string cssContent = "body { background-color: lightblue; } p { color: red; }";
            File.WriteAllText(cssPath, cssContent);

            // HTML content linking the external CSS
            string htmlContent = "<!DOCTYPE html><html><head><link rel=\"stylesheet\" href=\"style.css\" /></head><body><p>Hello, styled world!</p></body></html>";

            // Base URI pointing to the temporary folder
            string baseUri = new Uri(tempDir + Path.DirectorySeparatorChar).AbsoluteUri;

            // Load HTML document with base URI so the CSS can be resolved
            var document = new Aspose.Html.HTMLDocument(htmlContent, baseUri);

            // Render the document to PDF, ensuring styles are applied
            string outputPath = Path.Combine(currentDir, "output.pdf");
            var device = new Aspose.Html.Rendering.Pdf.PdfDevice(outputPath);
            document.RenderTo(device);

            Console.WriteLine("PDF generated successfully at: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}