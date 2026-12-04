// Load an HTML file, locate the <head> element, add a <style> element with CSS rules, and save the modified HTML.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output file paths
            string inputPath = "sample.html";
            string outputPath = "modified.html";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleContent = "<!DOCTYPE html><html><head></head><body><p>Hello, World!</p></body></html>";
                File.WriteAllText(inputPath, sampleContent);
            }

            // Load the HTML document from file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Locate the <head> element
            Aspose.Html.Collections.HTMLCollection headCollection = document.GetElementsByTagName("head");
            Aspose.Html.HTMLElement head = null;
            if (headCollection.Length > 0)
            {
                head = (Aspose.Html.HTMLElement)headCollection[0];
            }
            else
            {
                // Create <head> if it does not exist
                Aspose.Html.HTMLElement newHead = (Aspose.Html.HTMLElement)document.CreateElement("head");
                document.DocumentElement.InsertBefore(newHead, document.Body);
                head = newHead;
            }

            // Create a <style> element with CSS rules
            Aspose.Html.Dom.Element style = document.CreateElement("style");
            style.TextContent = "body { background-color: rgb(229, 243, 253); }";

            // Append the <style> element to <head>
            head.AppendChild(style);

            // Save the modified HTML document
            document.Save(outputPath);

            Console.WriteLine("HTML file has been modified and saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}