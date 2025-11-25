using BuyerCalculate.Api.Application.Interfaces;
using BuyerCalculate.Api.Domain.Entities;
using BuyerCalculate.Api.Domain.Exceptions;

namespace BuyerCalculate.Api.Application.Services
{
    public class FeeCalculator : IFeeCalculator
    {
        public FeesResult Calculate(decimal price, VehicleType type)
        {
            if (price < 0) throw new PriceNegativeException();

            var result = new FeesResult { Price = price, Type = type };

            decimal basicPercent = 0.10m;
            decimal basic = Math.Round(price * basicPercent, 2);

            if (type == VehicleType.Common)
            {
                basic = Math.Clamp(basic, 10m, 50m);
                result.SpecialSellerFee = Math.Round(price * 0.02m, 2);
            }
            else 
            {
                basic = Math.Clamp(basic, 25m, 200m);
                result.SpecialSellerFee = Math.Round(price * 0.04m, 2);
            }

            result.BasicBuyerFee = basic;

            if (price >= 1m && price <= 500m)
                result.AssociationFee = 5m;
            else if (price > 500m && price <= 1000m)
                result.AssociationFee = 10m;
            else if (price > 1000m && price <= 3000m)
                result.AssociationFee = 15m;
            else if (price > 3000m)
                result.AssociationFee = 20m;
            else
                result.AssociationFee = 0m;

            return result;
        }
    }
}
