// Load page.html, replace outerHTML of first h3 with an h4 subsection, and save h3_replaced.html.

using System;

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "page.html";
                string outputPath = "h3_replaced.html";

                if (!System.IO.File.Exists(inputPath))
                {
                    string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h3>Original Heading</h3><p>Content</p></body></html>";
                    System.IO.File.WriteAllText(inputPath, sampleHtml);
                }

                Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);
                Aspose.Html.Collections.HTMLCollection h3Collection = document.GetElementsByTagName("h3");

                if (h3Collection.Length > 0)
                {
                    Aspose.Html.HTMLElement h3Element = h3Collection[0] as Aspose.Html.HTMLElement;
                    if (h3Element != null)
                    {
                        h3Element.OuterHTML = "<h4>Subsection</h4>";
                    }
                }

                document.Save(outputPath);
                Console.WriteLine("Document saved to " + outputPath);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}