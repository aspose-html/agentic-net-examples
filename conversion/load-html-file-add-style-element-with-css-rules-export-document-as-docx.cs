// Load an HTML file, add a <style> element with CSS rules, and export the document as a DOCX file.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputPath = "sample.html";
            string outputPath = "output.docx";

            // Create a minimal HTML file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head></head><body><p>Hello World</p></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Create a <style> element with CSS rules
            Aspose.Html.Dom.Element style = document.CreateElement("style");
            style.TextContent = "p { color: blue; }";

            // Append the style element to the <head>
            Aspose.Html.HTMLElement head = (Aspose.Html.HTMLElement)document.GetElementsByTagName("head")[0];
            head.AppendChild(style);

            // Prepare DOCX save options
            Aspose.Html.Saving.DocSaveOptions docOptions = new Aspose.Html.Saving.DocSaveOptions();
            docOptions.DocumentFormat = Aspose.Html.Rendering.Doc.DocumentFormat.DOCX;

            // Convert and save the document as DOCX
            Aspose.Html.Converters.Converter.ConvertHTML(document, docOptions, outputPath);

            Console.WriteLine($"Document successfully saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}