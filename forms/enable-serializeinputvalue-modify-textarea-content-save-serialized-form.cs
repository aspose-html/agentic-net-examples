// Enable SerializeInputValue, modify the textarea content, and save as serialized_form.html.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string htmlContent = "<!DOCTYPE html><html><body><form><textarea id='t1'>Old content</textarea></form></body></html>";
            using (Aspose.Html.HTMLDocument doc = new Aspose.Html.HTMLDocument(htmlContent, "about:blank"))
            {
                Aspose.Html.Collections.HTMLCollection textareas = doc.GetElementsByTagName("textarea");
                if (textareas.Length > 0)
                {
                    Aspose.Html.HTMLTextAreaElement textarea = (Aspose.Html.HTMLTextAreaElement)textareas[0];
                    textarea.TextContent = "New content";
                }

                Aspose.Html.Saving.HTMLSaveOptions options = new Aspose.Html.Saving.HTMLSaveOptions();
                options.SerializeInputValue = true;

                doc.Save("serialized_form.html", options);
                Console.WriteLine("Document saved successfully to serialized_form.html");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}