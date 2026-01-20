using HotelSysAPI.src.Models.DTOs;
using HotelSysAPI.src.Models.Entities;
using HotelSysAPI.src.Repositories.Interfaces;
using HotelSysAPI.src.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelSysAPI.src.Controllers
{
    [Authorize(Roles = "Owner, Manager, Receptionist")]
    [ApiController]
    [Route("api/[controller]")]
    public class BillController : ControllerBase
    {
        private readonly IBillRepository _billRepository;
        private readonly IReservationRepository _reservationRepository;
        private readonly IGuestRepository _guestRepository;
        private readonly EmailService _emailService;

        public BillController(
            IBillRepository billRepository,
            IReservationRepository reservationRepository,
            IGuestRepository guestRepository,
            EmailService emailService)
        {
            _billRepository = billRepository;
            _reservationRepository = reservationRepository;
            _guestRepository = guestRepository;
            _emailService = emailService;
        }

        [HttpGet]
        public ActionResult<IEnumerable<BillDto>> GetAll()
        {
            var bills = _billRepository.GetAll()
                .Select(b => new BillDto
                {
                    Id = b.BillId,
                    ReservationId = b.ReservationId,
                    Amount = b.Price,
                    IssueDate = b.CreatedAt,
                })
                .ToList();

            return Ok(bills);
        }

        [HttpGet("{id}")]
        public ActionResult<BillDto> GetById(int id)
        {
            var bill = _billRepository.GetById(id);
            if (bill == null)
                return NotFound();

            var dto = new BillDto
            {
                Id = bill.BillId,
                ReservationId = bill.ReservationId,
                Amount = bill.Price,
                IssueDate = bill.CreatedAt,
            };
            return Ok(dto);
        }

        [HttpPost]
        public async Task<ActionResult<BillDto>> Create([FromBody] BillDto billDto)
        {
            var reservation = _reservationRepository.GetById(billDto.ReservationId);
            if (reservation == null)
                return BadRequest(new { errors = new[] { "Reservation not found for the given ReservationId." } });

            var bill = new Bill
            {
                BillingNo = Guid.NewGuid().ToString(),
                StayDates = $"{reservation.CheckIn.ToShortDateString()} - {reservation.CheckOut.ToShortDateString()}",
                ReservationId = billDto.ReservationId,
                Price = billDto.Amount,
                CreatedAt = billDto.IssueDate,
                Reservation = reservation
            };

            _billRepository.Add(bill);
            _billRepository.Save();

            // Fetch the latest bill from DB and map to DTO
            var savedBill = _billRepository.GetById(bill.BillId);
            if (savedBill == null)
                return NotFound();
            var resultDto = new BillDto
            {
                Id = savedBill.BillId,
                ReservationId = savedBill.ReservationId,
                Amount = savedBill.Price,
                IssueDate = savedBill.CreatedAt
            };

            // Send bill email notification to guest after successful bill generation
            var guest = _guestRepository.GetById(reservation.GuestId);
            if (guest != null && !string.IsNullOrWhiteSpace(guest.Email))
            {
                var subject = "Your Bill from HotelSys";
                var body = $"Dear {guest.Name},\n\nYour bill for reservation #{reservation.ReservationId} is generated. Amount: {bill.Price:C}.\nThank you for staying with us!";
                await _emailService.SendEmailAsync(guest.Email, subject, body);
            }

            return CreatedAtAction(nameof(GetById), new { id = savedBill.BillId }, resultDto);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<BillDto>> Update(int id, [FromBody] BillDto billDto)
        {
            if (!_billRepository.Exists(id))
                return NotFound();

            var bill = _billRepository.GetById(id);
            if (bill == null)
                return NotFound();

            var reservation = _reservationRepository.GetById(billDto.ReservationId);
            if (reservation == null)
                return BadRequest(new { errors = new[] { "Reservation not found for the given ReservationId." } });

            bill.ReservationId = billDto.ReservationId;
            bill.Price = billDto.Amount;
            bill.CreatedAt = billDto.IssueDate;
            bill.Reservation = reservation;

            _billRepository.Update(bill);
            _billRepository.Save();

            // Send bill update email to guest
            var guest = _guestRepository.GetById(reservation.GuestId);
            if (guest != null && !string.IsNullOrWhiteSpace(guest.Email))
            {
                var subject = "Your Bill Has Been Updated";
                var body = $"Dear {guest.Name},\n\nYour bill for reservation #{reservation.ReservationId} has been updated. New amount: {bill.Price:C}.\nThank you!";
                await _emailService.SendEmailAsync(guest.Email, subject, body);
            }

            // Fetch the latest bill from DB and map to DTO
            var updatedBill = _billRepository.GetById(bill.BillId);
            if (updatedBill == null)
                return NotFound();
            var resultDto = new BillDto
            {
                Id = updatedBill.BillId,
                ReservationId = updatedBill.ReservationId,
                Amount = updatedBill.Price,
                IssueDate = updatedBill.CreatedAt
            };

            return Ok(resultDto);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var bill = _billRepository.GetById(id);
            if (bill == null)
                return NotFound();

            var reservation = _reservationRepository.GetById(bill.ReservationId);
            var guest = reservation != null ? _guestRepository.GetById(reservation.GuestId) : null;

            _billRepository.Delete(bill);
            _billRepository.Save();

            // Send bill deletion email to guest
            if (guest != null && !string.IsNullOrWhiteSpace(guest.Email))
            {
                var subject = "Your Bill Has Been Deleted";
                var body = $"Dear {guest.Name},\n\nYour bill for reservation #{bill.ReservationId} has been deleted. If you have questions, please contact us.";
                await _emailService.SendEmailAsync(guest.Email, subject, body);
            }

            return NoContent();
        }
    }
}