// Select first heading element using QuerySelector, change its InnerHTML to updated title, and save.

public class Program
{
    public static void Main(string[] args)
    {
        try
        {
            string htmlContent = "<!DOCTYPE html><html><head><title>Original</title></head><body><h1>Old Title</h1><p>Sample paragraph.</p></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");
            var heading = (Aspose.Html.HTMLElement)document.QuerySelector("h1");
            if (heading != null)
            {
                heading.InnerHTML = "Updated Title";
            }
            string outputPath = "output.html";
            document.Save(outputPath);
            System.Console.WriteLine("Document saved to " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}