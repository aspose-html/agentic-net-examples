// Load input.html, set element inline style border-color #FF1493 and border-style solid via SetAttribute, save styled.html.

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
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello World</p></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            var document = new Aspose.Html.HTMLDocument(inputPath);
            var element = document.QuerySelector("body");
            if (element != null)
            {
                element.SetAttribute("style", "border-color:#FF1493;border-style:solid;");
            }

            document.Save(outputPath);
            System.Console.WriteLine("Styled HTML saved to " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}