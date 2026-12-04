// Load HTML, set inline margin-top 20px on banner class element, then save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<html><head><title>Test</title></head><body><div class='banner'>Hello</div></body></html>";
            string baseUri = "about:blank";

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, baseUri);
            Aspose.Html.Dom.Element element = document.QuerySelector(".banner");
            if (element != null)
            {
                element.SetAttribute("style", "margin-top:20px;");
            }

            string outputPath = "output.html";
            document.Save(outputPath);
            Console.WriteLine("Document saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}