// Select all elements with class "highlight" using QuerySelectorAll, set opacity attribute, and save to highlight.svg.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "highlight.svg";

            // Create a minimal sample HTML file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<html><body>" +
                                    "<div class=\"highlight\">Hello</div>" +
                                    "<p class=\"highlight\">World</p>" +
                                    "</body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Select all elements with class \"highlight\"
            var elements = document.QuerySelectorAll(".highlight");

            // Set opacity style for each selected element
            for (int i = 0; i < elements.Length; i++)
            {
                var element = (Aspose.Html.HTMLElement)elements[i];
                element.Style.SetProperty("opacity", "0.5");
            }

            // Save the modified document
            document.Save(outputPath);

            Console.WriteLine("Document saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}