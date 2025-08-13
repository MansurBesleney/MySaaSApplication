using Microsoft.AspNetCore.Mvc;
using MySaaSApplication.BackgroundJobs;
using Quartz;
using Volo.Abp.AspNetCore.Mvc;

namespace MySaaSApplication.Controllers;

/// <summary>
/// Test controller for manually triggering subscription expiry jobs
/// Simple controller for article demonstration
/// </summary>
[Route("api/test/subscription-jobs")]
public class SubscriptionJobTestController : AbpController
{
    private readonly IScheduler _scheduler;

    public SubscriptionJobTestController(IScheduler scheduler)
    {
        _scheduler = scheduler;
    }

    /// <summary>
    /// Manually trigger the subscription expiry notification job
    /// POST: /api/test/subscription-jobs/trigger
    /// </summary>
    [HttpPost("trigger")]
    public async Task<IActionResult> TriggerJob()
    {
        try
        {
            var jobKey = new JobKey(nameof(SubscriptionExpiryNotifierJob));
            await _scheduler.TriggerJob(jobKey);
            
            return Ok(new { 
                message = "Job triggered successfully! Check logs for results.",
                triggeredAt = DateTime.UtcNow 
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { 
                error = ex.Message,
                message = "Failed to trigger job"
            });
        }
    }

    /// <summary>
    /// Get basic scheduler status
    /// GET: /api/test/subscription-jobs/status
    /// </summary>
    [HttpGet("status")]
    public async Task<IActionResult> GetStatus()
    {
        try
        {
            var metadata = await _scheduler.GetMetaData();
            
            return Ok(new {
                schedulerName = metadata.SchedulerName,
                isStarted = _scheduler.IsStarted,
                numberOfJobsExecuted = metadata.NumberOfJobsExecuted,
                message = _scheduler.IsStarted ? "Scheduler is running" : "Scheduler is stopped"
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { 
                error = ex.Message,
                message = "Failed to get scheduler status"
            });
        }
    }
}