// Iterate over all input elements using GetElementsByTagName, record each Checked state, and save results to a text file.

using System;
using System.IO;
using System.Text;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML with various input elements
            string htmlContent = "<!DOCTYPE html><html><body>" +
                                 "<input type='checkbox' id='c1' checked>" +
                                 "<input type='checkbox' id='c2'>" +
                                 "<input type='text' id='t1' value='sample'>" +
                                 "</body></html>";

            // Load HTML from string (base URI is not needed for this example)
            HTMLDocument document = new HTMLDocument(htmlContent, "about:blank");

            // Get all input elements
            Aspose.Html.Collections.HTMLCollection inputs = document.GetElementsByTagName("input");

            // Prepare result text
            StringBuilder resultBuilder = new StringBuilder();

            for (int i = 0; i < inputs.Length; i++)
            {
                var node = inputs[i];
                if (node is HTMLInputElement inputElement)
                {
                    // Record the checked state (true/false)
                    resultBuilder.AppendLine($"Input #{i} (id={inputElement.Id}) Checked={inputElement.Checked}");
                }
            }

            // Save results to a text file
            string outputPath = "input_states.txt";
            File.WriteAllText(outputPath, resultBuilder.ToString());

            Console.WriteLine($"Checked states saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}