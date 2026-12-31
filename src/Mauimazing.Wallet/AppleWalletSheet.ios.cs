using CoreFoundation;
using PassKit;
using UIKit;

namespace Mauimazing.Wallet;

internal sealed class AppleWalletSheet : PKAddPassesViewController
{
	private static readonly TimeSpan _presentationTimeout = TimeSpan.FromSeconds(15);

	private readonly PKPass[] _passes;

	private readonly PassSheetFlow _flow;

	private bool _isPresented;

	private bool _isDismissalRequested;

	private bool _isCanceled;

	private AppleWalletSheet(PKPass[] passes, PassSheetFlow flow)
		: base(passes)
	{
		_passes = passes;
		_flow = flow;

		Finished += (_, _) => Dismiss();
	}

	public static void Show(PKPass[] passes, PassSheetFlow flow)
	{
		var presenter = WindowStateManager.Default.GetCurrentUIViewController();

		if (presenter is null || presenter.IsBeingDismissed || !IsOnScreen(presenter))
		{
			flow.Fail(CreateNoPageException());

			return;
		}

		var sheet = new AppleWalletSheet(passes, flow);

		presenter.PresentViewController(sheet, true, sheet.OnPresented);

		DispatchQueue.MainQueue.DispatchAfter(new DispatchTime(DispatchTime.Now, _presentationTimeout), sheet.EndIfNotPresented);

		flow.CloseSheetWhenCanceled(() => MainThread.BeginInvokeOnMainThread(sheet.Cancel));
	}

	public override void ViewDidAppear(bool animated)
	{
		base.ViewDidAppear(animated);

		DismissIfRequested();
	}

	public override void ViewDidDisappear(bool animated)
	{
		base.ViewDidDisappear(animated);

		var isBeingDismissed = IsBeingDismissed;

		DispatchQueue.MainQueue.DispatchAsync(() =>
		{
			if (isBeingDismissed || PresentingViewController is null)
			{
				DeliverResult();
			}
		});
	}

	private static bool IsOnScreen(UIViewController controller) =>
		controller.ViewIfLoaded?.Window is not null || controller.PresentingViewController is not null;

	private static InvalidOperationException CreateNoPageException() =>
		new("The app has no page that can show the sheet of Apple Wallet. The current page may be closing.");

	private void OnPresented()
	{
		_isPresented = true;

		DismissIfRequested();
	}

	private void EndIfNotPresented()
	{
		if (_isPresented || PresentingViewController is not null)
		{
			return;
		}

		if (_isDismissalRequested)
		{
			DeliverResult();
		}
		else
		{
			_flow.Fail(CreateNoPageException());
		}
	}

	private void Cancel()
	{
		if (!_isDismissalRequested)
		{
			_isCanceled = true;

			Dismiss();
		}
	}

	private void DismissIfRequested()
	{
		if (_isDismissalRequested || _flow.Completion.IsCompleted)
		{
			Dismiss();
		}
	}

	private void Dismiss()
	{
		_isDismissalRequested = true;

		if (!_isPresented || IsBeingDismissed)
		{
			return;
		}

		if (PresentingViewController is { } presenter)
		{
			presenter.DismissViewController(true, DeliverResult);
		}
		else
		{
			DeliverResult();
		}
	}

	private void DeliverResult()
	{
		if (_flow.Completion.IsCompleted)
		{
			return;
		}

		if (_isCanceled)
		{
			_flow.Close();

			return;
		}

		try
		{
			using var library = new PKPassLibrary();

			AppleWalletResult.Deliver(_flow, _passes.Select(library.Contains));
		}
		catch (Exception exception)
		{
			_flow.Fail(AppleWalletResult.CreateFailure(exception));
		}
	}
}
