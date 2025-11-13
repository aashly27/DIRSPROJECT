/*

PURPOSE:
This class represents a room in the external Google reservation system. 
It stores essential details about the room, including its unique identifier, 
maximum guest capacity, and rate. 

This class is primarily used for:
   • Validating reservations against room capacity and rate.
   • Mapping or integrating Google room data with internal DIRS rooms.
   • Ensuring consistency and preventing overbooking or pricing errors.

*/

using System;

namespace DIRSProject.Models.GoogleModel
{
    public class GoogleRoom
    {
        /*
         PROPERTY: Room
         TYPE: string
         DESCRIPTION: Number of the Google room.
         USAGE:
            • Used in reservation validation to check if a room exists.
            • Used for mapping between Google rooms and internal DIRS rooms.
        */
        public required string Room { get; set; }
        /*
         PROPERTY: MaxGuests
         TYPE: int
         DESCRIPTION: Maximum number of guests allowed in the room.
         USAGE:
            • Validated against the number of guests in reservations.
            • Helps prevent overbooking .
        */
        public required int MaxGuests { get; set; }

        /*
         PROPERTY: Rate
         TYPE: decimal
         DESCRIPTION: Cost of the room.
         USAGE:
            • Validated against the total amount of reservations.
            • Used in mapping between DIRS and Google systems.
        */
        public required decimal Rate { get; set; }
    }
}
