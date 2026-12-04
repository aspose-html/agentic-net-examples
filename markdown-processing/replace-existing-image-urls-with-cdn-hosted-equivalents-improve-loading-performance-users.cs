// Replace existing image URLs with CDN-hosted equivalents to improve loading performance for users.

using System;

class Program
{
    static async System.Threading.Tasks.Task Main(string[] args)
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "output.html";
            string cdnBase = "https://cdn.example.com";

            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath))
            {
                Aspose.Html.Collections.HTMLCollection images = document.GetElementsByTagName("img");
                for (int i = 0; i < images.Length; i++)
                {
                    Aspose.Html.Dom.Element imageElement = (Aspose.Html.Dom.Element)images[i];
                    string src = imageElement.GetAttribute("src");
                    if (string.IsNullOrWhiteSpace(src))
                    {
                        continue;
                    }

                    System.Uri baseUri = new System.Uri(document.BaseURI, System.UriKind.Absolute);
                    System.Uri resolvedUri = new System.Uri(baseUri, src);
                    System.Uri cdnUri = new System.Uri(new System.Uri(cdnBase), resolvedUri.AbsolutePath);
                    imageElement.SetAttribute("src", cdnUri.AbsoluteUri);
                }

                document.Save(outputPath);
            }
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}