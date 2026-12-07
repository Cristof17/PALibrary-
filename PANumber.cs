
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
<<<<<<< HEAD
        public static partial PANumber PANumberPerformDelete(PANumber pa);
        [LibraryImport("pa")]
        public static partial int PANumberOperatorEqual(PANumber one, PANumber other);
        [LibraryImport("pa")]
        public static partial int PANumberOperatorNotEqual(PANumber one, PANumber other);
        [LibraryImport("pa")]
        public static partial int PANumberOperatorLess(PANumber one, PANumber other);
        [LibraryImport("pa")]
        public static partial int PANumberOperatorGreater(PANumber one, PANumber other);
=======
        public static partial PANumber PADeleteNumber(PANumber pa);
>>>>>>> bbb400faf64c88c31b6dfc007ed4e0072a808891

        public static bool operator ==(PANumber one, PANumber other) => (PANumberOperatorEqual(one, other) == PA.PARESULT_SUCCESS) ? true : false;
        public static bool operator !=(PANumber one, PANumber other) => (PANumberOperatorNotEqual(one, other) == PA.PARESULT_SUCCESS) ? true : false;
        public static bool operator <(PANumber one, PANumber other) => (PANumberOperatorLess(one, other) == PA.PARESULT_SUCCESS) ? true : false;
        public static bool operator >(PANumber one, PANumber other) => (PANumberOperatorGreater(one, other) == PA.PARESULT_SUCCESS) ? true : false;
        public static implicit operator int(PANumber number) => (int)number.Value;
        public static implicit operator uint(PANumber number) => (uint)number.Value;
    }
}