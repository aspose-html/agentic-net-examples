// Use AccessibilityRules.GetAll to fetch all WCAG rule codes and descriptions for UI display.

class Program
{
    static void Main()
    {
        try
        {
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            var allRules = webAccessibility.Rules.GetRules(new string[0]);
            foreach (var rule in allRules)
            {
                System.Console.WriteLine($"{rule.Code}: {rule.Description}");
            }
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}