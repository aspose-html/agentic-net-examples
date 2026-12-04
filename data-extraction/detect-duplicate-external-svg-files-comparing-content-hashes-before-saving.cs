// Detect duplicate external SVG files by comparing content hashes before saving.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Input HTML file and output directory
            string inputHtmlPath = "sample.html";
            string outputFolder = "output_svgs";

            // Ensure output directory exists
            if (!System.IO.Directory.Exists(outputFolder))
            {
                System.IO.Directory.CreateDirectory(outputFolder);
            }

            // Create a minimal sample HTML if it does not exist
            if (!System.IO.File.Exists(inputHtmlPath))
            {
                string sampleHtml = "<html><body>" +
                                    "<svg width=\"100\" height=\"100\"><circle cx=\"50\" cy=\"50\" r=\"40\" fill=\"red\"/></svg>" +
                                    "<svg width=\"100\" height=\"100\"><circle cx=\"50\" cy=\"50\" r=\"40\" fill=\"red\"/></svg>" + // duplicate
                                    "<svg width=\"100\" height=\"100\"><rect width=\"100\" height=\"100\" fill=\"blue\"/></svg>" +
                                    "</body></html>";
                System.IO.File.WriteAllText(inputHtmlPath, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputHtmlPath);

            // Get all <svg> elements
            Aspose.Html.Collections.HTMLCollection svgs = document.GetElementsByTagName("svg");

            // Track hashes of processed SVG markup
            System.Collections.Generic.HashSet<string> seenHashes = new System.Collections.Generic.HashSet<string>();

            for (int i = 0; i < svgs.Length; i++)
            {
                Aspose.Html.HTMLElement svgElement = (Aspose.Html.HTMLElement)svgs[i];
                string markup = svgElement.OuterHTML;

                // Compute SHA256 hash of the SVG markup
                byte[] bytes = System.Text.Encoding.UTF8.GetBytes(markup);
                string hash;
                using (System.Security.Cryptography.SHA256 sha256 = System.Security.Cryptography.SHA256.Create())
                {
                    byte[] hashBytes = sha256.ComputeHash(bytes);
                    hash = System.BitConverter.ToString(hashBytes).Replace("-", string.Empty);
                }

                // Skip duplicate SVGs
                if (!seenHashes.Add(hash))
                {
                    continue;
                }

                // Save unique SVG to a file
                string outputPath = System.IO.Path.Combine(outputFolder, $"svg_{i}.svg");
                Aspose.Html.Dom.Svg.SVGDocument svgDoc = new Aspose.Html.Dom.Svg.SVGDocument(markup, "about:blank");
                svgDoc.Save(outputPath);
            }

            System.Console.WriteLine("SVG extraction completed.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}