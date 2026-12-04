// Load source.html, select all #myId elements with QuerySelectorAll("#myId"), foreach element set attribute style to "background-color:red;", and save to setstyle_myId_red.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Load the HTML document from a file
            var document = new Aspose.Html.HTMLDocument("source.html");

            // Select all elements with id="myId"
            Aspose.Html.Collections.NodeList elements = document.QuerySelectorAll("#myId");

            // Apply red background to each selected element
            foreach (Aspose.Html.Dom.Node node in elements)
            {
                var element = node as Aspose.Html.HTMLElement;
                if (element != null)
                {
                    element.Style.BackgroundColor = "red";
                }
            }

            // Save the modified document
            document.Save("setstyle_myId_red.html");

            Console.WriteLine("Document processed and saved successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}