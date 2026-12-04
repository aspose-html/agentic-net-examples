// Using supplied local HTML, generate heading IDs, insert PDF bookmarks, convert to PDF with HorizontalResolution 150, save.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "input.html";
            string savePath = "output.pdf";

            if (!File.Exists(sourcePath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Heading One</h1><h2>Heading Two</h2><h3>Heading Three</h3></body></html>";
                File.WriteAllText(sourcePath, sampleHtml);
            }

            var document = new Aspose.Html.HTMLDocument(sourcePath);

            string[] headingTags = new string[] { "h1", "h2", "h3", "h4", "h5", "h6" };
            int idCounter = 1;

            foreach (var tag in headingTags)
            {
                var collection = document.GetElementsByTagName(tag);
                for (int i = 0; i < collection.Length; i++)
                {
                    var element = (Aspose.Html.HTMLElement)collection[i];
                    if (!element.HasAttribute("id"))
                    {
                        element.SetAttribute("id", "heading-" + idCounter);
                        idCounter++;
                    }
                }
            }

            var options = new Aspose.Html.Saving.PdfSaveOptions();
            options.HorizontalResolution = 150;
            options.VerticalResolution = 150;

            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);
            Console.WriteLine("PDF conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}