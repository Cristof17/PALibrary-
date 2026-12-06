using System.Runtime.InteropServices;
using PA;
using BFS;
namespace PA
{
    [StructLayout(LayoutKind.Sequential)]
    public readonly partial struct PAOutput
    {
        public readonly BFSRecord Result
        {
            get
            {
                return _result; 
            }
        } 

        internal readonly BFSRecord _result;

        [LibraryImport("pa")]
        public static partial PAOutput PAAllocateOutput();
        [LibraryImport("pa")]
        public static partial PAOutput PAInitialiseOutput(PAOutput output, BFSRecord record);
        [LibraryImport("pa")]
        public static partial PAOutput PACopyOutput(PAOutput from, PAOutput to);
        [LibraryImport("pa")]
        public static partial void PARuinOutput(PAOutput pa);
        [LibraryImport("pa")]
        public static partial void PADeleteOutput(PAOutput pa);
        [LibraryImport("pa")]
        public static partial void PAPrintOutput(int result);

        // public static bool operator ==(PAOutput one, PAOutput other) => one._result == other._result;
        // public static bool operator !=(PAOutput one, PAOutput other) => one._result != other._result;
    }
}