using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;
using PA;

namespace PA
{

	[StructLayout(LayoutKind.Sequential)]
	public readonly partial struct PALink
	{
		public readonly PAPair Pair => _p;

		internal readonly PAPair _p;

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

		public static bool operator ==(PALink one, PALink other) => one._p == other._p;
		public static bool operator !=(PALink one, PALink other) => one._p != other._p;
	}
}