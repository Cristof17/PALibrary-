using System.Runtime.InteropServices;
using PA;

namespace PA
{
	public readonly partial struct PANormalTree
	{
		public readonly PATree Adj => _adj;

		public PAElement this[PAElement node]
        {
            get
            {
                return _adj[node];
            }
        }

		internal readonly PATree _adj;

		[LibraryImport("pa")]
		public static partial PANormalTree PAAllocateNormalTree();
		[LibraryImport("pa")]
		public static partial PANormalTree PAInitialiseNormalTree(PANormalTree normalTree, PATree tree);
		[LibraryImport("pa")]
		public static partial PANormalTree PACopyNormalTree(PANormalTree from, PANormalTree to);
		[LibraryImport("pa")]
		public static partial PANormalTree PARuinNormalTree(PANormalTree pa);
		[LibraryImport("pa")]
		public static partial PANormalTree PADeleteNormalTree(PANormalTree pa);
	}
}