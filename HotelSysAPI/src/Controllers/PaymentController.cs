using HotelSysAPI.src.Models.DTOs;
using HotelSysAPI.src.Models.Entities;
using HotelSysAPI.src.Repositories.Interfaces;
using HotelSysAPI.src.Validations;
using HotelSysAPI.src.Services;
using HotelSysAPI.src.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelSysAPI.src.Controllers
{
    [Authorize(Roles = UserRoles.OwnerManagerReceptionist)]
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentRepository _paymentRepository;
        private readonly IReservationRepository _reservationRepository;
        private readonly IGuestRepository _guestRepository;
        private readonly NotificationService _notificationService;

        public PaymentController(
            IPaymentRepository paymentRepository,
            IReservationRepository reservationRepository,
            IGuestRepository guestRepository,
            NotificationService notificationService)
        {
            _paymentRepository = paymentRepository;
            _reservationRepository = reservationRepository;
            _guestRepository = guestRepository;
            _notificationService = notificationService;
        }

        [HttpGet]
        public ActionResult<IEnumerable<PaymentDto>> GetAll()
        {
            var payments = _paymentRepository.GetAll()
                .Select(p => p.ToDto())
                .ToList();

            return Ok(payments);
        }

        [HttpGet("{id}")]
        public ActionResult<PaymentDto> GetById(int id)
        {
            var payment = _paymentRepository.GetById(id);
            if (payment == null)
                return NotFound();

            return Ok(payment.ToDto());
        }

        [HttpPost]
        public async Task<ActionResult<PaymentDto>> Create([FromBody] PaymentDto paymentDto)
        {
            var validationResult = ValidatePaymentDto(paymentDto);
            if (validationResult != null)
                return validationResult;

            var reservation = ValidateReservationExists(paymentDto.ReservationId);
            if (reservation == null)
                return BadRequest(new { errors = new[] { ErrorMessages.ReservationNotFound } });

            var payment = MapDtoToPayment(paymentDto, reservation);

            _paymentRepository.Add(payment);
            _paymentRepository.Save();

            var resultDto = await ProcessPaymentCreationAsync(payment, reservation);
            if (resultDto == null)
                return NotFound();

            return CreatedAtAction(nameof(GetById), new { id = payment.PaymentId }, resultDto);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<PaymentDto>> Update(int id, [FromBody] PaymentDto paymentDto)
        {
            if (!_paymentRepository.Exists(id))
                return NotFound();

            var validationResult = ValidatePaymentDto(paymentDto);
            if (validationResult != null)
                return validationResult;

            var payment = _paymentRepository.GetById(id);
            if (payment == null)
                return NotFound();

            var reservation = ValidateReservationExists(paymentDto.ReservationId);
            if (reservation == null)
                return BadRequest(new { errors = new[] { ErrorMessages.ReservationNotFound } });

            UpdatePaymentFromDto(payment, paymentDto, reservation);

            _paymentRepository.Update(payment);
            _paymentRepository.Save();

            var resultDto = await ProcessPaymentUpdateAsync(payment, reservation);
            if (resultDto == null)
                return NotFound();

            return Ok(resultDto);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var payment = _paymentRepository.GetById(id);
            if (payment == null)
                return NotFound();

            var reservation = _reservationRepository.GetById(payment.ReservationId);
            var guest = reservation != null ? _guestRepository.GetById(reservation.GuestId) : null;

            _paymentRepository.Delete(payment);
            _paymentRepository.Save();

            // Send payment deletion email to guest
            if (guest != null)
            {
                await _notificationService.SendPaymentDeletionAsync(guest, payment.ReservationId);
            }

            return NoContent();
        }

        private BadRequestObjectResult? ValidatePaymentDto(PaymentDto paymentDto)
        {
            var errors = PaymentValidation.Validate(paymentDto);
            return errors.Count > 0 ? BadRequest(new { errors }) : null;
        }

        private Reservation? ValidateReservationExists(int reservationId)
        {
            return _reservationRepository.GetById(reservationId);
        }

        private static Payment MapDtoToPayment(PaymentDto paymentDto, Reservation reservation)
        {
            return new Payment
            {
                ReservationId = paymentDto.ReservationId,
                TotalAmount = paymentDto.Amount,
                PayTime = paymentDto.PaymentDate,
                Status = paymentDto.Status,
                Reservation = reservation
            };
        }

        private static void UpdatePaymentFromDto(Payment payment, PaymentDto paymentDto, Reservation reservation)
        {
            payment.ReservationId = paymentDto.ReservationId;
            payment.TotalAmount = paymentDto.Amount;
            payment.PayTime = paymentDto.PaymentDate;
            payment.Status = paymentDto.Status;
            payment.Reservation = reservation;
        }

        private async Task<PaymentDto?> ProcessPaymentCreationAsync(Payment payment, Reservation reservation)
        {
            var savedPayment = _paymentRepository.GetById(payment.PaymentId);
            if (savedPayment == null)
                return null;
            
            var resultDto = savedPayment.ToDto();

            // Send payment confirmation email to guest after successful payment
            var guest = _guestRepository.GetById(reservation.GuestId);
            if (guest != null)
            {
                await _notificationService.SendPaymentConfirmationAsync(guest, payment.TotalAmount, reservation.ReservationId);
            }

            return resultDto;
        }

        private async Task<PaymentDto?> ProcessPaymentUpdateAsync(Payment payment, Reservation reservation)
        {
            var updatedPayment = _paymentRepository.GetById(payment.PaymentId);
            if (updatedPayment == null)
                return null;
            
            var resultDto = updatedPayment.ToDto();

            // Send payment update email to guest after successful update
            var guest = _guestRepository.GetById(reservation.GuestId);
            if (guest != null)
            {
                await _notificationService.SendPaymentUpdateAsync(guest, payment.TotalAmount, reservation.ReservationId);
            }

            return resultDto;
        }
    }
}