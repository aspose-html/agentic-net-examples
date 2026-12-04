// Convert an HTML file to DOCX with 1.5cm margins using rendering options.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "output.docx";

            // Create a minimal HTML file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(inputPath, "<html><body><h1>Hello World</h1></body></html>");
            }

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Define page size (A4) and 1.5 cm margins
            var pageSize = new Aspose.Html.Drawing.Size(
                Aspose.Html.Drawing.Unit.FromCentimeters(21),
                Aspose.Html.Drawing.Unit.FromCentimeters(29.7));

            var marginLength = Aspose.Html.Drawing.Unit.FromCentimeters(1.5);
            var pageMargin = new Aspose.Html.Drawing.Margin(
                marginLength, marginLength, marginLength, marginLength);

            var page = new Aspose.Html.Drawing.Page(pageSize, pageMargin);

            // Set up DOCX save options with the page layout
            var options = new Aspose.Html.Saving.DocSaveOptions();
            options.PageSetup.AnyPage = page;

            // Convert HTML to DOCX
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("Conversion completed: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}