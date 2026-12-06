using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;
using System.Threading.Tasks.Dataflow;
using PA;

namespace PA
{

    [StructLayout(LayoutKind.Sequential)]
    public readonly partial struct PAPair
    {

        public readonly PAElement Node => _node;

        public readonly PAElement Neigh => _neigh;

        internal readonly PAElement _node;

        internal readonly PAElement _neigh;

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

        public static bool operator ==(PAPair one, PAPair other) => (one._node == other._node) && (one._neigh == other._neigh);
        public static bool operator !=(PAPair one, PAPair other) => (one._node != other._node) || (one._neigh != other._neigh);
    }
}