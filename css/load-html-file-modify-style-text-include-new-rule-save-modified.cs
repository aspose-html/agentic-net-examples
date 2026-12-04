// Load an HTML file, modify its <style> element text to include a new rule, and save the modified file.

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
                string sampleHtml = "<!DOCTYPE html><html><head><style>p { color: red; }</style></head><body><p>Hello</p></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            var document = new Aspose.Html.HTMLDocument(inputPath);

            var styleElement = document.QuerySelector("style") as Aspose.Html.HTMLElement;

            if (styleElement != null)
            {
                string newRule = " body { background-color: rgb(229, 243, 253); }";
                styleElement.TextContent = styleElement.InnerHTML + newRule;
            }
            else
            {
                var style = document.CreateElement("style") as Aspose.Html.HTMLElement;
                style.TextContent = "body { background-color: rgb(229, 243, 253); }";

                var headNode = System.Linq.Enumerable.First(document.GetElementsByTagName("head"));
                var head = headNode as Aspose.Html.HTMLElement;
                if (head != null)
                {
                    head.AppendChild(style);
                }
            }

            document.Save(outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}