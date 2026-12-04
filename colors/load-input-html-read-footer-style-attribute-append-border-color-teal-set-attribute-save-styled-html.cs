// Load input.html, read footer style attribute, append border-color teal, set back with SetAttribute, save styled.html.

using System;
using System.IO;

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
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><footer style=\"padding:10px;\">Footer content</footer></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            Aspose.Html.Dom.Element footer = document.QuerySelector("footer");
            if (footer != null)
            {
                string style = footer.GetAttribute("style");
                string newStyle = style ?? string.Empty;
                if (newStyle.Length > 0 && !newStyle.EndsWith(";"))
                {
                    newStyle += ";";
                }
                newStyle += "border-color: teal;";
                footer.SetAttribute("style", newStyle);
            }
            else
            {
                Console.WriteLine("Footer element not found.");
            }

            document.Save(outputPath);
            Console.WriteLine($"Styled HTML saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}