
using System.Runtime.InteropServices;
using PA;

namespace PA
{
    [StructLayout(LayoutKind.Sequential)]
    public readonly partial struct PAResource
    {

        public readonly PANumber Value => _value;

        internal readonly PANumber _Value;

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

<<<<<<< HEAD
        [LibraryImport("pa")]
        internal static partial int PAResourceOperatorEqual(PAResource one, PAResource other);

        [LibraryImport("pa")]
        internal static partial int PAResourceOperatorNotEqual(PAResource one, PAResource other);

        public static bool operator ==(PAResource one, PAResource other) => (PAResourceOperatorEqual(one, other) == PA.PARESULT_SUCCESS) ? true : false;
        public static bool operator !=(PAResource one, PAResource other) => (PAResourceOperatorNotEqual(one, other) == PA.PARESULT_SUCCESS) ? true : false;

=======
        public static bool operator ==(PAResource one, PAResource other) => one._value == other._value;
        public static bool operator !=(PAResource one, PAResource other) => one._value != other._value;
>>>>>>> bbb400faf64c88c31b6dfc007ed4e0072a808891
    }
}