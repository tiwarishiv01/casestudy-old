using HotelSysAPI.src.Models.DTOs;
using HotelSysAPI.src.Models.Entities;
using HotelSysAPI.src.Repositories.Interfaces;
using HotelSysAPI.src.Validations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelSysAPI.src.Controllers
{
    [Authorize(Roles = "Owner, Manager")]
    [ApiController]
    [Route("api/[controller]")]
    public class RoomController : ControllerBase
    {
        private readonly IRoomRepository _roomRepository;

        public RoomController(IRoomRepository roomRepository)
        {
            _roomRepository = roomRepository;
        }

        [HttpGet]
        public ActionResult<IEnumerable<RoomDto>> GetAll()
        {
            var rooms = _roomRepository.GetAll()
                .Select(r => new RoomDto
                {
                    Id = r.RoomId,
                    RoomNumber = r.RoomNumber,
                    Type = r.RoomType,
                    Status = r.Status,
                    Price = r.Rate
                })
                .ToList();

            return Ok(rooms);
        }

        [HttpGet("{id}")]
        public ActionResult<RoomDto> GetById(int id)
        {
            var room = _roomRepository.GetById(id);
            if (room == null)
                return NotFound();

            var dto = new RoomDto
            {
                Id = room.RoomId,
                RoomNumber = room.RoomNumber,
                Type = room.RoomType,
                Status = room.Status,
                Price = room.Rate
            };
            return Ok(dto);
        }

        [HttpPost]
        public ActionResult<RoomDto> Create([FromBody] RoomDto roomDto)
        {
            var errors = RoomValidation.Validate(roomDto);
            if (errors.Count > 0)
                return BadRequest(new { errors });

            var room = new Room
            {
                RoomNumber = roomDto.RoomNumber,
                RoomType = roomDto.Type,
                Status = roomDto.Status,
                Rate = roomDto.Price
            };

            _roomRepository.Add(room);
            _roomRepository.Save();

            // Fetch the latest room from DB and map to DTO
            var savedRoom = _roomRepository.GetById(room.RoomId);
            if (savedRoom == null)
                return NotFound();
            var resultDto = new RoomDto
            {
                Id = savedRoom.RoomId,
                RoomNumber = savedRoom.RoomNumber,
                Type = savedRoom.RoomType,
                Status = savedRoom.Status,
                Price = savedRoom.Rate
            };

            // Send notification email after successful room creation (if needed)
            // Example:
            // await _emailService.SendEmailAsync("admin@hotelsys.com", "Room Created", $"Room {savedRoom.RoomNumber} has been created.");

            return CreatedAtAction(nameof(GetById), new { id = savedRoom.RoomId }, resultDto);
        }

        [HttpPut("{id}")]
        public ActionResult<RoomDto> Update(int id, [FromBody] RoomDto roomDto)
        {
            if (!_roomRepository.Exists(id))
                return NotFound();

            var errors = RoomValidation.Validate(roomDto);
            if (errors.Count > 0)
                return BadRequest(new { errors });

            var room = _roomRepository.GetById(id);
            if (room == null)
                return NotFound();

            room.RoomNumber = roomDto.RoomNumber;
            room.RoomType = roomDto.Type;
            room.Status = roomDto.Status;
            room.Rate = roomDto.Price;

            _roomRepository.Update(room);
            _roomRepository.Save();

            // Fetch the latest room from DB and map to DTO
            var updatedRoom = _roomRepository.GetById(id);
            if (updatedRoom == null)
                return NotFound();
            var resultDto = new RoomDto
            {
                Id = updatedRoom.RoomId,
                RoomNumber = updatedRoom.RoomNumber,
                Type = updatedRoom.RoomType,
                Status = updatedRoom.Status,
                Price = updatedRoom.Rate
            };

            return Ok(resultDto);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var room = _roomRepository.GetById(id);
            if (room == null)
                return NotFound();

            _roomRepository.Delete(room);
            _roomRepository.Save();

            return NoContent();
        }
    }
}