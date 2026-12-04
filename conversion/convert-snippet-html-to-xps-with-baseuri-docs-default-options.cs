// Convert snippet.html string to XPS using one-line Converter.ConvertHTML with baseUri '/docs', default XpsSaveOptions, and save docs_snippet.xps.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string html = "<html><body><h1>Hello World</h1></body></html>";
            var options = new Aspose.Html.Saving.XpsSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(html, "/docs", options, "docs_snippet.xps");
            System.Console.WriteLine("Conversion to XPS completed successfully.");
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}