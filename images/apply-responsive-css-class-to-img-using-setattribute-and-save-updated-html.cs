// In supplied local HTML, apply the responsive CSS class to the <img> element using SetAttribute with the class name and save the updated HTML.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output file paths
            string htmlPath = "sample.html";
            string outputPath = "updated.html";

            // Create a minimal sample HTML file if it does not exist
            if (!System.IO.File.Exists(htmlPath))
            {
                System.IO.File.WriteAllText(htmlPath, "<html><body><img src='image.png'></body></html>");
            }

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(htmlPath);

            // Find the first <img> element and set its class attribute
            var imgElement = document.QuerySelector("img") as Aspose.Html.HTMLElement;
            if (imgElement != null)
            {
                imgElement.SetAttribute("class", "responsive");
            }

            // Save the updated HTML document
            document.Save(outputPath);

            Console.WriteLine("Updated HTML saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}