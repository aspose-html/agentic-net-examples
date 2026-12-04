// Convert simple.html string to XPS using one-line Converter.ConvertHTML with baseUri '/', default XpsSaveOptions, and save inline.xps.

class Program
{
    static void Main()
    {
        try
        {
            string html = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, XPS!</h1></body></html>";
            string outputPath = "inline.xps";
            var options = new Aspose.Html.Saving.XpsSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(html, "/", options, outputPath);
            System.Console.WriteLine("Conversion to XPS completed successfully.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}