// Use QuerySelector to find the first paragraph containing specific text and apply inline color.

using System;

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                string htmlContent = "<html><body><p>First paragraph</p><p>Target paragraph</p></body></html>";
                var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");
                Aspose.Html.Dom.Element paragraph = document.QuerySelector("p");
                if (paragraph != null)
                {
                    paragraph.SetAttribute("style", "color: rgb(255,0,0);");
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