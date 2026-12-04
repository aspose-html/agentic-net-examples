// Ensure caption tracks contain synchronized timestamps matching the associated media timeline.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Saving;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare output directory
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
            Directory.CreateDirectory(outputDir);

            // Create a simple VTT caption file with synchronized timestamps
            string vttPath = Path.Combine(outputDir, "captions.vtt");
            string vttContent = "WEBVTT\r\n\r\n00:00.000 --> 00:10.000\r\nHello world\r\n";
            File.WriteAllText(vttPath, vttContent);

            // Sample HTML referencing a video and the caption track
            string htmlContent = "<!DOCTYPE html><html><head><title>Video with Captions</title></head>" +
                                 "<body><video id=\"myVideo\" width=\"640\" height=\"360\" controls>" +
                                 "<source src=\"sample.mp4\" type=\"video/mp4\">" +
                                 "<track kind=\"captions\" src=\"captions.vtt\" srclang=\"en\" label=\"English\" default>" +
                                 "</track></video></body></html>";

            // Load HTML document from inline content
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Ensure the track element points to the generated VTT file
            Aspose.Html.Collections.HTMLCollection tracks = document.GetElementsByTagName("track");
            if (tracks.Length > 0)
            {
                var trackElement = tracks[0] as Aspose.Html.HTMLElement;
                if (trackElement != null)
                {
                    trackElement.SetAttribute("src", "captions.vtt");
                }
            }

            // Save the modified HTML document
            var saveOptions = new Aspose.Html.Saving.HTMLSaveOptions();
            string htmlOutputPath = Path.Combine(outputDir, "index.html");
            document.Save(htmlOutputPath, saveOptions);

            Console.WriteLine("HTML and caption files have been generated successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}