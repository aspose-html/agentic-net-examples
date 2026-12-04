// Find all form elements, list their input field names and default values for analysis.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML with forms
            string htmlContent = @"
                <html>
                <body>
                    <form id='form1'>
                        <input type='text' name='username' value='john_doe' />
                        <input type='password' name='password' />
                        <textarea name='comments'>Default comment</textarea>
                    </form>
                    <form id='form2'>
                        <input type='email' name='email' value='example@example.com' />
                        <select name='country'>
                            <option value='us' selected>USA</option>
                            <option value='ca'>Canada</option>
                        </select>
                    </form>
                </body>
                </html>";

            // Load HTML document from string (inline content)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Get all form elements
            Aspose.Html.Collections.HTMLCollection forms = document.GetElementsByTagName("form");

            for (int i = 0; i < forms.Length; i++)
            {
                var formElement = (Aspose.Html.Dom.Element)forms[i];
                Console.WriteLine($"Form {i + 1}:");

                // Select input, select, and textarea elements within the form
                Aspose.Html.Collections.NodeList fields = formElement.QuerySelectorAll("input, select, textarea");

                for (int j = 0; j < fields.Length; j++)
                {
                    var field = (Aspose.Html.HTMLElement)fields[j];
                    string name = field.GetAttribute("name");
                    if (string.IsNullOrEmpty(name))
                        continue; // Skip elements without a name

                    // Try to get the default value
                    string value = field.GetAttribute("value");

                    // For textarea (or elements without a value attribute), use text content
                    if (string.IsNullOrEmpty(value))
                    {
                        var node = (Aspose.Html.Dom.Node)field;
                        value = node.TextContent ?? string.Empty;
                    }

                    Console.WriteLine($"  Name: {name}, Default Value: {value}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}