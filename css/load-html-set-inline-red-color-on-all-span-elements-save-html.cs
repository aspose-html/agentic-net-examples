// Load HTML, set inline red color on all span elements, and save HTML.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<html><body><span>First</span> <div><span>Second</span></div></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            var spanCollection = document.GetElementsByTagName("span");
            for (int i = 0; i < spanCollection.Length; i++)
            {
                var spanElement = spanCollection[i] as Aspose.Html.HTMLElement;
                if (spanElement != null)
                {
                    spanElement.Style.Color = "red";
                }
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