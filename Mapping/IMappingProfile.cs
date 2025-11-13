/*

    PURPOSE:
    This interface defines a blueprint for mapping profiles used in the DIRSProject.
    A mapping profile specifies rules for transforming data from a source object 
    to a target object, and validates both the input and output objects.

    IMPLEMENTATION:
    Any class implementing this interface must define:
       1. How to map a source object to a target object.
       2. How to validate the source object before mapping.
       3. How to validate the target object after mapping.

    This ensures standardization and consistency for all mapping operations 
    within the system.
    */




using System;     // Import core .NET functionality like base object types and exceptions.


namespace DIRSProject.Mapping
{
    
    public interface IMappingProfile
    {
        /*
        METHOD: Map
        PURPOSE:
           - Converts a given source object into a mapped target object.
           - Implements the rules for property-to-property mapping or transformations.
        PARAMETERS:
           - source: The object to be mapped. It must match the expected type defined by the profile.
        RETURNS:
           - An object representing the mapped target. The caller may need to cast it 
             to the appropriate target type.
        EXCEPTIONS:
           - Implementations may throw exceptions if the source object is null, 
             if required properties are missing, or if types are incompatible.
        
        */
        object Map(object source);

        /*
        
        METHOD: ValidateSource
        PURPOSE:
           - Validates the source object before performing the mapping operation.
           - Ensures that all required fields, types, and values meet preconditions 
             necessary for successful mapping.
        PARAMETERS:
           - source: The source object to validate.
        EXCEPTIONS:
           - Implementations should throw an exception if the source object is invalid,
             e.g., null, missing required fields, or wrong data types.
        */
        void ValidateSource(object source);

        /*
        METHOD: ValidateTarget
        PURPOSE:
           - Validates the target object after the mapping operation.
           - Ensures that the mapping was successful and the resulting object 
             satisfies postconditions.
        PARAMETERS:
           - target: The target object to validate.
        EXCEPTIONS:
           - Implementations should throw an exception if the target object is invalid,
             e.g., required fields are null or incorrect values are assigned.
        */
        void ValidateTarget(object target);
    }
}
