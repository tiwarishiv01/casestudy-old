namespace HotelSysAPI.src.Constants
{
    public static class ErrorMessages
    {
        public const string ReservationNotFound = "Reservation not found for the given ReservationId.";
        public const string GuestNotFound = "Guest not found for the given GuestId.";
        public const string RoomNotFound = "Room not found for the given RoomId.";
        public const string PaymentNotFound = "Payment not found.";
        public const string BillNotFound = "Bill not found.";
        public const string StaffNotFound = "Staff not found.";
        public const string InventoryItemNotFound = "Inventory item not found.";
        public const string UserNotFound = "User not found.";
        public const string ValidationFailed = "Validation failed. Please check the provided data.";
        public const string UnauthorizedAccess = "You are not authorized to perform this action.";
        public const string InternalServerError = "An internal server error occurred.";
    }

    public static class UserRoles
    {
        public const string Owner = "Owner";
        public const string Manager = "Manager";
        public const string Receptionist = "Receptionist";
        public const string OwnerManagerReceptionist = "Owner, Manager, Receptionist";
        public const string OwnerManager = "Owner, Manager";
    }

    public static class EmailSubjects
    {
        public const string PaymentConfirmation = "Payment Confirmation";
        public const string PaymentUpdated = "Payment Updated";
        public const string PaymentDeleted = "Payment Deleted";
        public const string ReservationConfirmation = "Reservation Confirmation";
        public const string ReservationUpdated = "Reservation Updated";
        public const string ReservationCancelled = "Reservation Cancelled";
        public const string BillGenerated = "Bill Generated";
    }

    public static class ValidationRules
    {
        public const int MinNameLength = 1;
        public const int MaxNameLength = 100;
        public const int MinPhoneLength = 10;
        public const int MaxPhoneLength = 15;
        public const int MinEmailLength = 5;
        public const int MaxEmailLength = 100;
        public const decimal MinPrice = 0;
        public const decimal MaxPrice = decimal.MaxValue;
    }
}
