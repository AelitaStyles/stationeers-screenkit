// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using Assets.Scripts.Objects.Items;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

using Stationeers.UiKit;

namespace Stationeers.ScreenKit;

/// <summary>
/// Compact form-field and status-banner helpers for WorldSpace terminal screens.
/// </summary>
public static class ScreenFormHelpers {
	/// <summary>
	/// Destroys cloned vanilla screen child objects on <paramref name="board"/> before mounting a custom UIKit screen.
	/// </summary>
	public static void StripClonedVanillaScreens(Motherboard board) {
		if (board?.Screens == null) {
			return;
		}
		for (int i = 0; i < board.Screens.Count; i++) {
			if (board.Screens[i] != null) {
				UnityEngine.Object.Destroy(board.Screens[i]);
			}
		}
		board.Screens.Clear();
	}

	/// <summary>Creates a flexible spacer element that pushes subsequent layout items to the bottom or right.</summary>
	public static GameObject CreateSpacer(Transform parent, string name = "Spacer") {
		GameObject spacer = UiPrimitives.CreateChild(parent, name, typeof(RectTransform), typeof(LayoutElement));
		ScreenLayoutBuilder.SetFlexibleLayout(spacer.GetComponent<LayoutElement>(), 1f, 1f);
		return spacer;
	}

	/// <summary>Creates a single-line hidden status/error banner label inside <paramref name="parent"/>.</summary>
	public static TextMeshProUGUI CreateStatusBanner(Transform parent, float height = 16f, float fontSize = 12f) {
		TextMeshProUGUI label = UiPrimitives.CreateLabel(parent, string.Empty, fontSize, ScreenTheme.VariantDanger, FontStyles.Bold);
		label.enableWordWrapping = false;
		label.raycastTarget = false;
		UiPrimitives.SetFixedHeight(label.gameObject.AddComponent<LayoutElement>(), height, flexibleWidth: 1f);
		label.gameObject.SetActive(false);
		return label;
	}

	/// <summary>Updates and displays a status banner label with <paramref name="text"/> and <paramref name="color"/>.</summary>
	public static void ShowStatus(TextMeshProUGUI label, string text, Color color) {
		if (label == null) {
			return;
		}
		label.color = color;
		label.text = text ?? string.Empty;
		label.gameObject.SetActive(true);
	}

	/// <summary>Creates a muted field header label paired with an inline WorldSpace text input.</summary>
	public static ScreenInlineInput CreateLabeledInlineInput(
		Transform parent,
		string labelText,
		string placeholder,
		int maxLength,
		Action onSubmit,
		float labelHeight = 16f,
		float labelFontSize = 11f,
		float inputHeight = 32f,
		float inputFontSize = 14f
	) {
		TextMeshProUGUI label = UiPrimitives.CreateLabel(parent, labelText, labelFontSize, ScreenTheme.TextMuted, FontStyles.Bold);
		label.alignment = TextAlignmentOptions.MidlineLeft;
		label.enableWordWrapping = false;
		label.raycastTarget = false;
		UiPrimitives.SetFixedHeight(label.gameObject.AddComponent<LayoutElement>(), labelHeight, flexibleWidth: 1f);

		ScreenInlineInput input = ScreenInputBuilder.CreateInlineInput(
			parent,
			placeholder: placeholder,
			initialValue: string.Empty,
			onSubmitted: _ => onSubmit?.Invoke(),
			height: inputHeight,
			fontSize: inputFontSize,
			unlockCursorWhenFocused: false
		);
		input.MaxLength = maxLength;
		return input;
	}

	/// <summary>
	/// Creates a single-row key-value field with a fixed-width muted label beside a flexible inline text input.
	/// </summary>
	public static ScreenInlineInput CreateHorizontalField(
		Transform parent,
		string labelText,
		string initialValue,
		Func<bool> focusValidator = null,
		Action<string> onSubmitted = null,
		float labelWidth = 60f,
		float rowHeight = 24f,
		float inputHeight = 23f,
		float fontSize = 12f
	) {
		GameObject row = ScreenBuilder.CreateRow(parent, "Field_" + labelText, height: rowHeight, spacing: 6f);
		TextMeshProUGUI lbl = UiPrimitives.CreateLabel(row.transform, labelText ?? string.Empty, 11f, ScreenTheme.TextMuted, FontStyles.Bold);
		lbl.enableWordWrapping = false;
		lbl.raycastTarget = false;
		UiPrimitives.SetFixedWidth(lbl, labelWidth);

		ScreenInlineInput input = ScreenInputBuilder.CreateInlineInput(
			row.transform,
			placeholder: labelText ?? string.Empty,
			initialValue: initialValue ?? string.Empty,
			onSubmitted: onSubmitted,
			height: inputHeight,
			fontSize: fontSize,
			unlockCursorWhenFocused: false,
			focusValidator: focusValidator
		);
		UiPrimitives.SetFlexibleWidth(input.gameObject, 1f);
		return input;
	}
}
