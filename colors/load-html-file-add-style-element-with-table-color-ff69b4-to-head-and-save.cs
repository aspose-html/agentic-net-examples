// Load an HTML file, add a <style> element with rule "table { color:#FF69B4 }" to head, and save.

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
                string sampleHtml = "<html><head></head><body><table><tr><td>Sample</td></tr></table></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            Aspose.Html.Collections.HTMLCollection headCollection = document.GetElementsByTagName("head");
            Aspose.Html.HTMLElement head = (Aspose.Html.HTMLElement)headCollection[0];

            Aspose.Html.Dom.Element style = document.CreateElement("style");
            style.TextContent = "table { color:#FF69B4 }";

            head.AppendChild(style);

            document.Save(outputPath);
            Console.WriteLine("HTML file saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}