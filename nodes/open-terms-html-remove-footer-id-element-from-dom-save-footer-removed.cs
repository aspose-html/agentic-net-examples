// Open terms.html, remove element id 'footer' from DOM, and save footer_removed.html.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "terms.html";
            string outputPath = "footer_removed.html";

            // Create a minimal sample file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<html><body><div id='footer'>Footer content</div></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Find the element with id 'footer' and remove it
            var footer = document.GetElementById("footer");
            if (footer != null && footer.ParentNode != null)
            {
                footer.ParentNode.RemoveChild(footer);
            }

            // Save the modified document
            document.Save(outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}