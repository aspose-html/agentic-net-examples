// Select all elements with class "shadow" using QuerySelectorAll, add a filter attribute, and save to shadowfilter.svg.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.svg";
            string outputPath = "shadowfilter.svg";

            if (!System.IO.File.Exists(inputPath))
            {
                string sampleSvg = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<svg xmlns=""http://www.w3.org/2000/svg"" width=""200"" height=""200"">
  <rect class=""shadow"" x=""10"" y=""10"" width=""100"" height=""100"" fill=""red""/>
  <circle cx=""150"" cy=""150"" r=""40"" fill=""blue""/>
</svg>";
                System.IO.File.WriteAllText(inputPath, sampleSvg);
            }

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            var nodeList = document.QuerySelectorAll(".shadow");

            for (int i = 0; i < nodeList.Length; i++)
            {
                Aspose.Html.HTMLElement element = (Aspose.Html.HTMLElement)nodeList[i];
                element.SetAttribute("filter", "url(#myFilter)");
            }

            document.Save(outputPath);
            System.Console.WriteLine("Modified SVG saved to " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}