// Prioritize remediation tasks based on severity levels and advisory technique impact scores.

public class RemediationTask
{
    public string Name { get; set; }
    public int Severity { get; set; }
    public int ImpactScore { get; set; }

    public RemediationTask(string name, int severity, int impactScore)
    {
        this.Name = name;
        this.Severity = severity;
        this.ImpactScore = impactScore;
    }
}

public class Program
{
    public static void Main()
    {
        try
        {
            var tasks = new System.Collections.Generic.List<RemediationTask>();
            tasks.Add(new RemediationTask("Update library", 5, 80));
            tasks.Add(new RemediationTask("Patch CVE-2021-1234", 4, 90));
            tasks.Add(new RemediationTask("Improve logging", 3, 50));
            tasks.Add(new RemediationTask("Remove unused code", 2, 30));

            tasks.Sort((a, b) =>
            {
                int severityCompare = b.Severity.CompareTo(a.Severity);
                if (severityCompare != 0) return severityCompare;
                return b.ImpactScore.CompareTo(a.ImpactScore);
            });

            var sb = new System.Text.StringBuilder();
            sb.AppendLine("<!DOCTYPE html>");
            sb.AppendLine("<html><head><meta charset=\"UTF-8\"><title>Remediation Report</title></head><body>");
            sb.AppendLine("<h1>Remediation Tasks Prioritized</h1>");
            sb.AppendLine("<table border=\"1\" cellpadding=\"5\" cellspacing=\"0\">");
            sb.AppendLine("<tr><th>Name</th><th>Severity</th><th>Impact Score</th></tr>");
            foreach (var t in tasks)
            {
                sb.AppendLine($"<tr><td>{System.Net.WebUtility.HtmlEncode(t.Name)}</td><td>{t.Severity}</td><td>{t.ImpactScore}</td></tr>");
            }
            sb.AppendLine("</table></body></html>");

            var document = new Aspose.Html.HTMLDocument(sb.ToString(), "about:blank");
            string outputPath = "remediation_report.html";
            document.Save(outputPath);
            System.Console.WriteLine($"Report saved to {outputPath}");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}