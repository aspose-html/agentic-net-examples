// Load HTMLDocument, create FormEditor for form index 0, assign city input via indexer, save with SerializeInputValue enabled.

using System;
using System.IO;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML with a form containing an input named "city"
            string htmlContent = @"
                <html>
                    <body>
                        <form id='myForm'>
                            <input type='text' name='city' value='Old City' />
                        </form>
                    </body>
                </html>";

            // Load the HTML document from the inline content
            using (Aspose.Html.HTMLDocument doc = new Aspose.Html.HTMLDocument(htmlContent, string.Empty))
            {
                // Create a FormEditor for the first form (index 0)
                Aspose.Html.Forms.FormEditor editor = Aspose.Html.Forms.FormEditor.Create(doc, 0);

                // Set the value of the input named "city"
                editor["city"].Value = "New York";

                // Prepare save options with SerializeInputValue enabled
                Aspose.Html.Saving.HTMLSaveOptions options = new Aspose.Html.Saving.HTMLSaveOptions();
                options.SerializeInputValue = true;

                // Define output path
                string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.html");

                // Save the modified document
                doc.Save(outputPath, options);
                Console.WriteLine($"Document saved to: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}