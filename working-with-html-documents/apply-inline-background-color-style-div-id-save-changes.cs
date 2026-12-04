// Apply an inline background-color style to a div identified by ID and save the changes.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><div id='myDiv'>Hello</div></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");
            var element = document.QuerySelector("#myDiv");
            if (element != null)
            {
                ((Aspose.Html.HTMLElement)element).Style.BackgroundColor = "rgb(255,0,0)";
            }
            string outputPath = "output.html";
            document.Save(outputPath);
            Console.WriteLine($"Document saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}