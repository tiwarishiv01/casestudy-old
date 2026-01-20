using HotelSysAPI.src.Models.DTOs;
using HotelSysAPI.src.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelSysAPI.src.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChatbotController : ControllerBase
    {
        private readonly IChatbotService _chatbotService;
        private readonly ILogger<ChatbotController> _logger;

        public ChatbotController(IChatbotService chatbotService, ILogger<ChatbotController> logger)
        {
            _chatbotService = chatbotService;
            _logger = logger;
        }

        /// <summary>
        /// Process a chat message and return a response from the hotel management system chatbot
        /// </summary>
        /// <param name="request">The chat message request</param>
        /// <returns>A response from the chatbot with relevant hotel information</returns>
        [HttpPost("chat")]
        public async Task<ActionResult<ChatResponseDto>> ProcessChatMessage([FromBody] ChatMessageDto request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.Message))
                {
                    return BadRequest(new { message = "Message cannot be empty" });
                }

                _logger.LogInformation("Processing chat message: {Message}", request.Message);

                var response = await _chatbotService.ProcessMessageAsync(request.Message, request.UserId);
                
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing chat message");
                return StatusCode(500, new { message = "An error occurred while processing your message" });
            }
        }

        /// <summary>
        /// Get general hotel information for chatbot context
        /// </summary>
        /// <returns>Basic hotel information that can be used by the chatbot</returns>
        [HttpGet("info")]
        public ActionResult<object> GetHotelInfo()
        {
            try
            {
                var info = new
                {
                    Message = "Welcome to our Hotel Management System Chatbot!",
                    Description = "I can help you with information about rooms, reservations, guests, staff, payments, and general hotel services.",
                    AvailableTopics = new string[]
                    {
                        "Room availability and types",
                        "Reservation assistance",
                        "Guest services",
                        "Staff information",
                        "Payment and billing",
                        "Hotel amenities and facilities",
                        "Check-in and check-out procedures"
                    },
                    SampleQuestions = new string[]
                    {
                        "What rooms do you have available?",
                        "How many guests are currently staying?",
                        "What services do you offer?",
                        "How can I make a reservation?",
                        "What are your check-in times?"
                    }
                };

                return Ok(info);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting hotel info");
                return StatusCode(500, new { message = "An error occurred while retrieving hotel information" });
            }
        }
    }
}
