using Azure.Core;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Rental.API.Models;
using Rental.API.Models.Requests;
using Rental.API.Services;
using System.Security.Claims;

namespace Rental.API.Controllers
{
    [Route("api/tool")]
    [ApiController]
    public class ToolController : ControllerBase
    {
        private readonly IToolService toolService;

        public ToolController(IToolService toolService)
        {
            this.toolService = toolService;
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CreateTool(CreateToolRequest request)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var result = await toolService.CreateToolAsync(request, userId);
            if (!result.IsSuccess)
            {
                return BadRequest(result.Errors);
            }

            return Ok(result.Data);
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetAllTool([FromQuery] GetToolsRequest request)
        {
            request.IsActive = true;
            var result = await toolService.GetAllToolAsync(request);
            if (!result.IsSuccess)
            {
                return BadRequest(result.Errors);
            }
            return Ok(result.Data);
        }

        [Authorize]
        [HttpGet("mine")]
        public async Task<IActionResult> GetAllMyTool()
        {
            var request = new GetToolsRequest {
                IsActive = null,
                UserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!
            };

            var result = await toolService.GetAllToolAsync(request);
            if (!result.IsSuccess)
            {
                return BadRequest(result.Errors);
            }
            return Ok(result.Data);
        }

        [Authorize]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetToolById(int id)
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var result = await toolService.GetToolByIdAsync(id, userId);
            if (!result.IsSuccess)
            {
                return BadRequest(result.Errors);
            }
            return Ok(result.Data);
        }

        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTool([FromBody] UpdateToolRequest request, int id)
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var result = await toolService.UpdateToolAsync(request, id, userId);
            if(!result.IsSuccess)
            {
                return BadRequest(result.Errors);
            }
            return Ok(result.Data);
        }

        [Authorize]
        [HttpGet("{id}/calendar")]
        public async Task<IActionResult> GetToolCalendar(int id)
        {
            var result = await toolService.GetToolCalendarAsync(id);
            if (!result.IsSuccess)
            {
                return BadRequest(result.Errors);
            }
            return Ok(result.Data);
        }

        [Authorize]
        [HttpPost("{id}/images")]
        public async Task<IActionResult> UploadImages([FromForm] UploadToolImagesRequest request, int id) 
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var result = await toolService.UploadImagesAsync(request, id, userId);
            if (!result.IsSuccess)
            {
                return BadRequest(result.Errors);
            }
			return Ok(new { message = "Successful upload the image(s)" });
		}

        [Authorize]
        [HttpDelete("{id}/images/{imageId}")]
        public async Task<IActionResult> DeleteImageById(int id, int imageId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var result = await toolService.DeleteImageByIdAsync(imageId, id, userId);
            if (!result.IsSuccess)
            {
                return BadRequest(result.Errors);
            }
            return Ok(new { message = "Successful delete the image" });
        }
	}
}
