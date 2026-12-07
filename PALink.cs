
using System.Runtime.InteropServices;

namespace PA
{

	[StructLayout(LayoutKind.Sequential)]
	public readonly partial struct PALink
	{
		public readonly PAPair Pair => _p;

		internal readonly PAPair _Pair;

		[LibraryImport("pa")]
		public static partial PALink PAAllocateLink();
		[LibraryImport("pa")]
		public static partial PALink PAInitialiseLink(PALink link, PAPair pair);
		[LibraryImport("pa")]
		public static partial PALink PACopyLink(PALink from, PALink to);
		[LibraryImport("pa")]
		public static partial PALink PARuinLink(PALink pa);
		[LibraryImport("pa")]
		public static partial PALink PADeleteLink(PALink pa);

<<<<<<< HEAD
		[LibraryImport("pa")]
		public static partial int PALinkOperatorEqual(PALink one, PALink other);

		[LibraryImport("pa")]
		public static partial int PALinkOperatorNotEqual(PALink onem, PALink other);


		public static bool operator ==(PALink one, PALink other) => (PALinkOperatorEqual(one, other) == PA.PARESULT_SUCCESS) ? true : false;
		public static bool operator !=(PALink one, PALink other) => (PALinkOperatorNotEqual(one, other) == PA.PARESULT_SUCCESS) ? true : false;
=======
		public static bool operator ==(PALink one, PALink other) => one._p == other._p;
		public static bool operator !=(PALink one, PALink other) => one._p != other._p;
>>>>>>> bbb400faf64c88c31b6dfc007ed4e0072a808891
	}
}