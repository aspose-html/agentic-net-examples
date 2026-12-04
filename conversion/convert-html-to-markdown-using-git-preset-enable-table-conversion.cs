// Convert HTML to Markdown using the Git preset while also enabling table conversion.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Define input HTML file and output Markdown file paths
            string htmlPath = "sample.html";
            string outputPath = "output.md";

            // Create a minimal HTML file containing a table
            string htmlContent = "<!DOCTYPE html><html><body>" +
                                 "<h1>Sample Table</h1>" +
                                 "<table>" +
                                 "<tr><th>Header 1</th><th>Header 2</th></tr>" +
                                 "<tr><td>Cell 1</td><td>Cell 2</td></tr>" +
                                 "</table>" +
                                 "</body></html>";
            File.WriteAllText(htmlPath, htmlContent);

            // Use the Git preset for Markdown conversion
            MarkdownSaveOptions options = MarkdownSaveOptions.Git;

            // Enable table conversion (if supported by the Features enum)
            options.Features = MarkdownFeatures.Table;

            // Perform the conversion
            Aspose.Html.Converters.Converter.ConvertHTML(htmlPath, options, outputPath);

            Console.WriteLine("Conversion completed successfully.");
            Console.WriteLine($"Markdown file saved to: {Path.GetFullPath(outputPath)}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during conversion:");
            Console.WriteLine(ex.Message);
        }
    }
}