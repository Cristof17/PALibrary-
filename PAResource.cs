using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Runtime.InteropServices;
using PA;

namespace PA
{
    [StructLayout(LayoutKind.Sequential)]
    public readonly partial struct PAResource
    {

        public readonly PANumber Value => _value;

        internal readonly PANumber _value;

        [LibraryImport("pa")]
        public static partial PAResource PAAllocateResource();
        [LibraryImport("pa")]
        public static partial PAResource PAInitialiseResource(PAResource resource, PANumber number);
        [LibraryImport("pa")]
        public static partial PAResource PACopyResource(PAResource from, PAResource to);
        [LibraryImport("pa")]
        public static partial int PARuinResource(PAResource pa);
        [LibraryImport("pa")]
        internal static partial int PADeleteResource(PAResource pa);

        public static bool operator ==(PAResource one, PAResource other) => one._value == other._value;
        public static bool operator !=(PAResource one, PAResource other) => one._value != other._value;
    }
}