// Convert inline Markdown links to reference‑style links and generate a reference list at the bottom.

using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        try
        {
            // Sample markdown with inline links
            string markdown = @"# Sample Document

This is a paragraph with an [inline link](https://example.com) and another [link to Google](https://google.com).

Another reference to the first link: [example again](https://example.com).";

            // Convert markdown to HTML using Aspose.Html
            using (MemoryStream mdStream = new MemoryStream(Encoding.UTF8.GetBytes(markdown)))
            {
                Aspose.Html.HTMLDocument htmlDoc = Aspose.Html.Converters.Converter.ConvertMarkdown(mdStream, "about:blank");
                string htmlPath = "output.html";
                htmlDoc.Save(htmlPath);
                Console.WriteLine($"HTML saved to: {htmlPath}");
            }

            // Transform inline markdown links to reference‑style links
            var linkMap = new Dictionary<string, int>();
            int nextRef = 1;

            string transformed = Regex.Replace(markdown, @"\[(?<text>[^\]]+)\]\((?<url>[^)]+)\)", match =>
            {
                string text = match.Groups["text"].Value;
                string url = match.Groups["url"].Value;

                if (!linkMap.TryGetValue(url, out int refNumber))
                {
                    refNumber = nextRef++;
                    linkMap[url] = refNumber;
                }

                return $"[{text}][{refNumber}]";
            });

            // Append reference list
            var sb = new StringBuilder();
            sb.AppendLine(transformed);
            sb.AppendLine();
            foreach (var kvp in linkMap)
            {
                sb.AppendLine($"[{kvp.Value}]: {kvp.Key}");
            }

            string result = sb.ToString();
            Console.WriteLine("Transformed Markdown:");
            Console.WriteLine(result);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}