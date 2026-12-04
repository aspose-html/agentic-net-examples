// Convert HTML to PDF after generating heading IDs, setting AnyPage size, and setting VerticalResolution 150, save as ids_any_vres.pdf.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML with headings
            string html = "<html><body><h1>Title</h1><h2>Subtitle</h2><h3>Section</h3></body></html>";

            // Load HTML document from string
            var document = new Aspose.Html.HTMLDocument(html, "about:blank");

            // Generate IDs for all heading elements (h1-h6)
            int idCounter = 1;
            string[] headingTags = { "h1", "h2", "h3", "h4", "h5", "h6" };
            foreach (string tag in headingTags)
            {
                var collection = document.GetElementsByTagName(tag);
                for (int i = 0; i < collection.Length; i++)
                {
                    var element = (Aspose.Html.Dom.Element)collection[i];
                    element.SetAttribute("id", $"heading{idCounter}");
                    idCounter++;
                }
            }

            // Configure PDF save options
            var options = new Aspose.Html.Saving.PdfSaveOptions();
            options.VerticalResolution = 150;

            // Define page size (e.g., Letter size) and zero margin
            var size = new Aspose.Html.Drawing.Size(
                Aspose.Html.Drawing.Length.FromInches(8.5f),
                Aspose.Html.Drawing.Length.FromInches(11f));
            var margin = new Aspose.Html.Drawing.Margin(0);
            var page = new Aspose.Html.Drawing.Page(size, margin);
            options.PageSetup.AnyPage = page;

            // Convert HTML to PDF
            string outputPath = "ids_any_vres.pdf";
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine($"PDF successfully created at '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}