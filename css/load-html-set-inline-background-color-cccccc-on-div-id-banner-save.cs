// Load HTML, set inline background-color #cccccc on div with id banner, then save.

using System;

public class Program
{
    public static void Main()
    {
        try
        {
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><div id=\"banner\">Banner</div></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");
            var banner = document.QuerySelector("#banner") as Aspose.Html.HTMLElement;
            if (banner != null)
            {
                banner.Style.BackgroundColor = "#cccccc";
            }
            string outputPath = "output.html";
            document.Save(outputPath);
            Console.WriteLine("HTML saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}