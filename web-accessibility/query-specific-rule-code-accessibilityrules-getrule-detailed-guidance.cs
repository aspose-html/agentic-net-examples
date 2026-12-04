// Query a specific rule by code using AccessibilityRules.GetRule to show detailed guidance.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Initialize WebAccessibility
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();

            // The rule code we want to find
            string targetRuleCode = "R1";

            // Example codes for principle, guideline, and criterion.
            // In a real scenario these should be replaced with actual codes present in the rule set.
            string principleCode = "P1";
            string guidelineCode = "G1";
            string criterionCode = "C1";

            bool found = false;

            // Retrieve the specific principle, guideline, and criterion.
            Aspose.Html.Accessibility.Principle principle = webAccessibility.Rules.GetPrinciple(principleCode);
            if (principle != null)
            {
                Aspose.Html.Accessibility.Guideline guideline = principle.GetGuideline(guidelineCode);
                if (guideline != null)
                {
                    Aspose.Html.Accessibility.Criterion criterion = guideline.GetCriterion(criterionCode);
                    if (criterion != null)
                    {
                        // Iterate through sufficient techniques (rules) of the criterion.
                        foreach (Aspose.Html.Accessibility.IRule rule in criterion.SufficientTechniques)
                        {
                            if (rule.Code == targetRuleCode)
                            {
                                Console.WriteLine("{0}:{1} - {2}", criterion.Code, criterion.Description, criterion.Level);
                                Console.WriteLine("{0}:{1}", rule.Code, rule.Description);
                                found = true;
                                break;
                            }
                        }
                    }
                }
            }

            if (!found)
            {
                Console.WriteLine("Rule with code '{0}' was not found.", targetRuleCode);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: {0}", ex.Message);
        }
    }
}