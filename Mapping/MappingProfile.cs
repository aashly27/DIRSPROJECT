/*

   PURPOSE:
   This class defines a mapping profile used by the MapHandler.
   A mapping profile specifies how to map properties from a source type to a destination type.

   It contains:
      • SourceType: The .NET type of the object being mapped from.
      • DestinationType: The .NET type of the object being mapped to.
      • PropertyMappings: A dictionary specifying how properties of the source map to properties of the target.

   USAGE:
   - Register an instance of MappingProfile in the MapHandler.
   - Used to dynamically map objects at runtime based on pre-defined property mappings.

   */



using System;  // Import basic .NET functionality, including the Type class for runtime type information.
using System.Collections.Generic;  // Import generic collection types like Dictionary.


namespace DIRSProject.Handler
{
   
    public class MappingProfile
    {
        /*
        PROPERTY: SourceType
        PURPOSE:
           - Holds the type of the source object for mapping.
           - Used by the MapHandler to identify which mapping profile to apply.
        ACCESS:
           - Public getter, read-only (set only in constructor).
        */
        public Type SourceType { get; }

        /*
        PROPERTY: DestinationType
        PURPOSE:
           - Holds the type of the target object that the source will be mapped to.
           - Used by the MapHandler to identify which mapping profile to apply.
        ACCESS:
           - Public getter, read-only (set only in constructor).
        */
        public Type DestinationType { get; }

        /*
        PROPERTY: PropertyMappings
        PURPOSE:
           - A dictionary mapping source property names (keys) to target property names (values).
           - Defines how each property of the source object should be copied or transformed to the target object.
        ACCESS:
           - Public getter, read-only (set only in constructor).
        */
        public Dictionary<string, string> PropertyMappings { get; }

        /*
        CONSTRUCTOR: MappingProfile
        PURPOSE:
           - Initializes a new instance of the MappingProfile class.
           - Ensures that the source type, destination type, and property mappings are defined at creation.
        PARAMETERS:
           - sourceType: Type of the source object.
           - destinationType: Type of the target object.
           - propertyMappings: Dictionary defining source-to-target property mapping.
        */
        public MappingProfile(Type sourceType, Type destinationType, Dictionary<string, string> propertyMappings)
        {
            // Assign the source type to the read-only property
            SourceType = sourceType;

            // Assign the destination type to the read-only property
            DestinationType = destinationType;

            // Assign the property mapping dictionary
            PropertyMappings = propertyMappings;
        }
    }
}
