// Update an audio element to include a <track> element for captions and set kind="captions" correctly.

using System;
using System.IO;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with an audio element
            string htmlContent = @"<!DOCTYPE html>
<html>
<head><title>Audio Test</title></head>
<body>
<audio id='myAudio' controls src='sample.mp3'></audio>
</body>
</html>";

            // Load the HTML document from the inline string
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Find the first <audio> element
            Aspose.Html.Collections.HTMLCollection audioCollection = document.GetElementsByTagName("audio");
            if (audioCollection.Length == 0)
            {
                System.Console.WriteLine("No <audio> element found.");
                return;
            }

            Aspose.Html.Dom.Element audioElement = audioCollection[0];

            // Create a <track> element for captions
            Aspose.Html.Dom.Element trackElement = document.CreateElement("track");
            trackElement.SetAttribute("src", "captions.vtt");
            trackElement.SetAttribute("kind", "captions");
            trackElement.SetAttribute("srclang", "en");
            trackElement.SetAttribute("label", "English Captions");

            // Append the <track> to the <audio> element
            audioElement.AppendChild(trackElement);

            // Save the modified document
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.html");
            document.Save(outputPath);

            System.Console.WriteLine("Modified HTML saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}