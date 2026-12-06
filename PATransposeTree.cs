using System.Runtime.InteropServices;
 using PA;

namespace PA
{
	[StructLayout(LayoutKind.Sequential)]
	public readonly partial struct PATransposeTree
	{
		public readonly PATree Adj_trans => _adj_trans;

		public PAElement this[PAElement node]
        {
			get
			{
				return _adj_trans[node];
			}
        }

		internal readonly PATree _adj_trans;

		[LibraryImport("pa")]
		internal static partial PATransposeTree PAAllocateTransposeTree();
		[LibraryImport("pa")]
		internal static partial PATransposeTree PAInitialiseTransposeTree(PATransposeTree transposeTree, PATree tree);
		[LibraryImport("pa")]
		internal static partial PATransposeTree PACopyTransposeTree(PATransposeTree from, PATransposeTree to);
		[LibraryImport("pa")]
		internal static partial PATransposeTree PARuinTransposeTree(PATransposeTree pa);
		[LibraryImport("pa")]
		internal static partial PATransposeTree PADeleteTransposeTree(PATransposeTree pa);
	}
}