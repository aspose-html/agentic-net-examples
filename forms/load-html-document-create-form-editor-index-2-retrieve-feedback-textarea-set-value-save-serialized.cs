// Load HTMLDocument, create FormEditor for form index 2, retrieve feedback textarea via GetElement<TextAreaElement>, set value, save serialized.

using System;
using Aspose.Html;
using Aspose.Html.Forms;
using Aspose.Html.Saving;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML with three forms, the third containing a textarea named "feedback"
            string htmlContent = @"
                <html>
                <body>
                    <form id='form1'>
                        <input type='text' name='field1' value='A' />
                    </form>
                    <form id='form2'>
                        <input type='text' name='field2' value='B' />
                    </form>
                    <form id='form3'>
                        <textarea name='feedback'></textarea>
                    </form>
                </body>
                </html>";

            // Load the HTML document from the string
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Create a FormEditor for the form at index 2 (third form)
            var formEditor = Aspose.Html.Forms.FormEditor.Create(document, 2);

            // Retrieve the textarea element (first element in the form)
            var feedbackTextArea = formEditor.GetElement<Aspose.Html.Forms.TextAreaElement>(0);
            feedbackTextArea.Value = "This is the feedback text.";

            // Prepare save options to serialize input values
            var saveOptions = new Aspose.Html.Saving.HTMLSaveOptions();
            saveOptions.SerializeInputValue = true;

            // Save the modified document
            string outputPath = "output.html";
            document.Save(outputPath, saveOptions);

            Console.WriteLine("Document saved successfully to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}