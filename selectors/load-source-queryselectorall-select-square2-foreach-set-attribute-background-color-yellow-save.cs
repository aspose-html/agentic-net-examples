// Load source.html, select all .square2 elements with QuerySelectorAll(".square2"), foreach element set attribute style to "background-color:yellow;", and save to setstyle_square2_yellow.html.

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
                string sampleHtml = "<html><head></head><body><div class='square2'>Sample</div></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            var document = new Aspose.Html.HTMLDocument(inputPath);
            var elements = document.QuerySelectorAll(".square2");

            foreach (Aspose.Html.HTMLElement element in elements)
            {
                element.Style.BackgroundColor = "yellow";
            }

            string outputPath = "setstyle_square2_yellow.html";
            document.Save(outputPath);
            Console.WriteLine($"Modified HTML saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}