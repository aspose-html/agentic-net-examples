// Insert a new meta tag for character encoding into the head section of the HTML document.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<html><head></head><body><p>Hello</p></body></html>";
            string baseUri = "about:blank";

            // Load HTML document from string
            var document = new Aspose.Html.HTMLDocument(htmlContent, baseUri);

            // Get or create <head> element
            var head = document.QuerySelector("head") as Aspose.Html.HTMLHeadElement;
            if (head == null)
            {
                head = document.CreateElement("head") as Aspose.Html.HTMLHeadElement;
                document.DocumentElement.InsertBefore(head, document.Body);
            }

            // Create new <meta charset="utf-8"> element
            var meta = document.CreateElement("meta") as Aspose.Html.Dom.Element;
            meta.SetAttribute("charset", "utf-8");

            // Append meta tag to head
            head.AppendChild(meta);

            // Save modified HTML to file
            string outputPath = "output.html";
            document.Save(outputPath);

            System.Console.WriteLine("Meta tag inserted and saved to " + outputPath);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}