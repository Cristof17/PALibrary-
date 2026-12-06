using System.Runtime.InteropServices;
// using System.Xml.Schema;
using PA;
using AL;
using System.Runtime.CompilerServices;
using System.Numerics;
using System.Dynamic;
using System.Diagnostics.CodeAnalysis;
namespace PA
{
    [StructLayout(LayoutKind.Sequential)]
    public readonly partial struct PASeries
    {
        public readonly PACount M => _m;

        public readonly unsafe PAElement* Adj => _adj;

        public unsafe PAElement this[PAElement node]
        {
            get
            {
                int iteration = 1;
                PAElement* curr;
                curr = _adj;
                while (iteration < _m)
                {
                    if (curr == null)
                    {
                        break;
                    }
                    if (node == (*curr))
                    {
                        return (*curr);
                    }
                    else
                    {
                        curr = _adj->_next;
                        iteration++;
                    }
                }
                return (*curr);
                // return _adj[node];
                // PAElement element = PAElement.PAElementPerformConstruct();
                // return element;
                // return _array[node];
                //get element at position node
            }
        }

        internal readonly PACount _m;

        internal unsafe readonly PAElement* _adj;

        [LibraryImport("pa")]
        public static partial PASeries PAAllocateSeries();
        [LibraryImport("pa")]
        public static unsafe partial PASeries PAInitialiseSeries(PASeries series, PACount m, PAElement* adj);
        [LibraryImport("pa")]
        public static partial PASeries PACopySeriesPASeries from, PASeries to);
        [LibraryImport("pa")]
        public static partial void PAPrintSeries(PASeries series);
        [LibraryImport("pa")]
        public static partial PASeries PARuinSeries(PASeries pa);
        [LibraryImport("pa")]
        public static partial PASeries PADeleteSeries(PASeries pa);

        public static unsafe bool operator ==(PASeries one, PASeries other) => (one._m == other._m) && ((*one._adj) == (*other._adj));
        public static unsafe bool operator !=(PASeries one, PASeries other) => (one._m != other._m) || ((*one._adj) != (*other._adj));
    }
}
// }
