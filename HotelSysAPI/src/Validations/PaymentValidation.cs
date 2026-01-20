using HotelSysAPI.src.Models.DTOs;
using System.Collections.Generic;

namespace HotelSysAPI.src.Validations
{
    public static class PaymentValidation
    {
        public static List<string> Validate(PaymentDto payment)
        {
            var errors = new List<string>();

            if (payment.ReservationId <= 0)
                errors.Add("ReservationId is required and must be positive.");

            if (payment.Amount <= 0)
                errors.Add("Amount must be greater than zero.");

            if (payment.PaymentDate == default)
                errors.Add("Payment date is required.");

            if (string.IsNullOrWhiteSpace(payment.Status))
                errors.Add("Status is required.");

            return errors;
        }
    }
}