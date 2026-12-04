// Add a meta author tag to an empty HTMLDocument and save as authorMeta.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string outputPath = "authorMeta.html";

            // Create an empty HTML document
            var doc = new Aspose.Html.HTMLDocument();

            // Create <meta name="author" content="John Doe">
            var meta = doc.CreateElement("meta");
            meta.SetAttribute("name", "author");
            meta.SetAttribute("content", "John Doe");

            // Try to find existing <head> element
            Aspose.Html.Collections.HTMLCollection headElements = doc.GetElementsByTagName("head");
            if (headElements.Length > 0)
            {
                var head = (Aspose.Html.Dom.Element)headElements[0];
                head.AppendChild(meta);
            }
            else
            {
                // Build minimal HTML structure: <html><head>...</head><body></body></html>
                var html = doc.CreateElement("html");
                var head = doc.CreateElement("head");
                head.AppendChild(meta);
                var body = doc.CreateElement("body");
                html.AppendChild(head);
                html.AppendChild(body);
                doc.AppendChild(html);
            }

            // Save the document
            doc.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}