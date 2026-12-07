using System;
// using System.Data.Common;
using System.Runtime.InteropServices;

namespace PA
{
    public readonly partial struct PACount
    {

        readonly PANumber Value { get { return _Value; }}

        internal readonly PANumber _Value;


        [LibraryImport("pa")]
        public static partial PACount PAAllocateCount();
        [LibraryImport("pa")]
        public static partial PACount PAInitialiseCount(PACount count, PANumber number);
        [LibraryImport("pa")]
        public static partial PACount PACopyCount(PACount from, PACount to);
        [LibraryImport("pa")]
        public static partial PACount PARuinCount(PACount pa);
        [LibraryImport("pa")]
        public static partial PACount PADeleteCount(PACount pa);
        [LibraryImport("pa")]
        public static partial int PACountIsLessThan(PACount one, PACount other);
        [LibraryImport("pa")]
        public static partial int PACountIsGreaterThan(PACount one, PACount other);
        
        [LibraryImport("pa")]
        public static partial int PACountIsEqualTo(PACount one, PACount other);

        [LibraryImport("pa")]
        public static partial int PACountIsNotEqualTo(PACount one, PACount other);

        public static bool operator ==(PACount one, PACount other) => (PACountIsEqualTo(one, other) == PA.PARESULT_SUCCESS) ? true : false;
        public static bool operator !=(PACount one, PACount other) => (PACountIsNotEqualTo(one, other) == PA.PARESULT_SUCCESS) ? true : false;
        public static bool operator <(PACount a, PACount b) => (PACountIsLessThan(a, b) == PA.PARESULT_SUCCESS) ? true : false;
        public static bool operator >(PACount a, PACount b) => (PACountIsGreaterThan(a, b) == PA.PARESULT_SUCCESS) ? true : false;
        public static implicit operator int(PACount count) => (int) count.Value;
        public static implicit operator uint(PACount count) => (uint) count.Value;
     
    }
}
