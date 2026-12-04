// Load blog.html using HTMLDocument, convert to Markdown using documented workflow, and save blog.md.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string sourcePath = "blog.html";
            if (!System.IO.File.Exists(sourcePath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample Blog</title></head><body><h1>Hello World</h1><p>This is a sample blog post.</p></body></html>";
                System.IO.File.WriteAllText(sourcePath, sampleHtml);
            }

            string outputPath = "blog.md";
            Aspose.Html.Saving.MarkdownSaveOptions options = new Aspose.Html.Saving.MarkdownSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(sourcePath, options, outputPath);
            Console.WriteLine("Conversion completed. Markdown saved at " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}