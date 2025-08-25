using HandsOnLab.BL;
using HandsOnLab.BL.DTO;
using Microsoft.AspNetCore.Mvc;
using System;

namespace HandsOnLab.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestDriveController : ControllerBase
    {
        private readonly ITestDriveBL _testDriveBL;

        public TestDriveController(ITestDriveBL testDriveBL)
        {
            _testDriveBL = testDriveBL;
        }

        // GET: api/TestDrive
        [HttpGet]
        public IActionResult GetAll()
        {
            try
            {
                var result = _testDriveBL.GetAllTestDrives();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error retrieving test drives: {ex.Message}");
            }
        }

        // GET: api/TestDrive/5
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            try
            {
                var result = _testDriveBL.GetTestDriveById(id);
                if (result == null)
                {
                    return NotFound($"Test drive with ID {id} not found.");
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error retrieving test drive: {ex.Message}");
            }
        }

        // POST: api/TestDrive
        [HttpPost]
        public IActionResult Create([FromBody] TestDriveInsertDTO testDriveInsertDTO)
        {
            if (testDriveInsertDTO == null)
            {
                return BadRequest("Test drive data is null.");
            }

            try
            {
                var result = _testDriveBL.CreateTestDrive(testDriveInsertDTO);
                return Ok(new
                {
                    message = "Test drive created successfully.",
                    data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // PUT: api/TestDrive/5/status
        [HttpPut("{id}/status")]
        public IActionResult UpdateStatus(int id, [FromBody] string newStatus)
        {
            if (string.IsNullOrWhiteSpace(newStatus))
                return BadRequest("Status is required.");

            var validStatuses = new[] { "Pending", "Progress", "Completed", "Cancelled" };
            if (!validStatuses.Contains(newStatus))
                return BadRequest($"Status '{newStatus}' is invalid.");

            try
            {
                _testDriveBL.UpdateStatus(id, newStatus);
                return Ok(new
                {
                    message = $"Status test drive ID {id} berhasil diperbarui menjadi '{newStatus}'."
                });
            }
            catch (ArgumentException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

    }
}