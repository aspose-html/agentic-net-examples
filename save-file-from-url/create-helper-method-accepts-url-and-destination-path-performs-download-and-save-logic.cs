// Create a helper method that accepts a URL and destination path, then performs the download and save logic.

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                string url = "https://example.com";
                string outputPath = "output.html";
                DownloadAndSave(url, outputPath);
                System.Console.WriteLine("Document saved to: " + outputPath);
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine("Error: " + ex.Message);
            }
        }

        static void DownloadAndSave(string url, string outputPath)
        {
            var document = new Aspose.Html.HTMLDocument(url);
            var options = new Aspose.Html.Saving.HTMLSaveOptions();
            options.ResourceHandlingOptions.JavaScript = Aspose.Html.Saving.ResourceHandling.Embed;
            document.Save(outputPath, options);
        }
    }
}