// Open page.html, add an option with value '2' and text 'Two' to select 'options', and save option_added.html.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "page.html";
            string outputPath = "option_added.html";

            // Create a minimal sample input file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><body><select id=\"options\"></select></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Find the first <select> element (assumed to be the target)
            Aspose.Html.Collections.HTMLCollection selects = document.GetElementsByTagName("select");
            if (selects.Length > 0)
            {
                var select = selects[0];

                // Create a new <option> element
                var option = document.CreateElement("option");
                option.SetAttribute("value", "2");
                option.TextContent = "Two";

                // Append the new option to the select element
                select.AppendChild(option);
            }

            // Save the modified document
            var saveOptions = new Aspose.Html.Saving.HTMLSaveOptions();
            saveOptions.ResourceHandlingOptions.JavaScript = Aspose.Html.Saving.ResourceHandling.Embed;
            document.Save(outputPath, saveOptions);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}