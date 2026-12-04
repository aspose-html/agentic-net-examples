// Replace all occurrences of a deprecated attribute (e.g., align) with equivalent CSS styling.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p align=\"center\">Centered paragraph.</p><div align=\"right\">Right aligned div.</div></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            Aspose.Html.Collections.NodeList elements = document.QuerySelectorAll("[align]");
            foreach (Aspose.Html.HTMLElement element in elements)
            {
                string alignValue = element.GetAttribute("align");
                element.RemoveAttribute("align");
                element.Style.SetProperty("text-align", alignValue);
            }

            string outputPath = "output.html";
            document.Save(outputPath);
            Console.WriteLine($"Modified HTML saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}