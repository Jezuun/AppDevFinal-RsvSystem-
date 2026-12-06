namespace RsvApplication
{
    // The English status words are what the code compares and what the database stores,
    // so they never change. Display() gives the translated word shown on screen.
    public static class ReservationStatus
    {
        // Same order as the Status drop-down: index 0 = Confirmed, 1 = Seated, ...
        public static readonly string[] Codes ={ "Confirmed", "Seated", "Completed", "Cancelled", "No-show" };

        // Looks in Strings.resx (and the French/Spanish files) for "status_" + code.
        // A resource name can't contain "-", so "No-show" is looked up as "status_NoShow".
        public static string Display(string code)
        {
            string text = Strings.ResourceManager.GetString("status_" + code.Replace("-", ""));
            return text ?? code; // no translation found = show the stored word
        }
    }
}