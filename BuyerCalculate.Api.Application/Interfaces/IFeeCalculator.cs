using BuyerCalculate.Api.Domain.Entities;

namespace BuyerCalculate.Api.Application.Interfaces
{
    public interface IFeeCalculator
    {
        FeesResult Calculate(decimal price, VehicleType type);
    }
}
