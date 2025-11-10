using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using WinitMasterDataIngestion.Domain.DTOs;
using WinitMasterDataIngestion.Services;

namespace WinitMasterDataIngestion.Controllers;

[ApiController]
[Route("api/v1/items")]
[Authorize]
public class ItemsController : ControllerBase
{
    private readonly IStagingLogger _logger;
    public ItemsController(IStagingLogger logger) => _logger = logger;

    [HttpPost("ingest")]
    public async Task<IActionResult> Ingest([FromBody] ItemIngestWrapper wrapper)
    {
        var raw = JsonSerializer.Serialize(wrapper);
        if (!ModelState.IsValid)
        {
            var errs = ModelState
                .SelectMany(kv => kv.Value!.Errors.Select(e => new { field = kv.Key, reason = e.ErrorMessage }))
                .ToList();

            var logId = await _logger.LogItemAsync(raw, 400, "VALIDATION_FAILED", JsonSerializer.Serialize(errs));
            return BadRequest(new
            {
                status = "Failure",
                message = "Validation failed for one or more fields.",
                validationErrors = errs
            });
        }

        var id = await _logger.LogItemAsync(raw, 202, "SUCCESS");
        return Accepted(new
        {
            status = "Success",
            message = "Item data received and queued for processing.",
            referenceId = $"INGEST-I-{DateTime.UtcNow:yyyyMMdd}-{id}"
        });
    }
}
