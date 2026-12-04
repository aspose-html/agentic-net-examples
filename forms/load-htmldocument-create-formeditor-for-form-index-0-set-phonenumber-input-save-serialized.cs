// Load HTMLDocument, create FormEditor for form index 0, set phoneNumber input via GetElement<InputElement>, save serialized.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<html><body><form><input type='text' name='phoneNumber' value=''></form></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, string.Empty);

            var formEditor = Aspose.Html.Forms.FormEditor.Create(document, 0);
            var phoneInput = formEditor.GetElement<Aspose.Html.Forms.InputElement>("phoneNumber");
            phoneInput.Value = "123-456-7890";

            var saveOptions = new Aspose.Html.Saving.HTMLSaveOptions();
            saveOptions.SerializeInputValue = true;

            document.Save("output.html", saveOptions);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}