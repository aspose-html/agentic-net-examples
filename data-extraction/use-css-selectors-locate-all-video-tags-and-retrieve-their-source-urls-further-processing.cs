// Use CSS selectors to locate all video tags and retrieve their source URLs for further processing.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<!DOCTYPE html><html><body>" +
                                 "<video src='video1.mp4'></video>" +
                                 "<video><source src='video2.webm'></source></video>" +
                                 "</body></html>";

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            var videoElements = document.QuerySelectorAll("video");

            foreach (Aspose.Html.HTMLElement video in videoElements)
            {
                string src = video.GetAttribute("src");
                if (!string.IsNullOrEmpty(src))
                {
                    System.Console.WriteLine(src);
                }
                else
                {
                    var sourceElements = video.QuerySelectorAll("source");
                    foreach (Aspose.Html.HTMLElement source in sourceElements)
                    {
                        string sourceSrc = source.GetAttribute("src");
                        if (!string.IsNullOrEmpty(sourceSrc))
                        {
                            System.Console.WriteLine(sourceSrc);
                        }
                    }
                }
            }
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}