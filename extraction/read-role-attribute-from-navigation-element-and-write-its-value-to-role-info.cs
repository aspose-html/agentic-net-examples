// Read role attribute from navigation element and write its value to role_info.txt.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with a navigation element
            string htmlContent = "<!DOCTYPE html><html><body><nav role=\"navigation\"><ul><li>Home</li></ul></nav></body></html>";

            // Load the HTML from the string (inline content)
            using (HTMLDocument document = new HTMLDocument(htmlContent, "about:blank"))
            {
                // Find the first <nav> element
                HTMLCollection navCollection = document.GetElementsByTagName("nav");
                if (navCollection.Length == 0)
                {
                    Console.WriteLine("No <nav> element found.");
                    return;
                }

                HTMLElement navElement = navCollection[0] as HTMLElement;
                if (navElement == null)
                {
                    Console.WriteLine("Failed to cast the navigation node to HTMLElement.");
                    return;
                }

                // Read the value of the 'role' attribute
                string roleValue = navElement.GetAttribute("role") ?? string.Empty;

                // Write the role value to a text file
                File.WriteAllText("role_info.txt", roleValue);
                Console.WriteLine($"Role attribute value '{roleValue}' written to role_info.txt");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}