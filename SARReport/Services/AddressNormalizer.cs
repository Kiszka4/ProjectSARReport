namespace ProjectSARReport.Services
{
    public static class AddressNormalizer
    {
        public static string Normalize(string value) => value.Trim().ToLowerInvariant();
    }
}
