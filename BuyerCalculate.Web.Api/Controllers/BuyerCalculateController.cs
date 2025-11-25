using BuyerCalculate.Api.Application.Interfaces;
using BuyerCalculate.Api.Domain.Entities;
using BuyerCalculate.Api.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace BuyerCalculate.Api.Web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BuyerCalculateController : ControllerBase
    {
        private readonly IFeeCalculator _calculator;

        public BuyerCalculateController(IFeeCalculator calculator) => _calculator = calculator;


        [HttpGet]
        public ActionResult<FeesResult> Get([FromQuery] decimal price, [FromQuery] string type)
        {
            if (!Enum.TryParse<VehicleType>(type, true, out var vtype))
                throw new InvalidVehicleTypeException();

            var res = _calculator.Calculate(price, vtype);
            return Ok(res);
        }
    }
}
