// Access the document's Images collection to iterate over all <img> elements.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string html = @"
                <html>
                    <body>
                        <h1>Sample Page</h1>
                        <img src='image1.png' alt='First' />
                        <p>Some text here.</p>
                        <img src='https://example.com/image2.jpg' alt='Second' />
                    </body>
                </html>";

            // Load HTML from string using two-argument constructor (content, baseUri)
            var document = new Aspose.Html.HTMLDocument(html, "about:blank");

            // Get all <img> elements
            Aspose.Html.Collections.HTMLCollection images = document.GetElementsByTagName("img");

            foreach (Aspose.Html.Dom.Element img in images)
            {
                string src = img.GetAttribute("src");
                Console.WriteLine($"Image src: {src}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}