// using System.Linq.Expressions;
using System;
using System.Runtime.InteropServices;
// using PA;

namespace PA
{
    [StructLayout(LayoutKind.Sequential)]
    public readonly partial struct PAElement
    {
        public readonly PAData Data => _data;

        public readonly PAStatus Status => _status

        public readonly PANumber Index => _index;

        // public readonly unsafe PAElement Next => _next;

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
        // internal readonly unsafe PAElement* _next;

        // internal unsafe readonly PAElement* Next { get { return _next; } }

        [LibraryImport("pa")]
        public static partial PAElement PAAllocateElement();
        [LibraryImport("pa")]
        public static partial PAElement PAInitialiseElement(PAElement element, PAData data, PAStatus status);
        [LibraryImport("pa")]
        public static partial PAElement PACopyElement(PAElement from, PAElement to);
        [LibraryImport("pa")]
        public static partial PAElement PARuinElement(PAElement pa);
        [LibraryImport("pa")]
        public static partial PAElement PADeleteElement(PAElement pa);
        [LibraryImport("pa")]
        public static partial int PAElementIsVisited(PAElement element);
        [LibraryImport("pa")]
        public static partial void PAResetElement(PAElement element);

        public static unsafe bool operator==(PAElement one, PAElement other) => (one._index == other._index) && ((*one._next) == (*other._next)) && (one._status == other._status);
        public static unsafe bool operator!=(PAElement one, PAElement other) => (one._index != other._index) || ((*one._next) != (*other._next)) || (one._status != other._status);
    }
}