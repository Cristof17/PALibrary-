
using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;
using PA;

namespace PA
{

    [StructLayout(LayoutKind.Sequential)]
    public readonly partial struct PAPair
    {

        public readonly PAElement Node => _node;

        public readonly PAElement Neigh => _neigh;


        public readonly PAElement _Node;

        public readonly PAElement _Neigh;

        [LibraryImport("pa")]
        public static partial PAPair PACopyPair(PAPair from, PAPair to);
        [LibraryImport("pa")]
        public static partial PAPair PAAllocatePair();
        [LibraryImport("pa")]
        public static partial PAPair PAInitialisePair(PAPair pair, PAElement node, PAElement neigh);
        [LibraryImport("pa")]
        public static partial int PARuinPair(PAPair pa);
        [LibraryImport("pa")]
        public static partial int PADeletePair(PAElement pa);

<<<<<<< HEAD
        [LibraryImport("pa")]
        public static partial int PAPairOperatorEqual(PAPair one, PAPair other);
        [LibraryImport("pa")]
        public static partial int PAPairOperatorNotEqual(PAPair one, PAPair other);

        public static bool operator ==(PAPair one, PAPair other) => (PAPairOperatorEqual(one, other) == PA.PARESULT_SUCCESS) ? true : false;
        public static bool operator !=(PAPair one, PAPair other) => (PAPairOperatorNotEqual(one, other) == PA.PARESULT_SUCCESS) ? true : false;

=======
        public static bool operator ==(PAPair one, PAPair other) => (one._node == other._node) && (one._neigh == other._neigh);
        public static bool operator !=(PAPair one, PAPair other) => (one._node != other._node) || (one._neigh != other._neigh);
>>>>>>> bbb400faf64c88c31b6dfc007ed4e0072a808891
    }
}