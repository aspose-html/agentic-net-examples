// Embed a .vtt caption file into the HTML document and reference it via a newly created <track> element.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Dom;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample VTT caption file
            string vttPath = "captions.vtt";
            string vttContent = @"WEBVTT

00:00:00.000 --> 00:00:05.000
Hello, world!

00:00:05.000 --> 00:00:10.000
This is a sample caption.";
            File.WriteAllText(vttPath, vttContent);

            // Create an HTML document from inline content
            string htmlContent = @"<!DOCTYPE html>
<html>
<head>
    <title>Video with Captions</title>
</head>
<body>
</body>
</html>";
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Create <video> element
            Aspose.Html.Dom.Element videoElement = document.CreateElement("video");
            videoElement.SetAttribute("controls", "controls");
            videoElement.SetAttribute("width", "640");
            videoElement.SetAttribute("height", "360");

            // (Optional) Add a placeholder <source> element
            Aspose.Html.Dom.Element sourceElement = document.CreateElement("source");
            sourceElement.SetAttribute("src", "sample.mp4");
            sourceElement.SetAttribute("type", "video/mp4");
            videoElement.AppendChild(sourceElement);

            // Create <track> element referencing the VTT file
            Aspose.Html.Dom.Element trackElement = document.CreateElement("track");
            trackElement.SetAttribute("kind", "captions");
            trackElement.SetAttribute("src", vttPath);
            trackElement.SetAttribute("srclang", "en");
            trackElement.SetAttribute("label", "English");
            trackElement.SetAttribute("default", "default");

            // Append <track> to <video>
            videoElement.AppendChild(trackElement);

            // Append <video> to the document body
            document.Body.AppendChild(videoElement);

            // Save the modified HTML document
            string outputPath = "output.html";
            document.Save(outputPath);

            Console.WriteLine($"HTML document with embedded captions saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}