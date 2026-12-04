// Load a local HTML document, remove a navigation link by ID using GetElementById and RemoveChild, and write the remaining link count to a report.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "report.txt";

            // Create a minimal sample HTML file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><body>" +
                                    "<a id=\"navLink\" href=\"#\">Home</a>" +
                                    "<a href=\"#\">About</a>" +
                                    "<a href=\"#\">Contact</a>" +
                                    "</body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Remove the navigation link by ID
            Aspose.Html.Dom.Element navLink = document.GetElementById("navLink");
            if (navLink != null && navLink.ParentNode != null)
            {
                navLink.ParentNode.RemoveChild(navLink);
            }

            // Count remaining <a> elements
            Aspose.Html.Collections.HTMLCollection links = document.GetElementsByTagName("a");
            int remainingCount = links.Length;

            // Write the count to a report file
            string report = $"Remaining link count: {remainingCount}";
            System.IO.File.WriteAllText(outputPath, report);
            System.Console.WriteLine(report);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}