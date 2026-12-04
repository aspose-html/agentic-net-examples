// Load source.html, select all div elements with QuerySelectorAll("div"), foreach element set attribute title to "Footer", and save to title_div_footer.html.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "source.html";
            string outputPath = "title_div_footer.html";

            // Create a minimal source.html if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><div>First</div><p>Paragraph</p><div>Second</div></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Select all div elements
            var nodes = document.QuerySelectorAll("div");

            // Set title attribute to "Footer" for each div
            for (int i = 0; i < nodes.Length; i++)
            {
                var element = nodes[i] as Aspose.Html.Dom.Element;
                if (element != null)
                {
                    element.SetAttribute("title", "Footer");
                }
            }

            // Save the modified document
            document.Save(outputPath);
            System.Console.WriteLine("Document saved to " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}