/*

   PURPOSE:
   This class defines a custom exception type called `MappingException` for the DIRSProject.
   It is specifically intended to signal errors that occur during mapping operations, 
   such as converting between different data models or synchronizing data between
   the internal DIRS system and external systems (e.g., Google Rooms/Reservations).

   By creating a dedicated exception type:
     • Errors can be clearly identified as mapping-related.
     • Catching and handling mapping-specific exceptions becomes easier.
     • Provides a descriptive error message when an issue occurs.

   */

using System;  // Importing the System namespace, which contains fundamental classes including Exception.

namespace DIRSProject.Exceptions
{

    // Custom exception class that inherits from the built-in System.Exception class.
    public class MappingException : Exception
    {
        /*
        CONSTRUCTOR: MappingException

        PARAMETERS:
          - string message : A descriptive message explaining the cause of the mapping error.

        PURPOSE:
        Initializes a new instance of the MappingException class with a custom error message.
        This message is passed to the base Exception class, which stores it and allows it to be
        accessed later (e.g., when logging or displaying the error).

        USAGE:
        throw new MappingException("Failed to map DIRS room to Google room due to invalid data.");
        */
        public MappingException(string message) : base(message)
        {
            // The base class (Exception) constructor is called to store the error message.
        }
    }
}
