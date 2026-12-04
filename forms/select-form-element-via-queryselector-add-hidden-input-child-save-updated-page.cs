// Select a form element via QuerySelector, add a hidden input child, and save the updated page.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output file paths
            string inputPath = "sample.html";
            string outputPath = "output.html";

            // Create a minimal HTML file with a form if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
    <form id=""myForm"" action=""/submit"" method=""post"">
        <input type=""text"" name=""username"" />
    </form>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Select the form element using QuerySelector
            Aspose.Html.Dom.Element formElement = document.QuerySelector("form");
            if (formElement == null)
            {
                Console.WriteLine("Form element not found.");
                return;
            }

            // Create a hidden input element
            Aspose.Html.Dom.Element hiddenInput = document.CreateElement("input");
            hiddenInput.SetAttribute("type", "hidden");
            hiddenInput.SetAttribute("name", "myHidden");
            hiddenInput.SetAttribute("value", "123");

            // Append the hidden input to the form
            formElement.AppendChild(hiddenInput);

            // Save the updated HTML document
            document.Save(outputPath);

            Console.WriteLine($"Updated HTML saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}