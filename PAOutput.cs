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
        public static partial PAOutput PAOutputPerformConstruct();
        [LibraryImport("pa")]
        public static partial PAOutput PAOutputPerformInit(PAOutput output, BFSRecord record);
        [LibraryImport("pa")]
        public static partial PAOutput PAOutputPerformCopy(PAOutput from, PAOutput to);
        [LibraryImport("pa")]
        public static partial void PAOutputPerformRuin(PAOutput pa);
        [LibraryImport("pa")]
        public static partial void PAOutputPerformDelete(PAOutput pa);
        [LibraryImport("pa")]
        public static partial void PAOutputPerformPrint(int result);

        // public static bool operator ==(PAOutput one, PAOutput other) => one._result == other._result;
        // public static bool operator !=(PAOutput one, PAOutput other) => one._result != other._result;
    }
}