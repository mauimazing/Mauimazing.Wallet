using PassKit;

namespace Mauimazing.Wallet;

internal sealed partial class AppleWalletPassesImplementation
{
	public bool IsSupported => PKAddPassesViewController.CanAddPasses;

	private static partial void ShowSheetOnMainThread(IReadOnlyList<byte[]> files, PassSheetFlow flow) =>
		AppleWalletSheet.Show([.. files.Select(AppleWalletPassFile.Read)], flow);

	private static partial bool ContainsPassOnMainThread(byte[] file)
	{
		using var pass = AppleWalletPassFile.Read(file);
		using var library = new PKPassLibrary();

		return library.Contains(pass);
	}
}
