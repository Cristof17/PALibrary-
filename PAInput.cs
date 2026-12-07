using System.Runtime.InteropServices;
using System;

namespace PA
{
    [StructLayout(LayoutKind.Sequential)]
    public readonly partial struct PAInput
    {

        public readonly PACount N => _n;

        public readonly PACount M => _m;

        public readonly PAList Adj => _adj;

        public readonly PAElement Sursa => _sursa;
        // _sursa;
        
        internal readonly PACount _n;

        internal readonly PACount _N;
        internal readonly PACount _M;
        internal readonly PAList _Adj;
        internal readonly PAElement _Sursa;

        [LibraryImport("pa")]
        public static partial PAInput PAAllocateInput();
        [LibraryImport("pa")]
        // static extern Input InputPerformInit(PAInput imPACount Count, PACount Count2, PAElement Element);
        public static partial PAInput PAInitialiseInput(PAInput input, PACount count, PAElement element);
        [LibraryImport("pa")]
        public static partial PAInput PACopyInput(PAInput from, PAInput to);
        [LibraryImport("pa")]
        public static partial void PARuinInput(PAInput pa);
        [LibraryImport("pa")]
        public static partial PAInput PADeleteInput(PAInput pa);

<<<<<<< HEAD
        [LibraryImport("pa")]
        public static partial int PAInputOperatorEqual(PAInput one, PAInput other);

        [LibraryImport("pa")]
        public static partial int PAInputOperatorNotEqual(PAInput one, PAInput other);

        public static bool operator ==(PAInput from, PAInput to) => (PAInputOperatorEqual(from, to) == PA.PARESULT_SUCCESS) ? true : false;
        public static bool operator !=(PAInput from, PAInput to) => (PAInputOperatorNotEqual(from, to) == PA.PARESULT_SUCCESS) ? true : false;
=======
        public static bool operator ==(PAInput from, PAInput to) => (from._n == to._n) && (from._m == to._m) && (from._adj == to._adj) && (from._sursa == to._sursa);
        public static bool operator !=(PAInput from, PAInput to) => (from._n != to._n) || (from._m != to._m) || (from._adj != to._adj) || (from._sursa != to._sursa);
>>>>>>> bbb400faf64c88c31b6dfc007ed4e0072a808891
    }
}
