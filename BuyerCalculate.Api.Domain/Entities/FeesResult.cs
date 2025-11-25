namespace BuyerCalculate.Api.Domain.Entities
{
    public class FeesResult
    {
        public decimal Price { get; set; }
        public VehicleType Type { get; set; }
        public decimal BasicBuyerFee { get; set; }
        public decimal SpecialSellerFee { get; set; }
        public decimal AssociationFee { get; set; }
        public decimal StorageFee { get; set; } = 100m;
        public decimal Total => Price + BasicBuyerFee + SpecialSellerFee + AssociationFee + StorageFee;
    }
}
