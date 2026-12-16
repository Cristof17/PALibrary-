using System;
using System.Runtime.InteropServices;

namespace PA
{
    [StructLayout(LayoutKind.Sequential)]
    public partial struct PAMemory
    {
        // internal 
        internal UIntPtr _address;

        public readonly UIntPtr address => _address;

        [LibraryImport("pa")]
        public static partial PAMemory PAAllocateMemory();

        [LibraryImport("pa")]
        public static partial PAMemory PAInitialiseMemory(PAMemory PA, UIntPtr address);

        [LibraryImport("pa")]
        // static partial PAMemory PADeleteMe
        public static partial PAMemory PADeleteMemory(PAMemory pa);

        // [LibraryImporty]
        // LibraryImportAttribute("")
        [LibraryImport("pa")]
        // static partial MA
        public static partial PAMemory PARuinMemory(PAMemory PA);
        
    }
}