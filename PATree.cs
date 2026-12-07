// using System.Runtime.InteropServices;
// // using System.Object;
// using System.Runtime.UnmanagedType;
using System;
using System.Runtime.InteropServices;

namespace PA
{
	[StructLayout(LayoutKind.Sequential)]
	public readonly partial struct PATree
	{

		public readonly PACount N => _n;

		public readonly PACount M => _m;

		public readonly PAList Adj => _adj;

		public readonly PAElement Sursa => _sursa;

		public UIntPtr this[PAElement node]
        {
			
            get
            {
				UIntPtr list = UIntPtr.Zero;
				return list;
                // return _adj[node];
            }
        }

		internal readonly PACount _n;

		internal readonly PACount _m;

		internal readonly PAList _adj;

		internal readonly PAElement _sursa;

		[LibraryImport("pa")]
		internal static partial PATree PAAllocateTree();
		[LibraryImport("pa")]
		internal static partial PATree PAInitialiseTree(PATree tree, PACount n, PACount m, PAList list, PAElement element);
		[LibraryImport("pa")]
		internal static partial PATree PACopyTree(PATree from, PATree to);
		[LibraryImport("pa")]
		internal static partial PATree PARuinTree(PATree pa);
		[LibraryImport("pa")]
		internal static partial PATree PADeleteTree(PATree pa);
	}
}