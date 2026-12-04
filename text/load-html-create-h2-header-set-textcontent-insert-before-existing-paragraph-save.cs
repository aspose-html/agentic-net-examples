// Load HTML, create a header element h2, set its TextContent, insert before an existing paragraph, and save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<html><body><p>Original paragraph.</p></body></html>";
            string baseUri = "about:blank";

            var document = new Aspose.Html.HTMLDocument(htmlContent, baseUri);
            var body = document.Body;

            // Create a new <h2> element and set its text
            var h2 = (Aspose.Html.HTMLHeadingElement)document.CreateElement("h2");
            h2.TextContent = "Inserted Header";

            // Locate the first <p> element
            var nodeList = document.GetElementsByTagName("p");
            if (nodeList.Length > 0)
            {
                var paragraph = (Aspose.Html.HTMLParagraphElement)nodeList[0];
                // Insert the <h2> before the <p>
                body.InsertBefore(h2, paragraph);
            }

            string outputPath = "output.html";
            document.Save(outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}