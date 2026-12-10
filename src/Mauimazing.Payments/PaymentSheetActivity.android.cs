using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.Gms.Wallet;
using Android.Gms.Wallet.Contract;
using Android.Runtime;
using AndroidX.Activity;
using AndroidX.Activity.Result;

namespace Mauimazing.Payments;

[Activity(
	Name = JavaName,
	Exported = false,
	Theme = "@android:style/Theme.Translucent.NoTitleBar",
	ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.ScreenSize | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.UiMode | ConfigChanges.Density | ConfigChanges.Keyboard | ConfigChanges.KeyboardHidden | ConfigChanges.Navigation)]
internal sealed class PaymentSheetActivity : ComponentActivity, IActivityResultCallback, Android.Gms.Tasks.IOnCompleteListener
{
	public const string JavaName = "mauimazing.payments.PaymentSheetActivity";

	private const string SessionExtra = "mauimazing.payments.session";

	private static readonly Dictionary<int, Session> _sessions = [];

	private static int _lastSessionId;

	private ActivityResultLauncher? _launcher;

	private Session? _session;

	public static void Show(Activity host, string requestJson, GooglePayEnvironment environment, PaymentFlow flow)
	{
		var session = new Session(++_lastSessionId, requestJson, environment, flow);

		_sessions.Add(session.Id, session);

		try
		{
			using var intent = new Intent(host, typeof(PaymentSheetActivity));
			intent.PutExtra(SessionExtra, session.Id);

			host.StartActivity(intent);
		}
		catch
		{
			_sessions.Remove(session.Id);

			throw;
		}

		flow.Completion.ContinueWith(
			static (_, state) => MainThread.BeginInvokeOnMainThread(() => End((Session)state!)),
			session,
			CancellationToken.None,
			TaskContinuationOptions.ExecuteSynchronously,
			TaskScheduler.Default);
	}

	public void OnComplete(Android.Gms.Tasks.Task task)
	{
		if (_session is not { } session || session.HasLaunchedSheet || session.Flow.Completion.IsCompleted || IsFinishing || IsDestroyed)
		{
			return;
		}

		session.HasLaunchedSheet = true;

		try
		{
			_launcher?.Launch(task);
		}
		catch (Exception exception)
		{
			Fail(session, exception);
		}
	}

	public void OnActivityResult(Java.Lang.Object? result)
	{
		if (_session is not { } session)
		{
			return;
		}

		Finish();

		_ = DeliverAsync(session.Flow, result);
	}

	protected override void OnCreate(Android.OS.Bundle? savedInstanceState)
	{
		base.OnCreate(savedInstanceState);

		_launcher = RegisterForActivityResult(new TaskResultContracts.GetPaymentDataResult(), this);

		if (!_sessions.TryGetValue(Intent?.GetIntExtra(SessionExtra, 0) ?? 0, out var session))
		{
			Finish();

			return;
		}

		_session = session;
		session.Activity = this;

		if (!session.HasLaunchedSheet)
		{
			LoadPaymentData(session);
		}
	}

	protected override void OnDestroy()
	{
		if (IsFinishing && _session is { } session)
		{
			session.Flow.Close();
		}

		base.OnDestroy();
	}

	private static void End(Session session)
	{
		_sessions.Remove(session.Id);

		session.Activity?.CloseSheet();
		session.Activity = null;
	}

	private static async Task DeliverAsync(PaymentFlow flow, Java.Lang.Object? result)
	{
		try
		{
			var taskResult = result.JavaCast<ApiTaskResult>();

			if (taskResult?.Status is not { } status)
			{
				flow.Fail(new PaymentSheetException(PaymentSheetError.Unknown, "Google Pay returned no result."));

				return;
			}

			if (!status.IsSuccess)
			{
				var exception = GooglePayError.CreateException(status.StatusCode, status.StatusMessage);

				if (exception is OperationCanceledException)
				{
					flow.Close();
				}
				else
				{
					flow.Fail(exception);
				}

				return;
			}

			var token = GooglePayResult.ReadToken(taskResult.Result.JavaCast<PaymentData>()?.ToJson());

			await flow.ConfirmAsync(token).ConfigureAwait(false);

			flow.Close();
		}
		catch (PaymentSheetException exception)
		{
			flow.Fail(exception);
		}
		catch (Exception exception)
		{
			flow.Fail(new PaymentSheetException(
				PaymentSheetError.Unknown,
				$"The result of Google Pay couldn't be read. ({exception.GetType().Name}: {exception.Message})",
				exception));
		}
	}

	private void LoadPaymentData(Session session)
	{
		try
		{
			using var request = PaymentDataRequest.FromJson(session.RequestJson);
			using var client = GooglePayClient.Create(this, session.Environment);

			client.LoadPaymentData(request).AddOnCompleteListener(this);
		}
		catch (Exception exception)
		{
			Fail(session, exception);
		}
	}

	private void Fail(Session session, Exception exception)
	{
		session.Flow.Fail(new PaymentSheetException(
			PaymentSheetError.Unknown,
			$"The payment sheet of Google Pay couldn't be shown. ({exception.GetType().Name}: {exception.Message})",
			exception));

		Finish();
	}

	private void CloseSheet()
	{
		if (IsFinishing || IsDestroyed)
		{
			return;
		}

		using var intent = new Intent(this, typeof(PaymentSheetActivity));
		intent.AddFlags(ActivityFlags.ClearTop | ActivityFlags.SingleTop);

		StartActivity(intent);
		Finish();
	}

	private sealed class Session
	{
		public Session(int id, string requestJson, GooglePayEnvironment environment, PaymentFlow flow)
		{
			Id = id;
			RequestJson = requestJson;
			Environment = environment;
			Flow = flow;
		}

		public int Id { get; }

		public string RequestJson { get; }

		public GooglePayEnvironment Environment { get; }

		public PaymentFlow Flow { get; }

		public PaymentSheetActivity? Activity { get; set; }

		public bool HasLaunchedSheet { get; set; }
	}
}
