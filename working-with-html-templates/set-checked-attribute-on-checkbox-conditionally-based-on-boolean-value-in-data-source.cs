// Set the checked attribute on a checkbox conditionally based on a boolean value in the data source.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML template with a checkbox
            string htmlTemplate = "<!DOCTYPE html><html><body><input type=\"checkbox\" id=\"myCheck\" /></body></html>";
            bool isChecked = true;
            string outputPath = "output.html";

            // Load the HTML content
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlTemplate, "about:blank");

            // Find the first input element (the checkbox)
            Aspose.Html.Collections.HTMLCollection inputs = document.GetElementsByTagName("input");
            if (inputs.Length > 0)
            {
                Aspose.Html.HTMLInputElement checkbox = (Aspose.Html.HTMLInputElement)inputs[0];
                // Set the checked attribute based on the boolean value
                checkbox.Checked = isChecked;
            }

            // Save the modified document
            document.Save(outputPath);

            System.Console.WriteLine("Document saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}