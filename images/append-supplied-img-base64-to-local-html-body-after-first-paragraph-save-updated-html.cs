// In supplied local HTML, append an img with supplied Base64 content element to the body after the first paragraph for proper placement and save the updated HTML.

using System;
using System.IO;
using System.Threading.Tasks;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;

class Program
{
    static async Task Main(string[] args)
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "output.html";
            string base64Data = "iVBORw0KGgoAAAANSUhEUgAAAAUA" +
                                "AAAFCAYAAACNbyblAAAAHElEQVQI12P4" +
                                "//8/w38GIAXDIBKE0DHxgljNBAAO" +
                                "9TXL0Y4OHwAAAABJRU5ErkJggg=="; // sample PNG

            // Ensure a minimal input file exists
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head>" +
                                    "<body><p>First paragraph.</p></body></html>";
                await File.WriteAllTextAsync(inputPath, sampleHtml);
            }

            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath))
            {
                HTMLCollection paragraphs = document.GetElementsByTagName("p");
                if (paragraphs.Length > 0)
                {
                    // Create the img element
                    Element img = document.CreateElement("img");
                    img.SetAttribute("src", "data:image/png;base64," + base64Data);
                    img.SetAttribute("alt", "Embedded Image");
                    img.SetAttribute("width", "100");
                    img.SetAttribute("height", "100");

                    // Insert after the first paragraph
                    Element firstParagraph = (Element)paragraphs[0];
                    firstParagraph.ParentNode.InsertBefore(img, firstParagraph.NextSibling);
                }

                document.Save(outputPath);
            }

            Console.WriteLine("HTML updated and saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}