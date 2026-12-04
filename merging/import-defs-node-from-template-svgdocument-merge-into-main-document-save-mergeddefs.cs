// Import a <defs> node from a template SVGDocument, merge into main document, and save to mergeddefs.svg.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample SVG contents
            string templateSvg = @"<svg xmlns=""http://www.w3.org/2000/svg"" width=""200"" height=""200""><defs><style type=""text/css"">.cls{fill:red;}</style></defs><rect width=""200"" height=""200"" class=""cls""/></svg>";
            string mainSvg = @"<svg xmlns=""http://www.w3.org/2000/svg"" width=""200"" height=""200""><circle cx=""100"" cy=""100"" r=""80"" fill=""blue""/></svg>";

            // File paths
            string templatePath = Path.Combine(Directory.GetCurrentDirectory(), "template.svg");
            string mainPath = Path.Combine(Directory.GetCurrentDirectory(), "main.svg");
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "mergeddefs.svg");

            // Write sample files
            File.WriteAllText(templatePath, templateSvg);
            File.WriteAllText(mainPath, mainSvg);

            // Load SVG documents
            Aspose.Html.Dom.Svg.SVGDocument templateDoc = new Aspose.Html.Dom.Svg.SVGDocument(templatePath);
            Aspose.Html.Dom.Svg.SVGDocument mainDoc = new Aspose.Html.Dom.Svg.SVGDocument(mainPath);

            // Get the <defs> element from the template
            Aspose.Html.Collections.HTMLCollection defsCollection = templateDoc.GetElementsByTagName("defs");
            if (defsCollection.Length == 0)
            {
                Console.WriteLine("No <defs> element found in the template SVG.");
                return;
            }
            Aspose.Html.Dom.Node defsNode = defsCollection[0];

            // Import the <defs> node into the main document
            Aspose.Html.Dom.Node importedDefs = mainDoc.ImportNode(defsNode, true);
            // Append imported <defs> to the root <svg> element
            Aspose.Html.Dom.Element rootElement = mainDoc.DocumentElement;
            rootElement.AppendChild(importedDefs);

            // Save the merged SVG
            Aspose.Html.Dom.Svg.Saving.SVGSaveOptions options = new Aspose.Html.Dom.Svg.Saving.SVGSaveOptions();
            mainDoc.Save(outputPath, options);

            Console.WriteLine($"Merged SVG saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}