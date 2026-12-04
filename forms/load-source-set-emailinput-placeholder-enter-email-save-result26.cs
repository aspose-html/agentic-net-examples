// Load source.html, set 'placeholder' attribute of input element with ID 'emailInput' to 'Enter email', and save as result26.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "source.html";
            string outputPath = "result26.html";

            // Create a minimal sample file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(inputPath,
                    "<!DOCTYPE html><html><body><input id=\"emailInput\" type=\"text\" /></body></html>");
            }

            using (Aspose.Html.HTMLDocument doc = new Aspose.Html.HTMLDocument(inputPath))
            {
                Aspose.Html.HTMLElement inputElem = (Aspose.Html.HTMLElement)doc.GetElementById("emailInput");
                if (inputElem != null)
                {
                    inputElem.SetAttribute("placeholder", "Enter email");
                }

                doc.Save(outputPath);
            }

            System.Console.WriteLine("Document saved to " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}