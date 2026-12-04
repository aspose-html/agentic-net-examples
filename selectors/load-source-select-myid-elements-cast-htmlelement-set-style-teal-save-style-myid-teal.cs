// Load source.html, select all #myId elements with QuerySelectorAll("#myId"), cast each match to HTMLElement and set Style.BackgroundColor to teal, and save to style_myId_teal.html.

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "source.html";
            string outputPath = "style_myId_teal.html";

            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><div id=\"myId\">Content</div></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            var document = new Aspose.Html.HTMLDocument(inputPath);
            var elements = document.QuerySelectorAll("#myId");
            foreach (Aspose.Html.HTMLElement element in elements)
            {
                element.Style.BackgroundColor = "teal";
            }
            document.Save(outputPath);
            System.Console.WriteLine("Document saved to " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}