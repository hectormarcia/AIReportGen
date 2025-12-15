namespace ReportGen
{
    using System.Text;

    public static class PromptBuilder
    {
        // System-level instructions: how the LLM should behave.
        public const string SystemPrompt = @"
You are an experienced maintenance engineer.
You create clear, structured, professional maintenance visit reports.

Requirements:
- Use concise, technical language.
- Highlight anomalies, risks, and recommended actions.
- Use headings and bullet points.
- Assume this will be sent to managers and technicians.
- Return ONLY a valid HTML fragment (no <html>, <head>, or <body> tags).";

        public static string BuildUserPrompt(
            string siteName,
            string assetName,
            string technicianName,
            string rawNotes,
            string csvContent)
        {
            var sb = new StringBuilder();

            sb.AppendLine("Generate a maintenance report based on the following input.");
            sb.AppendLine();
            sb.AppendLine($"Site Name: {siteName}");
            sb.AppendLine($"Asset / System: {assetName}");
            sb.AppendLine($"Technician: {technicianName}");
            sb.AppendLine();
            sb.AppendLine("Technician Notes:");
            sb.AppendLine(rawNotes);
            sb.AppendLine();

            if (!string.IsNullOrWhiteSpace(csvContent))
            {
                sb.AppendLine("Sensor / Measurement Data (CSV):");
                sb.AppendLine(csvContent);
                sb.AppendLine();
                sb.AppendLine("Please:");
                sb.AppendLine("- Interpret the trends and highlight abnormal values.");
                sb.AppendLine("- Call out any threshold breaches, if visible.");
            }

            sb.AppendLine();
            sb.AppendLine("Report structure:");
            sb.AppendLine("- Title");
            sb.AppendLine("- Summary");
            sb.AppendLine("- Site & Asset Details");
            sb.AppendLine("- Observations");
            sb.AppendLine("- Data Analysis (if CSV provided)");
            sb.AppendLine("- Issues & Risks");
            sb.AppendLine("- Recommended Actions");
            sb.AppendLine("- Next Steps / Follow-up");

            return sb.ToString();
        }
    }

}
