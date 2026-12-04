// Ensure back-to-top links have title="Back to top" using SetAttribute and save HTML.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string url = "https://example.com";
            string outputPath = "output.html";

            // Load the HTML document from the URL
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(url);

            // Get all anchor elements
            Aspose.Html.Collections.HTMLCollection links = document.GetElementsByTagName("a");

            // Iterate through the anchors and set title attribute for back-to-top links
            for (int i = 0; i < links.Length; i++)
            {
                Aspose.Html.HTMLAnchorElement anchor = links[i] as Aspose.Html.HTMLAnchorElement;
                if (anchor != null)
                {
                    string href = anchor.GetAttribute("href");
                    if (href == "#top")
                    {
                        anchor.SetAttribute("title", "Back to top");
                    }
                }
            }

            // Save the modified HTML document
            document.Save(outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}