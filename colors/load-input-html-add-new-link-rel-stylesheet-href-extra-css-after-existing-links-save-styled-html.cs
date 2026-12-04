// Load input.html, add new link rel stylesheet href extra.css after existing links, save styled.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "styled.html";

            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello</p></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);
            Aspose.Html.Collections.HTMLCollection heads = document.GetElementsByTagName("head");
            if (heads.Length == 0)
            {
                throw new Exception("No <head> element found in the document.");
            }
            Aspose.Html.Dom.Element head = (Aspose.Html.Dom.Element)heads[0];

            Aspose.Html.Dom.Element link = document.CreateElement("link");
            link.SetAttribute("rel", "stylesheet");
            link.SetAttribute("href", "extra.css");
            head.AppendChild(link);

            document.Save(outputPath);
            Console.WriteLine("Styled HTML saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}