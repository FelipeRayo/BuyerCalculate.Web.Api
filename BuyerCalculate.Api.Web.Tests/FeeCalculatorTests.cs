
using BuyerCalculate.Api.Application.Services;
using BuyerCalculate.Api.Domain.Entities;

namespace BuyerCalculate.Api.Web.Tests
{
    public class FeeCalculatorTests
    {
        private readonly FeeCalculator _calc = new FeeCalculator();


        [Theory]
        [InlineData(398.00, "Common", 39.80, 7.96, 5.00, 100.00, 550.76)]
        [InlineData(501.00, "Common", 50.00, 10.02, 10.00, 100.00, 671.02)]
        [InlineData(57.00, "Common", 10.00, 1.14, 5.00, 100.00, 173.14)]
        [InlineData(1800.00, "Luxury", 180.00, 72.00, 15.00, 100.00, 2167.00)]
        [InlineData(1100.00, "Common", 50.00, 22.00, 15.00, 100.00, 1287.00)]
        public void Calculate_CasesMatchExpected(decimal price, string type, decimal basic, decimal special, decimal assoc, decimal storage, decimal total)
        {
            var vtype = Enum.Parse<VehicleType>(type);
            var res = _calc.Calculate(price, vtype);


            Assert.Equal(price, res.Price);
            Assert.Equal(basic, res.BasicBuyerFee);
            Assert.Equal(special, res.SpecialSellerFee);
            Assert.Equal(assoc, res.AssociationFee);
            Assert.Equal(storage, res.StorageFee);
            Assert.Equal(total, res.Total);
        }
    }
}
