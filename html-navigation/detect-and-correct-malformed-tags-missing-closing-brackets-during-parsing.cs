// Detect and correct malformed tags such as missing closing brackets during parsing.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample malformed HTML (missing closing tags and brackets)
            string htmlContent = "<html><body><p>Paragraph<div>Unclosed div</p></body></html>";

            // Load the malformed HTML using the two‑argument constructor (content, baseUri)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Define output path for the corrected HTML
            string outputPath = "corrected.html";

            // Save the document; Aspose.HTML will automatically fix malformed markup
            var saveOptions = new Aspose.Html.Saving.HTMLSaveOptions();
            document.Save(outputPath, saveOptions);

            // Output the corrected HTML content
            string correctedHtml = System.IO.File.ReadAllText(outputPath);
            System.Console.WriteLine("Corrected HTML saved to: " + outputPath);
            System.Console.WriteLine("----- Corrected HTML -----");
            System.Console.WriteLine(correctedHtml);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}