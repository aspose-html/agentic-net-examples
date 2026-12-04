// Toggle the checked state of task list items programmatically to reflect completion status.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlTemplate = @"<!DOCTYPE html>
<html>
<head><title>Task List</title></head>
<body>
<ul>
<li><input type=""checkbox""/> Task 1</li>
<li><input type=""checkbox"" checked/> Task 2</li>
<li><input type=""checkbox""/> Task 3</li>
</ul>
</body>
</html>";
            bool isChecked = true;
            string outputPath = "output.html";

            // Load the HTML from the string using the two‑argument constructor
            Aspose.Html.HTMLDocument templateDocument = new Aspose.Html.HTMLDocument(htmlTemplate, "about:blank");

            // Find all <input> elements
            Aspose.Html.Collections.HTMLCollection inputs = templateDocument.GetElementsByTagName("input");

            for (int i = 0; i < inputs.Length; i++)
            {
                Aspose.Html.HTMLInputElement input = inputs[i] as Aspose.Html.HTMLInputElement;
                if (input != null && string.Equals(input.GetAttribute("type"), "checkbox", StringComparison.OrdinalIgnoreCase))
                {
                    input.Checked = isChecked;
                }
            }

            // Save the modified document
            templateDocument.Save(outputPath);
            Console.WriteLine($"Document saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}