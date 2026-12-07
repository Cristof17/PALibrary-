
using System.Runtime.InteropServices;

namespace PA
{

	[StructLayout(LayoutKind.Sequential)]
	public readonly partial struct PALink
	{
		public readonly PAPair Pair => _pair;

		internal readonly PAPair _pair;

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

		public static bool operator ==(PALink one, PALink other) => one.Pair == other.Pair;
		public static bool operator !=(PALink one, PALink other) => one.Pair != other.Pair;
	}
}