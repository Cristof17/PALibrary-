using System.Runtime.InteropServices;
using System;
namespace PA
{
    [StructLayout(LayoutKind.Sequential)]
    public readonly partial struct PAObject
    {
        internal readonly PAMemory _address;
        internal readonly PASize size;

        [LibraryImport("pa")]
        public static partial PAObject PAAllocateObject();

        [LibraryImport("pa")]
        public static partial PAObject PAInititaliseObject(PAObject PA, PAMemory address, PASize size);

        [LibraryImport("pa")]
        // static partial PAObject PADeleteObject(PAObject P)
        public static partial PAObject PADeleteObject(PAObject PA);

        [LibraryImport("pa")]
        public static partial PAObject PARuinObject(PAObject PA);

    }
}