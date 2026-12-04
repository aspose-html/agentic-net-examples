// Load header_internal_border_named.html, create style element with header { border-style: dashed; border-color: DarkGreen; }, append to head, save header_internal_border_named.html.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "header_internal_border_named.html";

            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head></head><body><header>Sample Header</header></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            var document = new Aspose.Html.HTMLDocument(inputPath);

            var headCollection = document.GetElementsByTagName("head");
            if (headCollection.Length == 0)
                throw new Exception("Head element not found.");

            var head = (Aspose.Html.HTMLElement)headCollection[0];

            var styleElement = (Aspose.Html.HTMLElement)document.CreateElement("style");
            styleElement.TextContent = "header { border-style: dashed; border-color: DarkGreen; }";

            head.AppendChild(styleElement);

            document.Save(inputPath);

            Console.WriteLine("Style element added and document saved successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}