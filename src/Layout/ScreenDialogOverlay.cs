// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

using Stationeers.UiKit;

namespace Stationeers.ScreenKit;

/// <summary>
/// Diegetic WorldSpace in-screen dialog overlay hosted inside a Console, Computer, Laptop, or Tablet
/// screen <see cref="RectTransform"/>. Renders text prompts and destructive confirmations directly on
/// the 3D screen glass instead of opening out-of-universe HUD popup modals.
/// </summary>
public sealed class ScreenDialogOverlay {
	/// <summary>Declarative request options for <see cref="ShowPrompt(PromptRequest)"/>.</summary>
	public sealed class PromptRequest {
		/// <summary>Header title displayed at the top of the card.</summary>
		public string Title { get; set; }
		/// <summary>Placeholder hint shown inside an empty input field.</summary>
		public string Placeholder { get; set; }
		/// <summary>Initial value populated in the input field.</summary>
		public string InitialValue { get; set; }
		/// <summary>Confirm button text (defaults to <c>OK</c>).</summary>
		public string ConfirmLabel { get; set; } = "OK";
		/// <summary>Whether submitting a blank value is permitted.</summary>
		public bool AllowEmpty { get; set; }
		/// <summary>Optional maximum character count (<c>0</c> = unlimited).</summary>
		public int CharacterLimit { get; set; }
		/// <summary>Callback invoked with the submitted trimmed text.</summary>
		public Action<string> OnSubmit { get; set; }
	}

	/// <summary>Declarative request options for <see cref="ShowConfirm(ConfirmRequest)"/>.</summary>
	public sealed class ConfirmRequest {
		/// <summary>Header title displayed at the top of the card.</summary>
		public string Title { get; set; }
		/// <summary>Explanatory body copy displayed above the action buttons.</summary>
		public string Body { get; set; }
		/// <summary>Confirm button label (defaults to <c>Confirm</c>).</summary>
		public string ConfirmLabel { get; set; } = "Confirm";
		/// <summary>Confirm button colour variant (defaults to <see cref="ScreenVariant.Danger"/>).</summary>
		public ScreenVariant ConfirmVariant { get; set; } = ScreenVariant.Danger;
		/// <summary>Callback invoked when the user confirms.</summary>
		public Action OnConfirm { get; set; }
	}

	private readonly RectTransform _hostRoot;
	private readonly bool _unlockCursor;
	private readonly Func<bool> _focusValidator;

	private GameObject _activeOverlay;
	private ScreenInlineInput _activeInput;

	/// <summary>Whether an in-screen prompt or confirmation dialog is currently displayed.</summary>
	public bool IsOpen => _activeOverlay != null;

	private ScreenDialogOverlay(RectTransform hostRoot, bool unlockCursor, Func<bool> focusValidator) {
		_hostRoot = hostRoot;
		_unlockCursor = unlockCursor;
		_focusValidator = focusValidator;
	}

	/// <summary>Creates a diegetic dialog overlay controller mounted on <paramref name="hostRoot"/>.</summary>
	public static ScreenDialogOverlay Create(
		RectTransform hostRoot,
		bool unlockCursor = false,
		Func<bool> focusValidator = null
	) => new(hostRoot, unlockCursor, focusValidator);

	/// <summary>Displays an in-screen text prompt card configured by <paramref name="request"/>.</summary>
	public void ShowPrompt(PromptRequest request) {
		if (request == null) return;
		ShowPrompt(
			request.Title,
			request.Placeholder,
			request.InitialValue,
			request.OnSubmit,
			request.ConfirmLabel ?? "OK",
			request.AllowEmpty,
			request.CharacterLimit
		);
	}

	/// <summary>
	/// Displays an in-screen text prompt card with an auto-focused <see cref="ScreenInlineInput"/>.
	/// Pressing Enter or clicking confirm submits the trimmed value; Escape, Cancel, or clicking the scrim dismisses.
	/// </summary>
	public void ShowPrompt(
		string title,
		string placeholder,
		string initialValue,
		Action<string> onSubmit,
		string confirmLabel = "OK",
		bool allowEmpty = false,
		int characterLimit = 0
	) {
		if (_hostRoot == null) return;
		Dismiss();

		Action<string> trySubmit = raw => {
			string trimmed = raw?.Trim() ?? string.Empty;
			if (!allowEmpty && string.IsNullOrEmpty(trimmed)) return;
			Dismiss();
			onSubmit?.Invoke(trimmed);
		};

		(_activeOverlay, _activeInput) = ScreenDialogCardBuilder.BuildPrompt(
			_hostRoot,
			title,
			placeholder,
			initialValue,
			confirmLabel,
			characterLimit,
			_unlockCursor,
			_focusValidator,
			trySubmit,
			Dismiss
		);
		_activeOverlay.transform.SetAsLastSibling();
		_activeInput?.Focus(selectAllOnFocus: true);
	}

	/// <summary>Displays an in-screen confirmation card configured by <paramref name="request"/>.</summary>
	public void ShowConfirm(ConfirmRequest request) {
		if (request == null) return;
		ShowConfirm(
			request.Title,
			request.Body,
			request.ConfirmLabel ?? "Confirm",
			request.OnConfirm,
			request.ConfirmVariant
		);
	}

	/// <summary>
	/// Displays an in-screen confirmation card (for destructive actions such as Delete, Wipe, or Unformat).
	/// Pressing Escape, Cancel, or clicking the scrim dismisses.
	/// </summary>
	public void ShowConfirm(
		string title,
		string body,
		string confirmLabel,
		Action onConfirm,
		ScreenVariant confirmVariant = ScreenVariant.Danger
	) {
		if (_hostRoot == null) return;
		Dismiss();

		_activeOverlay = ScreenDialogCardBuilder.BuildConfirm(
			_hostRoot,
			title,
			body,
			confirmLabel,
			confirmVariant,
			() => {
				Dismiss();
				onConfirm?.Invoke();
			},
			Dismiss
		);
		_activeOverlay.transform.SetAsLastSibling();
	}

	/// <summary>Blurs any active prompt input and destroys the active in-screen dialog overlay.</summary>
	public void Dismiss() {
		if (_activeInput != null) {
			_activeInput.Blur();
			_activeInput = null;
		}
		if (_activeOverlay != null) {
			Object.Destroy(_activeOverlay);
			_activeOverlay = null;
		}
	}
}

/// <summary>Dismisses an active <see cref="ScreenDialogOverlay"/> when the user presses Escape.</summary>
internal sealed class ScreenDialogEscapeWatcher : MonoBehaviour {
	internal Action OnDismiss { get; set; }

	private void Update() {
		if (Input.GetKeyDown(KeyCode.Escape)) {
			OnDismiss?.Invoke();
		}
	}
}

/// <summary>Builds diegetic WorldSpace prompt and confirmation cards for <see cref="ScreenDialogOverlay"/>.</summary>
internal static class ScreenDialogCardBuilder {
	internal static (GameObject Overlay, ScreenInlineInput Input) BuildPrompt(
		RectTransform hostRoot,
		string title,
		string placeholder,
		string initialValue,
		string confirmLabel,
		int characterLimit,
		bool unlockCursor,
		Func<bool> focusValidator,
		Action<string> onSubmit,
		Action onCancel
	) {
		GameObject overlay = ScreenDialogChromeBuilder.CreateScrim(hostRoot, onCancel);
		Transform card = ScreenDialogChromeBuilder.CreateDialogCard(overlay.transform, hostRoot, title);

		ScreenInlineInput input = ScreenInputBuilder.CreateInlineInput(
			card,
			placeholder: placeholder ?? string.Empty,
			initialValue: initialValue ?? string.Empty,
			onValueChanged: null,
			onSubmitted: onSubmit,
			height: 28f,
			fontSize: 12.5f,
			unlockCursorWhenFocused: unlockCursor,
			focusValidator: focusValidator,
			multiLine: false,
			markdown: false,
			showScrollbar: false
		);
		if (characterLimit > 0 && input != null) {
			input.MaxLength = characterLimit;
		}

		AddButtonRow(card, confirmLabel ?? "OK", ScreenVariant.Light, () => onSubmit?.Invoke(input.Value), onCancel);
		return (overlay, input);
	}

	internal static GameObject BuildConfirm(
		RectTransform hostRoot,
		string title,
		string body,
		string confirmLabel,
		ScreenVariant confirmVariant,
		Action onConfirm,
		Action onCancel
	) {
		GameObject overlay = ScreenDialogChromeBuilder.CreateScrim(hostRoot, onCancel);
		Transform card = ScreenDialogChromeBuilder.CreateDialogCard(overlay.transform, hostRoot, title);

		if (!string.IsNullOrEmpty(body)) {
			ScreenDisplayBuilder.CreateWrappedText(card, body, ScreenTheme.TextMuted, fontSize: 12f);
		}

		AddButtonRow(card, confirmLabel ?? "Confirm", confirmVariant, onConfirm, onCancel);
		return overlay;
	}

	private static void AddButtonRow(
		Transform card,
		string confirmLabel,
		ScreenVariant confirmVariant,
		Action onConfirm,
		Action onCancel
	) {
		GameObject row = ScreenBuilder.CreateRow(card, "DialogActions", height: 26f, spacing: 6f);
		UiPrimitives.AddFlexSpacer(row.transform, "DialogSpacer");
		ScreenButtonBuilder.CreateCompactButton(row.transform, "Cancel", onCancel, width: 72f, height: 25f, fontSize: 11f, variant: ScreenVariant.Neutral);
		ScreenButtonBuilder.CreateCompactButton(row.transform, confirmLabel, onConfirm, width: 82f, height: 25f, fontSize: 11f, variant: confirmVariant);
	}
}

/// <summary>Builds the dimmed backdrop scrim and framed dialog card shell for <see cref="ScreenDialogCardBuilder"/>.</summary>
internal static class ScreenDialogChromeBuilder {
	internal static GameObject CreateScrim(RectTransform hostRoot, Action onDismiss) {
		GameObject scrim = ScreenOverlayHelper.CreateDismissScrim(hostRoot, "ScreenDialogOverlay", ScreenOverlayHelper.DefaultScrimColor, onDismiss);
		ScreenDialogEscapeWatcher watcher = scrim.AddComponent<ScreenDialogEscapeWatcher>();
		watcher.OnDismiss = onDismiss;
		return scrim;
	}

	internal static Transform CreateDialogCard(Transform scrim, RectTransform hostRoot, string title) {
		float hostW = hostRoot != null && hostRoot.rect.width > 50f ? hostRoot.rect.width : 420f;
		float cardWidth = Mathf.Clamp(hostW - 44f, 236f, 340f);

		GameObject outer = UiPrimitives.CreateChild(
			scrim, "DialogCard", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
		RectTransform rt = outer.GetComponent<RectTransform>();
		rt.anchorMin = new Vector2(0.5f, 0.5f);
		rt.anchorMax = new Vector2(0.5f, 0.5f);
		rt.pivot = new Vector2(0.5f, 0.5f);
		rt.anchoredPosition = Vector2.zero;
		rt.sizeDelta = new Vector2(cardWidth, 0f);

		UiPrimitives.ConfigureSlicedImage(outer.GetComponent<Image>(), ScreenAssets.FramedPanel, Color.white, raycastTarget: true);
		UiPrimitives.ConfigureVerticalLayout(
			outer.GetComponent<VerticalLayoutGroup>(),
			spacing: 8f,
			padding: new RectOffset(14, 14, 12, 12),
			expandHeight: false
		);
		ContentSizeFitter fitter = outer.GetComponent<ContentSizeFitter>();
		fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
		fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

		TextMeshProUGUI titleLbl = UiPrimitives.CreateLabel(
			outer.transform, (title ?? string.Empty).ToUpperInvariant(), 12.5f, ScreenTheme.TextPrimary, FontStyles.Bold);
		titleLbl.enableWordWrapping = false;
		titleLbl.overflowMode = TextOverflowModes.Ellipsis;
		titleLbl.raycastTarget = false;
		UiPrimitives.SetFixedHeight(titleLbl.gameObject.AddComponent<LayoutElement>(), 18f, flexibleWidth: 1f);

		return outer.transform;
	}
}
