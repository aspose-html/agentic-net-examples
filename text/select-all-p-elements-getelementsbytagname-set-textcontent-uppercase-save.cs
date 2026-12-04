// Select all p elements via GetElementsByTagName, set their TextContent to uppercase, then save.

using System;

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                string htmlContent = "<!DOCTYPE html><html><body><p>Hello World</p><p>Another paragraph.</p></body></html>";
                Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");
                Aspose.Html.Collections.HTMLCollection elements = document.GetElementsByTagName("p");
                for (int i = 0; i < elements.Length; i++)
                {
                    Aspose.Html.Dom.Element element = (Aspose.Html.Dom.Element)elements[i];
                    if (element != null && element.TextContent != null)
                    {
                        element.TextContent = element.TextContent.ToUpperInvariant();
                    }
                }
                string outputPath = "output.html";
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