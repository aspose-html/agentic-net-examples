// Load HTML, add internal CSS setting image max-width and height auto, then save file.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define sample HTML content
            string htmlContent = "<!DOCTYPE html><html><head></head><body><img src='image.jpg' alt='Sample'></body></html>";

            // Load HTML document from string (inline content)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Get the <head> element
            Aspose.Html.Collections.HTMLCollection headCollection = document.GetElementsByTagName("head");
            if (headCollection.Length == 0)
                throw new InvalidOperationException("Head element not found.");
            var head = (Aspose.Html.HTMLElement)headCollection[0];

            // Create a <style> element with internal CSS
            var style = (Aspose.Html.HTMLElement)document.CreateElement("style");
            style.InnerHTML = "img { max-width: 100%; height: auto; }";

            // Append the style element to the head
            head.AppendChild(style);

            // Save the modified document
            string outputPath = "output.html";
            document.Save(outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}