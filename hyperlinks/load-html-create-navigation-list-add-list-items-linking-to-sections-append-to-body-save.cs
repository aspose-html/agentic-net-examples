// Load HTML, create a navigation list, add list items linking to sections, append to body, then save.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string outputPath = "output.html";

            // Load a minimal HTML document
            var doc = new Aspose.Html.HTMLDocument("<html><head></head><body></body></html>", "about:blank");
            var body = doc.Body;

            // Create sections to navigate to
            var h2_1 = (Aspose.Html.HTMLHeadingElement)doc.CreateElement("h2");
            h2_1.SetAttribute("id", "section1");
            h2_1.AppendChild(doc.CreateTextNode("Section 1"));
            body.AppendChild(h2_1);

            var h2_2 = (Aspose.Html.HTMLHeadingElement)doc.CreateElement("h2");
            h2_2.SetAttribute("id", "section2");
            h2_2.AppendChild(doc.CreateTextNode("Section 2"));
            body.AppendChild(h2_2);

            // Create navigation list
            var ul = (Aspose.Html.HTMLElement)doc.CreateElement("ul");

            var li1 = (Aspose.Html.HTMLElement)doc.CreateElement("li");
            var a1 = (Aspose.Html.HTMLAnchorElement)doc.CreateElement("a");
            a1.SetAttribute("href", "#section1");
            a1.AppendChild(doc.CreateTextNode("Go to Section 1"));
            li1.AppendChild(a1);
            ul.AppendChild(li1);

            var li2 = (Aspose.Html.HTMLElement)doc.CreateElement("li");
            var a2 = (Aspose.Html.HTMLAnchorElement)doc.CreateElement("a");
            a2.SetAttribute("href", "#section2");
            a2.AppendChild(doc.CreateTextNode("Go to Section 2"));
            li2.AppendChild(a2);
            ul.AppendChild(li2);

            // Insert navigation at the beginning of the body
            var firstChild = body.FirstChild;
            if (firstChild != null)
                body.InsertBefore(ul, firstChild);
            else
                body.AppendChild(ul);

            // Save the modified document
            doc.Save(outputPath);
            Console.WriteLine($"Document saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}