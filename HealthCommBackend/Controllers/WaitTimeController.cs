using Microsoft.AspNetCore.Mvc;
using HealthCommBackend.Services;
using HealthCommShared.DTOs;

namespace HealthCommBackend.Controllers
{
    // Defines the API controller
    [ApiController]
    // Sets the API endpoint route to api/WaitTime.
    [Route("api/[controller]")]
    public class WaitTimeController : ControllerBase
    {
        //  Used to retrieve hospital wait time that stored in service code
        private readonly WaitTimeService _waitTimeService;

        // Allows the controller to use the service without creating a new
        public WaitTimeController(WaitTimeService waitTimeService)
        {
            _waitTimeService = waitTimeService;
        }
            // Calls the service to retrieve information
        [HttpGet]
        public ActionResult<List<HospitalWaitTimeDTO>> GetHospitalWaitTimes()
        {
            var waitTimes = _waitTimeService.GetHospitalWaitTimes();
            // Returns the hospital wait time information to the client
            return Ok(waitTimes);
        }
    }
}
