using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.Gms.Pay;

namespace Mauimazing.Wallet;

[Activity(
	Name = JavaName,
	Exported = false,
	Theme = "@android:style/Theme.Translucent.NoTitleBar",
	ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.ScreenSize | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.UiMode | ConfigChanges.Density | ConfigChanges.Keyboard | ConfigChanges.KeyboardHidden | ConfigChanges.Navigation)]
internal sealed class GoogleWalletPassActivity : Activity
{
	public const string JavaName = "mauimazing.wallet.GoogleWalletPassActivity";

	private const string SessionExtra = "mauimazing.wallet.session";

	private const int SaveRequestCode = 1;

	private static readonly Dictionary<int, Session> _sessions = [];

	private static int _lastSessionId;

	private Session? _session;

	public static void Show(Activity host, string jwt, PassSheetFlow flow)
	{
		var session = new Session(++_lastSessionId, jwt, flow);

		_sessions.Add(session.Id, session);

		try
		{
			using var intent = new Intent(host, typeof(GoogleWalletPassActivity));
			intent.PutExtra(SessionExtra, session.Id);

			host.StartActivity(intent);
		}
		catch
		{
			_sessions.Remove(session.Id);

			throw;
		}

		flow.CloseSheetWhenCanceled(() => MainThread.BeginInvokeOnMainThread(() => Cancel(session)));
	}

	public override void StartIntentSenderForResult(
		IntentSender? intent,
		int requestCode,
		Intent? fillInIntent,
		ActivityFlags flagsMask,
		ActivityFlags flagsValues,
		int extraFlags,
		Android.OS.Bundle? options) =>
		RunOnUiThread(() => LaunchSheet(() =>
			base.StartIntentSenderForResult(intent, requestCode, fillInIntent, flagsMask, flagsValues, extraFlags, options)));

	protected override void OnCreate(Android.OS.Bundle? savedInstanceState)
	{
		base.OnCreate(savedInstanceState);

		if (!_sessions.TryGetValue(Intent?.GetIntExtra(SessionExtra, 0) ?? 0, out var session))
		{
			Finish();

			return;
		}

		_session = session;
		session.Activity = this;

		if (!session.HasLaunchedSheet)
		{
			SavePasses(session);
		}
	}

	protected override void OnActivityResult(int requestCode, Result resultCode, Intent? data)
	{
		base.OnActivityResult(requestCode, resultCode, data);

		if (requestCode != SaveRequestCode || _session is not { } session)
		{
			return;
		}

		Finish();

		GoogleWalletResult.Deliver(session.Flow, (int)resultCode, data?.GetStringExtra(PayClient.ExtraApiErrorMessage));
	}

	protected override void OnDestroy()
	{
		if (IsFinishing && _session is { } session)
		{
			_sessions.Remove(session.Id);
			session.Flow.Close();
		}

		base.OnDestroy();
	}

	private static void Cancel(Session session)
	{
		_sessions.Remove(session.Id);

		session.Activity?.CloseSheet();
		session.Flow.Close();
	}

	private void SavePasses(Session session)
	{
		try
		{
			using var client = Pay.GetClient(this);

			client.SavePassesJwt(session.Jwt, this, SaveRequestCode);
		}
		catch (Exception exception)
		{
			Fail(session, exception);
		}
	}

	private void LaunchSheet(Action launch)
	{
		if (_session is not { } session || session.HasLaunchedSheet || session.Flow.Completion.IsCompleted || IsFinishing || IsDestroyed)
		{
			return;
		}

		session.HasLaunchedSheet = true;

		try
		{
			launch();
		}
		catch (Exception exception)
		{
			Fail(session, exception);
		}
	}

	private void Fail(Session session, Exception exception)
	{
		session.Flow.Fail(GoogleWalletResult.CreateShowFailure(exception));

		Finish();
	}

	private void CloseSheet()
	{
		if (IsFinishing || IsDestroyed)
		{
			return;
		}

		using var intent = new Intent(this, typeof(GoogleWalletPassActivity));
		intent.AddFlags(ActivityFlags.ClearTop | ActivityFlags.SingleTop);

		StartActivity(intent);
		Finish();
	}

	private sealed class Session
	{
		public Session(int id, string jwt, PassSheetFlow flow)
		{
			Id = id;
			Jwt = jwt;
			Flow = flow;
		}

		public int Id { get; }

		public string Jwt { get; }

		public PassSheetFlow Flow { get; }

		public GoogleWalletPassActivity? Activity { get; set; }

		public bool HasLaunchedSheet { get; set; }
	}
}
