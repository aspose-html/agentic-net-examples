// Convert snippet.html string to XPS using one-line Converter.ConvertHTML with baseUri '/api', default XpsSaveOptions, and save api_snippet.xps.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string snippet = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, World!</h1></body></html>";
            var options = new Aspose.Html.Saving.XpsSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(snippet, "/api", options, "api_snippet.xps");
            System.Console.WriteLine("Conversion to XPS completed successfully.");
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}