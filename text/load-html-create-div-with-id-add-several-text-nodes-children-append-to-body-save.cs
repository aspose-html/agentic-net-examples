// Load HTML, create a div with id, add several text nodes as children, append to body, save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Create a new empty HTML document
            var document = new Aspose.Html.HTMLDocument();

            // Get the body element
            var body = document.Body;

            // Create a <div> element and set its id attribute
            var div = (Aspose.Html.HTMLElement)document.CreateElement("div");
            div.SetAttribute("id", "myDiv");

            // Create text nodes and append them to the div
            var textNode1 = document.CreateTextNode("Hello, ");
            var textNode2 = document.CreateTextNode("world!");
            div.AppendChild(textNode1);
            div.AppendChild(textNode2);

            // Append the div to the body
            body.AppendChild(div);

            // Save the modified document to a file
            document.Save("output.html");

            System.Console.WriteLine("HTML document saved to output.html");
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}