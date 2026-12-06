using System;
using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Runtime.InteropServices;
using PA;
namespace PA
{
    [StructLayout(LayoutKind.Sequential)]
    public readonly partial struct PAList
    {
        public readonly PACount N => _n;

        public readonly PASeries Adj => _adj;

        public PAElement this[PAElement node]
        {
            get
            {
                return _adj[node];
            }
        }

        internal readonly PACount _n;

        internal readonly PASeries _adj;

        [LibraryImport("pa")]
        public static partial PAList PAAllocateList();
        [LibraryImport("pa")]
        public static partial PAList PAInitialiseList(PAList list, PACount n, PASeries adj);
        [LibraryImport("pa")]
        public static partial PAList PACopyList(PAList from, PAList to);
        [LibraryImport("pa")]
        public static partial PAList PARuinList(PAList PA);
        [LibraryImport("pa")]
        public static partial PAList PADeleteList(PAList PA);
        [LibraryImport("pa")]
        public static partial void PAPrintList(PAList List);

        public static bool operator==(PAList one, PAList other) => (one._n == other._n) && (one._adj == other._adj);
        public static bool operator!=(PAList one, PAList other) => (one._n != other._n) || (one._adj != other._adj);
    }
}
