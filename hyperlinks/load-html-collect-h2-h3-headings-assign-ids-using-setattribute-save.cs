// Load HTML, collect h2 and h3 headings, assign IDs using SetAttribute, and save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<html><body><h2>Title 1</h2><h3>Subtitle 1</h3><h2>Title 2</h2></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            var h2Collection = document.GetElementsByTagName("h2");
            for (int i = 0; i < h2Collection.Length; i++)
            {
                var element = (Aspose.Html.HTMLElement)h2Collection[i];
                element.SetAttribute("id", $"h2-{i + 1}");
            }

            var h3Collection = document.GetElementsByTagName("h3");
            for (int i = 0; i < h3Collection.Length; i++)
            {
                var element = (Aspose.Html.HTMLElement)h3Collection[i];
                element.SetAttribute("id", $"h3-{i + 1}");
            }

            string outputPath = "output.html";
            document.Save(outputPath);
            Console.WriteLine($"Document saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}