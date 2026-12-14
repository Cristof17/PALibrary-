using System;
using System.Runtime.InteropServices;
namespace PA
{
    [StructLayout(LayoutKind.Sequential)]
    public readonly partial struct PAList
    {
        public readonly PACount N => _n;

        public readonly UIntPtr Adj => _adj;

        internal readonly PACount _n;

        internal readonly UIntPtr _adj;

        [LibraryImport("pa")]
        public static partial PAList PAAllocateList();
        [LibraryImport("pa")]
        public static partial PAList PAInitialiseList(PAList list, PACount n, UIntPtr adj);
        [LibraryImport("pa")]
        public static partial PAList PACopyList(PAList from, PAList to);
        [LibraryImport("pa")]
        public static partial PAList PARuinList(PAList PA);
        [LibraryImport("pa")]
        public static partial PAList PADeleteList(PAList PA);
        [LibraryImport("pa")]
        public static partial void PAPrintList(PAList List);
        [LibraryImport("pa")]
        public static partial UIntPtr PAGetFromListWithNumber(PAList list, PANumber number);

        public static bool operator==(PAList one, PAList other) => (one._n == other._n) && (one._adj == other._adj);
        public static bool operator!=(PAList one, PAList other) => (one._n != other._n) || (one._adj != other._adj);
    }
}
