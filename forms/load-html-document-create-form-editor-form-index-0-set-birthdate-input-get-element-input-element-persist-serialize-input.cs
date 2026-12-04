// Load HTMLDocument, create FormEditor for form index 0, set birthdate input using GetElement<InputElement>, persist with SerializeInputValue.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML with a form containing a birthdate input
            string htmlContent = "<!DOCTYPE html><html><body><form><input type='date' name='birthdate' /></form></body></html>";

            // Load the HTML document from the inline string
            using (var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank"))
            {
                // Create a FormEditor for the first form (index 0)
                var formEditor = Aspose.Html.Forms.FormEditor.Create(document, 0);

                // Get the birthdate input element by its name attribute
                var birthInput = formEditor.GetElement<Aspose.Html.Forms.InputElement>("birthdate");

                // Set the value of the birthdate input
                birthInput.Value = "1990-01-01";

                // Prepare save options to serialize input values
                var saveOptions = new Aspose.Html.Saving.HTMLSaveOptions();
                saveOptions.SerializeInputValue = true;

                // Save the modified document to a file
                document.Save("output.html", saveOptions);
            }

            System.Console.WriteLine("HTML document processed and saved successfully.");
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}