using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Mauimazing.Wallet.Sample;

public sealed class MainViewModel : INotifyPropertyChanged
{
	private readonly IGoogleWalletPasses _googleWalletPasses;

	private string _jwt = string.Empty;

	private bool _isAddingGooglePass;

	private bool _offersGoogleWallet;

	private string _googleCanAddPassesResult = "…";

	private string _googleStatus;

	private string _googleResult = string.Empty;

	public MainViewModel(IAppleWalletPasses appleWalletPasses, IGoogleWalletPasses googleWalletPasses)
	{
		ArgumentNullException.ThrowIfNull(appleWalletPasses);
		ArgumentNullException.ThrowIfNull(googleWalletPasses);

		_googleWalletPasses = googleWalletPasses;

		var device = DeviceInfo.Current;

		IsGoogleSupported = googleWalletPasses.IsSupported;

		Providers =
		[
			new ProviderStatus("Apple Wallet", appleWalletPasses.IsSupported, "The plugin doesn't add passes to Apple Wallet on this platform."),
			new ProviderStatus("Google Wallet", IsGoogleSupported, GetGoogleStatusDetail(IsGoogleSupported, device.Platform)),
		];

		_googleStatus = IsGoogleSupported
			? "Paste a JWT and tap the button to show the sheet of Google Wallet."
			: "This device can't add passes to Google Wallet.";

		AppleInjectedResult = FormatBool(appleWalletPasses.IsSupported);
		AppleStaticResult = FormatBool(AppleWalletPasses.Default.IsSupported);
		AppleSameInstanceResult = FormatBool(ReferenceEquals(appleWalletPasses, AppleWalletPasses.Default));

		GoogleInjectedResult = FormatBool(IsGoogleSupported);
		GoogleStaticResult = FormatBool(GoogleWalletPasses.Default.IsSupported);
		GoogleSameInstanceResult = FormatBool(ReferenceEquals(googleWalletPasses, GoogleWalletPasses.Default));

		Platform = $"{device.Platform} {device.VersionString}";
		Model = $"{device.Manufacturer} {device.Model}";
		Idiom = device.Idiom.ToString();
		DeviceKind = device.DeviceType == DeviceType.Virtual ? "Emulator or simulator" : "Physical device";

		AddGooglePassCommand = new Command(
			async () => await AddGooglePassAsync(),
			() => IsGoogleSupported && !IsAddingGooglePass && !string.IsNullOrWhiteSpace(Jwt));
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	public Command AddGooglePassCommand { get; }

	public IReadOnlyList<ProviderStatus> Providers { get; }

	public bool IsGoogleSupported { get; }

	public string Jwt
	{
		get => _jwt;
		set
		{
			if (SetProperty(ref _jwt, value))
			{
				AddGooglePassCommand.ChangeCanExecute();
			}
		}
	}

	public bool IsAddingGooglePass
	{
		get => _isAddingGooglePass;
		private set
		{
			if (SetProperty(ref _isAddingGooglePass, value))
			{
				AddGooglePassCommand.ChangeCanExecute();
			}
		}
	}

	public bool OffersGoogleWallet
	{
		get => _offersGoogleWallet;
		private set => SetProperty(ref _offersGoogleWallet, value);
	}

	public string GoogleCanAddPassesResult
	{
		get => _googleCanAddPassesResult;
		private set => SetProperty(ref _googleCanAddPassesResult, value);
	}

	public string GoogleStatus
	{
		get => _googleStatus;
		private set => SetProperty(ref _googleStatus, value);
	}

	public string GoogleResult
	{
		get => _googleResult;
		private set => SetProperty(ref _googleResult, value);
	}

	public string AppleInjectedResult { get; }

	public string AppleStaticResult { get; }

	public string AppleSameInstanceResult { get; }

	public string GoogleInjectedResult { get; }

	public string GoogleStaticResult { get; }

	public string GoogleSameInstanceResult { get; }

	public string Platform { get; }

	public string Model { get; }

	public string Idiom { get; }

	public string DeviceKind { get; }

	public async Task CheckGoogleWalletAsync()
	{
		if (!IsGoogleSupported)
		{
			GoogleCanAddPassesResult = "not supported";

			return;
		}

		try
		{
			OffersGoogleWallet = await _googleWalletPasses.CanAddPassesAsync();
			GoogleCanAddPassesResult = FormatBool(OffersGoogleWallet);
		}
		catch (Exception exception)
		{
			OffersGoogleWallet = false;
			GoogleCanAddPassesResult = exception.GetType().Name;
		}
	}

	private async Task AddGooglePassAsync()
	{
		IsAddingGooglePass = true;
		GoogleResult = string.Empty;
		GoogleStatus = "Waiting for the sheet of Google Wallet…";

		try
		{
			await _googleWalletPasses.AddPassAsync(Jwt.Trim());

			GoogleResult = "completed";
			GoogleStatus = "The passes of the JWT are in Google Wallet.";
		}
		catch (OperationCanceledException)
		{
			GoogleResult = nameof(OperationCanceledException);
			GoogleStatus = "The sheet was closed before the pass was added.";
		}
		catch (GoogleWalletPassException exception)
		{
			GoogleResult = nameof(GoogleWalletPassException);
			GoogleStatus = $"Google Wallet failed with {nameof(GoogleWalletPassError)}.{exception.Error}: {exception.Message}";
		}
		catch (Exception exception)
		{
			GoogleResult = exception.GetType().Name;
			GoogleStatus = $"The pass wasn't added: {exception.Message}";
		}
		finally
		{
			IsAddingGooglePass = false;
		}
	}

	private bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
	{
		if (EqualityComparer<T>.Default.Equals(field, value))
		{
			return false;
		}

		field = value;
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

		return true;
	}

	private static string FormatBool(bool value) => value ? "true" : "false";

	private static string GetGoogleStatusDetail(bool isSupported, DevicePlatform platform)
	{
		if (platform != DevicePlatform.Android)
		{
			return "The plugin doesn't add passes to Google Wallet on this platform.";
		}

		return isSupported
			? "Google Play services can show the sheet of Google Wallet on this device."
			: "Google Play services are missing, turned off or out of date, so Google Wallet can't show its sheet.";
	}
}
