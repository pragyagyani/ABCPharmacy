using ABCPharmacy.DTOs;
using ABCPharmacy.Services;
using Microsoft.AspNetCore.Mvc;

namespace ABCPharmacy.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SalesController : ControllerBase
{
    private readonly ISalesService _service;

    public SalesController(
        ISalesService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Sell(
        SellMedicineRequest request)
    {
        try
        {
            await _service.SellMedicineAsync(
                request);

            return Ok();
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}