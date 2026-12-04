// Change href attributes of all anchor tags to absolute URLs and save as anchorsAbsolute.html.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "sample.html";
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Test</title></head><body><a href=\"page1.html\">Link1</a> <a href=\"https://example.com/abs.html\">Absolute</a></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath))
            {
                Aspose.Html.Collections.HTMLCollection anchors = document.GetElementsByTagName("a");
                for (int i = 0; i < anchors.Length; i++)
                {
                    Aspose.Html.Dom.Element anchor = anchors[i] as Aspose.Html.Dom.Element;
                    if (anchor != null)
                    {
                        string href = anchor.GetAttribute("href");
                        if (!string.IsNullOrEmpty(href))
                        {
                            Aspose.Html.Url absoluteUrl = new Aspose.Html.Url(href, document.BaseURI);
                            anchor.SetAttribute("href", absoluteUrl.Href);
                        }
                    }
                }

                string outputPath = "anchorsAbsolute.html";
                document.Save(outputPath);
                Console.WriteLine($"Saved modified document to {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}