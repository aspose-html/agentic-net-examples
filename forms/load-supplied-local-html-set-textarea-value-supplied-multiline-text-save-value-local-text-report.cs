// Load supplied local HTML, set a textarea Value to supplied multiline text, and save that Value to a local text report.

using System;
using System.IO;
using Aspose.Html;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input HTML file and output report file paths
            string inputHtmlPath = "sample.html";
            string outputReportPath = "textarea_report.txt";

            // Create a minimal HTML file with a textarea if it does not exist
            if (!File.Exists(inputHtmlPath))
            {
                string minimalHtml = "<!DOCTYPE html><html><body><textarea id=\"myArea\"></textarea></body></html>";
                File.WriteAllText(inputHtmlPath, minimalHtml);
            }

            // Multiline text to set into the textarea
            string newText = @"Line 1
Line 2
Line 3
Line 4";

            // Load the HTML document from the local file
            using (var document = new Aspose.Html.HTMLDocument(inputHtmlPath))
            {
                // Find the first <textarea> element
                var textareaElements = document.GetElementsByTagName("textarea");
                if (textareaElements.Length > 0)
                {
                    // Cast to HTMLTextAreaElement and set its Value
                    var textarea = (Aspose.Html.HTMLTextAreaElement)textareaElements[0];
                    textarea.Value = newText;

                    // Retrieve the value (to ensure it was set) and write it to a text report
                    string savedValue = textarea.Value;
                    File.WriteAllText(outputReportPath, savedValue);
                }
                else
                {
                    Console.WriteLine("No <textarea> element found in the HTML document.");
                }
            }

            Console.WriteLine("Textarea value saved to: " + outputReportPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}