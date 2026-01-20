using HotelSysAPI.src.Models.DTOs;
using System.Collections.Generic;

namespace HotelSysAPI.src.Validations
{
    public static class RoomValidation
    {
        public static List<string> Validate(RoomDto room)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(room.RoomNumber))
                errors.Add("Room number is required.");

            if (string.IsNullOrWhiteSpace(room.Type))
                errors.Add("Room type is required.");

            if (string.IsNullOrWhiteSpace(room.Status))
                errors.Add("Room status is required.");

            if (room.Price < 0)
                errors.Add("Room price must be non-negative.");

            return errors;
        }
    }
}