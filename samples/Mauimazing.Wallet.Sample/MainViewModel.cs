using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Mauimazing.Wallet.Sample;

public sealed class MainViewModel : INotifyPropertyChanged
{
	private static readonly PickOptions _passPickOptions = new()
	{
		PickerTitle = "Pick .pkpass files",
		FileTypes = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
		{
			[DevicePlatform.iOS] = ["com.apple.pkpass-data", "com.apple.pkpass"],
		}),
	};

	private readonly IAppleWalletPasses _appleWalletPasses;

	private readonly IGoogleWalletPasses _googleWalletPasses;

	private FileResult[] _applePasses = [];

	private bool _isAddingApplePasses;

	private bool _isInAppleWallet;

	private string _applePassNames = "No file picked";

	private string _appleContainsResult = string.Empty;

	private string _appleStatus;

	private string _appleResult = string.Empty;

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

		_appleWalletPasses = appleWalletPasses;
		_googleWalletPasses = googleWalletPasses;

		var device = DeviceInfo.Current;

		IsAppleSupported = appleWalletPasses.IsSupported;
		IsGoogleSupported = googleWalletPasses.IsSupported;

		Providers =
		[
			new ProviderStatus("Apple Wallet", IsAppleSupported, GetAppleStatusDetail(IsAppleSupported, device.Platform)),
			new ProviderStatus("Google Wallet", IsGoogleSupported, GetGoogleStatusDetail(IsGoogleSupported, device.Platform)),
		];

		_appleStatus = IsAppleSupported
			? "Pick a .pkpass file, or several to add them in one sheet."
			: "This device can't add passes to Apple Wallet.";

		_googleStatus = IsGoogleSupported
			? "Paste a JWT and tap the button to show the sheet of Google Wallet."
			: "This device can't add passes to Google Wallet.";

		AppleInjectedResult = FormatBool(IsAppleSupported);
		AppleStaticResult = FormatBool(AppleWalletPasses.Default.IsSupported);
		AppleSameInstanceResult = FormatBool(ReferenceEquals(appleWalletPasses, AppleWalletPasses.Default));

		GoogleInjectedResult = FormatBool(IsGoogleSupported);
		GoogleStaticResult = FormatBool(GoogleWalletPasses.Default.IsSupported);
		GoogleSameInstanceResult = FormatBool(ReferenceEquals(googleWalletPasses, GoogleWalletPasses.Default));

		Platform = $"{device.Platform} {device.VersionString}";
		Model = $"{device.Manufacturer} {device.Model}";
		Idiom = device.Idiom.ToString();
		DeviceKind = device.DeviceType == DeviceType.Virtual ? "Emulator or simulator" : "Physical device";

		PickApplePassesCommand = new Command(
			async () => await PickApplePassesAsync(),
			() => IsAppleSupported && !IsAddingApplePasses);

		AddApplePassesCommand = new Command(
			async () => await AddApplePassesAsync(),
			() => IsAppleSupported && !IsAddingApplePasses && _applePasses.Length > 0);

		AddGooglePassCommand = new Command(
			async () => await AddGooglePassAsync(),
			() => IsGoogleSupported && !IsAddingGooglePass && !string.IsNullOrWhiteSpace(Jwt));
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	public Command PickApplePassesCommand { get; }

	public Command AddApplePassesCommand { get; }

	public Command AddGooglePassCommand { get; }

	public IReadOnlyList<ProviderStatus> Providers { get; }

	public bool IsAppleSupported { get; }

	public bool IsGoogleSupported { get; }

	public bool IsAddingApplePasses
	{
		get => _isAddingApplePasses;
		private set
		{
			if (SetProperty(ref _isAddingApplePasses, value))
			{
				PickApplePassesCommand.ChangeCanExecute();
				AddApplePassesCommand.ChangeCanExecute();
			}
		}
	}

	public bool IsInAppleWallet
	{
		get => _isInAppleWallet;
		private set
		{
			if (SetProperty(ref _isInAppleWallet, value))
			{
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(OffersAppleWallet)));
			}
		}
	}

	public bool OffersAppleWallet => IsAppleSupported && !IsInAppleWallet;

	public string ApplePassNames
	{
		get => _applePassNames;
		private set => SetProperty(ref _applePassNames, value);
	}

	public string AppleContainsResult
	{
		get => _appleContainsResult;
		private set => SetProperty(ref _appleContainsResult, value);
	}

	public string AppleStatus
	{
		get => _appleStatus;
		private set => SetProperty(ref _appleStatus, value);
	}

	public string AppleResult
	{
		get => _appleResult;
		private set => SetProperty(ref _appleResult, value);
	}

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

	private async Task PickApplePassesAsync()
	{
		try
		{
			FileResult[] files = [.. (await FilePicker.Default.PickMultipleAsync(_passPickOptions) ?? []).OfType<FileResult>()];

			if (files.Length == 0)
			{
				return;
			}

			_applePasses = files;
			IsInAppleWallet = false;
			AddApplePassesCommand.ChangeCanExecute();

			ApplePassNames = string.Join(", ", files.Select(static file => file.FileName));
			AppleResult = string.Empty;
			AppleStatus = "Tap the button to show the sheet of Apple Wallet.";

			await CheckApplePassesAsync();

			if (IsInAppleWallet)
			{
				AppleStatus = "There is nothing to add. Pick other files to see the button again.";
			}
		}
		catch (Exception exception)
		{
			AppleStatus = $"The files couldn't be picked: {exception.Message}";
		}
	}

	private async Task CheckApplePassesAsync()
	{
		var files = _applePasses;

		try
		{
			var held = 0;

			foreach (var file in files)
			{
				await using var pass = await file.OpenReadAsync();

				if (await _appleWalletPasses.ContainsPassAsync(pass))
				{
					held++;
				}
			}

			if (files != _applePasses)
			{
				return;
			}

			IsInAppleWallet = held == files.Length;
			AppleContainsResult = files.Length == 1 ? FormatBool(held == 1) : $"true for {held} of {files.Length}";
		}
		catch (AppleWalletPassException exception)
		{
			AppleContainsResult = $"{nameof(AppleWalletPassError)}.{exception.Error}";
			AppleStatus = exception.Message;
		}
		catch (Exception exception)
		{
			AppleContainsResult = exception.GetType().Name;
			AppleStatus = exception.Message;
		}
	}

	private async Task AddApplePassesAsync()
	{
		IsAddingApplePasses = true;
		AppleResult = string.Empty;
		AppleStatus = "Waiting for the sheet of Apple Wallet…";

		List<Stream> passes = [];

		try
		{
			foreach (var file in _applePasses)
			{
				passes.Add(await file.OpenReadAsync());
			}

			if (passes.Count == 1)
			{
				await _appleWalletPasses.AddPassAsync(passes[0]);
			}
			else
			{
				await _appleWalletPasses.AddPassesAsync(passes);
			}

			AppleResult = "completed";
			AppleStatus = passes.Count == 1 ? "The pass is in Apple Wallet." : "All the passes are in Apple Wallet.";
		}
		catch (OperationCanceledException)
		{
			AppleResult = nameof(OperationCanceledException);
			AppleStatus = passes.Count == 1
				? "The sheet was closed before the pass was added."
				: "The sheet was closed, and Apple Wallet doesn't hold all the passes.";
		}
		catch (AppleWalletPassException exception)
		{
			AppleResult = nameof(AppleWalletPassException);
			AppleStatus = $"Apple Wallet failed with {nameof(AppleWalletPassError)}.{exception.Error}: {exception.Message}";
		}
		catch (Exception exception)
		{
			AppleResult = exception.GetType().Name;
			AppleStatus = $"The pass wasn't added: {exception.Message}";
		}
		finally
		{
			foreach (var pass in passes)
			{
				await pass.DisposeAsync();
			}

			IsAddingApplePasses = false;
		}

		if (AppleResult != nameof(AppleWalletPassException))
		{
			await CheckApplePassesAsync();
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

	private static string GetAppleStatusDetail(bool isSupported, DevicePlatform platform)
	{
		if (platform != DevicePlatform.iOS)
		{
			return "The plugin doesn't add passes to Apple Wallet on this platform.";
		}

		return isSupported
			? "This device can add passes to Apple Wallet."
			: "This device can't add passes to Apple Wallet.";
	}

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
