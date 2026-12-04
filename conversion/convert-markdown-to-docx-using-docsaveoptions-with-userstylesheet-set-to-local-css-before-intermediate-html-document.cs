// Convert a Markdown file to a DOCX using DocSaveOptions with IUserAgentService.UserStyleSheet set to supplied local CSS text before loading through an intermediate HTMLDocument.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
            Directory.CreateDirectory(outputDir);

            string sourcePath = Path.Combine(outputDir, "document.md");
            string markdownContent = "# Sample Document\n\nThis is a **markdown** file.";
            File.WriteAllText(sourcePath, markdownContent);

            string cssContent = "body { font-family: Arial; }";

            var config = Aspose.Html.Configuration.Create();
            var userAgent = config.GetService<Aspose.Html.Services.IUserAgentService>();
            userAgent.UserStyleSheet = cssContent;

            using var document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath, config);
            var options = new Aspose.Html.Saving.DocSaveOptions();

            string savePath = Path.Combine(outputDir, "document-output.docx");
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);

            Console.WriteLine("Conversion completed. DOCX saved at " + savePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}