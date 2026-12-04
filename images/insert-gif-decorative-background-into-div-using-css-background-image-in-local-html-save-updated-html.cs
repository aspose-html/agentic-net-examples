// In supplied local HTML, insert a GIF image as a decorative background on a <div> using a CSS background-image rule and save the updated HTML.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "output.html";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><div>Content</div></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Locate the first <div> element and set a background GIF via CSS
            var div = document.QuerySelector("div") as Aspose.Html.HTMLElement;
            if (div != null)
            {
                div.SetAttribute("style", "background-image: url('flower.gif');");
            }

            // Save the modified HTML
            document.Save(outputPath);

            Console.WriteLine("Updated HTML saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}