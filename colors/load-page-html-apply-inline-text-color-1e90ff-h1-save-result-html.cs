// Load page.html, apply inline text color #1E90FF to <h1>, save result.html.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "page.html";
            string outputPath = "result.html";

            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<html><body><h1>Hello World</h1></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            var document = new Aspose.Html.HTMLDocument(inputPath);

            var h1Collection = document.GetElementsByTagName("h1");
            for (int i = 0; i < h1Collection.Length; i++)
            {
                var h1 = h1Collection[i] as Aspose.Html.HTMLElement;
                if (h1 != null)
                {
                    h1.Style.Color = "#1E90FF";
                }
            }

            document.Save(outputPath);
            Console.WriteLine($"Modified HTML saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}