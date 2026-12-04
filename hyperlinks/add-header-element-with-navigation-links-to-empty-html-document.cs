// Add a header element with navigation links to an empty HTMLDocument and save as headerNav.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string outputPath = "headerNav.html";

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument();

            Aspose.Html.HTMLElement body = document.Body;

            Aspose.Html.HTMLElement header = (Aspose.Html.HTMLElement)document.CreateElement("header");
            Aspose.Html.HTMLElement ul = (Aspose.Html.HTMLElement)document.CreateElement("ul");

            // Home link
            Aspose.Html.HTMLElement li1 = (Aspose.Html.HTMLElement)document.CreateElement("li");
            Aspose.Html.HTMLAnchorElement a1 = (Aspose.Html.HTMLAnchorElement)document.CreateElement("a");
            a1.SetAttribute("href", "home.html");
            a1.AppendChild(document.CreateTextNode("Home"));
            li1.AppendChild(a1);
            ul.AppendChild(li1);

            // About link
            Aspose.Html.HTMLElement li2 = (Aspose.Html.HTMLElement)document.CreateElement("li");
            Aspose.Html.HTMLAnchorElement a2 = (Aspose.Html.HTMLAnchorElement)document.CreateElement("a");
            a2.SetAttribute("href", "about.html");
            a2.AppendChild(document.CreateTextNode("About"));
            li2.AppendChild(a2);
            ul.AppendChild(li2);

            // Contact link
            Aspose.Html.HTMLElement li3 = (Aspose.Html.HTMLElement)document.CreateElement("li");
            Aspose.Html.HTMLAnchorElement a3 = (Aspose.Html.HTMLAnchorElement)document.CreateElement("a");
            a3.SetAttribute("href", "contact.html");
            a3.AppendChild(document.CreateTextNode("Contact"));
            li3.AppendChild(a3);
            ul.AppendChild(li3);

            header.AppendChild(ul);
            body.AppendChild(header);

            document.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}