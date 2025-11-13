/*
PROJECT: DIRSProject

PURPOSE:
The ReservationValidator class is responsible for ensuring the integrity and correctness of reservation data 
for both internal DIRS system reservations and external Google-synced reservations.

It ensures that:
    • Reservation objects are not null.
   • Guest names and room numbers are provided.
   • Check-in and check-out times are logically correct.
   • Minimum booking duration is respected (at least one night).
   • Check-in happens after 14:00 (2 PM) and check-out before 12:00 (noon).
   • Number of guests does not exceed the room's capacity.
   • Reservation amounts match the room rate (per night).
   • Rooms exist and are uniquely identified in both DIRS and Google systems.
   • A room cannot be double-booked; Google reservations are validated against DIRS rooms 
     and vice versa to prevent overlapping bookings(a particular date).
   • Emails are properly formatted.
   • Reservations do not conflict with existing bookings in either system.

If any rule is violated, a custom `ValidationException` is thrown.

USAGE:
- Called whenever a new reservation (DIRS or Google) is created or updated.
- Ensures data consistency across internal (DIRS) and external (Google) systems.
*/

using System;                            // Provides core .NET types, such as DateTime and Exception.
using System.Collections.Generic;        // Allows usage of generic lists like List<T>.
using System.Linq;                       // Enables LINQ operations (e.g., Any, FirstOrDefault).
using System.Text.RegularExpressions;    // Allows regex validation for email addresses.
using DIRSProject.Models.Model;          // Access to internal DIRS reservation and room models.
using DIRSProject.Models.GoogleModel;    // Access to external Google reservation and room models.
using DIRSProject.Exceptions;            // Provides the custom ValidationException class.

namespace DIRSProject.Utilities
{
    public static class ReservationValidator
    {
        // DIRS RESERVATION VALIDATION
        /*
         PURPOSE:
         Validates a DIRS Reservation object against multiple business rules:
           - Null checks
           - Guest name and room number
           - Logical check-in/check-out dates
           - Minimum nights
           - Check-in/out timing rules
           - Price and guest counts
           - Room existence
           - Overlapping reservations
         PARAMETERS:
           - res: Reservation object to validate
           - dirsReservations: Existing DIRS reservations
           - googleReservations: Existing Google reservations
           - dirsRooms: DIRS room data
           - googleRooms: Google room data
        */
        public static void ValidateReservation(
            Reservation res,
            List<Reservation> dirsReservations,
            List<GoogleReservation> googleReservations,
            List<Room> dirsRooms,
            List<GoogleRoom> googleRooms)
        {
            ValidateReservationNotNull(res, "DIRS");
            ValidateGuestName(res.GuestName, "DIRS");
            ValidateRoomNumber(res.RoomNumber, res.GuestName, "DIRS");
            ValidateCheckInBeforeCheckOut(res.CheckIn, res.CheckOut, res.GuestName, res.RoomNumber, "DIRS");
            ValidateReservationNights(res.CheckIn, res.CheckOut, res.RoomNumber); 
            ValidateCheckInTime(res.CheckIn, res.GuestName, res.RoomNumber, "DIRS");
            ValidateCheckOutTime(res.CheckOut, res.GuestName, res.RoomNumber, "DIRS");
            ValidateAmountGreaterThanZero(res.Price, res.GuestName, res.RoomNumber, "Price");
            ValidateNumberOfGuestsGreaterThanZero(res.NumberOfGuests, res.GuestName, res.RoomNumber, "DIRS");
            ValidateMaxGuests(res.RoomNumber, res.NumberOfGuests, dirsRooms, googleRooms);
            ValidateReservationAmount(res.RoomNumber, res.Price, dirsRooms, googleRooms);
            ValidateEmail(res.Email, res.GuestName);

            ValidateReservationConflicts(
                res.GuestName,
                res.RoomNumber,
                res.CheckIn,
                res.CheckOut,
                res.Id,
                false,
                dirsRooms,
                googleRooms,
                dirsReservations,
                googleReservations
            );
        }

        // GOOGLE RESERVATION VALIDATION
        /*
         PURPOSE:
         Validates a GoogleReservation object with similar rules to DIRS reservations:
           - Ensures correct guest, room, dates, timing, price, and number of guests
           - Checks for conflicts across all reservations
         PARAMETERS:
           - res: GoogleReservation object
           - dirsReservations: Existing DIRS reservations
           - googleReservations: Existing Google reservations
           - dirsRooms: DIRS room data
           - googleRooms: Google room data
        */
        public static void ValidateReservation(
            GoogleReservation res,
            List<Reservation> dirsReservations,
            List<GoogleReservation> googleReservations,
            List<Room> dirsRooms,
            List<GoogleRoom> googleRooms)
        {
            ValidateReservationNotNull(res, "Google");
            ValidateGuestName(res.Name, "Google");
            ValidateRoomNumber(res.Room, res.Name, "Google");
            ValidateCheckInBeforeCheckOut(res.StartDate, res.EndDate, res.Name, res.Room, "Google");
            ValidateReservationNights(res.StartDate, res.EndDate, res.Room);
            ValidateCheckInTime(res.StartDate, res.Name, res.Room, "Google");
            ValidateCheckOutTime(res.EndDate, res.Name, res.Room, "Google");
            ValidateAmountGreaterThanZero(res.TotalAmount, res.Name, res.Room, "TotalAmount");
            ValidateNumberOfGuestsGreaterThanZero(res.NumberOfGuests, res.Name, res.Room, "Google");
            ValidateMaxGuests(res.Room, res.NumberOfGuests, dirsRooms, googleRooms);
            ValidateReservationAmount(res.Room, res.TotalAmount, dirsRooms, googleRooms);
            ValidateEmail(res.Email, res.Name);

            ValidateReservationConflicts(
                res.Name,
                res.Room,
                res.StartDate,
                res.EndDate,
                res.ReservationId,
                true,
                dirsRooms,
                googleRooms,
                dirsReservations,
                googleReservations
            );
        }

        // COMMON VALIDATION METHODS

        // Check for null reservation object
        private static void ValidateReservationNotNull(object reservation, string reservationType)
        {
            if (reservation == null)
                throw new ValidationException($"{reservationType} reservation cannot be null.");
        }

        // Ensure guest name is provided
        private static void ValidateGuestName(string guestName, string reservationType)
        {
            if (string.IsNullOrWhiteSpace(guestName))
                throw new ValidationException($"Guest name is required for the {reservationType} reservation.");
        }

        // Ensure room number is provided
        private static void ValidateRoomNumber(string roomNumber, string guestName, string reservationType)
        {
            if (string.IsNullOrWhiteSpace(roomNumber))
                throw new ValidationException($"Reservation for {guestName}: Room number is required for {reservationType} reservation.");
        }

        // Check that check-in is before check-out
        private static void ValidateCheckInBeforeCheckOut(DateTime checkIn, DateTime checkOut, string guestName, string roomNumber, string reservationType)
        {
            if (checkIn >= checkOut)
                throw new ValidationException($"Reservation for {guestName} in Room {roomNumber}: Check-in must be before Check-out for {reservationType} reservation.");
        }

        // Check-in after minimum hour (default 14:00)
        private static void ValidateCheckInTime(DateTime checkIn, string guestName, string roomNumber, string reservationType, int minHour = 14)
        {
            if (checkIn.Hour < minHour)
                throw new ValidationException($"Reservation for {guestName} in Room {roomNumber}: Check-in must be after {minHour}:00 for {reservationType} reservation.");
        }

        // Check-out before maximum hour (default 12:00)
        private static void ValidateCheckOutTime(DateTime checkOut, string guestName, string roomNumber, string reservationType, int maxHour = 12)
        {
            if (checkOut.Hour > maxHour)
                throw new ValidationException($"Reservation for {guestName} in Room {roomNumber}: Check-out must be before {maxHour}:00 for {reservationType} reservation.");
        }

        // Ensure amount is positive
        private static void ValidateAmountGreaterThanZero(decimal amount, string guestName, string roomNumber, string amountField)
        {
            if (amount <= 0)
                throw new ValidationException($"Reservation for {guestName} in Room {roomNumber}: {amountField} must be greater than 0.");
        }

        // Ensure number of guests is positive
        private static void ValidateNumberOfGuestsGreaterThanZero(int numberOfGuests, string guestName, string roomNumber, string reservationType)
        {
            if (numberOfGuests <= 0)
                throw new ValidationException($"{reservationType} reservation for {guestName} in Room {roomNumber}: Number of guests must be greater than 0.");
        }

        // Ensure guests do not exceed room capacity
        private static void ValidateMaxGuests(string roomNumber, int numberOfGuests, List<Room> dirsRooms, List<GoogleRoom> googleRooms)
        {
            var dirsRoom = dirsRooms.FirstOrDefault(r => r.RoomNumber == roomNumber);
            if (dirsRoom != null && numberOfGuests > dirsRoom.Capacity)
                throw new ValidationException($"Reservation for room {roomNumber}: Number of guests ({numberOfGuests}) exceeds DIRS room capacity ({dirsRoom.Capacity}).");

            var googleRoom = googleRooms.FirstOrDefault(r => r.Room == roomNumber);
            if (googleRoom != null && numberOfGuests > googleRoom.MaxGuests)
                throw new ValidationException($"Reservation for room {roomNumber}: Number of guests ({numberOfGuests}) exceeds Google room capacity ({googleRoom.MaxGuests}).");
        }

        // Validate that the reservation amount matches room rate
        private static void ValidateReservationAmount(string roomNumber, decimal amount, List<Room> dirsRooms, List<GoogleRoom> googleRooms)
        {
            var dirsRoom = dirsRooms.FirstOrDefault(r => r.RoomNumber == roomNumber);
            if (dirsRoom != null && amount != dirsRoom.PricePerNight)
                throw new ValidationException($"Reservation for room {roomNumber}: Amount ({amount}) does not match DIRS room price ({dirsRoom.PricePerNight}).");

            var googleRoom = googleRooms.FirstOrDefault(r => r.Room == roomNumber);
            if (googleRoom != null && amount != googleRoom.Rate)
                throw new ValidationException($"Reservation for room {roomNumber}: Amount ({amount}) does not match Google room rate ({googleRoom.Rate}).");
        }

        // Validate proper email format
        private static void ValidateEmail(string email, string guestName)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ValidationException($"Reservation for {guestName}: Email is required.");

            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            if (!Regex.IsMatch(email, pattern))
                throw new ValidationException($"Reservation for {guestName}: Email '{email}' is not valid.");
        }

        // Validate that reservation does not overlap with existing bookings(particular date)
        private static void ValidateReservationConflicts(
            string guestName,
            string roomNumber,
            DateTime checkIn,
            DateTime checkOut,
            string reservationId,
            bool isGoogleReservation,
            List<Room> dirsRooms,
            List<GoogleRoom> googleRooms,
            List<Reservation> dirsReservations,
            List<GoogleReservation> googleReservations)
        {
            // Ensure the room exists in either DIRS or Google
            bool roomExists = dirsRooms.Any(r => r.RoomNumber == roomNumber) ||
                              googleRooms.Any(r => r.Room == roomNumber);

            if (!roomExists)
            {
                string source = isGoogleReservation ? "Google reservation" : "Reservation";
                throw new ValidationException($"{source} for {guestName}: Room {roomNumber} does not exist.");
            }

            // Check overlap with DIRS reservations
            foreach (var other in dirsReservations)
            {
                if (other.Id == reservationId) continue;

                bool overlap = other.RoomNumber == roomNumber &&
                               other.CheckOut > checkIn &&
                               other.CheckIn < checkOut;

                if (overlap)
                {
                    string source = isGoogleReservation ? "Google reservation" : "Reservation";
                    throw new ValidationException(
                        $"{source} for {guestName} in Room {roomNumber} conflicts with existing reservation for {other.GuestName} from {other.CheckIn:dd-MM-yyyy HH:mm} to {other.CheckOut:dd-MM-yyyy HH:mm}."
                    );
                }
            }

            // Check overlap with Google reservations
            foreach (var other in googleReservations)
            {
                if (other.ReservationId == reservationId) continue;

                bool overlap = other.Room == roomNumber &&
                               other.EndDate > checkIn &&
                               other.StartDate < checkOut;

                if (overlap)
                {
                    string source = isGoogleReservation ? "Google reservation" : "Reservation";
                    throw new ValidationException(
                        $"{source} for {guestName} in Room {roomNumber} conflicts with Google reservation for {other.Name} from {other.StartDate:dd-MM-yyyy HH:mm} to {other.EndDate:dd-MM-yyyy HH:mm}."
                    );
                }
            }
        }

        // Ensure reservation includes at least one night
        private static void ValidateReservationNights(DateTime checkIn, DateTime checkOut, string roomNumber)
        {
            int nights = (checkOut.Date - checkIn.Date).Days;

            if (nights < 1)
            {
                throw new ValidationException(
                    $"Reservation for room {roomNumber}: Booking must include at least one night."
                );
            }
        }
    }
}
