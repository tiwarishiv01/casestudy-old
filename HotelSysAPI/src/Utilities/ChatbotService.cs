using HotelSysAPI.src.Data;
using HotelSysAPI.src.Models.DTOs;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace HotelSysAPI.src.Utilities
{
    public interface IChatbotService
    {
        Task<ChatResponseDto> ProcessMessageAsync(string message, string? userId = null);
    }

    public class ChatbotService : IChatbotService
    {
        private readonly HotelDbContext _context;
        private readonly ILogger<ChatbotService> _logger;

        public ChatbotService(HotelDbContext context, ILogger<ChatbotService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<ChatResponseDto> ProcessMessageAsync(string message, string? userId = null)
        {
            try
            {
                var normalizedMessage = message.ToLowerInvariant();
                
                // First, try to handle specific entity queries
                var specificResponse = await HandleSpecificEntityQuery(message, normalizedMessage);
                if (!string.IsNullOrEmpty(specificResponse))
                {
                    return new ChatResponseDto
                    {
                        Response = specificResponse,
                        Context = "Specific Query Result",
                        Timestamp = DateTime.UtcNow
                    };
                }

                // Fall back to general context-based responses
                var context = await GetHotelContextAsync();
                var response = await GenerateResponseAsync(normalizedMessage, context);

                return new ChatResponseDto
                {
                    Response = response,
                    Context = "Hotel Management System",
                    Timestamp = DateTime.UtcNow
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing chatbot message: {Message}", message);
                return new ChatResponseDto
                {
                    Response = "I apologize, but I'm experiencing technical difficulties. Please try again later or contact our staff for assistance.",
                    Context = "Error",
                    Timestamp = DateTime.UtcNow
                };
            }
        }

        private async Task<HotelContextDto> GetHotelContextAsync()
        {
            var totalRooms = await _context.Rooms.CountAsync();
            var availableRooms = await _context.Rooms.CountAsync(r => r.Status == "Available");
            var totalGuests = await _context.Guests.CountAsync();
            var activeReservations = await _context.Reservations
                .CountAsync(r => r.CheckIn <= DateTime.Now && r.CheckOut >= DateTime.Now);
            var totalStaff = await _context.Staff.CountAsync();
            var totalRevenue = await _context.Payments.SumAsync(p => p.TotalAmount);
            
            var roomTypes = await _context.Rooms
                .Select(r => r.RoomType)
                .Distinct()
                .ToListAsync();

            return new HotelContextDto
            {
                TotalRooms = totalRooms,
                AvailableRooms = availableRooms,
                TotalGuests = totalGuests,
                ActiveReservations = activeReservations,
                TotalStaff = totalStaff,
                TotalRevenue = totalRevenue,
                RoomTypes = roomTypes,
                AvailableServices = new List<string> { "Room Service", "Housekeeping", "Concierge", "Laundry" }
            };
        }

        private async Task<string> HandleSpecificEntityQuery(string originalMessage, string normalizedMessage)
        {
            try
            {
                // Room-specific queries (e.g., "Room 101", "Tell me about room 205")
                var roomMatch = System.Text.RegularExpressions.Regex.Match(originalMessage, @"room\s*(\d+|[a-zA-Z]\d+)", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                if (roomMatch.Success)
                {
                    var roomNumber = roomMatch.Groups[1].Value;
                    return await GetRoomDetails(roomNumber);
                }

                // Guest-specific queries (e.g., "Guest John Smith", "Tell me about guest ID 123")
                var guestIdMatch = System.Text.RegularExpressions.Regex.Match(originalMessage, @"guest\s*(?:id\s*)?(\d+)", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                if (guestIdMatch.Success)
                {
                    var guestId = int.Parse(guestIdMatch.Groups[1].Value);
                    return await GetGuestDetails(guestId);
                }

                // Reservation-specific queries (e.g., "Reservation 456", "Booking ID 789")
                var reservationMatch = System.Text.RegularExpressions.Regex.Match(originalMessage, @"(?:reservation|booking)\s*(?:id\s*)?(\d+)", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                if (reservationMatch.Success)
                {
                    var reservationId = int.Parse(reservationMatch.Groups[1].Value);
                    return await GetReservationDetails(reservationId);
                }

                // Staff-specific queries (e.g., "Staff ID 123", "Employee 456")
                var staffMatch = System.Text.RegularExpressions.Regex.Match(originalMessage, @"(?:staff|employee)\s*(?:id\s*)?(\d+)", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                if (staffMatch.Success)
                {
                    var staffId = int.Parse(staffMatch.Groups[1].Value);
                    return await GetStaffDetails(staffId);
                }

                // Payment-specific queries (e.g., "Payment 789", "Transaction 456")
                var paymentMatch = System.Text.RegularExpressions.Regex.Match(originalMessage, @"(?:payment|transaction)\s*(?:id\s*)?(\d+)", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                if (paymentMatch.Success)
                {
                    var paymentId = int.Parse(paymentMatch.Groups[1].Value);
                    return await GetPaymentDetails(paymentId);
                }

                return string.Empty;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error handling specific entity query: {Message}", originalMessage);
                return string.Empty;
            }
        }

        private Task<string> GenerateResponseAsync(string message, HotelContextDto context)
        {
            // Room-related queries
            if (message.Contains("room") || message.Contains("accommodation"))
            {
                if (message.Contains("available") || message.Contains("vacancy"))
                {
                    return Task.FromResult($"We currently have {context.AvailableRooms} rooms available out of {context.TotalRooms} total rooms. " +
                           $"Our room types include: {string.Join(", ", context.RoomTypes)}. " +
                           "Would you like me to help you find a specific type of room?");
                }
                
                if (message.Contains("types") || message.Contains("kind"))
                {
                    return Task.FromResult($"We offer the following room types: {string.Join(", ", context.RoomTypes)}. " +
                           "Each room type has different amenities and pricing. Would you like details about a specific room type?");
                }

                if (message.Contains("book") || message.Contains("reserve"))
                {
                    return Task.FromResult("To make a reservation, please provide your check-in and check-out dates, preferred room type, and number of guests. " +
                           "You can also visit our reservation desk or call our front office for assistance.");
                }

                return Task.FromResult($"We have {context.TotalRooms} rooms in total with {context.AvailableRooms} currently available. " +
                       $"Our room types include: {string.Join(", ", context.RoomTypes)}. " +
                       "How can I assist you with room-related queries?");
            }

            // Guest and reservation queries
            if (message.Contains("guest") || message.Contains("reservation") || message.Contains("booking"))
            {
                if (message.Contains("check") && (message.Contains("in") || message.Contains("out")))
                {
                    return Task.FromResult("For check-in and check-out procedures, please visit our front desk with a valid ID. " +
                           "Check-in time is typically 3:00 PM and check-out is 11:00 AM. " +
                           "Early check-in or late check-out may be available upon request.");
                }

                return Task.FromResult($"We currently have {context.TotalGuests} registered guests and {context.ActiveReservations} active reservations. " +
                       "For reservation assistance, please contact our front desk or use our online booking system.");
            }

            // Staff and service queries
            if (message.Contains("staff") || message.Contains("service") || message.Contains("help"))
            {
                if (message.Contains("contact") || message.Contains("reach"))
                {
                    return Task.FromResult("Our staff is available 24/7 to assist you. You can reach us through the front desk, " +
                           "room service phone, or by visiting the lobby. For emergencies, please dial the emergency number.");
                }

                return Task.FromResult($"Our hotel has {context.TotalStaff} dedicated staff members ready to serve you. " +
                       $"Available services include: {string.Join(", ", context.AvailableServices)}. " +
                       "How can our team assist you today?");
            }

            // Payment and billing queries
            if (message.Contains("payment") || message.Contains("bill") || message.Contains("cost") || message.Contains("price"))
            {
                return Task.FromResult("We accept various payment methods including cash, credit cards, and digital payments. " +
                       "Bills are typically settled at check-out, but you can also request interim billing. " +
                       "For specific pricing information, please contact our front desk.");
            }

            // Amenities and facilities
            if (message.Contains("amenities") || message.Contains("facilities") || message.Contains("feature"))
            {
                return Task.FromResult($"Our hotel offers various amenities and services including: {string.Join(", ", context.AvailableServices)}. " +
                       "We also have different room types with varying features. " +
                       "Would you like information about specific amenities?");
            }

            // General hotel information
            if (message.Contains("hotel") || message.Contains("information") || message.Contains("about"))
            {
                return Task.FromResult($"Welcome to our hotel! We have {context.TotalRooms} rooms of various types, " +
                       $"with {context.AvailableRooms} currently available. " +
                       $"Our dedicated team of {context.TotalStaff} staff members is here to ensure your comfort. " +
                       "How can I assist you with your stay?");
            }

            // Greeting responses
            if (message.Contains("hello") || message.Contains("hi") || message.Contains("good"))
            {
                return Task.FromResult("Hello! Welcome to our hotel management system. I'm here to help you with information about " +
                       "rooms, reservations, services, and general hotel inquiries. How may I assist you today?");
            }

            // Default response with context
            return Task.FromResult("I'm here to help you with hotel-related inquiries including room availability, reservations, " +
                   "services, billing, and general information about our hotel. " +
                   $"Currently, we have {context.AvailableRooms} rooms available out of {context.TotalRooms}. " +
                   "Could you please be more specific about what you'd like to know?");
        }

        private async Task<string> GetRoomDetails(string roomNumber)
        {
            try
            {
                var room = await _context.Rooms
                    .Include(r => r.Reservations)
                        .ThenInclude(res => res.Guest)
                    .FirstOrDefaultAsync(r => r.RoomNumber == roomNumber);

                if (room == null)
                {
                    return $"I couldn't find any room with number '{roomNumber}'. Please check the room number and try again.";
                }

                var currentReservation = room.Reservations
                    .FirstOrDefault(r => r.CheckIn <= DateTime.Now && r.CheckOut >= DateTime.Now);

                var upcomingReservations = room.Reservations
                    .Where(r => r.CheckIn > DateTime.Now)
                    .OrderBy(r => r.CheckIn)
                    .Take(3)
                    .ToList();

                var response = $"🏨 Room {room.RoomNumber} Details:\n\n";
                response += $"• Type: {room.RoomType}\n";
                response += $"• Status: {room.Status}\n";
                response += $"• Rate: ${room.Rate:F2} per night\n";
                response += $"• Created: {room.CreatedAt:MMM dd, yyyy}\n\n";

                if (currentReservation != null)
                {
                    response += $"🏃 Current Occupancy:\n";
                    response += $"• Guest: {currentReservation.Guest.Name}\n";
                    response += $"• Check-in: {currentReservation.CheckIn:MMM dd, yyyy}\n";
                    response += $"• Check-out: {currentReservation.CheckOut:MMM dd, yyyy}\n";
                    response += $"• Guests: {currentReservation.Adults} adults, {currentReservation.Children} children\n";
                    response += $"• Status: {currentReservation.ReservationStatus}\n\n";
                }
                else
                {
                    response += $"✅ Room is currently {room.Status.ToLower()}\n\n";
                }

                if (upcomingReservations.Count > 0)
                {
                    response += $"📅 Upcoming Reservations:\n";
                    foreach (var reservation in upcomingReservations)
                    {
                        response += $"• {reservation.CheckIn:MMM dd} - {reservation.CheckOut:MMM dd}: {reservation.Guest.Name}\n";
                    }
                }
                else
                {
                    response += $"📅 No upcoming reservations\n";
                }

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting room details for room: {RoomNumber}", roomNumber);
                return $"I encountered an error while retrieving details for room {roomNumber}. Please try again later.";
            }
        }

        private async Task<string> GetGuestDetails(int guestId)
        {
            try
            {
                var guest = await _context.Guests
                    .Include(g => g.Reservations)
                        .ThenInclude(r => r.Room)
                    .Include(g => g.Reservations)
                        .ThenInclude(r => r.Payments)
                    .FirstOrDefaultAsync(g => g.GuestId == guestId);

                if (guest == null)
                {
                    return $"I couldn't find any guest with ID {guestId}. Please check the guest ID and try again.";
                }

                var activeReservations = guest.Reservations
                    .Where(r => r.CheckIn <= DateTime.Now && r.CheckOut >= DateTime.Now)
                    .ToList();

                var pastReservations = guest.Reservations
                    .Where(r => r.CheckOut < DateTime.Now)
                    .OrderByDescending(r => r.CheckOut)
                    .Take(3)
                    .ToList();

                var upcomingReservations = guest.Reservations
                    .Where(r => r.CheckIn > DateTime.Now)
                    .OrderBy(r => r.CheckIn)
                    .ToList();

                var totalSpent = guest.Reservations
                    .SelectMany(r => r.Payments)
                    .Sum(p => p.TotalAmount);

                var response = $"👤 Guest Details (ID: {guest.GuestId}):\n\n";
                response += $"• Name: {guest.Name}\n";
                response += $"• Email: {guest.Email}\n";
                response += $"• Phone: {guest.PhNum}\n";
                response += $"• Address: {guest.Address}\n";
                response += $"• Gender: {guest.Gender}\n";
                response += $"• Member Since: {guest.CreatedAt:MMM dd, yyyy}\n";
                response += $"• Total Spent: ${totalSpent:F2}\n";
                response += $"• Total Reservations: {guest.Reservations.Count}\n\n";

                if (activeReservations.Count > 0)
                {
                    response += $"🏨 Current Stay:\n";
                    foreach (var reservation in activeReservations)
                    {
                        response += $"• Room: {reservation.Room.RoomNumber} ({reservation.Room.RoomType})\n";
                        response += $"• Check-in: {reservation.CheckIn:MMM dd, yyyy}\n";
                        response += $"• Check-out: {reservation.CheckOut:MMM dd, yyyy}\n";
                        response += $"• Status: {reservation.ReservationStatus}\n";
                    }
                    response += "\n";
                }

                if (upcomingReservations.Count > 0)
                {
                    response += $"📅 Upcoming Reservations:\n";
                    foreach (var reservation in upcomingReservations)
                    {
                        response += $"• {reservation.CheckIn:MMM dd} - {reservation.CheckOut:MMM dd}: Room {reservation.Room.RoomNumber}\n";
                    }
                    response += "\n";
                }

                if (pastReservations.Count > 0)
                {
                    response += $"📋 Recent Past Stays:\n";
                    foreach (var reservation in pastReservations)
                    {
                        response += $"• {reservation.CheckIn:MMM dd} - {reservation.CheckOut:MMM dd}: Room {reservation.Room.RoomNumber}\n";
                    }
                }

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting guest details for guest ID: {GuestId}", guestId);
                return $"I encountered an error while retrieving details for guest ID {guestId}. Please try again later.";
            }
        }

        private async Task<string> GetReservationDetails(int reservationId)
        {
            try
            {
                var reservation = await _context.Reservations
                    .Include(r => r.Guest)
                    .Include(r => r.Room)
                    .Include(r => r.Payments)
                    .Include(r => r.Bills)
                    .FirstOrDefaultAsync(r => r.ReservationId == reservationId);

                if (reservation == null)
                {
                    return $"I couldn't find any reservation with ID {reservationId}. Please check the reservation ID and try again.";
                }

                var totalPaid = reservation.Payments.Sum(p => p.TotalAmount);
                var totalBilled = reservation.Bills.Sum(b => b.Price + b.Taxes + b.Services);
                var remainingBalance = totalBilled - totalPaid;

                var response = $"📋 Reservation Details (ID: {reservation.ReservationId}):\n\n";
                response += $"• Guest: {reservation.Guest.Name}\n";
                response += $"• Room: {reservation.Room.RoomNumber} ({reservation.Room.RoomType})\n";
                response += $"• Check-in: {reservation.CheckIn:MMM dd, yyyy HH:mm}\n";
                response += $"• Check-out: {reservation.CheckOut:MMM dd, yyyy HH:mm}\n";
                response += $"• Duration: {reservation.Nights} nights\n";
                response += $"• Guests: {reservation.Adults} adults, {reservation.Children} children\n";
                response += $"• Status: {reservation.ReservationStatus}\n";
                response += $"• Created: {reservation.CreatedAt:MMM dd, yyyy}\n\n";

                response += $"💰 Financial Summary:\n";
                response += $"• Total Billed: ${totalBilled:F2}\n";
                response += $"• Total Paid: ${totalPaid:F2}\n";
                response += $"• Balance: ${remainingBalance:F2}\n\n";

                if (reservation.Payments.Count > 0)
                {
                    response += $"💳 Payment History:\n";
                    foreach (var payment in reservation.Payments.OrderByDescending(p => p.PayTime))
                    {
                        response += $"• {payment.PayTime:MMM dd, yyyy}: ${payment.TotalAmount:F2} ({payment.Status})\n";
                    }
                    response += "\n";
                }

                // Check if guest is currently checked in
                var isCurrentlyStaying = reservation.CheckIn <= DateTime.Now && reservation.CheckOut >= DateTime.Now;
                if (isCurrentlyStaying)
                {
                    var daysRemaining = (reservation.CheckOut - DateTime.Now).Days;
                    response += $"🏨 Current Status: Guest is currently checked in ({daysRemaining} days remaining)\n";
                }
                else if (reservation.CheckIn > DateTime.Now)
                {
                    var daysUntilArrival = (reservation.CheckIn - DateTime.Now).Days;
                    response += $"📅 Upcoming: Guest arrives in {daysUntilArrival} days\n";
                }
                else
                {
                    response += $"✅ Completed: Stay ended on {reservation.CheckOut:MMM dd, yyyy}\n";
                }

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting reservation details for reservation ID: {ReservationId}", reservationId);
                return $"I encountered an error while retrieving details for reservation ID {reservationId}. Please try again later.";
            }
        }

        private async Task<string> GetStaffDetails(int staffId)
        {
            try
            {
                var staff = await _context.Staff
                    .Include(s => s.User)
                    .FirstOrDefaultAsync(s => s.StaffId == staffId);

                if (staff == null)
                {
                    return $"I couldn't find any staff member with ID {staffId}. Please check the staff ID and try again.";
                }

                var response = $"👨‍💼 Staff Details (ID: {staff.StaffId}):\n\n";
                response += $"• Name: {staff.EmpName}\n";
                response += $"• Position: {staff.Designation}\n";
                response += $"• Age: {staff.Age}\n";
                response += $"• Address: {staff.EmpAddr}\n";
                response += $"• Email: {staff.Email}\n";
                response += $"• Salary: ${staff.Salary:F2}\n";

                if (staff.User != null)
                {
                    response += $"• System User: {staff.User.UserName}\n";
                    response += $"• User Role: {staff.User.Role}\n";
                }

                response += $"• Created: {staff.CreatedAt:MMM dd, yyyy}\n";

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting staff details for staff ID: {StaffId}", staffId);
                return $"I encountered an error while retrieving details for staff ID {staffId}. Please try again later.";
            }
        }

        private async Task<string> GetPaymentDetails(int paymentId)
        {
            try
            {
                var payment = await _context.Payments
                    .Include(p => p.Reservation)
                        .ThenInclude(r => r.Guest)
                    .Include(p => p.Reservation)
                        .ThenInclude(r => r.Room)
                    .FirstOrDefaultAsync(p => p.PaymentId == paymentId);

                if (payment == null)
                {
                    return $"I couldn't find any payment with ID {paymentId}. Please check the payment ID and try again.";
                }

                var response = $"💳 Payment Details (ID: {payment.PaymentId}):\n\n";
                response += $"• Amount: ${payment.TotalAmount:F2}\n";
                response += $"• Status: {payment.Status}\n";
                response += $"• Payment Date: {payment.PayTime:MMM dd, yyyy HH:mm}\n";
                response += $"• Created: {payment.CreatedAt:MMM dd, yyyy}\n\n";

                response += $"📋 Related Reservation:\n";
                response += $"• Reservation ID: {payment.Reservation.ReservationId}\n";
                response += $"• Guest: {payment.Reservation.Guest.Name}\n";
                response += $"• Room: {payment.Reservation.Room.RoomNumber} ({payment.Reservation.Room.RoomType})\n";
                response += $"• Stay Period: {payment.Reservation.CheckIn:MMM dd} - {payment.Reservation.CheckOut:MMM dd, yyyy}\n";

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting payment details for payment ID: {PaymentId}", paymentId);
                return $"I encountered an error while retrieving details for payment ID {paymentId}. Please try again later.";
            }
        }
    }
}
