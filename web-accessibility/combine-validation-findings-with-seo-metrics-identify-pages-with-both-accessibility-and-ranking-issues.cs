// Combine validation findings with SEO metrics to identify pages with both accessibility and ranking issues.

using System;
using System.Collections.Generic;
using Aspose.Html;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Sample URLs to analyze
            List<string> urls = new List<string>
            {
                "https://example.com",
                "https://example.org"
            };

            // Dummy SEO scores for each URL (0-100, higher is better)
            Dictionary<string, int> seoScores = new Dictionary<string, int>
            {
                { "https://example.com", 85 },
                { "https://example.org", 45 }
            };

            // Threshold below which SEO is considered poor
            int seoThreshold = 50;

            // Initialize accessibility validator (all rules)
            WebAccessibility webAccessibility = new WebAccessibility();
            AccessibilityValidator validator = webAccessibility.CreateValidator(ValidationBuilder.All);

            foreach (string url in urls)
            {
                using (HTMLDocument document = new HTMLDocument(url))
                {
                    ValidationResult validationResult = validator.Validate(document);

                    bool hasAccessibilityIssues = !validationResult.Success;
                    bool hasLowSeoScore = seoScores.ContainsKey(url) && seoScores[url] < seoThreshold;

                    if (hasAccessibilityIssues && hasLowSeoScore)
                    {
                        Console.WriteLine($"URL: {url} has accessibility issues and low SEO score ({seoScores[url]}).");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}