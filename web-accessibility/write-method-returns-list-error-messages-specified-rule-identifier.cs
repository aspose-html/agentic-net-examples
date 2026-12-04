// Write a method that returns a list of error messages for a specified rule identifier.

using System;
using System.Collections.Generic;
using Aspose.Html;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;

class Program
{
    static void Main()
    {
        try
        {
            // Example rule identifier; replace with an actual rule code as needed
            string ruleId = "R1";
            List<string> messages = GetErrorMessagesForRule(ruleId);
            if (messages.Count == 0)
            {
                Console.WriteLine("No errors found for rule: " + ruleId);
            }
            else
            {
                Console.WriteLine("Errors for rule: " + ruleId);
                foreach (string msg in messages)
                {
                    Console.WriteLine("- " + msg);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }

    static List<string> GetErrorMessagesForRule(string ruleId)
    {
        var errorMessages = new List<string>();

        // Sample HTML content
        string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Test</h1></body></html>";
        var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

        // Create accessibility validator with all rules
        var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
        var validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);
        ValidationResult validationResult = validator.Validate(document);

        // Iterate over rule results
        foreach (RuleValidationResult ruleResult in validationResult.Details)
        {
            if (ruleResult.Rule != null && ruleResult.Rule.Code == ruleId)
            {
                // Collect error messages from technique results
                foreach (Aspose.Html.Accessibility.ITechniqueResult techResult in ruleResult.Errors)
                {
                    if (techResult != null && techResult.Error != null)
                    {
                        errorMessages.Add(techResult.Error.ErrorMessage);
                    }
                }
            }
        }

        return errorMessages;
    }
}