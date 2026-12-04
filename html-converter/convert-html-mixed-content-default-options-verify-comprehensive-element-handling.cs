// Convert HTML with mixed content using default options to verify comprehensive element handling.

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<!DOCTYPE html><html><head><title>Mixed Content Test</title></head><body><h1>Welcome</h1><p>This is a paragraph with <strong>bold</strong>, <em>italic</em>, a <a href='https://example.com'>link</a>, and an image:<br/><img src='https://via.placeholder.com/100' alt='Sample Image' /></p><ul><li>List item 1</li><li>List item 2</li></ul></body></html>";
            string outputPath = "mixed_content_output.xps";

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");
            Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            System.Console.WriteLine("HTML conversion completed successfully. Output saved to: " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}