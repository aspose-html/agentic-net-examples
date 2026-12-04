// Load input.html, set element with id box border style solid and border color hsla(30,100%,50%,0.8), save styled.html.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "styled.html";

            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><div id=\"box\">Content</div></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);
            Aspose.Html.HTMLElement box = (Aspose.Html.HTMLElement)document.GetElementById("box");
            box.Style.BorderStyle = "solid";
            box.Style.BorderColor = "hsla(30,100%,50%,0.8)";
            document.Save(outputPath);
            Console.WriteLine("Styled HTML saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}