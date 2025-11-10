using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WinitMasterDataIngestion.Data;

namespace WinitMasterDataIngestion.Controllers;

[ApiController]
[Route("api/v1/dashboard")]
public class DashboardController : ControllerBase
{
    private readonly AppDbContext _db;
    public DashboardController(AppDbContext db) => _db = db;

   
    [HttpGet("summary")]
    [AllowAnonymous]
    public async Task<IActionResult> Summary()
    {
        var total = await _db.LogCustomerIngestions.CountAsync() + await _db.LogItemIngestions.CountAsync();

        var api202 = await _db.LogCustomerIngestions.CountAsync(x => x.HttpStatus == 202)
                   + await _db.LogItemIngestions.CountAsync(x => x.HttpStatus == 202);
        var api400 = await _db.LogCustomerIngestions.CountAsync(x => x.HttpStatus == 400)
                   + await _db.LogItemIngestions.CountAsync(x => x.HttpStatus == 400);

        var procPending = await _db.LogCustomerIngestions.CountAsync(x => x.ProcessStatus == "PENDING")
                        + await _db.LogItemIngestions.CountAsync(x => x.ProcessStatus == "PENDING");
        var procProcessed = await _db.LogCustomerIngestions.CountAsync(x => x.ProcessStatus == "PROCESSED")
                          + await _db.LogItemIngestions.CountAsync(x => x.ProcessStatus == "PROCESSED");
        var procError = await _db.LogCustomerIngestions.CountAsync(x => x.ProcessStatus == "ERROR")
                      + await _db.LogItemIngestions.CountAsync(x => x.ProcessStatus == "ERROR");

        var custTotal = await _db.LogCustomerIngestions.CountAsync();
        var itemTotal = await _db.LogItemIngestions.CountAsync();

        return Ok(new
        {
            totalRequests = total,
            domainBreakdown = new { customer = custTotal, item = itemTotal },
            ingestionStatus = new { http202 = api202, http400 = api400 },
            processingStatus = new { pending = procPending, processed = procProcessed, error = procError }
        });
    }

    [HttpGet("logs")]
    [AllowAnonymous]
    public async Task<IActionResult> Logs([FromQuery] string domain = "Customer", [FromQuery] int take = 100)
    {
        if (domain.Equals("Customer", StringComparison.OrdinalIgnoreCase))
        {
            var rows = await _db.LogCustomerIngestions
                .OrderByDescending(x => x.RequestTime).Take(take)
                .Select(x => new {
                    referenceId = x.LogId,
                    domain = x.Domain,
                    receivedTime = x.RequestTime,
                    httpStatus = x.HttpStatus,
                    validationDetails = x.ValidationDetails,
                    processStatus = x.ProcessStatus,
                    rawPayload = x.RawPayload
                }).ToListAsync();
            return Ok(rows);
        }
        else
        {
            var rows = await _db.LogItemIngestions
                .OrderByDescending(x => x.RequestTime).Take(take)
                .Select(x => new {
                    referenceId = x.LogId,
                    domain = x.Domain,
                    receivedTime = x.RequestTime,
                    httpStatus = x.HttpStatus,
                    validationDetails = x.ValidationDetails,
                    processStatus = x.ProcessStatus,
                    rawPayload = x.RawPayload
                }).ToListAsync();
            return Ok(rows);
        }
    }
}
