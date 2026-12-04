// Save each downloaded image to a specified output folder preserving original filenames.

namespace Example
{
    class Program
    {
        static async System.Threading.Tasks.Task Main(string[] args)
        {
            try
            {
                string inputPath = System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), "input.html");
                string outputDir = System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), "output_images");
                System.IO.Directory.CreateDirectory(outputDir);

                if (!System.IO.File.Exists(inputPath))
                {
                    string sampleHtml = "<html><body><img src=\"https://via.placeholder.com/150\" /></body></html>";
                    System.IO.File.WriteAllText(inputPath, sampleHtml);
                }

                using (var document = new Aspose.Html.HTMLDocument(inputPath))
                {
                    var images = document.GetElementsByTagName("img");
                    using (var httpClient = new System.Net.Http.HttpClient())
                    {
                        for (int i = 0; i < images.Length; i++)
                        {
                            var imgElement = (Aspose.Html.Dom.Element)images[i];
                            string src = imgElement.GetAttribute("src");
                            if (string.IsNullOrWhiteSpace(src))
                                continue;

                            System.Uri baseUri = new System.Uri(document.BaseURI, System.UriKind.Absolute);
                            System.Uri resolvedUri = new System.Uri(baseUri, src);
                            byte[] imageBytes = await httpClient.GetByteArrayAsync(resolvedUri.AbsoluteUri);
                            string fileName = System.IO.Path.GetFileName(resolvedUri.AbsolutePath);
                            string outputPath = System.IO.Path.Combine(outputDir, fileName);
                            System.IO.File.WriteAllBytes(outputPath, imageBytes);
                        }
                    }
                }

                System.Console.WriteLine("Images downloaded to: " + outputDir);
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}