// Convert HTML to PDF after inserting TOC and setting HorizontalResolution 150, save as toc_hres.pdf.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "sample.html";
            string savePath = "toc_hres.pdf";

            if (!File.Exists(sourcePath))
            {
                File.WriteAllText(sourcePath, "<html><head><title>Sample</title></head><body><h1>Heading 1</h1><p>Content.</p><h2>Subheading</h2></body></html>");
            }

            HTMLDocument document = new HTMLDocument(sourcePath);

            // Create a simple TOC element
            Element tocElement = document.CreateElement("div");
            HTMLElement toc = (HTMLElement)tocElement;
            toc.InnerHTML = "<h2>Table of Contents</h2><ul><li>Heading 1</li><li>Subheading</li></ul>";

            // Insert TOC at the beginning of the body
            if (document.Body.FirstChild != null)
            {
                document.Body.InsertBefore(tocElement, document.Body.FirstChild);
            }
            else
            {
                document.Body.AppendChild(tocElement);
            }

            PdfSaveOptions options = new PdfSaveOptions();
            options.HorizontalResolution = 150;
            options.VerticalResolution = 150;

            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);

            Console.WriteLine("Conversion completed successfully. Output saved to: " + Path.GetFullPath(savePath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}