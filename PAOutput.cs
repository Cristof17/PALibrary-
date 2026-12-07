using System.Runtime.InteropServices;
using BFS;
namespace PA
{
    [StructLayout(LayoutKind.Sequential)]
    public readonly partial struct PAOutput
    {
        readonly BFSRecord Result { get { return _Result; } }

        internal readonly BFSRecord _Result;

        [LibraryImport("pa")]
        public static partial PAOutput PAAllocateOutput();
        [LibraryImport("pa")]
        public static partial PAOutput PAInitialiseOutput(PAOutput output, BFSRecord record);
        [LibraryImport("pa")]
        public static partial PAOutput PACopyOutput(PAOutput from, PAOutput to);
        [LibraryImport("pa")]
        public static partial PAOutput PARuinOutput(PAOutput pa);
        [LibraryImport("pa")]
        public static partial PAOutput PADeleteOutput(PAOutput pa);
        [LibraryImport("pa")]
        public static partial void PAPrintOutput(int result);

        [LibraryImport("pa")]
        public static partial int PAOutputOperatorEqual(PAOutput one, PAOutput other);

        [LibraryImport("pa")]
        public static partial int PAOutputOperatorNotEqual(PAOutput one, PAOutput other);

        public static bool operator ==(PAOutput one, PAOutput other) => (PAOutputOperatorEqual(one, other) == PA.PARESULT_SUCCESS) ? true : false;
        public static bool operator !=(PAOutput one, PAOutput other) => (PAOutputOperatorNotEqual(one, other) == PA.PARESULT_SUCCESS) ? true : false;

        // public static bool operator ==(PAOutput one, PAOutput other) => one._result == other._result;
        // public static bool operator !=(PAOutput one, PAOutput other) => one._result != other._result;
    }
}