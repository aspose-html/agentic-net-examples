// After converting template, retrieve input element's Attributes collection and write each attribute name to a text file.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html;
using Aspose.Html.Converters;
using Aspose.Html.Loading;

class Program
{
    static void Main()
    {
        try
        {
            // Define file paths
            string sourcePath = "source.html";
            string templateDataPath = "data.xml";
            string resultPath = "result.html";
            string attributesOutputPath = "attributes.txt";

            // Create a minimal source HTML file if it does not exist
            if (!File.Exists(sourcePath))
            {
                File.WriteAllText(sourcePath,
                    "<!DOCTYPE html><html><body><input type=\"text\" name=\"username\" value=\"test\" disabled></body></html>");
            }

            // Create a minimal template data file (empty XML) if it does not exist
            if (!File.Exists(templateDataPath))
            {
                File.WriteAllText(templateDataPath, "<root></root>");
            }

            // Load the source document
            var document = new Aspose.Html.HTMLDocument(sourcePath, new Aspose.Html.Configuration());

            // Prepare template data and options
            var templateData = new Aspose.Html.Converters.TemplateData(templateDataPath);
            var options = new Aspose.Html.Loading.TemplateLoadOptions();

            // Convert the template (output document is returned)
            Aspose.Html.HTMLDocument resultDoc = Aspose.Html.Converters.Converter.ConvertTemplate(document, templateData, options);

            // Save the converted document
            resultDoc.Save(resultPath);

            // Retrieve the first <input> element
            var inputs = resultDoc.GetElementsByTagName("input");
            if (inputs.Length == 0)
            {
                Console.WriteLine("No <input> elements found.");
                return;
            }

            var input = (Aspose.Html.HTMLInputElement)inputs[0];

            // Collect attribute names
            var attributeNames = new List<string>();
            var attrs = input.Attributes;
            for (int i = 0; i < attrs.Length; i++)
            {
                var attr = attrs[i];
                attributeNames.Add(attr.Name);
            }

            // Write attribute names to a text file
            File.WriteAllLines(attributesOutputPath, attributeNames);

            Console.WriteLine("Attribute names written to: " + attributesOutputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}