// Use FirstChild of a div to prepend a new span element and save the HTML.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with a div
            string htmlContent = "<html><body><div><p>Original paragraph.</p></div></body></html>";
            // Load the HTML document from the string
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank"))
            {
                // Get the first <div> element
                Aspose.Html.Collections.HTMLCollection divs = document.GetElementsByTagName("div");
                if (divs.Length > 0)
                {
                    Aspose.Html.HTMLElement div = (Aspose.Html.HTMLElement)divs[0];
                    // Get the first child of the div
                    Aspose.Html.Dom.Node firstChild = div.FirstChild;
                    // Create a new <span> element with text
                    Aspose.Html.HTMLElement span = (Aspose.Html.HTMLElement)document.CreateElement("span");
                    Aspose.Html.Dom.Text textNode = document.CreateTextNode("Prepended ");
                    span.AppendChild(textNode);
                    // Prepend the span before the first child
                    div.InsertBefore(span, firstChild);
                }

                // Save the modified HTML to a file
                string outputPath = "output.html";
                document.Save(outputPath);
                System.Console.WriteLine("HTML saved to: " + outputPath);
            }
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}