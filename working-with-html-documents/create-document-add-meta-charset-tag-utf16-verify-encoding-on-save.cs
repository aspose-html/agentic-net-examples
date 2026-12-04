// Create a document, add a meta charset tag for UTF‑16, and verify correct encoding on save.

using System;
using System.IO;
using System.Text;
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
            string htmlContent = "<!DOCTYPE html><html><head></head><body>Hello</body></html>";

            // Load HTML into document (inline content requires base URI)
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Create <meta charset="UTF-16"> element
            Aspose.Html.Dom.Element meta = document.CreateElement("meta");
            meta.SetAttribute("charset", "UTF-16");

            // Append meta element to <head>
            Aspose.Html.Collections.HTMLCollection headElements = document.GetElementsByTagName("head");
            if (headElements.Length > 0)
            {
                Aspose.Html.Dom.Element head = headElements[0] as Aspose.Html.Dom.Element;
                head.AppendChild(meta);
            }

            // Save document to file
            string outputPath = "output.html";
            document.Save(outputPath);

            // Verify saved file encoding (UTF-16) and presence of meta tag
            string savedContent = File.ReadAllText(outputPath, Encoding.Unicode);
            bool containsMeta = savedContent.Contains("charset=\"UTF-16\"");
            Console.WriteLine(containsMeta ? "UTF-16 encoding verified." : "Verification failed.");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}