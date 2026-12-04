// Create a document, add a link element referencing a stylesheet, and ensure stylesheet loads on render.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

public class Program
{
    public static void Main()
    {
        try
        {
            // Create a temporary folder for the example files
            string tempFolder = Path.Combine(Path.GetTempPath(), "AsposeHtmlExample");
            Directory.CreateDirectory(tempFolder);

            // Write a simple stylesheet that changes the background color
            string cssPath = Path.Combine(tempFolder, "style.css");
            File.WriteAllText(cssPath, "body { background-color: #FFCCCC; }");

            // Base URI for the document (folder containing the stylesheet)
            string baseUri = new Uri(tempFolder + Path.DirectorySeparatorChar).AbsoluteUri;

            // Minimal HTML content
            string htmlContent = "<html><head></head><body><p>Hello World</p></body></html>";

            // Create the HTML document with inline content and a base URI
            HTMLDocument document = new HTMLDocument(htmlContent, baseUri);

            // Create a <link> element referencing the stylesheet
            Element link = document.CreateElement("link");
            link.SetAttribute("rel", "stylesheet");
            link.SetAttribute("href", "style.css");

            // Append the <link> element to the <head> section
            HTMLElement head = (HTMLElement)document.GetElementsByTagName("head")[0];
            head.AppendChild(link);

            // Render the document to PDF to ensure the stylesheet is applied
            PdfSaveOptions pdfOptions = new PdfSaveOptions();
            string outputPdf = Path.Combine(tempFolder, "output.pdf");
            Aspose.Html.Converters.Converter.ConvertHTML(document, pdfOptions, outputPdf);

            Console.WriteLine("PDF generated at: " + outputPdf);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}