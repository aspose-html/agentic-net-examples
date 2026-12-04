// Insert a navigation bar div before main content using InsertBefore and save the updated page.

using System;
using System.Threading;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Collections;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<html><head><title>Sample</title></head><body><div id=\"main\"><p>Hello World</p></div></body></html>";
            string baseUri = "about:blank";

            // Load HTML document from string
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, baseUri))
            {
                // Create navigation bar div
                HTMLElement navDiv = (HTMLElement)document.CreateElement("div");
                navDiv.SetAttribute("id", "navbar");
                navDiv.InnerHTML = "<ul><li>Home</li><li>About</li></ul>";

                // Find the element with id="main"
                HTMLCollection divs = document.GetElementsByTagName("div");
                HTMLElement mainDiv = null;
                foreach (Node node in divs)
                {
                    if (node is HTMLElement el && el.GetAttribute("id") == "main")
                    {
                        mainDiv = el;
                        break;
                    }
                }

                // Insert navigation bar before the main content
                if (mainDiv != null && mainDiv.ParentNode != null)
                {
                    Node parent = mainDiv.ParentNode;
                    parent.InsertBefore(navDiv, mainDiv);
                }

                // Save the updated document
                string outputPath = "updated_page.html";
                document.Save(outputPath);
                Console.WriteLine($"Updated HTML saved to: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}