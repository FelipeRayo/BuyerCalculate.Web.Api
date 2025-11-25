namespace BuyerCalculate.Api.Domain.Exceptions
{
    public class PriceNegativeException: Exception
    {
        public PriceNegativeException() : base("Price must be non-negative") { }
    }
}
