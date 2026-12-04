// Open page.html, add a checked checkbox input to form, and save checkbox_added.html.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "page.html";
            string outputPath = "checkbox_added.html";

            // Ensure the input file exists; create a minimal sample if not.
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><form id=\"myForm\"></form></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document.
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Get the first <form> element.
            var forms = document.GetElementsByTagName("form");
            if (forms.Length == 0)
                throw new InvalidOperationException("No <form> element found in the document.");

            var form = (Aspose.Html.HTMLFormElement)forms[0];

            // Create a new <input type=\"checkbox\"> element.
            var element = document.CreateElement("input");
            var checkbox = (Aspose.Html.HTMLInputElement)element;
            checkbox.SetAttribute("type", "checkbox");
            checkbox.Checked = true;

            // Append the checkbox to the form.
            form.AppendChild(checkbox);

            // Save the modified document.
            document.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}