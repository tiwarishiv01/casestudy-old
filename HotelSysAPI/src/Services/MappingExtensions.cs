using HotelSysAPI.src.Models.DTOs;
using HotelSysAPI.src.Models.Entities;

namespace HotelSysAPI.src.Services
{
    public static class MappingExtensions
    {
        public static PaymentDto ToDto(this Payment payment)
        {
            return new PaymentDto
            {
                Id = payment.PaymentId,
                ReservationId = payment.ReservationId,
                Amount = payment.TotalAmount,
                PaymentDate = payment.PayTime,
                Status = payment.Status
            };
        }

        public static BillDto ToDto(this Bill bill)
        {
            return new BillDto
            {
                Id = bill.BillId,
                ReservationId = bill.ReservationId,
                Amount = bill.Price,
                IssueDate = bill.CreatedAt
            };
        }

        public static GuestDto ToDto(this Guest guest)
        {
            return new GuestDto
            {
                Id = guest.GuestId,
                Name = guest.Name,
                Email = guest.Email,
                Phone = guest.PhNum,
                Address = guest.Address,
                Gender = guest.Gender
            };
        }

        public static RoomDto ToDto(this Room room)
        {
            return new RoomDto
            {
                Id = room.RoomId,
                RoomNumber = room.RoomNumber,
                Type = room.RoomType,
                Price = room.Rate,
                Status = room.Status
            };
        }

        public static Payment ToEntity(this PaymentDto dto, Reservation? reservation = null)
        {
            return new Payment
            {
                PaymentId = dto.Id,
                ReservationId = dto.ReservationId,
                TotalAmount = dto.Amount,
                PayTime = dto.PaymentDate,
                Status = dto.Status,
                Reservation = reservation!
            };
        }
    }
}
