// Convert an HTML file to Markdown using Converter.ConvertHTML with default MarkdownSaveOptions and save the .md file.

class Program
{
    static void Main()
    {
        try
        {
            string htmlPath = "input.html";
            string savePath = "output.md";

            if (!System.IO.File.Exists(htmlPath))
            {
                System.IO.File.WriteAllText(htmlPath, "<html><body><h1>Hello World</h1><p>This is a sample.</p></body></html>");
            }

            Aspose.Html.Saving.MarkdownSaveOptions options = new Aspose.Html.Saving.MarkdownSaveOptions();

            Aspose.Html.Converters.Converter.ConvertHTML(htmlPath, options, savePath);

            System.Console.WriteLine("Conversion completed. Markdown saved to " + savePath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}