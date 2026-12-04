// Generate a nested ordered list of headings, insert as <nav> inside body, and save HTML.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Create a new HTML document
            var doc = new Aspose.Html.HTMLDocument();

            // Get the body element
            var body = doc.Body;

            // Create heading 1
            var h1 = (Aspose.Html.HTMLHeadingElement)doc.CreateElement("h1");
            h1.SetAttribute("id", "section1");
            h1.AppendChild(doc.CreateTextNode("Section 1"));
            body.AppendChild(h1);

            // Create heading 2
            var h2 = (Aspose.Html.HTMLHeadingElement)doc.CreateElement("h2");
            h2.SetAttribute("id", "section1-1");
            h2.AppendChild(doc.CreateTextNode("Subsection 1.1"));
            body.AppendChild(h2);

            // Create heading 3
            var h3 = (Aspose.Html.HTMLHeadingElement)doc.CreateElement("h3");
            h3.SetAttribute("id", "section1-1-1");
            h3.AppendChild(doc.CreateTextNode("Subsubsection 1.1.1"));
            body.AppendChild(h3);

            // Build navigation <nav> with nested ordered list
            var nav = (Aspose.Html.HTMLElement)doc.CreateElement("nav");
            var ol = (Aspose.Html.HTMLElement)doc.CreateElement("ol");

            // First list item linking to h1
            var li1 = (Aspose.Html.HTMLElement)doc.CreateElement("li");
            var a1 = (Aspose.Html.HTMLAnchorElement)doc.CreateElement("a");
            a1.SetAttribute("href", "#section1");
            a1.AppendChild(doc.CreateTextNode("Section 1"));
            li1.AppendChild(a1);
            ol.AppendChild(li1);

            // Second list item linking to h2 with nested list
            var li2 = (Aspose.Html.HTMLElement)doc.CreateElement("li");
            var a2 = (Aspose.Html.HTMLAnchorElement)doc.CreateElement("a");
            a2.SetAttribute("href", "#section1-1");
            a2.AppendChild(doc.CreateTextNode("Subsection 1.1"));
            li2.AppendChild(a2);

            var innerOl = (Aspose.Html.HTMLElement)doc.CreateElement("ol");
            var innerLi = (Aspose.Html.HTMLElement)doc.CreateElement("li");
            var innerA = (Aspose.Html.HTMLAnchorElement)doc.CreateElement("a");
            innerA.SetAttribute("href", "#section1-1-1");
            innerA.AppendChild(doc.CreateTextNode("Subsubsection 1.1.1"));
            innerLi.AppendChild(innerA);
            innerOl.AppendChild(innerLi);
            li2.AppendChild(innerOl);
            ol.AppendChild(li2);

            // Append the ordered list to nav
            nav.AppendChild(ol);

            // Insert nav at the beginning of the body
            var firstChild = body.FirstChild;
            if (firstChild != null)
                body.InsertBefore(nav, firstChild);
            else
                body.AppendChild(nav);

            // Save the document
            string outputPath = "output.html";
            doc.Save(outputPath);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}