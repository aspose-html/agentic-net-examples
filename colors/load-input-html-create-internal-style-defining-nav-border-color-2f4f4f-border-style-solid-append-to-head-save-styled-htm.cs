// Load input.html, create internal style defining .nav { border-color:#2F4F4F; border-style:solid; }, append to head, save styled.html.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "styled.html";

            // Create a minimal sample input file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head></head><body><div class=\"nav\">Navigation</div></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Get the <head> element
            var headCollection = document.GetElementsByTagName("head");
            if (headCollection.Length == 0)
            {
                throw new InvalidOperationException("The HTML document does not contain a <head> element.");
            }
            var head = (Aspose.Html.Dom.Element)headCollection[0];

            // Create a <style> element and set its content
            var style = (Aspose.Html.HTMLElement)document.CreateElement("style");
            style.InnerHTML = ".nav { border-color:#2F4F4F; border-style:solid; }";

            // Append the style element to the head
            head.AppendChild(style);

            // Save the modified document
            document.Save(outputPath);

            Console.WriteLine("Styled HTML saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}