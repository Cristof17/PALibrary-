

using System.Runtime.InteropServices;
using PA;

namespace PA
{
    [StructLayout(LayoutKind.Sequential)]
    public readonly partial struct PAData
    {

        public readonly PAResource Resource => _resource;
        
        internal readonly PAResource _resource;

        [LibraryImport("pa")]
        public static partial PAData PAAllocateData();
        [LibraryImport("pa")]
        public static partial PAData PAInitialiseData(PAData data, PAResource resource);
        [LibraryImport("pa")]
        public static partial PAData PACopyData(PAData from, PAData to);
        [LibraryImport("pa")]
        public static partial PAData PARuinData(PAData pa);
        [LibraryImport("pa")]
        public static partial PAData PADeleteData(PAData pa);

        [LibraryImport("pa")]
        public static partial int PADataOperatorEqual(PAData one, PAData other);
        [LibraryImport("pa")]
        public static partial int PADataOperatorNotEqual(PAData one, PAData other);

        public override bool Equals(object obj)
        {
            return base.Equals(obj);
        }

    }
}