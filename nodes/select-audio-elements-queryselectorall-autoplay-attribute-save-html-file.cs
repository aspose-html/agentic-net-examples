// Select all audio elements with QuerySelectorAll, set autoplay attribute, and save the HTML file.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><audio src=\"song1.mp3\"></audio><audio src=\"song2.mp3\"></audio></body></html>";
            string baseUri = "about:blank";
            string outputPath = "output.html";

            var document = new Aspose.Html.HTMLDocument(htmlContent, baseUri);
            var nodes = document.QuerySelectorAll("audio");
            for (int i = 0; i < nodes.Length; i++)
            {
                var element = nodes[i] as Aspose.Html.Dom.Element;
                if (element != null)
                {
                    element.SetAttribute("autoplay", "autoplay");
                }
            }

            document.Save(outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}