// Load an HTML file, change the first h1's text color to #FF1493 via inline CSS, and save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "output.html";

            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<html><body><h1>Sample Title</h1></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);
            Aspose.Html.Collections.HTMLCollection h1Collection = document.GetElementsByTagName("h1");
            if (h1Collection.Length > 0)
            {
                Aspose.Html.HTMLElement header = (Aspose.Html.HTMLElement)h1Collection[0];
                header.Style.Color = "#FF1493";
            }

            document.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}