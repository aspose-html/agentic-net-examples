// Create an HTML document, embed a video element with controls, and export to HTML preserving playback.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<!DOCTYPE html><html><head><meta charset=\"UTF-8\"><title>Video Example</title></head><body><video controls width=\"640\" height=\"360\" src=\"https://example.com/sample.mp4\"></video></body></html>";
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");
            string outputPath = "video_example.html";
            document.Save(outputPath);
            Console.WriteLine("HTML with video saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}