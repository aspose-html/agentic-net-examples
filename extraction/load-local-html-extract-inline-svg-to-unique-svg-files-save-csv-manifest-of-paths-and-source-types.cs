// Load supplied local HTML, extract its inline svg elements to uniquely named local SVG files, and save a CSV manifest of paths and source types.

using System;

public class Program
{
    public static void Main()
    {
        try
        {
            // Input HTML file path
            string htmlPath = "sample.html";

            // Create a minimal sample HTML file if it does not exist
            if (!System.IO.File.Exists(htmlPath))
            {
                string sampleHtml = "<html><body><h1>Sample</h1><svg width=\"100\" height=\"100\"><circle cx=\"50\" cy=\"50\" r=\"40\" stroke=\"green\" fill=\"yellow\"/></svg></body></html>";
                System.IO.File.WriteAllText(htmlPath, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);
            Aspose.Html.Collections.HTMLCollection svgs = document.GetElementsByTagName("svg");

            // Create CSV manifest
            using (System.IO.StreamWriter csvWriter = new System.IO.StreamWriter("manifest.csv", false))
            {
                csvWriter.WriteLine("FilePath,SourceType");

                for (int i = 0; i < svgs.Length; i++)
                {
                    Aspose.Html.HTMLElement svgElement = (Aspose.Html.HTMLElement)svgs[i];
                    string svgContent = svgElement.OuterHTML;
                    string fileName = $"svg_{i}.svg";

                    // Save each SVG to a separate file
                    Aspose.Html.Dom.Svg.SVGDocument svgDoc = new Aspose.Html.Dom.Svg.SVGDocument(svgContent, "about:blank");
                    svgDoc.Save(fileName);

                    // Write entry to CSV
                    csvWriter.WriteLine($"{fileName},SVG");
                }
            }

            Console.WriteLine("SVG extraction and manifest creation completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}