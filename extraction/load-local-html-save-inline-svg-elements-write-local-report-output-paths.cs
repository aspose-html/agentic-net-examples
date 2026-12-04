// Load supplied local HTML, save inline svg elements and write a local report of their output paths.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputHtmlPath = "sample.html";

            if (!File.Exists(inputHtmlPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
<h1>Example</h1>
<svg width=""100"" height=""100""><circle cx=""50"" cy=""50"" r=""40"" stroke=""green"" stroke-width=""4"" fill=""yellow"" /></svg>
<svg width=""200"" height=""200""><rect width=""200"" height=""200"" style=""fill:blue;"" /></svg>
</body>
</html>";
                File.WriteAllText(inputHtmlPath, sampleHtml);
            }

            var document = new Aspose.Html.HTMLDocument(inputHtmlPath);
            var svgs = document.GetElementsByTagName("svg");

            string outputDir = "SvgOutputs";
            Directory.CreateDirectory(outputDir);

            string reportPath = Path.Combine(outputDir, "report.csv");
            using (var csvWriter = new System.IO.StreamWriter(reportPath, false))
            {
                csvWriter.WriteLine("Index,FilePath");

                for (int i = 0; i < svgs.Length; i++)
                {
                    var svgElement = (Aspose.Html.HTMLElement)svgs[i];
                    string markup = svgElement.OuterHTML;

                    string fileName = $"svg_{i}.svg";
                    string filePath = Path.Combine(outputDir, fileName);

                    var svgDoc = new Aspose.Html.Dom.Svg.SVGDocument(markup, "about:blank");
                    svgDoc.Save(filePath);

                    csvWriter.WriteLine($"{i},{filePath}");
                }
            }

            Console.WriteLine("SVG extraction completed. Report saved to: " + reportPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}