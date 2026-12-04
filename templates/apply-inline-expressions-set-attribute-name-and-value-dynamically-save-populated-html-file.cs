// Apply inline expressions to set both attribute name and value dynamically and save populated HTML file.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<html><body><p>Original</p></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            var paragraphs = document.GetElementsByTagName("p");
            if (paragraphs.Length > 0)
            {
                var paragraph = (Aspose.Html.HTMLElement)paragraphs[0];
                string attrName = $"data-{Guid.NewGuid().ToString("N")}";
                string attrValue = $"value-{DateTime.Now.Ticks}";
                paragraph.SetAttribute(attrName, attrValue);
            }

            string outputPath = "output.html";
            document.Save(outputPath);
            Console.WriteLine($"HTML saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}