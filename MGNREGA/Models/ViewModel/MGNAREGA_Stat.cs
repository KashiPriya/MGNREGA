namespace MGNREGA.Models.ViewModel
{
    public class MGNAREGA_Stat
    {
        public string Id { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;

        public string Scheme { get; set; } = string.Empty;

        public string SubScheme { get; set; } = string.Empty;

        public string AssetType { get; set; } = string.Empty;

        public string FinancialYear { get; set; } = string.Empty;

        public string GramPanchayat { get; set; } = string.Empty;

        public DateTime UpdatedAt { get; set; } 

        public string DisplaySubtitle =>
            !string.IsNullOrWhiteSpace(SubScheme)
                ? SubScheme
                : !string.IsNullOrWhiteSpace(AssetType)
                    ? AssetType
                    : "new entry";
    }
}