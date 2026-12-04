// Load supplied local HTML, replace its local stylesheet links with style elements containing the supplied CSS text, and save HTML.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "output.html";
            string cssContent = "body { background-color: #f0f0f0; }";

            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><link rel=\"stylesheet\" href=\"style.css\"></head><body><p>Hello World</p></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            var document = new Aspose.Html.HTMLDocument(inputPath);

            var links = document.GetElementsByTagName("link");
            for (int i = 0; i < links.Length; i++)
            {
                var link = (Aspose.Html.HTMLElement)links[i];
                string rel = link.GetAttribute("rel");
                if (rel != null && rel.Equals("stylesheet", StringComparison.OrdinalIgnoreCase))
                {
                    var style = (Aspose.Html.HTMLElement)document.CreateElement("style");
                    style.InnerHTML = cssContent;

                    var parent = link.ParentNode;
                    if (parent != null)
                    {
                        parent.ReplaceChild(style, link);
                    }
                }
            }

            document.Save(outputPath);
            Console.WriteLine($"Modified HTML saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}