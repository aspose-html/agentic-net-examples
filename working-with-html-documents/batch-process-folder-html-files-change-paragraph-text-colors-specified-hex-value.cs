// Batch process a folder of HTML files to change all paragraph text colors to a specified hex value.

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
            string inputFolder = "InputHtml";
            string outputFolder = "OutputHtml";
            string targetColor = "#FF5733";

            // Ensure input folder exists; create a sample file if empty
            if (!Directory.Exists(inputFolder))
            {
                Directory.CreateDirectory(inputFolder);
                string sampleFile = Path.Combine(inputFolder, "sample.html");
                File.WriteAllText(sampleFile, "<html><body><p>Sample paragraph 1.</p><p>Sample paragraph 2.</p></body></html>");
            }

            // Ensure output folder exists
            if (!Directory.Exists(outputFolder))
            {
                Directory.CreateDirectory(outputFolder);
            }

            string[] htmlFiles = Directory.GetFiles(inputFolder, "*.html");
            foreach (string filePath in htmlFiles)
            {
                // Load the HTML document from file
                HTMLDocument document = new HTMLDocument(filePath);

                // Get all <p> elements and change their text color
                HTMLCollection paragraphs = document.GetElementsByTagName("p");
                foreach (HTMLElement paragraph in paragraphs)
                {
                    paragraph.Style.Color = targetColor;
                }

                // Save the modified document to the output folder
                string outputPath = Path.Combine(outputFolder, Path.GetFileName(filePath));
                document.Save(outputPath);
            }

            Console.WriteLine("Processing completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}