// Load article_internal_bg_rgba.html, insert style element with article { background-color: rgba(200,220,240,0.6); }, append to head, save article_internal_bg_rgba.html.

using System;

public class Program
{
    public static void Main()
    {
        try
        {
            string inputPath = "article_internal_bg_rgba.html";

            // Create a minimal sample file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head></head><body><article>Sample</article></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Locate or create the <head> element
            var headCollection = document.GetElementsByTagName("head");
            Aspose.Html.HTMLElement head = null;
            if (headCollection.Length > 0)
            {
                head = (Aspose.Html.HTMLElement)headCollection[0];
            }
            else
            {
                head = (Aspose.Html.HTMLElement)document.CreateElement("head");
                var bodyCollection = document.GetElementsByTagName("body");
                if (bodyCollection.Length > 0)
                {
                    var body = (Aspose.Html.HTMLElement)bodyCollection[0];
                    document.DocumentElement.InsertBefore(head, body);
                }
                else
                {
                    document.DocumentElement.AppendChild(head);
                }
            }

            // Create a <style> element with the desired CSS
            var style = document.CreateElement("style");
            style.TextContent = "article { background-color: rgba(200,220,240,0.6); }";

            // Append the style element to the head
            head.AppendChild(style);

            // Save the modified document back to the same file
            document.Save(inputPath);

            Console.WriteLine("Style element inserted and document saved successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}