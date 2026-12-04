// Load an HTML file into an HTMLDocument, modify paragraph text color using inline CSS, and save.

using System;
using System.IO;
using System.Linq;
using Aspose.Html;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "output.html";

            if (!File.Exists(inputPath))
            {
                string sampleContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello, World!</p></body></html>";
                File.WriteAllText(inputPath, sampleContent);
            }

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            var paragraphs = document.GetElementsByTagName("p");
            Aspose.Html.HTMLElement paragraph = (Aspose.Html.HTMLElement)Enumerable.First(paragraphs);
            paragraph.Style.Color = "red";

            document.Save(outputPath);
            Console.WriteLine("Modified HTML saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}