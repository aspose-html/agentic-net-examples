// Load html_create_internal_li_bg.html, create style element with li { background-color: #ffeecc; }, add to head, save html_create_internal_li_bg.html.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "html_create_internal_li_bg.html";

            // Create a minimal sample file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head></head><body><ul><li>Item</li></ul></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Get or create the <head> element
            var head = document.QuerySelector("head") as Aspose.Html.HTMLElement;
            if (head == null)
            {
                head = (Aspose.Html.HTMLElement)document.CreateElement("head");
                document.DocumentElement.InsertBefore(head, document.Body);
            }

            // Create a <style> element with the desired CSS
            var style = document.CreateElement("style") as Aspose.Html.HTMLElement;
            style.InnerHTML = "li { background-color: #ffeecc; }";

            // Append the style element to the head
            head.AppendChild(style);

            // Save the modified document back to the same file
            document.Save(inputPath);

            Console.WriteLine("Style element added and document saved successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}