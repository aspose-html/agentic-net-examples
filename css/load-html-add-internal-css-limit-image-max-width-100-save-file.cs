// Load HTML, add internal CSS limiting image max-width to 100%, then save file.

using System;

public class Program
{
    public static void Main()
    {
        try
        {
            // Define file paths
            string htmlPath = "sample.html";
            string outputPath = "output.html";

            // Create a minimal sample HTML file if it does not exist
            if (!System.IO.File.Exists(htmlPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><img src=\"image.png\" alt=\"Sample Image\"/></body></html>";
                System.IO.File.WriteAllText(htmlPath, sampleHtml);
            }

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(htmlPath);

            // Get the <head> element; create it if missing
            var head = (Aspose.Html.HTMLElement)document.QuerySelector("head");
            if (head == null)
            {
                head = (Aspose.Html.HTMLElement)document.CreateElement("head");
                var htmlRoot = (Aspose.Html.HTMLElement)document.QuerySelector("html");
                if (htmlRoot != null)
                {
                    htmlRoot.InsertBefore(head, document.Body);
                }
                else
                {
                    // Fallback: insert before body at the document level
                    document.InsertBefore(head, document.Body);
                }
            }

            // Create a <style> element with the required CSS
            var style = (Aspose.Html.HTMLElement)document.CreateElement("style");
            style.InnerHTML = "img { max-width: 100%; }";

            // Append the style element to the head
            head.AppendChild(style);

            // Save the modified document
            document.Save(outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}