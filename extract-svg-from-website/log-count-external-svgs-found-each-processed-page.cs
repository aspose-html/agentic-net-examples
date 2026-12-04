// Log the count of external SVGs found on each processed page.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            string inputFolder = "input";
            string outputFolder = "output";

            if (!Directory.Exists(inputFolder))
            {
                Directory.CreateDirectory(inputFolder);
                // Create a sample HTML file
                string samplePath = Path.Combine(inputFolder, "sample.html");
                File.WriteAllText(samplePath, "<html><body><svg></svg><svg></svg></body></html>");
            }

            if (!Directory.Exists(outputFolder))
                Directory.CreateDirectory(outputFolder);

            string[] htmlFiles = Directory.GetFiles(inputFolder, "*.html");
            foreach (string htmlPath in htmlFiles)
            {
                // Load the HTML document from file
                HTMLDocument document = new HTMLDocument(htmlPath);

                // Get all <svg> elements
                HTMLCollection svgs = document.GetElementsByTagName("svg");
                int svgCount = svgs.Length;

                // Log the count
                Console.WriteLine($"File '{Path.GetFileName(htmlPath)}' contains {svgCount} SVG element(s).");

                // Optionally, copy the file to output folder (demonstration)
                string destPath = Path.Combine(outputFolder, Path.GetFileName(htmlPath));
                File.Copy(htmlPath, destPath, true);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}