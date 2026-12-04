// Convert an HTML file to Markdown using default Converter options.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "sample.html";
            string savePath = "output.md";

            if (!File.Exists(sourcePath))
            {
                File.WriteAllText(sourcePath, "<!DOCTYPE html><html><body><h1>Hello World</h1><p>This is a sample.</p></body></html>");
            }

            Aspose.Html.Saving.MarkdownSaveOptions options = new Aspose.Html.Saving.MarkdownSaveOptions();

            Aspose.Html.Converters.Converter.ConvertHTML(sourcePath, options, savePath);

            Console.WriteLine($"HTML converted to Markdown successfully. Output file: {savePath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}