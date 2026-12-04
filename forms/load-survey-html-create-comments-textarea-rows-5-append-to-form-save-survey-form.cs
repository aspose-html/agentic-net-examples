// Load survey.html, create a textarea named 'comments' with rows '5', append to form, and save survey_form.html.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "survey.html";
            string outputPath = "survey_form.html";

            // Create a minimal sample file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string minimalHtml = "<html><body><form></form></body></html>";
                System.IO.File.WriteAllText(inputPath, minimalHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument doc = new Aspose.Html.HTMLDocument(inputPath);

            // Find the first <form> element
            Aspose.Html.Collections.HTMLCollection forms = doc.GetElementsByTagName("form");
            if (forms.Length > 0)
            {
                Aspose.Html.HTMLFormElement form = (Aspose.Html.HTMLFormElement)forms[0];

                // Create a <textarea> element
                Aspose.Html.HTMLTextAreaElement textarea = (Aspose.Html.HTMLTextAreaElement)doc.CreateElement("textarea");
                textarea.SetAttribute("name", "comments");
                textarea.SetAttribute("rows", "5");

                // Append the textarea to the form
                form.AppendChild(textarea);
            }

            // Save the modified document
            doc.Save(outputPath);
            Console.WriteLine($"Document saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}