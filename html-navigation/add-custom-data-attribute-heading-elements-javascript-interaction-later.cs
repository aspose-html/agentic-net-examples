// Add a custom data‑attribute to all heading elements for JavaScript interaction later.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Create a new HTML document
            Aspose.Html.HTMLDocument doc = new Aspose.Html.HTMLDocument();

            // Get the body element
            Aspose.Html.HTMLElement body = doc.Body;

            // Create an <h1> heading
            Aspose.Html.HTMLHeadingElement h1 = (Aspose.Html.HTMLHeadingElement)doc.CreateElement("h1");
            h1.SetAttribute("data-custom", "heading1");
            h1.AppendChild(doc.CreateTextNode("Sample Heading 1"));
            body.AppendChild(h1);

            // Create an <h2> heading
            Aspose.Html.HTMLHeadingElement h2 = (Aspose.Html.HTMLHeadingElement)doc.CreateElement("h2");
            h2.SetAttribute("data-custom", "heading2");
            h2.AppendChild(doc.CreateTextNode("Sample Heading 2"));
            body.AppendChild(h2);

            // Save the document to a file
            string outputPath = "output.html";
            doc.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}