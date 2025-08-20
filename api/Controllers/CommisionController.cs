using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FCamara.CommissionCalculator.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CommisionController : ControllerBase
    {
        [ProducesResponseType(typeof(CommissionCalculationResponse), 200)]
        [ProducesResponseType(typeof(CommissionCalculationResponse), 400)]
        [HttpPost]
        public IActionResult Calculate(CommissionCalculationRequest calculationRequest)
        {
            if (calculationRequest.LocalSalesCount < 0 || calculationRequest.ForeignSalesCount < 0 || calculationRequest.AverageSaleAmount < 0) { return BadRequest(new CommissionCalculationResponse()); }
            else
            {
                return Ok(new CommissionCalculationResponse()
                {
                    FCamaraCommissionAmount = ((decimal)0.2 * calculationRequest.LocalSalesCount * calculationRequest.AverageSaleAmount) + ((decimal)0.35 * calculationRequest.ForeignSalesCount * calculationRequest.AverageSaleAmount),
                    CompetitorCommissionAmount = ((decimal)0.02 * calculationRequest.LocalSalesCount * calculationRequest.AverageSaleAmount) + ((decimal)0.0755 * calculationRequest.ForeignSalesCount * calculationRequest.AverageSaleAmount)
                });
            }
        }
    }

    public class CommissionCalculationRequest
    {
        public decimal AverageSaleAmount { get; set; }
        public int ForeignSalesCount { get; set; }
        public int LocalSalesCount { get; set; }
    }

    public class CommissionCalculationResponse
    {
        public decimal CompetitorCommissionAmount { get; set; }
        public decimal FCamaraCommissionAmount { get; set; }
    }
}