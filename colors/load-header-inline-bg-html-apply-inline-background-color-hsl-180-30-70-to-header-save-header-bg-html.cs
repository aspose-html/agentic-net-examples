// Load header_inline_bg.html, apply inline background-color hsl(180,30%,70%) to <header>, save header_bg.html.

using System;

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "header_inline_bg.html";
                string outputPath = "header_bg.html";

                if (!System.IO.File.Exists(inputPath))
                {
                    string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><header>Header Content</header><p>Paragraph</p></body></html>";
                    System.IO.File.WriteAllText(inputPath, sampleHtml);
                }

                Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);
                Aspose.Html.Collections.HTMLCollection headers = document.GetElementsByTagName("header");
                if (headers.Length > 0)
                {
                    Aspose.Html.HTMLElement header = (Aspose.Html.HTMLElement)headers[0];
                    header.Style.BackgroundColor = "hsl(180,30%,70%)";
                }

                document.Save(outputPath);
                Console.WriteLine("Saved modified document to " + outputPath);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}