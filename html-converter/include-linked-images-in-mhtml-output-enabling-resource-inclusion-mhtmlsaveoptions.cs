// Include linked images in MHTML output by enabling resource inclusion in MHTMLSaveOptions.

class Program
{
    static void Main()
    {
        try
        {
            string html = "<html><body><h1>Sample</h1><img src=\"https://via.placeholder.com/150\" alt=\"Sample Image\"/></body></html>";
            string outputPath = "output.mhtml";

            var options = new Aspose.Html.Saving.MHTMLSaveOptions();
            options.ResourceHandlingOptions.Default = Aspose.Html.Saving.ResourceHandling.Embed;
            options.ResourceHandlingOptions.MaxHandlingDepth = 5;

            Aspose.Html.Converters.Converter.ConvertHTML(html, options, outputPath);

            System.Console.WriteLine("MHTML file saved to " + System.IO.Path.GetFullPath(outputPath));
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}