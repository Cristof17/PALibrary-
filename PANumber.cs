using System.Runtime.InteropServices;
// using System.Xml.Serialization;
using PA;

namespace PA
{
    [StructLayout(LayoutKind.Sequential)]
    public readonly partial struct PANumber
    {
        public readonly int Value => _value;
        internal readonly int _value;

        [LibraryImport("pa")]
        public static partial PANumber PAAllocateNumber();
        [LibraryImport("pa")]
        public static partial PANumber PAInitialiseNumber(PANumber Number, int Value);
        [LibraryImport("pa")]
        public static partial PANumber PACopyNumber(PANumber from, PANumber to);
        [LibraryImport("pa")]
        public static partial PANumber PARuinNumber(PANumber pa);
        [LibraryImport("pa")]
        public static partial PANumber PADeleteNumber(PANumber pa);

        public static bool operator <(PANumber a, PANumber b) => a._value < b._value;
        public static bool operator >(PANumber a, PANumber b) => a._value > b._value;
        public static implicit operator int(PANumber a) => (int)a._value;
    }
}