// Apply a cancellation token to the validation process to allow graceful termination during long batch runs.

using System;
using System.IO;
using System.Threading;
using Aspose.Html;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Prepare sample HTML file
            string inputPath = "sample.html";
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<!DOCTYPE html><html><head><title>Test</title></head><body><p>Hello</p></body></html>");
            }

            // Create configuration
            Configuration configuration = new Configuration();

            // Cancellation token source (e.g., cancel after 10 seconds)
            CancellationTokenSource cts = new CancellationTokenSource();
            cts.CancelAfter(TimeSpan.FromSeconds(10));
            CancellationToken token = cts.Token;

            // Load HTML document
            using (HTMLDocument document = new HTMLDocument(inputPath, configuration))
            {
                // Check cancellation before validation
                if (token.IsCancellationRequested)
                {
                    Console.WriteLine("Operation cancelled before validation.");
                    return;
                }

                // Create validator
                WebAccessibility webAcc = new WebAccessibility();
                var validator = webAcc.CreateValidator(ValidationBuilder.All);

                // Perform validation
                ValidationResult validationResult = validator.Validate(document);

                // Output results
                Console.WriteLine($"Validation success: {validationResult.Success}");
                foreach (var ruleResult in validationResult.Details)
                {
                    Console.WriteLine($"Rule {ruleResult.Rule.Code}: {(ruleResult.Success ? "Pass" : "Fail")}");
                    foreach (var technique in ruleResult.Errors)
                    {
                        Console.WriteLine($"  Error: {technique.Error.ErrorMessage}");
                    }
                }
            }
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("Validation was cancelled.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}