// List all downloadable file links by filtering anchor hrefs with common file extensions.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string samplePath = System.IO.Path.Combine(System.Environment.CurrentDirectory, "sample.html");
            if (!System.IO.File.Exists(samplePath))
            {
                string htmlContent = "<html><body>" +
                    "<a href=\"file1.pdf\">PDF</a>" +
                    "<a href=\"file2.docx\">DOCX</a>" +
                    "<a href=\"image.png\">Image</a>" +
                    "<a href=\"https://example.com\">External</a>" +
                    "</body></html>";
                System.IO.File.WriteAllText(samplePath, htmlContent);
            }

            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(samplePath))
            {
                System.Collections.Generic.List<string> downloadableLinks = new System.Collections.Generic.List<string>();
                string[] extensions = new string[]
                {
                    ".pdf", ".docx", ".xlsx", ".zip", ".png", ".jpg", ".jpeg",
                    ".gif", ".txt", ".csv", ".mp3", ".mp4"
                };

                foreach (Aspose.Html.Dom.Element linkElement in document.Links)
                {
                    string href = linkElement.GetAttribute("href");
                    if (string.IsNullOrEmpty(href))
                        continue;

                    Aspose.Html.Url resolvedUrl = new Aspose.Html.Url(href, document.BaseURI);
                    string urlString = resolvedUrl.Href;
                    string ext = System.IO.Path.GetExtension(urlString);
                    if (string.IsNullOrEmpty(ext))
                        continue;

                    foreach (string e in extensions)
                    {
                        if (ext.Equals(e, System.StringComparison.OrdinalIgnoreCase))
                        {
                            downloadableLinks.Add(urlString);
                            break;
                        }
                    }
                }

                System.Console.WriteLine("Downloadable file links found:");
                foreach (string link in downloadableLinks)
                {
                    System.Console.WriteLine(link);
                }
            }
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}