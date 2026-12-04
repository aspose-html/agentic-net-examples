// Load html_body_internal_fallback.html, add internal CSS body { background-color:#e0e0e0; background-color:rgba(224,224,224,0.9); }, save html_body_internal_fallback.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "html_body_internal_fallback.html";

            // Load the HTML document from file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Get the <head> element
            Aspose.Html.Collections.HTMLCollection headCollection = document.GetElementsByTagName("head");
            if (headCollection.Length > 0)
            {
                Aspose.Html.Dom.Element head = (Aspose.Html.Dom.Element)headCollection[0];

                // Create a <style> element with the required CSS
                Aspose.Html.Dom.Element style = document.CreateElement("style");
                style.TextContent = "body { background-color:#e0e0e0; background-color:rgba(224,224,224,0.9); }";

                // Append the style element to the head
                head.AppendChild(style);
            }

            // Save the modified document back to the same file
            document.Save(inputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}