// Load an HTML file, compress its whitespace, and write the minified version to disk.

using System;
using System.IO;
using System.Text.RegularExpressions;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "output.min.html";

            // Create a sample input file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sample = "<!DOCTYPE html>\n<html>\n<head>\n    <title>Sample</title>\n</head>\n<body>\n    <h1>   Hello   World   </h1>\n    <p>This   is   a   sample   paragraph.</p>\n</body>\n</html>";
                File.WriteAllText(inputPath, sample);
            }

            // Load the HTML file using Aspose.HTML
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Read the original HTML content
            string htmlContent = File.ReadAllText(inputPath);

            // Compress whitespace: replace sequences of whitespace with a single space and trim
            string minified = Regex.Replace(htmlContent, @"\s+", " ").Trim();

            // Write the minified HTML to disk
            File.WriteAllText(outputPath, minified);

            Console.WriteLine($"Minified HTML saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}