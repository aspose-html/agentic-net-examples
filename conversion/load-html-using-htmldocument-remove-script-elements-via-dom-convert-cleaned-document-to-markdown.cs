// Load HTML using HTMLDocument, remove script elements via the DOM, and convert the cleaned document to Markdown.

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "sample.html";
                string outputPath = "output.md";

                // Create a minimal sample HTML file if it does not exist
                if (!System.IO.File.Exists(inputPath))
                {
                    string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Welcome</h1><script>alert('Hello');</script></body></html>";
                    System.IO.File.WriteAllText(inputPath, sampleHtml);
                }

                // Load the HTML document
                Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

                // Get all <script> elements
                var scripts = document.GetElementsByTagName("script");

                // Remove script elements safely
                for (int i = scripts.Length - 1; i >= 0; i--)
                {
                    var script = scripts[i];
                    if (script.ParentNode != null)
                    {
                        script.ParentNode.RemoveChild(script);
                    }
                }

                // Convert the cleaned HTML to Markdown
                Aspose.Html.Saving.MarkdownSaveOptions markdownOptions = new Aspose.Html.Saving.MarkdownSaveOptions();
                Aspose.Html.Converters.Converter.ConvertHTML(document, markdownOptions, outputPath);

                System.Console.WriteLine("Conversion completed. Markdown saved at " + outputPath);
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine(ex.Message);
            }
        }
    }
}