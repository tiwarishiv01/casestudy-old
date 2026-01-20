using HotelSysAPI.src.Models.DTOs;
using System.Collections.Generic;

namespace HotelSysAPI.src.Validations
{
    public static class ReservationValidation
    {
        public static List<string> Validate(ReservationDto reservation)
        {
            var errors = new List<string>();

            if (reservation.GuestId <= 0)
                errors.Add("GuestId is required and must be positive.");

            if (reservation.RoomId <= 0)
                errors.Add("RoomId is required and must be positive.");

            if (reservation.CheckInDate == default)
                errors.Add("Check-in date is required.");

            if (reservation.CheckOutDate == default)
                errors.Add("Check-out date is required.");

            if (reservation.CheckOutDate <= reservation.CheckInDate)
                errors.Add("Check-out date must be after check-in date.");

            if (string.IsNullOrWhiteSpace(reservation.Status))
                errors.Add("Status is required.");

            return errors;
        }
    }
}