// Load input.html, set first section element border style solid and border color orange using HTMLElement.Style, save styled.html.

using System;

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "input.html";
                string outputPath = "styled.html";

                if (!System.IO.File.Exists(inputPath))
                {
                    string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><section>Content</section></body></html>";
                    System.IO.File.WriteAllText(inputPath, sampleHtml);
                }

                var document = new Aspose.Html.HTMLDocument(inputPath);

                var sections = document.GetElementsByTagName("section");
                if (sections.Length > 0)
                {
                    var firstNode = sections[0];
                    var firstSection = firstNode as Aspose.Html.HTMLElement;
                    if (firstSection != null)
                    {
                        firstSection.Style.BorderStyle = "solid";
                        firstSection.Style.BorderColor = "orange";
                    }
                }

                document.Save(outputPath);
                Console.WriteLine("Styled HTML saved to " + outputPath);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}