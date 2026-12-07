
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


        public readonly PAElement _node;

        public readonly PAElement _neigh;

        [LibraryImport("pa")]
        public static partial PAPair PACopyPair(PAPair from, PAPair to);
        [LibraryImport("pa")]
        public static partial PAPair PAAllocatePair();
        [LibraryImport("pa")]
        public static partial PAPair PAInitialisePair(PAPair pair, PAElement node, PAElement neigh);
        [LibraryImport("pa")]
        public static partial PAPair PARuinPair(PAPair pa);
        [LibraryImport("pa")]
        public static partial PAPair PADeletePair(PAElement pa);

        public static bool operator ==(PAPair one, PAPair other) => (one._node == other._node) && (one._neigh == other._neigh);
        public static bool operator !=(PAPair one, PAPair other) => (one._node != other._node) || (one._neigh != other._neigh);
    }
}