using Microsoft.AspNetCore.Mvc;
using ABCPharmacy.DTOs;
using ABCPharmacy.Services;

namespace ABCPharmacy.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MedicinesController : ControllerBase
{
    private readonly IMedicineService _service;

    public MedicinesController(
        IMedicineService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var medicines =
            await _service.GetAllAsync();

        return Ok(medicines);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        CreateMedicineRequest request)
    {
        await _service.AddAsync(request);

        return Created();
    }
}