// Add a missing <track> element with kind="captions" and appropriate src attribute to a video element programmatically.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML with a video element missing a track element
            string htmlContent = @"
                <html>
                    <body>
                        <video id='myVideo' controls>
                            <source src='sample.mp4' type='video/mp4'>
                        </video>
                    </body>
                </html>";

            // Load the HTML content into a document (base URI is not needed for this example)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Find the first <video> element
            Aspose.Html.Collections.HTMLCollection videos = document.GetElementsByTagName("video");
            if (videos != null && videos.Length > 0)
            {
                // Get the video element
                var videoElement = videos[0] as Aspose.Html.Dom.Element;
                if (videoElement != null)
                {
                    // Create a new <track> element
                    var trackElement = document.CreateElement("track") as Aspose.Html.Dom.Element;
                    if (trackElement != null)
                    {
                        // Set required attributes
                        trackElement.SetAttribute("kind", "captions");
                        trackElement.SetAttribute("src", "captions.vtt");
                        trackElement.SetAttribute("srclang", "en");
                        trackElement.SetAttribute("label", "English");

                        // Append the track element to the video element
                        videoElement.AppendChild(trackElement);
                    }
                }
            }

            // Save the modified HTML to a file
            string outputPath = "output.html";
            document.Save(outputPath);
            Console.WriteLine($"Modified HTML saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}