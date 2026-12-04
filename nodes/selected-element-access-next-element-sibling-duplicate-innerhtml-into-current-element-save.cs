// From a selected element, access NextElementSibling, duplicate its InnerHTML into the current element, and save.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Sample HTML with two sibling elements
            string html = "<html><body><div id=\"first\">First</div><div id=\"second\">Second</div></body></html>";

            // Load HTML from string (inline content)
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(html, "about:blank");

            // Select the element with id=\"first\"
            Aspose.Html.Collections.NodeList nodeList = document.QuerySelectorAll("#first");
            if (nodeList.Length > 0)
            {
                Aspose.Html.HTMLElement element = (Aspose.Html.HTMLElement)nodeList[0];

                // Get its next element sibling
                Aspose.Html.HTMLElement sibling = element.NextElementSibling as Aspose.Html.HTMLElement;
                if (sibling != null)
                {
                    // Duplicate sibling's InnerHTML into the current element
                    element.InnerHTML = sibling.InnerHTML;
                }
            }

            // Save the modified document to a file
            document.Save("output.html");
            System.Console.WriteLine("Document saved to output.html");
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}