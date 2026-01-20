using HotelSysAPI.src.Models.Entities;
using HotelSysAPI.src.Utilities;

namespace HotelSysAPI.src.Services
{
    public class NotificationService
    {
        private readonly EmailService _emailService;

        public NotificationService(EmailService emailService)
        {
            _emailService = emailService;
        }

        public async Task SendPaymentConfirmationAsync(Guest guest, decimal amount, int reservationId)
        {
            if (guest == null || string.IsNullOrWhiteSpace(guest.Email))
                return;

            var subject = "Payment Confirmation";
            var body = $"Dear {guest.Name},\n\nYour payment of {amount:C} for reservation #{reservationId} has been received.\nThank you!";
            await _emailService.SendEmailAsync(guest.Email, subject, body);
        }

        public async Task SendPaymentUpdateAsync(Guest guest, decimal amount, int reservationId)
        {
            if (guest == null || string.IsNullOrWhiteSpace(guest.Email))
                return;

            var subject = "Payment Updated";
            var body = $"Dear {guest.Name},\n\nYour payment for reservation #{reservationId} has been updated. New amount: {amount:C}.\nThank you!";
            await _emailService.SendEmailAsync(guest.Email, subject, body);
        }

        public async Task SendPaymentDeletionAsync(Guest guest, int reservationId)
        {
            if (guest == null || string.IsNullOrWhiteSpace(guest.Email))
                return;

            var subject = "Payment Deleted";
            var body = $"Dear {guest.Name},\n\nYour payment for reservation #{reservationId} has been deleted. If you have questions, please contact us.";
            await _emailService.SendEmailAsync(guest.Email, subject, body);
        }

        public async Task SendReservationConfirmationAsync(Guest guest, int reservationId, DateTime checkIn, DateTime checkOut)
        {
            if (guest == null || string.IsNullOrWhiteSpace(guest.Email))
                return;

            var subject = "Reservation Confirmation";
            var body = $"Dear {guest.Name},\n\nYour reservation #{reservationId} has been confirmed.\nCheck-in: {checkIn:yyyy-MM-dd}\nCheck-out: {checkOut:yyyy-MM-dd}\nThank you for choosing us!";
            await _emailService.SendEmailAsync(guest.Email, subject, body);
        }

        public async Task SendReservationUpdateAsync(Guest guest, int reservationId)
        {
            if (guest == null || string.IsNullOrWhiteSpace(guest.Email))
                return;

            var subject = "Reservation Updated";
            var body = $"Dear {guest.Name},\n\nYour reservation #{reservationId} has been updated. Please review the changes.\nThank you!";
            await _emailService.SendEmailAsync(guest.Email, subject, body);
        }

        public async Task SendReservationCancellationAsync(Guest guest, int reservationId)
        {
            if (guest == null || string.IsNullOrWhiteSpace(guest.Email))
                return;

            var subject = "Reservation Cancelled";
            var body = $"Dear {guest.Name},\n\nYour reservation #{reservationId} has been cancelled. If you have questions, please contact us.";
            await _emailService.SendEmailAsync(guest.Email, subject, body);
        }

        public async Task SendBillNotificationAsync(Guest guest, decimal amount, int reservationId)
        {
            if (guest == null || string.IsNullOrWhiteSpace(guest.Email))
                return;

            var subject = "Bill Generated";
            var body = $"Dear {guest.Name},\n\nA bill of {amount:C} has been generated for your reservation #{reservationId}.\nThank you for your stay!";
            await _emailService.SendEmailAsync(guest.Email, subject, body);
        }
    }
}
