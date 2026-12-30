using System.Diagnostics.CodeAnalysis;
using Android.Gms.Common;
using Android.Gms.Extensions;
using Android.Gms.Pay;
using Android.Util;

namespace Mauimazing.Wallet;

internal sealed partial class GoogleWalletPassesImplementation
{
	private const string LogTag = "Mauimazing.Wallet";

	[DynamicDependency(DynamicallyAccessedMemberTypes.PublicParameterlessConstructor, typeof(GoogleWalletPassActivity))]
	public GoogleWalletPassesImplementation()
	{
	}

	public bool IsSupported
	{
		get
		{
			try
			{
				return Android.App.Application.Context is { } context
					&& GoogleApiAvailabilityLight.Instance.IsGooglePlayServicesAvailable(context) == ConnectionResult.Success;
			}
			catch (Java.Lang.Throwable)
			{
				return false;
			}
		}
	}

	private static async partial Task<bool> CanAddPassesOnPlatformAsync(CancellationToken cancellationToken)
	{
		try
		{
			using var client = Pay.GetClient(Android.App.Application.Context);

			var status = await client.GetPayApiAvailabilityStatus(PayClientRequestType.SavePassesJwt)
				.AsAsync<Java.Lang.Integer>()
				.WaitAsync(cancellationToken)
				.ConfigureAwait(false);

			return status?.IntValue() == PayApiAvailabilityStatus.Available;
		}
		catch (Exception exception) when (exception is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
		{
			Log.Warn(LogTag, $"Google couldn't say whether it offers Google Wallet to this user, which counts as no. ({exception.GetType().Name}: {exception.Message})");

			return false;
		}
	}

	private static partial void ShowSheetOnMainThread(string jwt, PassSheetFlow flow)
	{
		var activity = Platform.CurrentActivity
			?? throw new InvalidOperationException("The app has no activity to show the sheet of Google Wallet in.");

		GoogleWalletPassActivity.Show(activity, jwt, flow);
	}
}
