// Select all input elements with QuerySelectorAll, set required attribute, and save the document.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Sample HTML content with input elements
            string htmlContent = "<!DOCTYPE html><html><body><form>" +
                                 "<input type='text' name='first'/>" +
                                 "<input type='checkbox' name='agree'/>" +
                                 "</form></body></html>";

            // Load the HTML document from the string (inline content)
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, string.Empty))
            {
                // Select all input elements
                var nodeList = document.QuerySelectorAll("input");

                // Set the required attribute on each input element
                for (int i = 0; i < nodeList.Length; i++)
                {
                    var element = (Aspose.Html.Dom.Element)nodeList[i];
                    element.SetAttribute("required", "required");
                }

                // Save the modified document to a file
                string outputPath = "output.html";
                document.Save(outputPath);
                System.Console.WriteLine($"Document saved to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}