// Create an HTMLDocument from a string, add a form with input fields, and save as form.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string html = "<!DOCTYPE html><html><body>" +
                          "<form id='myForm'>" +
                          "<input type='text' name='firstName' value=''/>" +
                          "<input type='text' name='lastName' value=''/>" +
                          "</form>" +
                          "</body></html>";

            var doc = new Aspose.Html.HTMLDocument(html, string.Empty);

            Aspose.Html.Collections.HTMLCollection inputElements = doc.GetElementsByTagName("input");

            if (inputElements.Length > 0)
            {
                var firstInput = (Aspose.Html.HTMLInputElement)inputElements[0];
                firstInput.Value = "John";
            }

            if (inputElements.Length > 1)
            {
                var secondInput = (Aspose.Html.HTMLInputElement)inputElements[1];
                secondInput.Value = "Doe";
            }

            var options = new Aspose.Html.Saving.HTMLSaveOptions();
            options.SerializeInputValue = true;

            doc.Save("form.html", options);
            Console.WriteLine("HTML form saved to form.html");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}