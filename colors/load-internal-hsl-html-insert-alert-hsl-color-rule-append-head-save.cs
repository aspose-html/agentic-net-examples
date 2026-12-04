// Load internal_hsl.html, insert style rule for .alert { color: hsl(0,100%,50%); }, append to head, save internal_hsl.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "internal_hsl.html";

            // Create a minimal file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(inputPath, "<!DOCTYPE html><html><head></head><body></body></html>");
            }

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Get the <head> element
            var headCollection = document.GetElementsByTagName("head");
            if (headCollection.Length == 0)
            {
                throw new Exception("The document does not contain a <head> element.");
            }
            var head = (Aspose.Html.HTMLElement)headCollection[0];

            // Create a <style> element with the desired rule
            var style = document.CreateElement("style");
            style.TextContent = ".alert { color: hsl(0,100%,50%); }";

            // Append the style element to the head
            head.AppendChild(style);

            // Save the modified document back to the same file
            document.Save(inputPath);

            Console.WriteLine("Style rule added and document saved successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}