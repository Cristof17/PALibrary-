using System.Runtime.InteropServices;
// using System.Xml.Schema;
using System;
namespace PA
{
    [StructLayout(LayoutKind.Sequential)]
    public readonly partial struct PASeries
    {
        public readonly PACount M => _m;

        public readonly UIntPtr Adj => _adj;

        internal readonly UIntPtr _adj;

        internal readonly PACount _m;

        public UIntPtr this[PAElement node]
        {
            get
            {
                return UIntPtr.Zero;
            }
        }
                // UIntPtr start = _adj;
                // PANumber number;
                // number = PANumber.PANumberPerformConstruct();
                // number = PANumber.PANumberPerformInit(number, 1);
                // PACount count;
                // count = PACount.PACountPerformConstruct();
                // count = PACount.PACountPerformInit(count, number);
                // void* auxPtr;
                // PAElement* elementPtr;
                // PAElement element;
                // while (count < _m)
                // {
                //     start = _adj;
                //     start += (uint)Marshal.SizeOf<PAElement>();
                //     auxPtr = start.ToPointer();
                //     elementPtr = (PAElement*)auxPtr;
                //     element = *elementPtr;
                //     if (node == element)
                //     {
                //         return _adj;
                //     }
                // }
                
                // int iteration = 1;
                // PAElement* curr;
                // curr = _adj;
                // while (iteration < (int)_m)
                // {
                //     if (curr == null)
                //     {
                //         break;
                //     }
                //     if (node == (*curr))
                //     {
                //         return (*curr);
                //     }
                //     else
                //     {
                //         // curr = _adj->;
                //         iteration++;
                //     }
                // }
                // return (*curr);
                // return _adj[node];
                // PAElement element = PAElement.PAElementPerformConstruct();
                // return element;
                // return _array[node];
                //get element at position node

        // internal unsafe readonly PAElement* _adj;

        [LibraryImport("pa")]
        public static partial PASeries PAAllocateSeries();
        [LibraryImport("pa")]
        public static partial PASeries PAInitialiseSeries(PASeries series, PACount m, UIntPtr adj);
        [LibraryImport("pa")]
        public static partial PASeries PACopySeries(PASeries from, PASeries to);
        [LibraryImport("pa")]
        public static partial void PAPrintSeries(PASeries series);
        [LibraryImport("pa")]
        public static partial PASeries PARuinSeries(PASeries pa);
        [LibraryImport("pa")]
        public static partial PASeries PADeleteSeries(PASeries pa);
        [LibraryImport("pa")]
        // public static partial PASeries PAElementAtPosition(struct PASeries, struct)
        public static partial UIntPtr PAGetFromSeriesWithNumber(PASeries series, PANumber number);

        public static bool operator ==(PASeries one, PASeries other) => (one._m == other._m) && ((one._adj) == (other._adj));
        public static bool operator !=(PASeries one, PASeries other) => (one._m != other._m) || ((one._adj) != (other._adj));
    }
}
// }
