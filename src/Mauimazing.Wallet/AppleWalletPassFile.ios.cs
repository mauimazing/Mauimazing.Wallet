using System.Runtime.InteropServices;
using Foundation;
using ObjCRuntime;
using PassKit;

namespace Mauimazing.Wallet;

internal static class AppleWalletPassFile
{
	public static PKPass Read(byte[] file)
	{
		using var data = NSData.FromArray(file);

		var handle = InitWithData(
			Alloc(Class.GetHandle(typeof(PKPass)), Selector.GetHandle("alloc")),
			Selector.GetHandle("initWithData:error:"),
			data.Handle,
			out var errorHandle);

		if (Runtime.GetNSObject<PKPass>(handle, owns: true) is { } pass)
		{
			return pass;
		}

		var error = Runtime.GetNSObject<NSError>(errorHandle);

		var underlyingError = error?.UserInfo?[NSError.UnderlyingErrorKey] as NSError;

		throw AppleWalletResult.CreateException(
			error?.Domain,
			error?.Code ?? 0,
			error?.LocalizedDescription,
			underlyingError?.UserInfo?[NSError.LocalizedDescriptionKey]?.ToString());
	}

	[DllImport(Constants.ObjectiveCLibrary, EntryPoint = "objc_msgSend")]
	private static extern nint Alloc(nint receiver, nint selector);

	[DllImport(Constants.ObjectiveCLibrary, EntryPoint = "objc_msgSend")]
	private static extern nint InitWithData(nint receiver, nint selector, nint data, out nint error);
}
