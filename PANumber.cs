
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

        [LibraryImport("pa")]
        public static partial int PANumberIsEqualTo(PANumber one, PANumber other);
        [LibraryImport("pa")]
        public static partial int PANumberIsNotEqualTo(PANumber one, PANumber other);
        [LibraryImport("pa")]
        public static partial int PANumberIsLessThan(PANumber one, PANumber other);
        [LibraryImport("pa")]
        public static partial int PANumberIsGreaterThan(PANumber one, PANumber other);
        public static bool operator ==(PANumber one, PANumber other) => (PANumberIsEqualTo(one, other) == PA.PARESULT_SUCCESS) ? true : false;
        public static bool operator !=(PANumber one, PANumber other) => (PANumberIsNotEqualTo(one, other) == PA.PARESULT_SUCCESS) ? true : false;
        public static bool operator <(PANumber one, PANumber other) => (PANumberIsLessThan(one, other) == PA.PARESULT_SUCCESS) ? true : false;
        public static bool operator >(PANumber one, PANumber other) => (PANumberIsGreaterThan(one, other) == PA.PARESULT_SUCCESS) ? true : false;
        public static implicit operator int(PANumber number) => (int)number.Value;
        public static implicit operator uint(PANumber number) => (uint)number.Value;
    }
}