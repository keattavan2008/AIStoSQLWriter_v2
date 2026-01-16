using System.Text.Json;

namespace AIStoSQLWriter_v2.Helpers
{
    /// <summary>
    /// Helper class for extracting table names from message context
    /// </summary>
    public static class TableNameExtractor
    {
        public static string? ExtractTableName(string? messageContext)
        {
            if (string.IsNullOrWhiteSpace(messageContext))
                return null;

            try
            {
                var jsonDoc = JsonDocument.Parse(messageContext);
                var pathValue = jsonDoc.RootElement.GetProperty("Path").GetString();

                if (string.IsNullOrWhiteSpace(pathValue))
                    return null;

                const string startText = "Tables('";
                const string endText = "')";

                var startIndex = pathValue.IndexOf(startText, StringComparison.Ordinal);
                if (startIndex < 0) return null;

                startIndex += startText.Length;
                var endIndex = pathValue.IndexOf(endText, startIndex, StringComparison.Ordinal);

                if (endIndex >= 0)
                {
                    return pathValue.Substring(startIndex, endIndex - startIndex);
                }
            }
            catch
            {
                // Return null on any parsing error
            }

            return null;
        }
    }
}
