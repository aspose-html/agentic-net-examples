// Extract Checked property of an input element after conversion and write boolean value to a text file.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Converters;
using Aspose.Html.Loading;

class Program
{
    static void Main()
    {
        try
        {
            // Define HTML template with a checkbox input
            string htmlTemplate = "<!DOCTYPE html><html><body><input type=\"checkbox\" id=\"chk\" checked></body></html>";

            // Create a temporary XML data file required by the template conversion API
            string xmlDataPath = Path.GetTempFileName();
            File.WriteAllText(xmlDataPath, "<root></root>");

            // Prepare template conversion options
            var contentOptions = new TemplateContentOptions(xmlDataPath, TemplateContent.XML);
            var templateData = new TemplateData(contentOptions);
            var loadOptions = new TemplateLoadOptions();

            // Load the HTML template document (inline content, base URI placeholder)
            var templateDocument = new HTMLDocument(htmlTemplate, "about:blank");

            // Perform template conversion (returns a new HTMLDocument)
            HTMLDocument resultDocument = Aspose.Html.Converters.Converter.ConvertTemplate(templateDocument, templateData, loadOptions);

            // Retrieve the input element and its Checked property
            var input = (HTMLInputElement)resultDocument.GetElementsByTagName("input")[0];
            bool isChecked = input.Checked;

            // Write the boolean value to a text file
            string outputPath = "checked.txt";
            File.WriteAllText(outputPath, isChecked.ToString());

            // Optionally save the resulting HTML document
            resultDocument.Save("result.html");

            Console.WriteLine("Checked property value: " + isChecked);
            Console.WriteLine("Value written to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}