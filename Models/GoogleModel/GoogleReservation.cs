/*
PURPOSE:
This class represents a reservation object that is synced from Google (external system). 
It contains all relevant reservation details needed for validation, mapping, and processing in the DIRSProject.

USAGE:
------
- Used in validators to check dates, guest counts, room capacities, and total amounts.
- Used in mapping or integration with internal DIRS reservation objects.
- Helps prevent overbooking, invalid guest counts, or incorrect pricing.

*/

using System;  

namespace DIRSProject.Models.GoogleModel
{
    public class GoogleReservation
    {
        /*
        PROPERTY: ReservationId
        TYPE: string
        PURPOSE:
           - Unique identifier for the Google reservation.
           - Distinguishes each reservation, especially when checking for conflicts or mapping.
        DESCRIPTION:
           - Must be assigned a value to identify the reservation.
           - Can be automatically assigned a new GUID when creating a new reservation.
        */
        public required string ReservationId { get; set; }

        /*
        PROPERTY: Name
        TYPE: string
        PURPOSE:
           - Name of the guest making the reservation.
           - Used for validation, reporting, and conflict resolution.
        DESCRIPTION:
           - Represents the guest's  name.
           - Required for all validation and reporting processes.
        */
        public required string Name { get; set; }

        /*
        PROPERTY: Email
        TYPE: string
        PURPOSE:
           - Email address of the guest.
           - Used to validate correct email format.
        DESCRIPTION:
           - Represents the guest's contact email.
           - Must be a valid email format for notifications and identification.
        */
        public required string Email { get; set; }

        /*
        PROPERTY: Room
        TYPE: string
        PURPOSE:
           - Room identifier assigned to this reservation.
           - Used to validate room existence, capacity, and conflicts with other reservations.
        DESCRIPTION:
           - Links the reservation to a specific room in either DIRS or Google systems.
           - Required for conflict detection and validation.
        */
        public required string Room { get; set; }

        /*
        PROPERTY: TotalAmount
        TYPE: decimal
        PURPOSE:
           - The total cost of the reservation.
           - Validated against the room price/rate to prevent incorrect amounts.
        DESCRIPTION:
           - Represents the total charge for the reservation.
           - Used for validation against room pricing.
        */
        public required decimal TotalAmount { get; set; }

        /*
        PROPERTY: StartDate
        TYPE: DateTime
        PURPOSE:
           - Start date and time of the reservation (check-in).
           - Used for validation, conflict detection, and scheduling.
        DESCRIPTION:
           - Indicates the check-in date and time.
           - Must be before EndDate and follow check-in rules (after 14:00).
        */
        public required DateTime StartDate { get; set; }

        /*
        PROPERTY: EndDate
        TYPE: DateTime
        PURPOSE:
           - End date and time of the reservation (check-out).
           - Used for validation, conflict detection, and scheduling.
        DESCRIPTION:
           - Indicates the check-out date and time.
           - Must be after StartDate and follow check-out rules (before 12:00).
        */
        public required DateTime EndDate { get; set; }

        /*
        PROPERTY: NumberOfGuests
        TYPE: int
        PURPOSE:
           - Number of guests included in the reservation.
           - Used for validation against the room capacity to prevent overbooking.
        DESCRIPTION:
           - Represents how many people will stay in the reserved room.
           - Must be greater than 0 and not exceed room capacity.
        */
        public required int NumberOfGuests { get; set; }
    }
}
