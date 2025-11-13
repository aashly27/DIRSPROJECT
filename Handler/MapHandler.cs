/*

    PURPOSE:
    This static utility class is responsible for mapping objects from a source type to a target type
    based on predefined property mapping profiles (MappingProfile).

    Key Responsibilities:
      • Register mapping profiles to define how properties map between types.
      • Perform mapping of properties dynamically at runtime using reflection.
      • Throw custom MappingException if mapping fails due to missing types, missing properties, or read-only destinations.

    */


using System;                     // Provides core .NET classes like Object, Type, Activator, Exception.
using System.Collections.Generic; // Provides List<T>, Dictionary<TKey, TValue>.
using System.Reflection;           // Provides reflection capabilities to inspect and manipulate properties at runtime.
using DIRSProject.Exceptions;      // Custom exception types, e.g., MappingException.
using DIRSProject.Mapping;         // MappingProfile class, which defines property mapping rules.

namespace DIRSProject.Handler
{
    
    public static class MapHandler
    {
        // Stores all registered mapping profiles
        private static readonly List<MappingProfile> Profiles = new();

        /*
        METHOD: Register
        PURPOSE:
        Adds a new mapping profile to the list of registered profiles.
        A profile defines how to map properties between a source type and a destination type.

        PARAMETERS:
          - MappingProfile profile : The mapping profile to register. Cannot be null.

        EXCEPTIONS:
          - Throws MappingException if the profile is null.
  
        */
        public static void Register(MappingProfile profile)
        {
            if (profile == null)
                throw new MappingException("Cannot register a null mapping profile.");

            Profiles.Add(profile);
        }

        /*
        
        METHOD: Map
        PURPOSE:
        Maps an object of a source type to a target type using a registered MappingProfile.
        It copies property values from the source object to a new instance of the target type based
        on the defined property mappings.

        PARAMETERS:
          - object data        : The source object to map. Cannot be null.
          - string sourceType  : The fully qualified name of the source type .
          - string targetType  : The fully qualified name of the target type.

        RETURNS:
          - object : A new instance of the target type with mapped property values.

        EXCEPTIONS:
          - MappingException is thrown if:
              • data is null
              • sourceType or targetType is invalid
              • no mapping profile exists for the given source-target pair
              • a source or destination property is missing or read-only
              • target instance cannot be created
        */
        public static object Map(object data, string sourceType, string targetType)
        {
            // Ensure source object is not null
            if (data == null)
                throw new MappingException("Source data cannot be null.");

            // Resolve types from string names
            Type source = Type.GetType(sourceType);
            Type target = Type.GetType(targetType);

            // Check if type resolution succeeded
            if (source == null)
                throw new MappingException("Invalid source type: " + sourceType);
            if (target == null)
                throw new MappingException("Invalid target type: " + targetType);

            // Find the mapping profile that matches the source and target types
            MappingProfile profile = Profiles.Find(p => p.SourceType == source && p.DestinationType == target);
            if (profile == null)
                throw new MappingException("No mapping found for " + sourceType + " -> " + targetType);

            // Create a new instance of the target type
            object destinationObj = Activator.CreateInstance(target);
            if (destinationObj == null)
                throw new MappingException("Failed to create instance of target type " + targetType);

            // Iterate through property mappings defined in the profile
            foreach (KeyValuePair<string, string> kvp in profile.PropertyMappings)
            {
                // Get the PropertyInfo object for source and destination properties
                PropertyInfo sourceProp = source.GetProperty(kvp.Key, BindingFlags.Public | BindingFlags.Instance);
                PropertyInfo destProp = target.GetProperty(kvp.Value, BindingFlags.Public | BindingFlags.Instance);

                // Validate properties
                if (sourceProp == null)
                    throw new MappingException("Source property '" + kvp.Key + "' not found on " + sourceType);
                if (destProp == null)
                    throw new MappingException("Destination property '" + kvp.Value + "' not found on " + targetType);
                if (!destProp.CanWrite)
                    throw new MappingException("Destination property '" + kvp.Value + "' is read-only.");

                // Get the value from the source object and set it on the destination object
                object value = sourceProp.GetValue(data, null);
                destProp.SetValue(destinationObj, value, null);
            }

            // Return the fully mapped target object
            return destinationObj;
        }
    }
}
