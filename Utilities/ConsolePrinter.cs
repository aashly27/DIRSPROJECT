/*
        PURPOSE:
        This utility class provides methods to print DIRS and Google reservations and room data.
        It also demonstrates the mapping between internal DIRS models and external Google models.

        USAGE:
        - Used to display DIRS → Google reservations and rooms.
        - Used to display Google → DIRS reservations and rooms.
        - Supports mapping via MapHandler and prints both the original and mapped objects.
    */

using System;  // Provides core .NET functionalities, including Console output, DateTime, etc.
using System.Collections.Generic;  // Enables use of generic collections like List<T>.
using DIRSProject.Models.Model;  // Imports internal DIRS models, e.g., Reservation, Room.
using DIRSProject.Models.GoogleModel;  // Imports external Google models, e.g., GoogleReservation, GoogleRoom.
using DIRSProject.Handler;  // Imports mapping handler for object-to-object mapping.

namespace DIRSProject.Utilities
{
    
    public static class ConsolePrinter
    {
        /*
            METHOD: PrintMappings
            PURPOSE:
            Iterates through all reservations and rooms from both DIRS and Google,
            prints their details, and shows the mapped counterpart for each object.

            PARAMETERS:
            dirsReservations: List of DIRS Reservation objects.
            googleReservations: List of GoogleReservation objects.
            dirsRooms: List of DIRS Room objects.
            googleRooms: List of GoogleRoom objects.

            OUTPUT:
            Console output showing original and mapped objects in a readable format.
        */
        public static void PrintMappings(
            List<Reservation> dirsReservations,
            List<GoogleReservation> googleReservations,
            List<Room> dirsRooms,
            List<GoogleRoom> googleRooms)
        {
            // DIRS → Google Reservations
            Console.WriteLine("               DIRS → Google Reservations\n");
            foreach (Reservation res in dirsReservations)
            {
                DisplayDirsReservation(res);  // Print original DIRS reservation
                Console.WriteLine("\nMapped to:");

                object mapped = MapHandler.Map(
                    res,
                    "DIRSProject.Models.Model.Reservation",
                    "DIRSProject.Models.GoogleModel.GoogleReservation"
                );

                GoogleReservation googleRes = (GoogleReservation)mapped;
                DisplayGoogleReservation(googleRes);  // Print mapped Google reservation
                Console.WriteLine();
            }

            // Google → DIRS Reservations
            Console.WriteLine("               Google → DIRS Reservations \n");
            foreach (GoogleReservation res in googleReservations)
            {
                DisplayGoogleReservation(res);  // Print original Google reservation
                Console.WriteLine("\nMapped to:");

                object mapped = MapHandler.Map(
                    res,
                    "DIRSProject.Models.GoogleModel.GoogleReservation",
                    "DIRSProject.Models.Model.Reservation"
                );

                Reservation dirsRes = (Reservation)mapped;
                DisplayDirsReservation(dirsRes);  // Print mapped DIRS reservation
                Console.WriteLine();
            }

            // DIRS → Google Rooms
            Console.WriteLine("               DIRS → Google Rooms\n");
            foreach (Room room in dirsRooms)
            {
                DisplayRoom(room, "DIRS Room");  // Print original DIRS room
                Console.WriteLine("Mapped to:");

                object mapped = MapHandler.Map(
                    room,
                    "DIRSProject.Models.Model.Room",
                    "DIRSProject.Models.GoogleModel.GoogleRoom"
                );

                GoogleRoom googleRoom = (GoogleRoom)mapped;
                DisplayGoogleRoom(googleRoom);  // Print mapped Google room
                Console.WriteLine();
            }

            // Google → DIRS Rooms
            Console.WriteLine("               Google → DIRS Rooms\n");
            foreach (GoogleRoom room in googleRooms)
            {
                DisplayGoogleRoom(room, "Google Room");  // Print original Google room
                Console.WriteLine("Mapped to:");

                object mapped = MapHandler.Map(
                    room,
                    "DIRSProject.Models.GoogleModel.GoogleRoom",
                    "DIRSProject.Models.Model.Room"
                );

                Room dirsRoom = (Room)mapped;
                DisplayRoom(dirsRoom, "DIRS Room");  // Print mapped DIRS room
            }
        }

        /*
            METHOD: DisplayDirsReservation
            PURPOSE:
            Prints the details of a DIRS Reservation object to the console.
            Also calculates the total price based on price per night and number of nights.

            PARAMETERS:
            res: DIRS Reservation object to display.
            title: Optional string for a custom title in the output.
        */
        public static void DisplayDirsReservation(Reservation res, string title = "DIRS Reservation")
        {
            Console.WriteLine(title);
            Console.WriteLine("Id: " + res.Id);
            Console.WriteLine("Guest Name: " + res.GuestName);
            Console.WriteLine("Email: " + res.Email);
            Console.WriteLine("Check-In: " + res.CheckIn.ToString("dd-MM-yyyy HH:mm:ss"));
            Console.WriteLine("Check-Out: " + res.CheckOut.ToString("dd-MM-yyyy HH:mm:ss"));
            Console.WriteLine("Room Number: " + res.RoomNumber);

            int nights = (res.CheckOut.Date - res.CheckIn.Date).Days;  // Calculate number of nights

            Console.WriteLine("Price: " + res.Price.ToString("F2"));
            Console.WriteLine($"Total Price: {res.Price * nights:F2} ({nights} nights)");
            Console.WriteLine("Number of Guests: " + res.NumberOfGuests);
            Console.WriteLine();
        }

        /*
            METHOD: DisplayGoogleReservation
            PURPOSE:
            Prints the details of a GoogleReservation object to the console.
            Calculates total amount based on per-night amount and number of nights.

            PARAMETERS:
            res: GoogleReservation object to display.
            title: Optional string for a custom title in the output.
        */
        public static void DisplayGoogleReservation(GoogleReservation res, string title = "Google Reservation")
        {
            Console.WriteLine(title);
            Console.WriteLine("Reservation Id: " + res.ReservationId);
            Console.WriteLine("Name: " + res.Name);
            Console.WriteLine("Email: " + res.Email);
            Console.WriteLine("Start Date: " + res.StartDate.ToString("dd-MM-yyyy HH:mm:ss"));
            Console.WriteLine("End Date: " + res.EndDate.ToString("dd-MM-yyyy HH:mm:ss"));
            Console.WriteLine("Room: " + res.Room);

            int nights = (res.EndDate.Date - res.StartDate.Date).Days;

            Console.WriteLine("Amount: " + res.TotalAmount.ToString("F2"));
            Console.WriteLine("Total Amount: " + (res.TotalAmount * nights).ToString("F2") + $" ({nights} nights)");
            Console.WriteLine("Number of Guests: " + res.NumberOfGuests);
            Console.WriteLine();
        }

        /*
            METHOD: DisplayRoom
            PURPOSE:
            Prints the details of a DIRS Room object .

            PARAMETERS:
            room: DIRS Room object to display.
            title: Optional string for a custom title in the output.
        */
        public static void DisplayRoom(Room room, string title = "DIRS Room")
        {
            Console.WriteLine(title);
            Console.WriteLine("Room Number: " + room.RoomNumber);
            Console.WriteLine("Capacity: " + room.Capacity);
            Console.WriteLine("Price per Night: " + room.PricePerNight.ToString("F2"));
            Console.WriteLine();
        }

        /*
            METHOD: DisplayGoogleRoom
            PURPOSE:
            Prints the details of a GoogleRoom object..

            PARAMETERS:
            room: GoogleRoom object to display.
            title: Optional string for a custom title in the output.
        */
        public static void DisplayGoogleRoom(GoogleRoom room, string title = "Google Room")
        {
            Console.WriteLine(title);
            Console.WriteLine("Room: " + room.Room);
            Console.WriteLine("Max Guests: " + room.MaxGuests);
            Console.WriteLine("Rate: " + room.Rate.ToString("F2"));
            Console.WriteLine();
        }
    }
}
