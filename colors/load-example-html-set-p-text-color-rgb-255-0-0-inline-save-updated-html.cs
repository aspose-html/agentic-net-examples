// Load example.html, set <p> text color using rgb(255,0,0) inline, save updated.html.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "example.html";
            string outputPath = "updated.html";

            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<html><body><p>Hello World</p></body></html>");
            }

            var document = new Aspose.Html.HTMLDocument(inputPath);

            HTMLCollection paragraphs = document.GetElementsByTagName("p");
            for (int i = 0; i < paragraphs.Length; i++)
            {
                if (paragraphs[i] is HTMLElement paragraph)
                {
                    paragraph.Style.Color = "rgb(255,0,0)";
                }
            }

            document.Save(outputPath);
            Console.WriteLine($"Document saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}