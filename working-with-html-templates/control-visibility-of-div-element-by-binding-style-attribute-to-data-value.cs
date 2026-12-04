// Control the visibility of a div element by binding its style attribute to a data value.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with a div element
            string htmlContent = "<html><body><div id='myDiv'>Hello World</div></body></html>";

            // Load the HTML content into a document (using two-argument constructor)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Find the div element by its ID
            Aspose.Html.Dom.Element divElement = document.QuerySelector("#myDiv");

            // Data value that controls visibility
            bool isVisible = false; // Change to true to make the div visible

            // Bind the style attribute to the data value
            if (isVisible)
            {
                divElement.SetAttribute("style", "display:block;");
            }
            else
            {
                divElement.SetAttribute("style", "display:none;");
            }

            // Save the modified document to a file
            string outputPath = "output.html";
            document.Save(outputPath);

            Console.WriteLine($"Document saved to '{outputPath}'. Div visibility set to {(isVisible ? "visible" : "hidden")}.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}