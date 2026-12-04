// Modify video elements to include keyboard‑focusable controls by adding tabindex attributes where needed.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<!DOCTYPE html><html><body><video src='movie.mp4'></video><video src='movie2.mp4' tabindex='-1'></video></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            var videoElements = document.GetElementsByTagName("video");
            for (int i = 0; i < videoElements.Length; i++)
            {
                var node = videoElements[i];
                if (node is Aspose.Html.HTMLElement videoElement)
                {
                    if (!videoElement.HasAttribute("tabindex"))
                    {
                        videoElement.SetAttribute("tabindex", "0");
                    }
                }
            }

            string outputPath = "output.html";
            document.Save(outputPath);
            System.Console.WriteLine($"Modified HTML saved to {outputPath}");
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}