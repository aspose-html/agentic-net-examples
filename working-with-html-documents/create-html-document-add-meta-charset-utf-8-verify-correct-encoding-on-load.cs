// Create an HTML document, add a meta charset UTF‑8, and verify correct encoding on load.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<!DOCTYPE html><html><head><meta charset=\"UTF-8\"></head><body><p>Hello, Aspose.HTML!</p></body></html>";
            string outputPath = "output.html";

            using (var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank"))
            {
                var metaElements = document.GetElementsByTagName("meta");
                foreach (Aspose.Html.Dom.Element meta in metaElements)
                {
                    if (meta.GetAttribute("charset") != "UTF-8")
                    {
                        meta.SetAttribute("charset", "UTF-8");
                    }
                }

                document.Save(outputPath);
            }

            System.Console.WriteLine("HTML document saved to: " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}