
using System;
using System.Runtime.InteropServices;


namespace PA
{
    [StructLayout(LayoutKind.Sequential)]
    public readonly partial struct PAStatus
    {

        public readonly int Visited => _visited;

        internal readonly int _visited;

        [LibraryImport("pa")]
        internal static partial 
        PAStatus PAAllocateStatus();

        [LibraryImport("pa")]
        internal static partial 
        PAStatus PAInitialiseStatus(PAStatus status, int visited);

        [LibraryImport("pa")]
        internal static partial 
        PAStatus PACopyStatus(PAStatus from, PAStatus to);

        [LibraryImport("pa")]
        internal static partial 
        PAStatus PARuinStatus(PAStatus pa);

        [LibraryImport("pa")]
        internal static partial 
        PAStatus PADeleteStatus(PAStatus pa);

        public static bool operator==(PAStatus one, PAStatus other) => one._visited == other._visited;
        public static bool operator!=(PAStatus one, PAStatus other) => one._visited != other._visited;
    }
}