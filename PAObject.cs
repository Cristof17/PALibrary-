using System.Runtime.InteropServices;
using System;
namespace PA
{
    [StructLayout(LayoutKind.Sequential)]
    public readonly partial struct PAObject
    {
        internal readonly UIntPtr _address;

        public readonly UIntPtr address => _address;
        // internal readonly PASize size;

        [LibraryImport("pa")]
        public static partial PAObject PAAllocateObject();

        [LibraryImport("pa")]
        public static partial PAObject PAInititaliseObject(PAObject PA, UIntPtr address);

        [LibraryImport("pa")]
        // static partial PAObject PADeleteObject(PAObject P)
        public static partial PAObject PADeleteObject(PAObject PA);

        [LibraryImport("pa")]
        public static partial PAObject PARuinObject(PAObject PA);

        [LibraryImport("pa")]
        public static partial PAObject PACopyMemory(PAObject from, PAObject to);

        [LibraryImport("pa")]

        public static partial PAObject PACopyObject(PAObject from, PAObject to);

    }
}