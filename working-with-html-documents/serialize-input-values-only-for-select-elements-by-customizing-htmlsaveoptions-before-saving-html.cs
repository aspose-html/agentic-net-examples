// Serialize input values only for select elements by customizing HTMLSaveOptions before saving HTML.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Saving;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML with an input and a select element
            string htmlContent = @"
                <html>
                <body>
                    <form>
                        <input type='text' id='txtInput' />
                        <select id='selOptions'>
                            <option value='opt1'>Option 1</option>
                            <option value='opt2'>Option 2</option>
                        </select>
                    </form>
                </body>
                </html>";

            // Load the HTML document from the string
            using (Aspose.Html.HTMLDocument doc = new Aspose.Html.HTMLDocument(htmlContent, "about:blank"))
            {
                // Set value for the input element
                Aspose.Html.Collections.HTMLCollection inputElements = doc.GetElementsByTagName("input");
                if (inputElements.Length > 0)
                {
                    Aspose.Html.HTMLInputElement input = (Aspose.Html.HTMLInputElement)inputElements[0];
                    input.Value = "Sample Text";
                }

                // Set selected value for the select element
                Aspose.Html.Collections.HTMLCollection selectElements = doc.GetElementsByTagName("select");
                if (selectElements.Length > 0)
                {
                    Aspose.Html.HTMLSelectElement select = (Aspose.Html.HTMLSelectElement)selectElements[0];
                    select.Value = "opt2"; // selects the option with value 'opt2'
                }

                // Configure HTML save options to serialize input values
                Aspose.Html.Saving.HTMLSaveOptions saveOptions = new Aspose.Html.Saving.HTMLSaveOptions();
                saveOptions.SerializeInputValue = true;

                // Define output path
                string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.html");

                // Save the modified document with the specified options
                doc.Save(outputPath, saveOptions);
                Console.WriteLine($"HTML saved to: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}