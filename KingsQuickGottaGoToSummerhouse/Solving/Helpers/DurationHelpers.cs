namespace KingsQuickGottaGoToSummerhouse.Solving.Helpers
{
    public static class DurationHelpers
    {
        // Helps to parse "yrs" string into duration
        public static int GetDuration(string yrs, int currentYear)
        {
            string[] parts = yrs.Split('-');

            if (!int.TryParse(parts[0], out var startYear))
                return 0;

            if (parts.Length > 1 && int.TryParse(parts[1], out var endYear))
            {
                // parsed & passed
            }
            else if (parts.Length > 1 && string.IsNullOrWhiteSpace(parts[1]))
            {
                endYear = currentYear; // still reigning
            }
            else
            {
                endYear = startYear;
            }

            return endYear - startYear + 1;
        }
    }
}
