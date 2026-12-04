// Load source.html, set 'type' attribute of input element with ID 'submitBtn' to 'submit', and save as result27.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "source.html";
            string outputPath = "result27.html";

            // Load the HTML document from file
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Find the input element with ID 'submitBtn'
            var element = document.QuerySelector("#submitBtn") as Aspose.Html.Dom.Element;
            if (element != null)
            {
                // Set the 'type' attribute to 'submit'
                element.SetAttribute("type", "submit");
            }

            // Save the modified document
            document.Save(outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}