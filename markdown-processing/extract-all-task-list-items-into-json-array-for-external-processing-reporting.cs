// Extract all task list items into a JSON array for external processing or reporting.

using System;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Html;
using Aspose.Html.Dom;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML containing task list items
            string htmlContent = @"<html><body><ul>" +
                                 @"<li><input type='checkbox'/> Task 1</li>" +
                                 @"<li>Regular item</li>" +
                                 @"<li><input type='checkbox'/> Task 2</li>" +
                                 @"</ul></body></html>";

            // Load HTML from string (inline content)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Select all <li> elements
            var liNodes = document.QuerySelectorAll("li");

            var taskItems = new List<string>();

            foreach (Node node in liNodes)
            {
                if (node is Aspose.Html.HTMLElement liElement)
                {
                    // Check if the <li> contains a checkbox input
                    var checkbox = liElement.QuerySelector("input[type=checkbox]");
                    if (checkbox != null)
                    {
                        // Extract the visible text of the list item
                        string text = liElement.TextContent.Trim();
                        taskItems.Add(text);
                    }
                }
            }

            // Serialize the list of tasks to JSON
            string json = JsonSerializer.Serialize(taskItems);
            Console.WriteLine(json);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}