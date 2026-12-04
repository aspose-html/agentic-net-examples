// Using supplied local HTML, insert PDF bookmarks after generating heading IDs, then convert to PDF, save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "output.pdf";

            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Title</h1><h2>Section</h2><p>Content</p></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            var document = new Aspose.Html.HTMLDocument(inputPath);

            string[] headingTags = new string[] { "h1", "h2", "h3", "h4", "h5", "h6" };
            int idCounter = 1;
            foreach (var tag in headingTags)
            {
                Aspose.Html.Collections.HTMLCollection headings = document.GetElementsByTagName(tag);
                for (int i = 0; i < headings.Length; i++)
                {
                    var element = headings[i] as Aspose.Html.HTMLElement;
                    if (element != null && string.IsNullOrEmpty(element.Id))
                    {
                        element.Id = "heading_" + idCounter++;
                    }
                }
            }

            var options = new Aspose.Html.Saving.PdfSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("PDF saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}