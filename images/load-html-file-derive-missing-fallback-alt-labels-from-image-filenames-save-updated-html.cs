// Load an HTML file, derive missing fallback alt labels from image filenames, and save the updated HTML.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output file paths
            string inputPath = "sample.html";
            string outputPath = "updated.html";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
    <h1>Test Page</h1>
    <img src=""picture.jpg"">
    <img src=""icons/icon.png"" alt="""">
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Get all <img> elements
            Aspose.Html.Collections.HTMLCollection images = document.GetElementsByTagName("img");

            // Iterate over each image element
            foreach (Aspose.Html.Dom.Element node in images)
            {
                var img = node as Aspose.Html.HTMLImageElement;
                if (img != null)
                {
                    string alt = img.GetAttribute("alt");
                    if (string.IsNullOrWhiteSpace(alt))
                    {
                        // Derive alt text from the image filename
                        string src = img.GetAttribute("src");
                        string autoAlt = "Image";

                        if (!string.IsNullOrEmpty(src))
                        {
                            try
                            {
                                Uri uri = new Uri(src, UriKind.RelativeOrAbsolute);
                                string path = uri.IsAbsoluteUri ? uri.AbsolutePath : src;
                                string fileName = Path.GetFileNameWithoutExtension(path);
                                if (!string.IsNullOrEmpty(fileName))
                                {
                                    autoAlt = fileName;
                                }
                            }
                            catch
                            {
                                // If URI parsing fails, keep default alt text
                            }
                        }

                        img.SetAttribute("alt", autoAlt);
                    }
                }
            }

            // Save the updated HTML document
            document.Save(outputPath);
            Console.WriteLine($"Updated HTML saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}