// Load source.html, set 'disabled' attribute on first '.button' element using QuerySelector, and save as result2.html.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "source.html";
            string outputPath = "result2.html";

            // Create a minimal sample input file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><button class=\"button\">Click Me</button></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            HTMLDocument document = new HTMLDocument(inputPath);

            // Select the first element with class 'button' and set the 'disabled' attribute
            Element element = document.QuerySelector(".button");
            if (element != null)
            {
                element.SetAttribute("disabled", "disabled");
            }

            // Save the modified document
            document.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}