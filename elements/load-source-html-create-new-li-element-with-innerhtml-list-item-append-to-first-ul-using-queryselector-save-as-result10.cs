// Load source.html, create a new 'li' element with InnerHTML 'List item', append to first 'ul' using QuerySelector, and save as result10.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Load the source HTML file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument("source.html");

            // Find the first <ul> element
            Aspose.Html.HTMLElement ul = (Aspose.Html.HTMLElement)document.QuerySelector("ul");
            if (ul != null)
            {
                // Create a new <li> element with the desired content
                Aspose.Html.HTMLElement li = (Aspose.Html.HTMLElement)document.CreateElement("li");
                li.InnerHTML = "List item";

                // Append the new <li> to the <ul>
                ul.AppendChild(li);
            }

            // Save the modified document
            document.Save("result10.html");
        }
        catch (Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}