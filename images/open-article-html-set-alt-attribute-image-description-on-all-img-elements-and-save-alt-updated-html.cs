// Open article.html, set alt attribute 'Image description' on all img elements, and save alt_updated.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Load the source HTML file
            var document = new Aspose.Html.HTMLDocument("article.html");

            // Get all <img> elements
            Aspose.Html.Collections.HTMLCollection images = document.GetElementsByTagName("img");

            // Set alt attribute where missing or empty
            foreach (Aspose.Html.Dom.Element node in images)
            {
                var img = node as Aspose.Html.HTMLImageElement;
                if (img != null)
                {
                    string alt = img.GetAttribute("alt");
                    if (string.IsNullOrWhiteSpace(alt))
                    {
                        img.SetAttribute("alt", "Image description");
                    }
                }
            }

            // Save the modified document
            document.Save("alt_updated.html");
            Console.WriteLine("Alt attributes updated and saved to alt_updated.html");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}