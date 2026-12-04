// Use the online Color Contrast Checker API to programmatically verify contrast ratios for identified elements.

using System;
using System.Net.Http;
using System.Threading;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with inline styles
            string htmlContent = @"
                <html>
                    <head><title>Contrast Test</title></head>
                    <body>
                        <div style='color:#ffffff; background-color:#000000;'>White on Black</div>
                        <p style='color:#777777; background-color:#ffffff;'>Gray on White</p>
                        <span style='color:#ff0000;'>Red text without background</span>
                    </body>
                </html>";

            // Load HTML from string (use two‑argument constructor)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Get all <div>, <p>, and <span> elements (example set)
            var divs = document.GetElementsByTagName("div");
            var paragraphs = document.GetElementsByTagName("p");
            var spans = document.GetElementsByTagName("span");

            // Process collections
            ProcessElements(divs);
            ProcessElements(paragraphs);
            ProcessElements(spans);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }

    static void ProcessElements(Aspose.Html.Collections.HTMLCollection collection)
    {
        for (int i = 0; i < collection.Length; i++)
        {
            var element = collection[i] as Aspose.Html.HTMLElement;
            if (element == null) continue;

            string style = element.GetAttribute("style");
            if (string.IsNullOrEmpty(style)) continue;

            string foreground = null;
            string background = null;

            // Simple style parsing
            var declarations = style.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var decl in declarations)
            {
                var parts = decl.Split(new[] { ':' }, 2);
                if (parts.Length != 2) continue;
                var name = parts[0].Trim().ToLowerInvariant();
                var value = parts[1].Trim();

                if (name == "color")
                    foreground = value;
                else if (name == "background-color")
                    background = value;
            }

            if (string.IsNullOrEmpty(foreground) || string.IsNullOrEmpty(background))
                continue; // Need both colors for contrast check

            // Call the online Color Contrast Checker API (WebAIM example)
            string apiUrl = $"https://webaim.org/resources/contrastchecker/?fcolor={foreground.TrimStart('#')}&bcolor={background.TrimStart('#')}&api=1";

            using (var httpClient = new System.Net.Http.HttpClient())
            {
                // Synchronous call for simplicity
                var responseTask = httpClient.GetStringAsync(apiUrl);
                responseTask.Wait();

                string apiResult = responseTask.Result;
                Console.WriteLine($"Element <{element.TagName}>:");
                Console.WriteLine($"  Foreground: {foreground}, Background: {background}");
                Console.WriteLine($"  API Result: {apiResult}");
                Console.WriteLine();
            }
        }
    }
}