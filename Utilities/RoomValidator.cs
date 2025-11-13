/*


PURPOSE:
This utility class is responsible for validating room data from both the internal DIRS system
and external Google system. It ensures that each room entry is valid, logically consistent, 
and unique across both platforms.

Specifically, it validates that:
   • Room objects are not null.
   • Room numbers (identifiers) are provided and not empty.
   • Room capacity or max guests is greater than zero.
   • Room price or rate is positive.
   • No duplicate room numbers exist within DIRS or Google systems individually.
   • No room number exists simultaneously in both DIRS and Google systems (cross-platform uniqueness).

This prevents duplicate, invalid, or conflicting room entries and ensures data integrity
between internal and external systems. If any validation rule fails, a custom
`ValidationException` is thrown with a descriptive error message.

USAGE:
- Called whenever a new room is added or updated in DIRS or Google systems.
- Ensures that room data is consistent and prevents conflicts across both platforms.
*/

using System;                       // Provides basic .NET types, e.g., Exception handling.
using System.Collections.Generic;   // Provides List<T> and other collection types.
using System.Linq;                  // Provides LINQ operations for filtering, grouping, and querying collections.
using DIRSProject.Models.Model;     // Provides the DIRS Room model.
using DIRSProject.Models.GoogleModel; // Provides the GoogleRoom model.
using DIRSProject.Exceptions;       // Provides custom ValidationException.

namespace DIRSProject.Utilities
{
    public static class RoomValidator
    {
       /*
        METHOD: Validate(Room)
         PURPOSE:
            Validates a DIRS room object to ensure its properties are correct.
            Checks for null, valid room number, capacity, and positive price.
         PARAMETERS:
            room - the DIRS Room object to validate.
       */

        public static void Validate(Room room)
        {
            ValidateRoomNotNull(room);
            ValidateRoomNumberField(room.RoomNumber, "DIRS");
            ValidateRoomCapacity(room.Capacity, room.RoomNumber, "Capacity");
            ValidateRoomPrice(room.PricePerNight, room.RoomNumber, "PricePerNight");
        }

        /*
         METHOD: Validate(GoogleRoom)
         PURPOSE:
            Validates a GoogleRoom object from the external system.
            Checks for null, valid room number, capacity, and positive rate.
         PARAMETERS:
            room - the GoogleRoom object to validate.
        */
        public static void Validate(GoogleRoom room)
        {
            ValidateRoomNotNull(room);
            ValidateRoomNumberField(room.Room, "Google");
            ValidateRoomCapacity(room.MaxGuests, room.Room, "MaxGuests");
            ValidateRoomPrice(room.Rate, room.Room, "Rate");
        }

        /*
         METHOD: ValidateRoomNotNull
         PURPOSE:
            Ensures that the room object is not null.
         PARAMETERS:
            room - object to check.
        */
        private static void ValidateRoomNotNull(object room)
        {
            if (room == null)
                throw new ValidationException("Room cannot be null.");
        }

        /*
         METHOD: ValidateRoomNumberField
         PURPOSE:
            Ensures the room has a non-empty identifier.
         PARAMETERS:
            roomIdentifier - the room number or name.
            sourceType - "DIRS" or "Google" for the error message context.
        */
        private static void ValidateRoomNumberField(string roomIdentifier, string sourceType)
        {
            if (string.IsNullOrWhiteSpace(roomIdentifier))
                throw new ValidationException($"{sourceType} Room number is required.");
        }

        /*
         METHOD: ValidateRoomCapacity
         PURPOSE:
            Ensures that room capacity or max guests is greater than zero.
         PARAMETERS:
            capacity - capacity of the room.
            roomIdentifier - room number or name.
            fieldName - descriptive field name for error messages.
        */
        private static void ValidateRoomCapacity(int capacity, string roomIdentifier, string fieldName)
        {
            if (capacity <= 0)
                throw new ValidationException($"Room {roomIdentifier}: {fieldName} must be greater than 0.");
        }
        /*
        METHOD: ValidateRoomPrice
        PURPOSE:
            Ensures that the room's price or rate is positive.
         PARAMETERS:
            price - price of the room.
            roomIdentifier - room number or name.
            fieldName - descriptive field name for error messages.
        */
        private static void ValidateRoomPrice(decimal price, string roomIdentifier, string fieldName)
        {
            if (price <= 0)
                throw new ValidationException($"Room {roomIdentifier}: {fieldName} must be greater than 0.");
        }

        /*
         METHOD: ValidateUniqueRooms
         PURPOSE:
            Ensures that DIRS rooms are unique:
              1. No duplicates within DIRS.
              2. No duplicates across Google rooms.
         PARAMETERS:
            dirsRooms - list of DIRS Room objects.
            googleRooms - list of GoogleRoom objects.
        */

        public static void ValidateUniqueRooms(List<Room> dirsRooms, List<GoogleRoom> googleRooms)
        {
            var duplicatesInDirs = dirsRooms
                .GroupBy(r => r.RoomNumber)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToList();

            if (duplicatesInDirs.Count > 0)
                throw new ValidationException($"Duplicate DIRS room numbers found: {string.Join(", ", duplicatesInDirs)}");

            var duplicatesAcrossPlatforms = dirsRooms
                .Where(r => googleRooms.Any(gr => gr.Room == r.RoomNumber))
                .Select(r => r.RoomNumber)
                .ToList();

            if (duplicatesAcrossPlatforms.Count > 0)
                throw new ValidationException($"DIRS room numbers already exist in Google rooms: {string.Join(", ", duplicatesAcrossPlatforms)}");
        }

        /*
         METHOD: ValidateUniqueGoogleRooms
         PURPOSE:
            Ensures that Google rooms are unique:
              1. No duplicates within Google rooms.
              2. No duplicates across DIRS rooms.
         PARAMETERS:
            googleRooms - list of GoogleRoom objects.
            dirsRooms - list of DIRS Room objects.
        */
        public static void ValidateUniqueGoogleRooms(List<GoogleRoom> googleRooms, List<Room> dirsRooms)
        {
            var duplicatesInGoogle = googleRooms
                .GroupBy(r => r.Room)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToList();

            if (duplicatesInGoogle.Count > 0)
                throw new ValidationException($"Duplicate Google room numbers found: {string.Join(", ", duplicatesInGoogle)}");

            var duplicatesAcrossPlatforms = googleRooms
                .Where(gr => dirsRooms.Any(dr => dr.RoomNumber == gr.Room))
                .Select(gr => gr.Room)
                .ToList();

            if (duplicatesAcrossPlatforms.Count > 0)
                throw new ValidationException($"Google room numbers already exist in DIRS rooms: {string.Join(", ", duplicatesAcrossPlatforms)}");
        }
    }
}
