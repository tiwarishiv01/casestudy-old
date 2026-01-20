using HotelSysAPI.src.Models.DTOs;
using HotelSysAPI.src.Models.Entities;
using HotelSysAPI.src.Repositories.Interfaces;
using HotelSysAPI.src.Validations;
using HotelSysAPI.src.Utilities;
using HotelSysAPI.src.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelSysAPI.src.Controllers
{
    [Authorize(Roles = "Owner, Manager, Receptionist")]
    [ApiController]
    [Route("api/[controller]")]
    public class ReservationController : ControllerBase
    {
        private readonly IReservationRepository _reservationRepository;
        private readonly IGuestRepository _guestRepository;
        private readonly IRoomRepository _roomRepository;
        private readonly IPaymentRepository _paymentRepository;
        private readonly NotificationService _notificationService;

        public ReservationController(
            IReservationRepository reservationRepository,
            IGuestRepository guestRepository,
            IRoomRepository roomRepository,
            IPaymentRepository paymentRepository,
            NotificationService notificationService)
        {
            _reservationRepository = reservationRepository;
            _guestRepository = guestRepository;
            _roomRepository = roomRepository;
            _paymentRepository = paymentRepository;
            _notificationService = notificationService;
        }

        [HttpGet]
        public ActionResult<IEnumerable<ReservationDto>> GetAll()
        {
            var reservations = _reservationRepository.GetAll().ToList();
            var payments = _paymentRepository.GetAll().ToList();
            var reservationDtos = reservations.Select(r => {
                var latestPayment = payments
                    .Where(p => p.ReservationId == r.ReservationId)
                    .OrderByDescending(p => p.PayTime)
                    .FirstOrDefault();
                return new ReservationDto
                {
                    Id = r.ReservationId,
                    GuestId = r.GuestId,
                    RoomId = r.RoomId,
                    CheckInDate = r.CheckIn,
                    CheckOutDate = r.CheckOut,
                    Status = r.ReservationStatus,
                    PaymentStatus = latestPayment?.Status ?? "Unpaid"
                };
            }).ToList();
            return Ok(reservationDtos);
        }

        [HttpGet("{id}")]
        public ActionResult<ReservationDto> GetById(int id)
        {
            var reservation = _reservationRepository.GetById(id);
            if (reservation == null)
                return NotFound();

            var dto = new ReservationDto
            {
                Id = reservation.ReservationId,
                GuestId = reservation.GuestId,
                RoomId = reservation.RoomId,
                CheckInDate = reservation.CheckIn,
                CheckOutDate = reservation.CheckOut,
                Status = reservation.ReservationStatus
            };
            return Ok(dto);
        }

        [HttpPost]
        public async Task<ActionResult<ReservationDto>> Create([FromBody] ReservationDto reservationDto)
        {
            var errors = ReservationValidation.Validate(reservationDto);
            if (errors.Count > 0)
                return BadRequest(new { errors });

            var guest = _guestRepository.GetById(reservationDto.GuestId);
            var room = _roomRepository.GetById(reservationDto.RoomId);

            if (guest == null)
                return BadRequest(new { errors = new[] { "Guest not found." } });
            if (room == null)
                return BadRequest(new { errors = new[] { "Room not found." } });

            var reservation = new Reservation
            {
                GuestId = reservationDto.GuestId,
                RoomId = reservationDto.RoomId,
                CheckIn = reservationDto.CheckInDate,
                CheckOut = reservationDto.CheckOutDate,
                ReservationStatus = reservationDto.Status,
                Guest = guest,
                Room = room
            };

            _reservationRepository.Add(reservation);
            _reservationRepository.Save();

            // Fetch the latest reservation from DB and map to DTO
            var savedReservation = _reservationRepository.GetById(reservation.ReservationId);
            if (savedReservation == null)
                return NotFound();
            var resultDto = new ReservationDto
            {
                Id = savedReservation.ReservationId,
                GuestId = savedReservation.GuestId,
                RoomId = savedReservation.RoomId,
                CheckInDate = savedReservation.CheckIn,
                CheckOutDate = savedReservation.CheckOut,
                Status = savedReservation.ReservationStatus
            };

            // Send confirmation email
            await _notificationService.SendReservationConfirmationAsync(guest, reservation.ReservationId, reservation.CheckIn, reservation.CheckOut);

            return CreatedAtAction(nameof(GetById), new { id = savedReservation.ReservationId }, resultDto);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ReservationDto>> Update(int id, [FromBody] ReservationDto reservationDto)
        {
            if (!_reservationRepository.Exists(id))
                return NotFound();

            var errors = ReservationValidation.Validate(reservationDto);
            if (errors.Count > 0)
                return BadRequest(new { errors });

            var reservation = _reservationRepository.GetById(id);
            if (reservation == null)
                return NotFound();

            var guest = _guestRepository.GetById(reservationDto.GuestId);
            var room = _roomRepository.GetById(reservationDto.RoomId);

            if (guest == null)
                return BadRequest(new { errors = new[] { "Guest not found." } });
            if (room == null)
                return BadRequest(new { errors = new[] { "Room not found." } });

            reservation.GuestId = reservationDto.GuestId;
            reservation.RoomId = reservationDto.RoomId;
            reservation.CheckIn = reservationDto.CheckInDate;
            reservation.CheckOut = reservationDto.CheckOutDate;
            reservation.ReservationStatus = reservationDto.Status;
            reservation.Guest = guest;
            reservation.Room = room;

            _reservationRepository.Update(reservation);
            _reservationRepository.Save();

            // Fetch the latest reservation from DB and map to DTO
            var updatedReservation = _reservationRepository.GetById(id);
            if (updatedReservation == null)
                return NotFound();
            var resultDto = new ReservationDto
            {
                Id = updatedReservation.ReservationId,
                GuestId = updatedReservation.GuestId,
                RoomId = updatedReservation.RoomId,
                CheckInDate = updatedReservation.CheckIn,
                CheckOutDate = updatedReservation.CheckOut,
                Status = updatedReservation.ReservationStatus
            };

            // Send update email
            await _notificationService.SendReservationUpdateAsync(guest, reservation.ReservationId);

            return Ok(resultDto);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var reservation = _reservationRepository.GetById(id);
            if (reservation == null)
                return NotFound();

            var guest = _guestRepository.GetById(reservation.GuestId);

            _reservationRepository.Delete(reservation);
            _reservationRepository.Save();

            // Send cancellation email
            if (guest != null)
            {
                await _notificationService.SendReservationCancellationAsync(guest, id);
            }

            return NoContent();
        }
    }
}