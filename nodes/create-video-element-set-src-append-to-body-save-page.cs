// Create a video element, set src attribute, append to Body, and save the page.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Create a new empty HTML document
            var document = new Aspose.Html.HTMLDocument();

            // Build basic HTML structure: <html><head></head><body></body></html>
            var htmlElement = document.CreateElement("html");
            var headElement = document.CreateElement("head");
            var bodyElement = document.CreateElement("body");

            document.AppendChild(htmlElement);
            htmlElement.AppendChild(headElement);
            htmlElement.AppendChild(bodyElement);

            // Create a video element and set its src attribute
            var videoElement = document.CreateElement("video");
            videoElement.SetAttribute("src", "https://example.com/video.mp4");

            // Append the video element to the body
            bodyElement.AppendChild(videoElement);

            // Save the modified document to a file
            var saveOptions = new Aspose.Html.Saving.HTMLSaveOptions();
            document.Save("output.html", saveOptions);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}