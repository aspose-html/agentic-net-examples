// Add a new INPUT element to the first form in Forms collection and save as form_extended.html.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Sample HTML with a form
            string htmlContent = "<!DOCTYPE html><html><body><form id=\"myForm\"><input type=\"text\" name=\"existing\" value=\"old\" /></form></body></html>";

            // Load HTML document from string
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Get the first form element
            var forms = document.GetElementsByTagName("form");
            if (forms.Length == 0)
            {
                System.Console.WriteLine("No form elements found in the document.");
                return;
            }
            var firstForm = (Aspose.Html.HTMLFormElement)forms[0];

            // Create a new input element
            var newInput = (Aspose.Html.HTMLInputElement)document.CreateElement("input");
            newInput.SetAttribute("type", "text");
            newInput.SetAttribute("name", "newField");
            newInput.SetAttribute("value", "default");

            // Append the new input to the form
            firstForm.AppendChild(newInput);

            // Save the modified document
            var saveOptions = new Aspose.Html.Saving.HTMLSaveOptions();
            saveOptions.SerializeInputValue = true;
            document.Save("form_extended.html", saveOptions);

            System.Console.WriteLine("Document saved as form_extended.html");
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}