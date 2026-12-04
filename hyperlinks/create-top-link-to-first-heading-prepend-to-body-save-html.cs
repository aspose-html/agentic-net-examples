// Create a top link <a> to the first heading, prepend to body, and save HTML.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Create a new empty HTML document
            var doc = new Aspose.Html.HTMLDocument();

            // Get the body element
            var body = doc.Body;

            // Create the first heading with an id
            var h1 = (Aspose.Html.HTMLHeadingElement)doc.CreateElement("h1");
            h1.SetAttribute("id", "firstHeading");
            h1.AppendChild(doc.CreateTextNode("First Heading"));
            body.AppendChild(h1);

            // Create a top link that points to the first heading
            var topLink = (Aspose.Html.HTMLAnchorElement)doc.CreateElement("a");
            topLink.SetAttribute("href", "#firstHeading");
            topLink.AppendChild(doc.CreateTextNode("Go to First Heading"));

            // Prepend the link to the body
            var firstChild = body.FirstChild;
            if (firstChild != null)
                body.InsertBefore(topLink, firstChild);
            else
                body.AppendChild(topLink);

            // Save the modified HTML to a file
            string outputPath = "output.html";
            doc.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}