// Load an HTML file, generate a <style> element defining ".highlight { color:#FFD700 }", append to head, and save.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "output.html";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath,
                    "<!DOCTYPE html><html><head><title>Sample</title></head><body><p class=\"highlight\">Hello</p></body></html>");
            }

            // Load the HTML document from file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Get the <head> element
            Aspose.Html.Collections.HTMLCollection headCollection = document.GetElementsByTagName("head");
            if (headCollection.Length > 0)
            {
                Aspose.Html.Dom.Element head = (Aspose.Html.Dom.Element)headCollection[0];

                // Create a <style> element with the desired CSS
                Aspose.Html.Dom.Element style = (Aspose.Html.Dom.Element)document.CreateElement("style");
                style.TextContent = ".highlight { color:#FFD700 }";

                // Append the style element to the head
                head.AppendChild(style);
            }

            // Save the modified document
            document.Save(outputPath);

            Console.WriteLine("HTML processed and saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}