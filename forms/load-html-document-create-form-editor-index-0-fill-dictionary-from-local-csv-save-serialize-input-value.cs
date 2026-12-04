// Load HTMLDocument, create FormEditor for form index 0, fill dictionary from local CSV file, save with SerializeInputValue.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html;
using Aspose.Html.Forms;
using Aspose.Html.Saving;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define file paths
            string htmlInputPath = "input.html";
            string csvPath = "data.csv";
            string htmlOutputPath = "output.html";

            // Ensure sample HTML file exists
            if (!File.Exists(htmlInputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<body>
    <form id='myForm'>
        <input type='text' name='firstName' />
        <input type='text' name='lastName' />
        <input type='email' name='email' />
    </form>
</body>
</html>";
                File.WriteAllText(htmlInputPath, sampleHtml);
            }

            // Ensure sample CSV file exists (format: name,value)
            if (!File.Exists(csvPath))
            {
                string[] sampleCsv = new string[]
                {
                    "firstName,John",
                    "lastName,Doe",
                    "email,john.doe@example.com"
                };
                File.WriteAllLines(csvPath, sampleCsv);
            }

            // Load HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlInputPath);

            // Create FormEditor for the first form (index 0)
            Aspose.Html.Forms.FormEditor editor = Aspose.Html.Forms.FormEditor.Create(document, 0);

            // Read CSV and fill form fields
            string[] lines = File.ReadAllLines(csvPath);
            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                string[] parts = line.Split(new char[] { ',' }, 2);
                if (parts.Length != 2)
                    continue;

                string fieldName = parts[0].Trim();
                string fieldValue = parts[1].Trim();

                // Get the input element by name and set its value
                Aspose.Html.Forms.InputElement input = editor.GetElement<Aspose.Html.Forms.InputElement>(fieldName);
                if (input != null)
                {
                    input.Value = fieldValue;
                }
            }

            // Save the document with SerializeInputValue = true
            Aspose.Html.Saving.HTMLSaveOptions saveOptions = new Aspose.Html.Saving.HTMLSaveOptions();
            saveOptions.SerializeInputValue = true;
            document.Save(htmlOutputPath, saveOptions);

            Console.WriteLine("Form fields populated and document saved to: " + htmlOutputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}