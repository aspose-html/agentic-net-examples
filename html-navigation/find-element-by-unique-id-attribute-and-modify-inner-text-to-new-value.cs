// Find an element by its unique ID attribute and modify its inner text to a new value.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<html><body><p id=\"myElement\">Old Text</p></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            var elements = document.QuerySelectorAll("#myElement");
            foreach (Aspose.Html.HTMLElement element in elements)
            {
                element.InnerHTML = "New Text";
            }

            string outputPath = "output.html";
            document.Save(outputPath);
            Console.WriteLine("Modified HTML saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}