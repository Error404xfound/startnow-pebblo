using startnow_pebblo.Data;

namespace startnow_pebblo.Domain
{
    public class CoinTransaction : BaseDomainModel
    {
        // Positive when earning, negative for spending and reversals
        public int CoinValue { get; set; }

        public CoinTransactionType Type { get; set; }
        public int? FocusSessionId { get; set; }

        public string UserId { get; set; }
        public ApplicationUser User { get; set; }
    }
}