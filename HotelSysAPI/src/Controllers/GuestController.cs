using HotelSysAPI.src.Models.DTOs;
using HotelSysAPI.src.Models.Entities;
using HotelSysAPI.src.Repositories.Interfaces;
using HotelSysAPI.src.Validations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelSysAPI.src.Controllers
{
    [Authorize(Roles = "Owner, Manager, Receptionist")]
    [ApiController]
    [Route("api/[controller]")]
    public class GuestController : ControllerBase
    {
        private readonly IGuestRepository _guestRepository;

        public GuestController(IGuestRepository guestRepository)
        {
            _guestRepository = guestRepository;
        }

        [HttpGet]
        public ActionResult<IEnumerable<GuestDto>> GetAll()
        {
            var guests = _guestRepository.GetAll()
                .Select(g => new GuestDto
                {
                    Id = g.GuestId,
                    Name = g.Name,
                    Email = g.Email,
                    Phone = g.PhNum,
                    Address = g.Address,
                    Gender = g.Gender
                })
                .ToList();

            return Ok(guests);
        }

        [HttpGet("{name}")]
        public ActionResult<GuestDto> GetByName(string name)
        {
            var guest = _guestRepository.GetAll().FirstOrDefault(g => g.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
            if (guest == null)
                return NotFound();

            var dto = new GuestDto
            {
                Id = guest.GuestId,
                Name = guest.Name,
                Email = guest.Email,
                Phone = guest.PhNum,
                Address = guest.Address,
                Gender = guest.Gender
            };
            return Ok(dto);
        }

        [HttpPost]
        public ActionResult<GuestDto> Create([FromBody] GuestDto guestDto)
        {
            var errors = GuestValidation.Validate(guestDto);
            if (errors.Count > 0)
                return BadRequest(new { errors });

            var guest = new Guest
            {
                Name = guestDto.Name,
                Email = guestDto.Email,
                PhNum = guestDto.Phone,
                Address = guestDto.Address,
                Gender = guestDto.Gender
            };

            _guestRepository.Add(guest);
            _guestRepository.Save();

            // Fetch the latest guest from DB and map to DTO
            var savedGuest = _guestRepository.GetById(guest.GuestId);
            if (savedGuest == null)
                return NotFound();
            var resultDto = new GuestDto
            {
                Id = savedGuest.GuestId,
                Name = savedGuest.Name,
                Email = savedGuest.Email,
                Phone = savedGuest.PhNum,
                Address = savedGuest.Address,
                Gender = savedGuest.Gender
            };

            // If EmailService is available, send welcome email here
            // Example:
            // if (!string.IsNullOrWhiteSpace(savedGuest.Email))
            //     await _emailService.SendEmailAsync(savedGuest.Email, "Welcome to HotelSys", $"Dear {savedGuest.Name},\n\nThank you for registering with HotelSys. We look forward to your stay!");

            return CreatedAtAction(nameof(GetByName), new { name = savedGuest.Name }, resultDto);
        }

        [HttpPut("{id}")]
        public ActionResult<GuestDto> Update(int id, [FromBody] GuestDto guestDto)
        {
            if (!_guestRepository.Exists(id))
                return NotFound();

            var errors = GuestValidation.Validate(guestDto);
            if (errors.Count > 0)
                return BadRequest(new { errors });

            var guest = _guestRepository.GetById(id);
            if (guest == null)
                return NotFound();

            guest.Name = guestDto.Name;
            guest.Email = guestDto.Email;
            guest.PhNum = guestDto.Phone;
            guest.Address = guestDto.Address;
            guest.Gender = guestDto.Gender;

            _guestRepository.Update(guest);
            _guestRepository.Save();

            // Fetch the latest guest from DB and map to DTO
            var updatedGuest = _guestRepository.GetById(id);
            if (updatedGuest == null)
                return NotFound();
            var resultDto = new GuestDto
            {
                Id = updatedGuest.GuestId,
                Name = updatedGuest.Name,
                Email = updatedGuest.Email,
                Phone = updatedGuest.PhNum,
                Address = updatedGuest.Address,
                Gender = updatedGuest.Gender
            };

            return Ok(resultDto);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var guest = _guestRepository.GetById(id);
            if (guest == null)
                return NotFound();

            _guestRepository.Delete(guest);
            _guestRepository.Save();

            return NoContent();
        }
    }
}