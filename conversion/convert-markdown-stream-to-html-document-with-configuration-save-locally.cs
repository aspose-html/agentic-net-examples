// Convert a Markdown stream to an HTMLDocument using Converter.ConvertMarkdown with Configuration and save the resulting HTML locally.

using System;
using System.IO;
using System.Text;
using Aspose.Html;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Sample markdown content
            string markdown = "# Hello World\nThis is a **markdown** sample.";
            // Create a memory stream from the markdown string
            MemoryStream stream = new MemoryStream(Encoding.UTF8.GetBytes(markdown));
            // Create a configuration instance (default settings)
            Configuration config = new Configuration();
            // Convert markdown stream to an HTMLDocument
            HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(stream, "about:blank", config);
            // Define output HTML file path
            string outputPath = "converted.html";
            // Save the HTML document to the file system
            document.Save(outputPath);
            // Output the resulting HTML to console
            Console.WriteLine(document.DocumentElement.OuterHTML);
            Console.WriteLine("Conversion completed. HTML saved at " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}