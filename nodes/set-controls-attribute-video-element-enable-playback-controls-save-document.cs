// Set controls attribute on video element to enable playback controls and save the document.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<html><body><video src='sample.mp4'></video></body></html>";
            string outputPath = "output.html";

            // Load HTML from string using two-argument constructor
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Select all video elements
            Aspose.Html.Collections.NodeList videos = document.QuerySelectorAll("video");

            // Set the 'controls' attribute on each video element
            for (int i = 0; i < videos.Length; i++)
            {
                Aspose.Html.Dom.Element videoElement = (Aspose.Html.Dom.Element)videos[i];
                videoElement.SetAttribute("controls", "controls");
            }

            // Save the modified document
            document.Save(outputPath);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}