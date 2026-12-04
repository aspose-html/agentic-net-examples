// Extract CSRF token hidden input values from forms for security testing purposes.

using System;

namespace AsposeHtmlCsrfExtractor
{
    class Program
    {
        static void Main()
        {
            try
            {
                string html = @"<html><body>" +
                              "<form action='/login' method='post'>" +
                              "<input type='hidden' name='csrf_token' value='abc123'/>" +
                              "<input type='text' name='username'/>" +
                              "</form>" +
                              "<form action='/update' method='post'>" +
                              "<input type='hidden' name='csrf' value='def456'/>" +
                              "</form>" +
                              "</body></html>";

                Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(html, "about:blank");

                Aspose.Html.Collections.HTMLCollection forms = document.GetElementsByTagName("form");
                for (int i = 0; i < forms.Length; i++)
                {
                    Aspose.Html.HTMLFormElement form = (Aspose.Html.HTMLFormElement)forms[i];
                    Aspose.Html.Collections.HTMLCollection inputs = form.GetElementsByTagName("input");
                    for (int j = 0; j < inputs.Length; j++)
                    {
                        Aspose.Html.HTMLInputElement input = (Aspose.Html.HTMLInputElement)inputs[j];
                        if (input.Type == "hidden" && input.Name != null &&
                            input.Name.IndexOf("csrf", System.StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            System.Console.WriteLine($"Form {i + 1} CSRF token: {input.Value}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}