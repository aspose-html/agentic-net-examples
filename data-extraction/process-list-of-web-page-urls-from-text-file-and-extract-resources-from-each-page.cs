// Process a list of web page URLs from a text file and extract resources from each page.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Ensure the input file exists with sample URLs
            const string inputFile = "urls.txt";
            if (!File.Exists(inputFile))
            {
                File.WriteAllText(inputFile, "https://example.com\nhttps://www.w3.org/");
            }

            string[] urlLines = File.ReadAllLines(inputFile);
            foreach (string line in urlLines)
            {
                string url = line.Trim();
                if (string.IsNullOrEmpty(url))
                    continue;

                using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(url))
                {
                    Console.WriteLine($"Processing: {url}");

                    // Extract image resources
                    Aspose.Html.Collections.HTMLCollection images = document.GetElementsByTagName("img");
                    foreach (Aspose.Html.Dom.Element img in images)
                    {
                        string src = img.GetAttribute("src");
                        if (!string.IsNullOrEmpty(src))
                        {
                            Aspose.Html.Url resolved = new Aspose.Html.Url(src, document.BaseURI);
                            Console.WriteLine($"Image: {resolved.Href}");
                        }
                    }

                    // Extract script resources
                    Aspose.Html.Collections.HTMLCollection scripts = document.GetElementsByTagName("script");
                    foreach (Aspose.Html.Dom.Element script in scripts)
                    {
                        string src = script.GetAttribute("src");
                        if (!string.IsNullOrEmpty(src))
                        {
                            Aspose.Html.Url resolved = new Aspose.Html.Url(src, document.BaseURI);
                            Console.WriteLine($"Script: {resolved.Href}");
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}