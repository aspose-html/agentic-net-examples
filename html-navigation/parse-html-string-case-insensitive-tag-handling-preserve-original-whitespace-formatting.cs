// Parse an HTML string with case‑insensitive tag handling and preserve original whitespace formatting.

using System;

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                System.String htmlContent = "<DIV>   <p>Text</p>   </DIV>";
                System.String baseUri = "about:blank";

                using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, baseUri))
                {
                    // Preserve original whitespace by retrieving the outer HTML
                    System.String outerHtml = document.DocumentElement.OuterHTML;
                    Console.WriteLine("Outer HTML with original whitespace:");
                    Console.WriteLine(outerHtml);

                    // Case‑insensitive tag handling: retrieve DIV elements using lower‑case tag name
                    Aspose.Html.Collections.HTMLCollection elements = document.GetElementsByTagName("div");
                    Console.WriteLine("Found elements:");
                    for (int i = 0; i < elements.Length; i++)
                    {
                        Aspose.Html.Dom.Element element = (Aspose.Html.Dom.Element)elements[i];
                        Console.WriteLine(element.TagName);
                    }
                }
            }
            catch (System.Exception ex)
            {
                Console.Error.WriteLine("Error: " + ex.Message);
            }
        }
    }
}