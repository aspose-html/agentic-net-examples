// Add a source child element to the video with type attribute and save the updated HTML.

using System;
using System.IO;
using System.Text;
using Aspose.Html;
using Aspose.Html.Dom;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<html><body><video id='myVideo' src='movie.mp4'></video></body></html>";
            byte[] bytes = Encoding.UTF8.GetBytes(htmlContent);
            using (var inputStream = new MemoryStream(bytes))
            {
                using (var document = new Aspose.Html.HTMLDocument(inputStream, "about:blank"))
                {
                    var videoElements = document.GetElementsByTagName("video");
                    foreach (Aspose.Html.Dom.Element video in videoElements)
                    {
                        var source = document.CreateElement("source");
                        source.SetAttribute("src", "movie.webm");
                        source.SetAttribute("type", "video/webm");
                        video.AppendChild(source);
                    }

                    document.Save("output.html");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}