// Use document.QuerySelectorAll("body h2, body h3") to collect headings, assign IDs with SetAttribute, and save as modified.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h2>First</h2><p>Paragraph</p><h3>Second</h3></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            var headings = document.QuerySelectorAll("body h2, body h3");
            int index = 1;
            foreach (Aspose.Html.Dom.Node node in headings)
            {
                var heading = node as Aspose.Html.HTMLHeadingElement;
                if (heading != null)
                {
                    heading.SetAttribute("id", "heading-" + index);
                    index++;
                }
            }

            document.Save("modified.html");
            Console.WriteLine("Document saved as modified.html");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}