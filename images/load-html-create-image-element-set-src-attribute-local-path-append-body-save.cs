// Load HTML, create an image element, set src attribute to a local path, append to body, save.

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");
            var body = document.Body;
            var img = document.CreateElement("img");
            img.SetAttribute("src", "image.png");
            body.AppendChild(img);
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