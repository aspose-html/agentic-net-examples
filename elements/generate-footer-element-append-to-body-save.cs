// Generate a FOOTER element, append to Body, and save as footer_added.html.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Create a new empty HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument();

            // Get the <body> element (create one if it doesn't exist)
            Aspose.Html.HTMLElement body;
            if (document.GetElementsByTagName("body").Length > 0)
            {
                body = (Aspose.Html.HTMLElement)document.GetElementsByTagName("body")[0];
            }
            else
            {
                // If no body, create and append it to the document
                body = (Aspose.Html.HTMLElement)document.CreateElement("body");
                document.DocumentElement.AppendChild(body);
            }

            // Create a <footer> element
            Aspose.Html.Dom.Element footer = document.CreateElement("footer");

            // Add some text to the footer
            Aspose.Html.Dom.Text footerText = document.CreateTextNode("This is the footer.");
            footer.AppendChild(footerText);

            // Append the footer to the body
            body.AppendChild(footer);

            // Save the modified document
            Aspose.Html.Saving.HTMLSaveOptions options = new Aspose.Html.Saving.HTMLSaveOptions();
            document.Save("footer_added.html", options);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}