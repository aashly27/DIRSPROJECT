/*
PURPOSE:
This is the main entry point of the DIRSProject console application. 
It demonstrates the process of registering, validating, and displaying mappings
between internal DIRS rooms/reservations and external Google rooms/reservations.

The program workflow includes:
   • Registration of object mappings (DIRS and Google).
   • Sample room and reservation creation for both platforms.
   • Validation of room and reservation data to ensure consistency.
   • Validation of uniqueness of room numbers within and across DIRS and Google systems.
   • Validation of reservations (check-in/check-out, number of guests, minimum nights, booking conflicts).
   • Displaying mapped objects in a console.

All validation failures are captured using a custom `ValidationException` with descriptive messages,
while unexpected runtime errors are also caught and reported.

*/

using System;
using System.Collections.Generic;
using DIRSProject.Models.Model;
using DIRSProject.Models.GoogleModel;
using DIRSProject.Utilities;
using DIRSProject.Exceptions;
using DIRSProject.Handler;

namespace DIRSProject
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                // Register Mappings
                // Sets up property mappings between DIRS and Google models.
                RegisterMappings();

                // Prepare Rooms
                // Sample room data for both platforms.
                var dirsRooms = GetDirsRooms();
                var googleRooms = GetGoogleRooms();

                // Validate Rooms
                // Ensure room data is valid and unique within and across platforms.
                foreach (var room in dirsRooms) RoomValidator.Validate(room);
                foreach (var room in googleRooms) RoomValidator.Validate(room);
                RoomValidator.ValidateUniqueRooms(dirsRooms, googleRooms);
                RoomValidator.ValidateUniqueGoogleRooms(googleRooms, dirsRooms);

                // Prepare Reservations
                // Sample reservation data for both platforms.
                var dirsReservations = GetDirsReservations();
                var googleReservations = GetGoogleReservations();

                
                // Validate Reservations
                // Ensures reservations are consistent, do not conflict, and respect rules.
                foreach (var res in dirsReservations)
                    ReservationValidator.ValidateReservation(
                        res, dirsReservations, googleReservations, dirsRooms, googleRooms);

                foreach (var res in googleReservations)
                    ReservationValidator.ValidateReservation(
                        res, dirsReservations, googleReservations, dirsRooms, googleRooms);

                // Display Mappings
                // Print DIRS and Google reservations and rooms.
                ConsolePrinter.PrintMappings(dirsReservations, googleReservations, dirsRooms, googleRooms);
            }
            catch (ValidationException vex)
            {
                // Catch validation-specific errors and display a friendly message.
                Console.WriteLine($"Validation error: {vex.Message}");
            }
            catch (Exception ex)
            {
                // Catch unexpected errors.
                Console.WriteLine($"Unexpected error: {ex.Message}");
            }
        }

       
        // METHOD: RegisterMappings
        // PURPOSE: Registers mapping rules between DIRS and Google objects for property translation.
        
        private static void RegisterMappings()
        {
            // DIRS → Google Reservation mapping
            MapHandler.Register(new MappingProfile(
                typeof(Reservation), typeof(GoogleReservation),
                new Dictionary<string, string>
                {
                    { "Id", "ReservationId" },
                    { "GuestName", "Name" },
                    { "Email", "Email" },
                    { "CheckIn", "StartDate" },
                    { "CheckOut", "EndDate" },
                    { "RoomNumber", "Room" },
                    { "Price", "TotalAmount" },
                    { "NumberOfGuests", "NumberOfGuests" }
                }));

            // Google → DIRS Reservation mapping
            MapHandler.Register(new MappingProfile(
                typeof(GoogleReservation), typeof(Reservation),
                new Dictionary<string, string>
                {
                    { "ReservationId", "Id" },
                    { "Name", "GuestName" },
                    { "Email", "Email" },
                    { "StartDate", "CheckIn" },
                    { "EndDate", "CheckOut" },
                    { "Room", "RoomNumber" },
                    { "TotalAmount", "Price" },
                    { "NumberOfGuests", "NumberOfGuests" }
                }));

            // DIRS → Google Room mapping
            MapHandler.Register(new MappingProfile(
                typeof(Room), typeof(GoogleRoom),
                new Dictionary<string, string>
                {
                    { "RoomNumber", "Room" },
                    { "Capacity", "MaxGuests" },
                    { "PricePerNight", "Rate" }
                }));

            // Google → DIRS Room mapping
            MapHandler.Register(new MappingProfile(
                typeof(GoogleRoom), typeof(Room),
                new Dictionary<string, string>
                {
                    { "Room", "RoomNumber" },
                    { "MaxGuests", "Capacity" },
                    { "Rate", "PricePerNight" }
                }));
        }

        // SAMPLE DATA 

        private static List<Room> GetDirsRooms() => new()
        {
            new Room { RoomNumber = "100", Capacity = 2, PricePerNight = 200.00m},
            new Room { RoomNumber = "101", Capacity = 2, PricePerNight = 150.00m },
            new Room { RoomNumber = "102", Capacity = 3, PricePerNight = 200.00m }
        };

        private static List<GoogleRoom> GetGoogleRooms() => new()
        {
            new GoogleRoom { Room = "200", MaxGuests = 3, Rate = 100.00m },
            new GoogleRoom { Room = "201", MaxGuests = 4, Rate = 400.00m },
            new GoogleRoom { Room = "202", MaxGuests = 2, Rate = 150.00m }

        };

        private static List<Reservation> GetDirsReservations() => new()
        {
            new Reservation
            {
                Id = Guid.NewGuid().ToString(),
                GuestName = "John",
                Email = "john@example.com",
                RoomNumber = "100",
                CheckIn = DateTime.Today.AddDays(45).AddHours(14),   
                CheckOut = DateTime.Today.AddDays(46).AddHours(12),  
                Price = 200.00m,
                NumberOfGuests = 2
            },
            new Reservation
            {
                Id = Guid.NewGuid().ToString(),
                GuestName = "Mary",
                Email = "mary@example.com",
                RoomNumber = "200",
                CheckIn = DateTime.Today.AddDays(43).AddHours(14),
                CheckOut = DateTime.Today.AddDays(47).AddHours(12),
                Price = 100.00m,
                NumberOfGuests = 1
            }
        };

        private static List<GoogleReservation> GetGoogleReservations() => new()
        {
            new GoogleReservation
            {
                ReservationId = Guid.NewGuid().ToString(),
                Name = "Alex",
                Email = "alex@example.com",
                Room = "101",
                StartDate = DateTime.Today.AddDays(3).AddHours(14),
                EndDate = DateTime.Today.AddDays(5).AddHours(11),
                TotalAmount = 150.00m,
                NumberOfGuests = 2
            },
            new GoogleReservation
            {
                ReservationId = Guid.NewGuid().ToString(),
                Name = "Ashly",
                Email = "ashly@example.com",
                Room = "201",
                StartDate = DateTime.Today.AddDays(13).AddHours(14),
                EndDate = DateTime.Today.AddDays(15).AddHours(12),
                TotalAmount = 400.00m,
                NumberOfGuests = 1
            }
        };
    }
}
