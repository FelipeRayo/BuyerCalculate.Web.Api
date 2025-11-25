namespace BuyerCalculate.Api.Domain.Exceptions
{
    public class InvalidVehicleTypeException: Exception
    {
        public InvalidVehicleTypeException() : base("Vehicle type is invalid. Allowed types are: Common, Luxury") { }
    }
}
