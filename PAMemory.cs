using System;
using System.Runtime.InteropServices;

namespace PA
{
    [StructLayout(LayoutKind.Sequential)]
    public partial struct PAMemory
    {
        // internal 
        internal UIntPtr _address;

        internal UIntPtr _size;

        public readonly UIntPtr address => _address;

        public readonly UIntPtr size => _size;

        [LibraryImport("pa")]
        public static partial PAMemory PAAllocateMemory();

        [LibraryImport("pa")]
        public static partial PAMemory PAInitialiseMemory(PAMemory PA, UIntPtr address, UIntPtr _size);

        [LibraryImport("pa")]
        // static partial PAMemory PADeleteMe
        public static partial PAMemory PADeleteMemory(PAMemory pa);

        // [LibraryImporty]
        // LibraryImportAttribute("")
        [LibraryImport("pa")]
        // static partial MA
        public static partial PAMemory PARuinMemory(PAMemory PA);
        
        [LibraryImport("pa")]
        public static partial PAMemory PACopyMemory(PAMemory from, PAMemory to);
    }
}