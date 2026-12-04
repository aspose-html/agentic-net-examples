// Load supplied local HTML, append a fragment containing a paragraph and link, and save the updated parent element InnerHTML to a local HTML file.

using System;

namespace AsposeHtmlExample
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                string inputPath = "input.html";
                string outputPath = "output.html";

                if (!System.IO.File.Exists(inputPath))
                {
                    string minimalHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body></body></html>";
                    System.IO.File.WriteAllText(inputPath, minimalHtml);
                }

                using (Aspose.Html.HTMLDocument doc = new Aspose.Html.HTMLDocument(inputPath))
                {
                    Aspose.Html.HTMLElement body = doc.Body;

                    Aspose.Html.HTMLElement fragment = (Aspose.Html.HTMLElement)doc.CreateElement("div");
                    fragment.InnerHTML = "<p>This is a new paragraph. <a href=\"https://example.com\">Example Link</a></p>";

                    body.AppendChild(fragment);

                    string updatedHtml = body.InnerHTML;
                    System.IO.File.WriteAllText(outputPath, updatedHtml);
                }

                System.Console.WriteLine("Updated HTML saved to " + outputPath);
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}