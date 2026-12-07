using System.Runtime.InteropServices;
using System;
namespace PA
{
	public readonly partial struct PANormalTree
	{

		public readonly PATree Adj => _adj;

		public UIntPtr this[PAElement node]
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
<<<<<<< HEAD
		public static partial PANormalTree PANormalTreePerformDelete(PANormalTree pa);

=======
		public static partial PANormalTree PADeleteNormalTree(PANormalTree pa);
>>>>>>> bbb400faf64c88c31b6dfc007ed4e0072a808891
	}
}