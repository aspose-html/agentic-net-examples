// Define a CSS variable for border color and reference it in the table border-color rule.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string htmlContent = "<!DOCTYPE html><html><head></head><body><table><tr><td>Cell</td></tr></table></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            var style = (Aspose.Html.HTMLElement)document.CreateElement("style");
            style.TextContent = @"
:root {
    --border-color: #ff0000;
}
table {
    border: 2px solid var(--border-color);
    border-collapse: collapse;
}
td {
    border: 1px solid var(--border-color);
    padding: 5px;
}";
            var head = document.QuerySelector("head");
            head.AppendChild(style);

            string outputPath = "output.html";
            document.Save(outputPath);
            System.Console.WriteLine($"HTML saved to {outputPath}");
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}