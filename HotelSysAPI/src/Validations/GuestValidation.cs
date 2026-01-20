using HotelSysAPI.src.Models.DTOs;

namespace HotelSysAPI.src.Validations
{
    public static class GuestValidation
    {
        public static List<string> Validate(GuestDto guest)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(guest.Name))
                errors.Add("Name is required.");

            if (string.IsNullOrWhiteSpace(guest.Email))
                errors.Add("Email is required.");
            else if (!guest.Email.Contains("@") || !guest.Email.Contains("."))
                errors.Add("Email format is invalid.");

            if (string.IsNullOrWhiteSpace(guest.Phone))
                errors.Add("Phone is required.");
            else if (guest.Phone.Length < 7 || guest.Phone.Length > 15)
                errors.Add("Phone number must be between 7 and 15 digits.");

            if (string.IsNullOrWhiteSpace(guest.Address))
                errors.Add("Address is required.");

            return errors;
        }
    }
}