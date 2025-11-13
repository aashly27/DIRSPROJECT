/*

   PURPOSE:
   This class defines a custom exception type called `ValidationException` for the DIRSProject.
   It is intended to signal errors that occur during validation processes, such as:

     • Validating reservations (DIRS or Google).
     • Validating room properties (capacity, price, room number).
     • Checking guest counts, email formats, and date/time constraints.

   Using a dedicated exception type allows the project to:
     • Clearly distinguish validation errors from other types of exceptions (e.g., mapping errors, system errors).
     • Handle validation errors in a specific way, such as logging, user notifications, or rejecting invalid data.
     • Provide descriptive messages that explain why the validation failed.

   */

using System;  // Imports the System namespace, which contains fundamental classes such as Exception.

namespace DIRSProject.Exceptions
{
   
    // Custom exception class that inherits from the built-in System.Exception class.
    public class ValidationException : Exception
    {
        /*
         
        CONSTRUCTOR: ValidationException
        PARAMETERS:
          - string message : A descriptive message explaining why the validation failed.

        PURPOSE:
        Initializes a new instance of the ValidationException class with a custom error message.
        This message is passed to the base Exception class, which stores it internally and
        allows it to be accessed later through Exception.Message.

        USAGE:
        throw new ValidationException("Guest name is required for the reservation.");

        */
        public ValidationException(string message) : base(message)
        {
            // Calls the base Exception constructor with the provided message.
          
        }
    }
}
