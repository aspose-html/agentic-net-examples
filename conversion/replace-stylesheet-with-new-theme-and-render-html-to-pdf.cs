// Using supplied local HTML, replace existing stylesheet link with new-theme.css and render the document to PDF.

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
                string sampleHtml = "<!DOCTYPE html><html><head><link rel=\"stylesheet\" href=\"old-style.css\"></head><body><h1>Hello World</h1></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            var document = new Aspose.Html.HTMLDocument(inputPath);

            var links = document.GetElementsByTagName("link");
            for (int i = 0; i < links.Length; i++)
            {
                var link = links[i] as Aspose.Html.HTMLElement;
                if (link != null && link.GetAttribute("rel") == "stylesheet")
                {
                    link.SetAttribute("href", "new-theme.css");
                }
            }

            var options = new Aspose.Html.Saving.PdfSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            System.Console.WriteLine("PDF generated at: " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}