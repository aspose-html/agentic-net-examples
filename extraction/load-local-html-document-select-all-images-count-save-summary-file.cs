// Load a local HTML document, select all images with QuerySelectorAll('img'), count them, and save the count to a summary file.

class Program
{
    static void Main()
    {
        try
        {
            string htmlPath = "sample.html";
            string summaryPath = "summary.txt";

            if (!System.IO.File.Exists(htmlPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><img src=\"image1.png\"/><img src=\"image2.jpg\"/></body></html>";
                System.IO.File.WriteAllText(htmlPath, sampleHtml);
            }

            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath))
            {
                Aspose.Html.Collections.NodeList images = document.QuerySelectorAll("img");
                int count = images.Length;
                System.IO.File.WriteAllText(summaryPath, count.ToString());
            }

            System.Console.WriteLine("Image count saved to " + summaryPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}