using KingsQuickGottaGoToSummerhouse.Utils.Interface;

namespace KingsQuickGottaGoToSummerhouse.Utils
{
    public class UrlChecker : IUrlChecker
    {
        public bool IsValidUrl(string input, out Uri? uri)
        {
            uri = null;

            if (string.IsNullOrWhiteSpace(input))
                return false;

            if (Uri.TryCreate(input, UriKind.Absolute, out var parsed)
                && (parsed.Scheme == Uri.UriSchemeHttp || parsed.Scheme == Uri.UriSchemeHttps))
            {
                uri = parsed;
                return true;
            }

            return false;
        }
    }
}
