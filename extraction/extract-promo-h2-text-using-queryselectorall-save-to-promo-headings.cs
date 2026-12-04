// Extract text from ".promo h2" elements using document.QuerySelectorAll('.promo h2') and save to promo_headings.txt.

using System;
using System.Text;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with .promo h2 elements
            string htmlContent = "<html><body><div class='promo'><h2>First Heading</h2><h2>Second Heading</h2></div></body></html>";
            string baseUri = "about:blank";

            // Load HTML document from string
            HTMLDocument document = new HTMLDocument(htmlContent, baseUri);

            // Select all .promo h2 elements
            Aspose.Html.Collections.NodeList headings = document.QuerySelectorAll(".promo h2");

            // Extract text content
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < headings.Length; i++)
            {
                HTMLElement element = (HTMLElement)headings[i];
                sb.AppendLine(element.TextContent.Trim());
            }

            // Save to file
            string outputPath = "promo_headings.txt";
            File.WriteAllText(outputPath, sb.ToString());

            Console.WriteLine("Extracted headings saved to: " + Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}