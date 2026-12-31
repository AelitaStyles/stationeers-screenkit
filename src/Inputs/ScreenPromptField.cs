// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using Stationeers.UiKit;
using TMPro;
using UnityEngine;

namespace Stationeers.ScreenKit;

/// <summary>
/// Holds live value state for a <see cref="ScreenInputBuilder.CreatePrompt"/> control so
/// network updates stay in sync and open modals auto-close if the screen is disabled or destroyed.
/// </summary>
internal sealed class ScreenPromptField : MonoBehaviour {
	/// <summary>Visible value/placeholder label inside the prompt button.</summary>
	public TextMeshProUGUI ValueLabel;

	/// <summary>Optional backing inline input used when <see cref="ScreenInputBuilder.PreferInlineInput"/> is enabled.</summary>
	public ScreenInlineInput InlineInput;

	/// <summary>Current stored raw string value.</summary>
	public string CurrentValue = string.Empty;

	/// <summary>Placeholder text displayed when <see cref="CurrentValue"/> is empty.</summary>
	public string Placeholder = string.Empty;

	/// <summary>Updates the stored value and refreshes the backing inline input or fallback label.</summary>
	public void SetValue(string value) {
		CurrentValue = value ?? string.Empty;
		if (InlineInput != null) {
			InlineInput.SetValue(CurrentValue, notify: false);
			return;
		}
		RefreshDisplay();
	}

	/// <summary>Synchronises <see cref="CurrentValue"/> from an inline submit without re-entering <see cref="ScreenInlineInput"/>.</summary>
	public void SyncFromInline(string value) => CurrentValue = value ?? string.Empty;

	/// <summary>Updates <see cref="ValueLabel"/> directly when no <see cref="InlineInput"/> is attached.</summary>
	public void RefreshDisplay() {
		if (ValueLabel == null) return;
		bool hasText = !string.IsNullOrEmpty(CurrentValue);
		ValueLabel.text = hasText ? CurrentValue : Placeholder;
		ValueLabel.color = hasText ? ScreenTheme.TextPrimary : ScreenTheme.TextMuted;
		ValueLabel.fontStyle = hasText ? FontStyles.Normal : FontStyles.Italic;
	}

	private void OnDisable() => TextPromptModal.CloseIfOwner(this);

	private void OnDestroy() => TextPromptModal.CloseIfOwner(this);
}
