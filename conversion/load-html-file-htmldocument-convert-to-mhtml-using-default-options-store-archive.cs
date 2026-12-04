// Load an HTML file with HTMLDocument, convert it to MHTML using default MHTMLSaveOptions, and store the archive.

class Program
{
    static void Main()
    {
        string sourcePath = "sample.html";
        string outputPath = "output.mhtml";

        if (!System.IO.File.Exists(sourcePath))
        {
            string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, Aspose!</h1></body></html>";
            System.IO.File.WriteAllText(sourcePath, sampleHtml);
        }

        try
        {
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(sourcePath);
            Aspose.Html.Saving.MHTMLSaveOptions options = new Aspose.Html.Saving.MHTMLSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
            System.Console.WriteLine("MHTML file saved to: " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}