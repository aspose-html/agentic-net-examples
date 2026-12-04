// Load input.html, set element selected by table border style solid and border color rgb(100,150,200), save styled.html.

using System;
using System.IO;
using Aspose.Html;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "styled.html";

            // Create a minimal sample input file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
<table style='border-style: solid; border-color: rgb(100,150,200);'>
<tr><td>Cell 1</td></tr>
</table>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Select the table element with the specified border style and color
            Aspose.Html.Dom.Element element = document.QuerySelector("table[style*='border-style: solid'][style*='border-color: rgb(100,150,200)']");

            if (element != null)
            {
                // Change the border style to dashed while keeping the same color
                element.SetAttribute("style", "border-style: dashed; border-color: rgb(100,150,200);");
            }

            // Save the modified document
            document.Save(outputPath);
            Console.WriteLine("Styled HTML saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}