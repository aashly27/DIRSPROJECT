/*
PURPOSE:
This class represents a room in the internal DIRS system. 
It contains all necessary room details used for reservations, validation, and pricing calculations.

USAGE:
- Used in reservation validation to check room existence, capacity, and price.
- Used in mapping, reporting, and pricing calculations.
- Helps maintain consistency between internal room data and external Google room data.

*/

using System;  

namespace DIRSProject.Models.Model
{
    public class Room
    {
        /*
        PROPERTY: RoomNumber
        TYPE: string
        PURPOSE:
           - Unique number for the room.
           - Used to link reservations to a specific room.
        DESCRIPTION:
           - Required for all reservations and validation checks.
        */
        public required string RoomNumber { get; set; }

        /*
        PROPERTY: Capacity
        TYPE: int
        PURPOSE:
           - Maximum number of guests that the room can accommodate.
           - Used to validate that reservations do not exceed the room's capacity.
        DESCRIPTION:
           - Represents the total allowed occupancy for the room.
           - Must be greater than 0 to prevent invalid reservations.
        */
        public required int Capacity { get; set; }

        /*
        PROPERTY: PricePerNight
        TYPE: decimal
        PURPOSE:
           - Cost of the room .
           - Used to validate reservation pricing and calculate total charges.
        DESCRIPTION:
           - Represents the rate for the room.
           - Must be greater than 0 to ensure valid pricing.
        */
        public required decimal PricePerNight { get; set; }
    }
}
