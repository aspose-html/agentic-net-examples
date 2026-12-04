// Retrieve audio source URLs from audio tags and save them to a manifest file.

using System;
using System.IO;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        try
        {
            string html = @"<html><body>" +
                          "<audio src='audio1.mp3'></audio>" +
                          "<audio src='audio2.ogg'></audio>" +
                          "<audio></audio>" +
                          "</body></html>";

            // Load the HTML document from the string
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(html, "about:blank");

            // Retrieve all <audio> elements
            Aspose.Html.Collections.HTMLCollection audioElements = document.GetElementsByTagName("audio");

            List<string> audioUrls = new List<string>();

            for (int i = 0; i < audioElements.Length; i++)
            {
                Aspose.Html.Dom.Element audioElement = (Aspose.Html.Dom.Element)audioElements[i];
                string src = audioElement.GetAttribute("src");
                if (!string.IsNullOrEmpty(src))
                {
                    // Resolve relative URLs against the document's base URI
                    Aspose.Html.Url resolvedUrl = new Aspose.Html.Url(src, document.BaseURI);
                    audioUrls.Add(resolvedUrl.Href);
                }
            }

            // Save the list of audio source URLs to a manifest file
            string manifestPath = "audio_manifest.txt";
            File.WriteAllLines(manifestPath, audioUrls);
            Console.WriteLine($"Audio manifest saved to {manifestPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}