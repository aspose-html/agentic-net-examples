// Generate heading IDs, insert TOC, render HTML to JPEG with ScaleToPageWidth and ScaleToPageHeight, save as ids_toc_scaled.jpg.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string htmlPath = "sample.html";
            string outputPath = "ids_toc_scaled.jpg";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(htmlPath))
            {
                string sampleHtml = @"
<!DOCTYPE html>
<html>
<head><title>Sample Document</title></head>
<body>
<h1>Introduction</h1>
<p>Welcome to the sample document.</p>
<h2>Section One</h2>
<p>Details of section one.</p>
<h2>Section Two</h2>
<p>Details of section two.</p>
<h3>Subsection</h3>
<p>More details.</p>
</body>
</html>";
                File.WriteAllText(htmlPath, sampleHtml);
            }

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(htmlPath);

            // Generate heading IDs and collect them for TOC
            var headings = new System.Collections.Generic.List<Aspose.Html.HTMLElement>();
            for (int level = 1; level <= 6; level++)
            {
                string tagName = "h" + level;
                var collection = document.GetElementsByTagName(tagName);
                for (int i = 0; i < collection.Length; i++)
                {
                    var heading = (Aspose.Html.HTMLElement)collection[i];
                    if (string.IsNullOrEmpty(heading.GetAttribute("id")))
                    {
                        string id = "heading_" + level + "_" + i;
                        heading.SetAttribute("id", id);
                    }
                    headings.Add(heading);
                }
            }

            // Build TOC element
            var tocDiv = (Aspose.Html.HTMLElement)document.CreateElement("div");
            var tocHeader = (Aspose.Html.HTMLElement)document.CreateElement("h2");
            tocHeader.TextContent = "Table of Contents";
            tocDiv.AppendChild(tocHeader);

            var ul = (Aspose.Html.HTMLElement)document.CreateElement("ul");
            foreach (var heading in headings)
            {
                var li = (Aspose.Html.HTMLElement)document.CreateElement("li");
                var a = (Aspose.Html.HTMLElement)document.CreateElement("a");
                string id = heading.GetAttribute("id");
                a.SetAttribute("href", "#" + id);
                a.TextContent = heading.TextContent;
                li.AppendChild(a);
                ul.AppendChild(li);
            }
            tocDiv.AppendChild(ul);

            // Insert TOC at the beginning of the body
            if (document.Body.FirstChild != null)
                document.Body.InsertBefore(tocDiv, document.Body.FirstChild);
            else
                document.Body.AppendChild(tocDiv);

            // Configure image rendering options with scaling to fit page width/height
            var imageOptions = new Aspose.Html.Rendering.Image.ImageRenderingOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
            imageOptions.PageSetup.AdjustToWidestPage = true; // Fit to widest content width
            imageOptions.PageSetup.ScaleLimit = 1.0f; // No additional scaling limit

            // Render the document to JPEG
            var device = new Aspose.Html.Rendering.Image.ImageDevice(imageOptions, outputPath);
            document.RenderTo(device);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}