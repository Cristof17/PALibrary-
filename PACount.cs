using System;
using System.Diagnostics.CodeAnalysis;

// using System.Data.Common;
using System.Runtime.InteropServices;
using PA;

namespace PA
{
    [StructLayout(LayoutKind.Sequential)]
    public readonly partial struct PACount
    {

        public readonly PANumber Value => _value;

        internal readonly PANumber _value;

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

        public static bool operator <(PACount a, PACount b) => a._value < b._value;
        public static bool operator >(PACount a, PACount b) => a._value > b._value;
        public static implicit operator int(PACount count) => (int)count._value;
        public static bool operator ==(PACount from, PACount to) => from._value == to._value;
        public static bool operator !=(PACount from, PACount to) => from._value != to._value;
    }
}
