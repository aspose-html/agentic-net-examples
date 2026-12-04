// Load input.html, set element text color green and background color lightgray via SetAttribute style, save styled.html.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "styled.html";

            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello World</p></body></html>");
            }

            var document = new HTMLDocument(inputPath);
            Element body = document.Body as Element;
            if (body != null)
            {
                body.SetAttribute("style", "color: green; background-color: lightgray;");
            }

            document.Save(outputPath);
            Console.WriteLine("Styled HTML saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}