// Load source.html, select all div elements with QuerySelectorAll("div"), foreach element set attribute style to "background-color:brown;", and save to setstyle_div_brown.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "source.html";
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<html><body><div>Sample</div><p>Paragraph</p><div>Another</div></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            var document = new Aspose.Html.HTMLDocument(inputPath);
            Aspose.Html.Collections.NodeList elements = document.QuerySelectorAll("div");
            foreach (Aspose.Html.HTMLElement element in elements)
            {
                element.Style.BackgroundColor = "brown";
            }

            string outputPath = "setstyle_div_brown.html";
            document.Save(outputPath);
            Console.WriteLine($"Modified HTML saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}