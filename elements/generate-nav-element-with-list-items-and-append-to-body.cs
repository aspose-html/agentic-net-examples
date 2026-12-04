// Generate a NAV element with list items, append to Body, and save as navigation.html.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string outputPath = "navigation.html";

            // Create a new empty HTML document
            Aspose.Html.HTMLDocument doc = new Aspose.Html.HTMLDocument();
            Aspose.Html.HTMLElement body = doc.Body;

            // Create <nav> element
            Aspose.Html.HTMLElement nav = (Aspose.Html.HTMLElement)doc.CreateElement("nav");

            // Create <ul> element
            Aspose.Html.HTMLElement ul = (Aspose.Html.HTMLElement)doc.CreateElement("ul");

            // First list item
            Aspose.Html.HTMLElement li1 = (Aspose.Html.HTMLElement)doc.CreateElement("li");
            Aspose.Html.HTMLAnchorElement a1 = (Aspose.Html.HTMLAnchorElement)doc.CreateElement("a");
            a1.SetAttribute("href", "https://example.com/home");
            a1.AppendChild(doc.CreateTextNode("Home"));
            li1.AppendChild(a1);
            ul.AppendChild(li1);

            // Second list item
            Aspose.Html.HTMLElement li2 = (Aspose.Html.HTMLElement)doc.CreateElement("li");
            Aspose.Html.HTMLAnchorElement a2 = (Aspose.Html.HTMLAnchorElement)doc.CreateElement("a");
            a2.SetAttribute("href", "https://example.com/about");
            a2.AppendChild(doc.CreateTextNode("About"));
            li2.AppendChild(a2);
            ul.AppendChild(li2);

            // Append <ul> to <nav>
            nav.AppendChild(ul);

            // Insert <nav> at the beginning of the body
            Aspose.Html.Dom.Node firstChild = body.FirstChild;
            if (firstChild != null)
                body.InsertBefore(nav, firstChild);
            else
                body.AppendChild(nav);

            // Save the document
            doc.Save(outputPath);
        }
        catch (System.Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}