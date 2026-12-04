// Generate <a href="#pN"> links for each paragraph, prepend to paragraph, and save HTML.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string outputPath = "output.html";

            Aspose.Html.HTMLDocument doc = new Aspose.Html.HTMLDocument();
            Aspose.Html.HTMLElement body = doc.Body;

            // Create and add heading
            Aspose.Html.HTMLHeadingElement h1 = (Aspose.Html.HTMLHeadingElement)doc.CreateElement("h1");
            Aspose.Html.Dom.Text txtH1 = doc.CreateTextNode("Sample Document");
            h1.AppendChild(txtH1);
            body.AppendChild(h1);

            // Create paragraphs with anchor links
            for (int i = 1; i <= 3; i++)
            {
                // Paragraph element
                Aspose.Html.HTMLParagraphElement p = (Aspose.Html.HTMLParagraphElement)doc.CreateElement("p");
                p.SetAttribute("id", "p" + i);

                // Anchor element linking to the paragraph
                Aspose.Html.HTMLAnchorElement a = (Aspose.Html.HTMLAnchorElement)doc.CreateElement("a");
                a.SetAttribute("href", "#p" + i);
                Aspose.Html.Dom.Text txtA = doc.CreateTextNode("Link");
                a.AppendChild(txtA);

                // Paragraph text
                Aspose.Html.Dom.Text txtP = doc.CreateTextNode(" This is paragraph " + i + ".");

                // Prepend anchor to paragraph
                p.AppendChild(a);
                p.AppendChild(txtP);

                // Add paragraph to body
                body.AppendChild(p);
            }

            // Save the HTML document
            doc.Save(outputPath);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}