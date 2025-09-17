namespace KingsQuickGottaGoToSummerhouse.Utils.Interface
{
    public interface IUrlChecker
    {
        bool IsValidUrl(string input, out Uri? uri);
    }
}
