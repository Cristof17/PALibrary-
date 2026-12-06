using System.ComponentModel;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using System.Numerics;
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

        public static bool operator ==(PAData one, PAData other) => one._resource == other._resource;
        public static bool operator != (PAData one, PAData other) => one._resource != other._resource;

        public override bool Equals(object obj)
        {
            return base.Equals(obj);
        }

        public override int GetHashCode()
        {
            return base.GetHashCode();
        }
    }
}