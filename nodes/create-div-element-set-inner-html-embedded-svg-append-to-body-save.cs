// Create a div element, set its inner HTML to embedded SVG markup, append to Body, and save.

public class Program
{
    public static void Main()
    {
        try
        {
            string htmlContent = "<!DOCTYPE html><html><head></head><body></body></html>";
            string baseUri = "about:blank";
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, baseUri);

            string svgMarkup = "<svg width=\"100\" height=\"100\" xmlns=\"http://www.w3.org/2000/svg\"><circle cx=\"50\" cy=\"50\" r=\"40\" stroke=\"green\" stroke-width=\"4\" fill=\"yellow\" /></svg>";

            Aspose.Html.Dom.Element divElement = document.CreateElement("div");
            ((Aspose.Html.HTMLElement)divElement).InnerHTML = svgMarkup;

            document.Body.AppendChild(divElement);

            string outputPath = "output.html";
            document.Save(outputPath);

            System.Console.WriteLine("HTML saved to " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}