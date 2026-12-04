// Generate an HTML preview of the Markdown content using the built‑in renderer for visual verification.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "sample.md";
            string outputPath = "output.html";

            if (!File.Exists(sourcePath))
            {
                File.WriteAllText(sourcePath, "# Hello World\n\nThis is a **markdown** sample.");
            }

            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);
            document.Save(outputPath);

            Console.WriteLine(document.DocumentElement.OuterHTML);
            Console.WriteLine("Conversion completed. HTML saved at " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}