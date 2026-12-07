using System;
using System.Runtime.InteropServices;
namespace PA
{
    [StructLayout(LayoutKind.Sequential)]
    public readonly partial struct PAList
    {
<<<<<<< HEAD
        readonly PACount N { get { return _N; } }

        readonly UIntPtr Adj { get { return _Adj; } }
=======
        public readonly PACount N => _n;

        public readonly PASeries Adj => _adj;
>>>>>>> bbb400faf64c88c31b6dfc007ed4e0072a808891

        internal readonly PACount _N;

        internal readonly UIntPtr _Adj;

        [LibraryImport("pa")]
        public static partial PAList PAAllocateList();
        [LibraryImport("pa")]
<<<<<<< HEAD
        public static partial PAList PAListPerformInit(PAList list, PACount n, in PASeries adj);
=======
        public static partial PAList PAInitialiseList(PAList list, PACount n, PASeries adj);
>>>>>>> bbb400faf64c88c31b6dfc007ed4e0072a808891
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
