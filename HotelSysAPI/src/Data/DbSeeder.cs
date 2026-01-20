using HotelSysAPI.src.Models.Entities;
using HotelSysAPI.src.Utilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;

namespace HotelSysAPI.src.Data
{
    public static class DbSeeder
    {
        public static void Seed(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<HotelDbContext>();

            // Apply migrations only if not using InMemory database
            if (!context.Database.IsInMemory())
            {
                context.Database.Migrate();
            }
            else
            {
                // For InMemory database, ensure the database is created
                context.Database.EnsureCreated();
            }

            // Seed Users (Owner, Manager, Receptionist)
            if (!context.Users.Any())
            {
                context.Users.AddRange(
                    new User
                    {
                        UserName = "Owner",
                        UserPassword = PasswordHasher.HashPassword("Owner@123"),
                        Role = RoleConstants.Owner,
                        Email = "owner@hotel.com",
                        CreatedAt = DateTime.UtcNow
                    },
                    new User
                    {
                        UserName = "Manager 01",
                        UserPassword = PasswordHasher.HashPassword("Manager@123"),
                        Role = RoleConstants.Manager,
                        Email = "manager01@hotel.com",
                        CreatedAt = DateTime.UtcNow
                    },
                    new User
                    {
                        UserName = "Receptionist 01",
                        UserPassword = PasswordHasher.HashPassword("Receptionist@123"),
                        Role = RoleConstants.Receptionist,
                        Email = "receptionist01@hotel.com",
                        CreatedAt = DateTime.UtcNow
                    }
                );
                context.SaveChanges();
            }

            // Seed Staff
            if (!context.Staff.Any())
            {
                var managerUser = context.Users.FirstOrDefault(u => u.Role == RoleConstants.Manager);
                var receptionistUser = context.Users.FirstOrDefault(u => u.Role == RoleConstants.Receptionist);

                context.Staff.AddRange(
                    new Staff
                    {
                        UserId = managerUser != null ? managerUser.UserId : 0,
                        EmpName = "Manager One",
                        Designation = "Manager",
                        Email = "manager1@example.com",
                        EmpAddr = "Manager Address",
                        User = managerUser!,
                    },
                    new Staff
                    {
                        UserId = receptionistUser != null ? receptionistUser.UserId : 0,
                        EmpName = "Receptionist One",
                        Designation = "Receptionist",
                        Email = "receptionist1@example.com",
                        EmpAddr = "Receptionist Address",
                        User = receptionistUser!,
                    }
                );
                context.SaveChanges();
            }

            // Seed Guests
            if (!context.Guests.Any())
            {
                context.Guests.AddRange(
                    new Guest
                    {
                        Name = "John Doe",
                        Email = "john.doe@example.com",
                        PhNum = "1234567890",
                        Address = "123 Main St",
                        Gender = "Male"
                    },
                    new Guest
                    {
                        Name = "Jane Smith",
                        Email = "jane.smith@example.com",
                        PhNum = "9876543210",
                        Address = "456 Elm St",
                        Gender = "Female"
                    }
                );
                context.SaveChanges();
            }

            // Seed Rooms
            if (!context.Rooms.Any())
            {
                context.Rooms.AddRange(
                    new Room
                    {
                        RoomNumber = "101",
                        RoomType = "Single",
                        Status = "Available",
                        Rate = 1000
                    },
                    new Room
                    {
                        RoomNumber = "102",
                        RoomType = "Double",
                        Status = "Available",
                        Rate = 1500
                    }
                );
                context.SaveChanges();
            }

            // Seed Reservations
            if (!context.Reservations.Any())
            {
                var guest = context.Guests.FirstOrDefault();
                var room = context.Rooms.FirstOrDefault();

                if (guest != null && room != null)
                {
                    context.Reservations.Add(
                        new Reservation
                        {
                            GuestId = guest.GuestId,
                            RoomId = room.RoomId,
                            CheckIn = DateTime.UtcNow.Date,
                            CheckOut = DateTime.UtcNow.Date.AddDays(2),
                            ReservationStatus = "Confirmed",
                            Guest = guest,
                            Room = room
                        }
                    );
                    context.SaveChanges();
                }
            }

            // Seed Payments
            if (!context.Payments.Any())
            {
                var reservation = context.Reservations.FirstOrDefault();
                if (reservation != null)
                {
                    context.Payments.Add(
                        new Payment
                        {
                            ReservationId = reservation.ReservationId,
                            TotalAmount = 2000,
                            PayTime = DateTime.UtcNow,
                            Status = "Completed",
                            Reservation = reservation
                        }
                    );
                    context.SaveChanges();
                }
            }

            // Seed Bills
            if (!context.Bills.Any())
            {
                var reservation = context.Reservations.FirstOrDefault();
                if (reservation != null)
                {
                    context.Bills.Add(
                        new Bill
                        {
                            ReservationId = reservation.ReservationId,
                            BillingNo = "BILL001",
                            StayDates = "2023-10-01 to 2023-10-03",
                            Price = 2000,
                            Taxes = 200,
                            Services = 100,
                            CreatedAt = DateTime.UtcNow,
                            Reservation = reservation
                        }
                    );
                    context.SaveChanges();
                }
            }

            // Seed Inventory
            if (!context.Inventory.Any())
            {
                context.Inventory.AddRange(
                    new Inventory
                    {
                        ItemName = "Towel",
                        Quantity = 50,
                        UnitPrice = 10,
                        CreatedAt = DateTime.UtcNow
                    },
                    new Inventory
                    {
                        ItemName = "Soap",
                        Quantity = 100,
                        UnitPrice = 5,
                        CreatedAt = DateTime.UtcNow
                    }
                );
                context.SaveChanges();
            }
        }
    }
}