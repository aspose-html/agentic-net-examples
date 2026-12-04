// Include external JavaScript files in MHTML package by enabling resource inclusion in MHTMLSaveOptions.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML and external JavaScript files
            string sourcePath = "sample.html";
            string jsPath = "script.js";
            File.WriteAllText(sourcePath,
                "<!DOCTYPE html>\n" +
                "<html>\n" +
                "<head>\n" +
                "    <title>Sample</title>\n" +
                "    <script src=\"script.js\"></script>\n" +
                "</head>\n" +
                "<body>\n" +
                "    <h1>Hello World</h1>\n" +
                "</body>\n" +
                "</html>");
            File.WriteAllText(jsPath,
                "console.log('Hello from external script');");

            // Configure MHTML save options to embed external JavaScript files
            Aspose.Html.Saving.MHTMLSaveOptions options = new Aspose.Html.Saving.MHTMLSaveOptions();
            options.ResourceHandlingOptions.JavaScript = Aspose.Html.Saving.ResourceHandling.Embed;
            // Optional: limit resource handling depth
            options.ResourceHandlingOptions.MaxHandlingDepth = 5;

            // Convert HTML to MHTML with resources embedded
            string outputPath = "output.mhtml";
            Aspose.Html.Converters.Converter.ConvertHTML(sourcePath, options, outputPath);

            Console.WriteLine("MHTML file created successfully at: " + Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}