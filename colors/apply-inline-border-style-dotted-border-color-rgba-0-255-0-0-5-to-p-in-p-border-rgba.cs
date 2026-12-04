// Load p_border_rgba.html, apply inline border-style dotted and border-color rgba(0,255,0,0.5) to <p>, save p_border_rgba.html.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "p_border_rgba.html";

            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Sample paragraph</p></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            var document = new Aspose.Html.HTMLDocument(inputPath);
            Aspose.Html.Collections.HTMLCollection pCollection = document.GetElementsByTagName("p");
            var pElement = (Aspose.Html.HTMLElement)pCollection[0];
            pElement.Style.BorderStyle = "dotted";
            pElement.Style.BorderColor = "rgba(0,255,0,0.5)";
            document.Save(inputPath);

            Console.WriteLine("Border style applied and saved to " + inputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}