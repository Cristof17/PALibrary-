// using System.Linq.Expressions;
using System;
using System.Runtime.InteropServices;
// using PA;

namespace PA
{
    public readonly partial struct PAElement
    {
        readonly PAData Data { get { return _data; } }
        readonly PAStatus Status { get { return _status; } }
        readonly PANumber Index { get { return _index; } }

        // public unsafe PAElement this[PAElement node]
        // {
        //     get
        //     {
        //         //do logic for iteration and comparison
        //         return *_next;
        //     }
        // }

        internal readonly PAData _data;

        internal readonly PAStatus _status;

        internal readonly PANumber _index;

        // internal readonly unsafe PAElement* _next;

        // internal unsafe readonly PAElement* Next { get { return _next; } }

        [LibraryImport("pa")]
        public static partial PAElement PAElementPerformConstruct();
        [LibraryImport("pa")]
        public static partial PAElement PAElementPerformInit(PAElement element, PAData data, PAStatus status, PANumber index);
        [LibraryImport("pa")]
        public static partial PAElement PAElementPerformCopy(PAElement from, PAElement to);
        [LibraryImport("pa")]
        public static partial PAElement PAElementPerformRuin(PAElement pa);
        [LibraryImport("pa")]
        public static partial PAElement PAElementPerformDelete(PAElement pa);

        [LibraryImport("pa")]
        public static partial PAElement PAElementGetWithAddress(UIntPtr address);
        
        [LibraryImport("pa")]
        public static partial int PAElementIsVisited(PAElement element);
        [LibraryImport("pa")]
        public static partial void PAElementReset(PAElement element);

        [LibraryImport("pa")]
        public static partial int PAElementOperatorEqual(PAElement one, PAElement other);
        [LibraryImport("pa")]
        public static partial int PAElementOperatorNotEqual(PAElement one, PAElement other);

        public static bool operator ==(PAElement one, PAElement other) => (PAElementOperatorEqual(one, other) == PA.PARESULT_SUCCESS) ? true : false;
        public static bool operator !=(PAElement one, PAElement other) => (PAElementOperatorNotEqual(one, other) == PA.PARESULT_SUCCESS) ? true : false;

    }
}