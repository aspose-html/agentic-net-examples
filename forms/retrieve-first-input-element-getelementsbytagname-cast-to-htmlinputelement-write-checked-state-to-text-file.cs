// Retrieve first input element with GetElementsByTagName, cast to HTMLInputElement, and write its Checked state to a text file.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with a checkbox input
            string htmlContent = "<html><body><input type='checkbox' checked></body></html>";
            // Load HTML from string using two-argument constructor
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Retrieve the first <input> element
            Aspose.Html.Collections.HTMLCollection inputs = document.GetElementsByTagName("input");
            if (inputs.Length == 0)
            {
                Console.WriteLine("No input elements found.");
                return;
            }

            Aspose.Html.HTMLInputElement input = (Aspose.Html.HTMLInputElement)inputs[0];
            bool isChecked = input.Checked;

            // Write the Checked state to a text file
            string outputPath = "output.txt";
            System.IO.File.WriteAllText(outputPath, isChecked.ToString());

            Console.WriteLine($"Checked state written to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}