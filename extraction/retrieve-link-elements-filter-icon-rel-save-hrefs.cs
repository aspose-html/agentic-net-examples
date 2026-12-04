// Retrieve all <link> elements with document.GetElementsByTagName('link'), filter rel containing "icon", and save hrefs to icon_hrefs.txt.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Sample HTML content with <link> elements
            string htmlContent = @"
                <html>
                    <head>
                        <link rel='icon' href='https://example.com/favicon.ico' />
                        <link rel='stylesheet' href='styles.css' />
                        <link rel='apple-touch-icon' href='https://example.com/apple-touch.png' />
                        <link rel='shortcut icon' href='https://example.com/shortcut.ico' />
                    </head>
                    <body></body>
                </html>";

            // Load HTML document from string
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Get all <link> elements
            Aspose.Html.Collections.HTMLCollection linkElements = document.GetElementsByTagName("link");

            // Collect hrefs of links whose rel attribute contains "icon"
            System.Collections.Generic.List<string> iconHrefs = new System.Collections.Generic.List<string>();

            for (int i = 0; i < linkElements.Length; i++)
            {
                Aspose.Html.Dom.Element link = linkElements[i] as Aspose.Html.Dom.Element;
                if (link != null)
                {
                    string rel = link.GetAttribute("rel");
                    if (!string.IsNullOrEmpty(rel) && rel.Contains("icon"))
                    {
                        string href = link.GetAttribute("href");
                        if (!string.IsNullOrEmpty(href))
                        {
                            iconHrefs.Add(href);
                        }
                    }
                }
            }

            // Save hrefs to a text file
            string outputPath = "icon_hrefs.txt";
            System.IO.File.WriteAllLines(outputPath, iconHrefs);

            System.Console.WriteLine($"Saved {iconHrefs.Count} icon href(s) to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}