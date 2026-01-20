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
    public class StaffController : ControllerBase
    {
        private readonly IStaffRepository _staffRepository;
        private readonly IUserRepository _userRepository;

        public StaffController(IStaffRepository staffRepository, IUserRepository userRepository)
        {
            _staffRepository = staffRepository;
            _userRepository = userRepository;
        }

        [HttpGet]
        public ActionResult<IEnumerable<StaffDto>> GetAll()
        {
            var staffList = _staffRepository.GetAll()
                .Select(s => new StaffDto
                {
                    Id = s.StaffId,
                    UserId = s.UserId,
                    Name = s.EmpName,
                    Designation = s.Designation,
                    Email = s.Email,
                    Address = s.EmpAddr
                })
                .ToList();

            return Ok(staffList);
        }

        [HttpGet("{id}")]
        public ActionResult<StaffDto> GetById(int id)
        {
            var staff = _staffRepository.GetById(id);
            if (staff == null)
                return NotFound();

            var dto = new StaffDto
            {
                Id = staff.StaffId,
                UserId = staff.UserId,
                Name = staff.EmpName,
                Designation = staff.Designation,
                Email = staff.Email,
                Address = staff.EmpAddr
            };
            return Ok(dto);
        }

        [HttpPost]
        public ActionResult<StaffDto> Create([FromBody] StaffDto staffDto)
        {
            var errors = StaffValidation.Validate(staffDto);
            if (errors.Count > 0)
                return BadRequest(new { errors });

            // Fetch the User entity using IUserRepository
            var user = _userRepository.GetById(staffDto.UserId);
            if (user == null)
                return BadRequest(new { errors = new[] { "User not found for the given UserId." } });

            var staff = new Staff
            {
                UserId = staffDto.UserId,
                EmpName = staffDto.Name,
                Designation = staffDto.Designation,
                Email = staffDto.Email,
                EmpAddr = staffDto.Address,
                User = user // Set the required navigation property
            };

            _staffRepository.Add(staff);
            _staffRepository.Save();

            // Fetch the latest staff from DB and map to DTO
            var savedStaff = _staffRepository.GetById(staff.StaffId);
            if (savedStaff == null)
                return NotFound();
            var resultDto = new StaffDto
            {
                Id = savedStaff.StaffId,
                UserId = savedStaff.UserId,
                Name = savedStaff.EmpName,
                Designation = savedStaff.Designation,
                Email = savedStaff.Email,
                Address = savedStaff.EmpAddr
            };

            // Send notification email after successful staff creation (if needed)
            // Example:
            // await _emailService.SendEmailAsync(savedStaff.Email, "Welcome to HotelSys Staff", $"Dear {savedStaff.EmpName},\n\nYou have been added as staff. Welcome!");

            return CreatedAtAction(nameof(GetById), new { id = savedStaff.StaffId }, resultDto);
        }

        [HttpPut("{id}")]
        public ActionResult<StaffDto> Update(int id, [FromBody] StaffDto staffDto)
        {
            if (!_staffRepository.Exists(id))
                return NotFound();

            var errors = StaffValidation.Validate(staffDto);
            if (errors.Count > 0)
                return BadRequest(new { errors });

            var staff = _staffRepository.GetById(id);
            if (staff == null)
                return NotFound();

            staff.UserId = staffDto.UserId;
            staff.EmpName = staffDto.Name;
            staff.Designation = staffDto.Designation;
            staff.Email = staffDto.Email;
            staff.EmpAddr = staffDto.Address;

            _staffRepository.Update(staff);
            _staffRepository.Save();

            // Fetch the latest staff from DB and map to DTO
            var updatedStaff = _staffRepository.GetById(id);
            if (updatedStaff == null)
                return NotFound();
            var resultDto = new StaffDto
            {
                Id = updatedStaff.StaffId,
                UserId = updatedStaff.UserId,
                Name = updatedStaff.EmpName,
                Designation = updatedStaff.Designation,
                Email = updatedStaff.Email,
                Address = updatedStaff.EmpAddr
            };

            return Ok(resultDto);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var staff = _staffRepository.GetById(id);
            if (staff == null)
                return NotFound();

            _staffRepository.Delete(staff);
            _staffRepository.Save();

            return NoContent();
        }
    }
}