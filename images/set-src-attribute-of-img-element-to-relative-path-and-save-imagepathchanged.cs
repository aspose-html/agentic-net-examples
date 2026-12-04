// Set the src attribute of an img element to a relative path and save as imagePathChanged.html.

class Program
{
    static async System.Threading.Tasks.Task Main(string[] args)
    {
        try
        {
            string inputHtml = "<html><body><img id=\"myImg\" src=\"https://example.com/images/pic.png\" alt=\"Sample\"/></body></html>";
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputHtml, "https://example.com/"))
            {
                Aspose.Html.Collections.HTMLCollection images = document.GetElementsByTagName("img");
                for (int i = 0; i < images.Length; i++)
                {
                    Aspose.Html.Dom.Element img = (Aspose.Html.Dom.Element)images[i];
                    img.SetAttribute("src", "images/pic.png");
                }
                string outputPath = "imagePathChanged.html";
                document.Save(outputPath);
            }
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}