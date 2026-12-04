// Open page.html, prepend a meta description tag to head, and save meta_desc.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Load the source HTML file
            var document = new Aspose.Html.HTMLDocument("page.html");

            // Get or create the <head> element
            var head = document.QuerySelector("head") as Aspose.Html.HTMLHeadElement;
            if (head == null)
            {
                head = document.CreateElement("head") as Aspose.Html.HTMLHeadElement;
                var htmlElement = document.DocumentElement;
                htmlElement.InsertBefore(head, htmlElement.FirstChild);
            }

            // Create the <meta name="description" content="..."> element
            var meta = document.CreateElement("meta") as Aspose.Html.HTMLElement;
            meta.SetAttribute("name", "description");
            meta.SetAttribute("content", "This is a sample description.");

            // Prepend the meta element to the head
            if (head.FirstChild != null)
                head.InsertBefore(meta, head.FirstChild);
            else
                head.AppendChild(meta);

            // Save the modified document
            document.Save("meta_desc.html");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}