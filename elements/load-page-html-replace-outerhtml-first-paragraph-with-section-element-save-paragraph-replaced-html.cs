// Load page.html, replace outerHTML of first paragraph with a section element, and save paragraph_replaced.html.

using System;
using System.IO;

namespace AsposeHtmlExample
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "page.html";
                string outputPath = "paragraph_replaced.html";

                // Create a minimal sample file if it does not exist
                if (!File.Exists(inputPath))
                {
                    string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Original paragraph.</p></body></html>";
                    File.WriteAllText(inputPath, sampleHtml);
                }

                using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath))
                {
                    // Retrieve the first <p> element
                    Aspose.Html.Collections.HTMLCollection paragraphs = document.Body.GetElementsByTagName("p");
                    if (paragraphs.Length > 0)
                    {
                        Aspose.Html.HTMLParagraphElement firstParagraph = paragraphs[0] as Aspose.Html.HTMLParagraphElement;
                        if (firstParagraph != null)
                        {
                            // Replace its outerHTML with a <section> element
                            firstParagraph.OuterHTML = "<section>Replaced section content.</section>";
                        }
                    }

                    // Save the modified document
                    document.Save(outputPath);
                }

                Console.WriteLine("Modified document saved to: " + outputPath);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}