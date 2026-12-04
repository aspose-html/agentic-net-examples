// Load input.html, select all .happy span elements, count them, and save the count to count.txt.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            // Load the HTML file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument("input.html");

            // Select all <span class=\"happy\"> elements
            Aspose.Html.Collections.NodeList elements = document.QuerySelectorAll("span.happy");

            // Count the selected elements
            int count = 0;
            foreach (Aspose.Html.HTMLElement element in elements)
            {
                count++;
            }

            // Save the count to a text file
            System.IO.File.WriteAllText("count.txt", count.ToString());
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}