using HotelSysAPI.src.Models.DTOs;
using System.Collections.Generic;

namespace HotelSysAPI.src.Validations
{
    public static class StaffValidation
    {
        public static List<string> Validate(StaffDto staff)
        {
            var errors = new List<string>();

            if (staff.UserId <= 0)
                errors.Add("UserId is required and must be positive.");

            if (string.IsNullOrWhiteSpace(staff.Name))
                errors.Add("Name is required.");

            if (string.IsNullOrWhiteSpace(staff.Designation))
                errors.Add("Designation is required.");

            if (string.IsNullOrWhiteSpace(staff.Email))
                errors.Add("Email is required.");
            else if (!staff.Email.Contains("@") || !staff.Email.Contains("."))
                errors.Add("Email format is invalid.");

            if (string.IsNullOrWhiteSpace(staff.Address))
                errors.Add("Address is required.");

            return errors;
        }
    }
}