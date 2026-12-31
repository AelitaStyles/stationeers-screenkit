// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using Stationeers.UiKit;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Stationeers.ScreenKit;

/// <summary>
/// Builds compact inline <c>[- / value / +]</c> stepper controls for WorldSpace screens.
/// </summary>
public static class ScreenStepper {
	/// <summary>
	/// Creates an inline horizontal stepper row with left/right step buttons flanking a centred readout label.
	/// </summary>
	public static (GameObject Row, Button PrevButton, TextMeshProUGUI ValueLabel, Button NextButton) CreateInline(
		Transform parent,
		string initialValue,
		Action onPrev,
		Action onNext,
		string prevSymbol = "-",
		string nextSymbol = "+",
		float buttonWidth = 28f,
		float height = 26f,
		float fontSize = 11.5f,
		float valueWidth = 0f,
		ScreenVariant buttonVariant = ScreenVariant.Neutral
	) {
		GameObject row = ScreenBuilder.CreateRow(parent, "Stepper", height: height, spacing: 4f);
		Button prevBtn = ScreenButtonBuilder.CreateCompactButton(
			row.transform, prevSymbol ?? "-", onPrev, width: buttonWidth, height: height, fontSize: fontSize, variant: buttonVariant);

		TextMeshProUGUI valueLabel = UiPrimitives.CreateLabel(
			row.transform, initialValue ?? string.Empty, fontSize, ScreenTheme.TextPrimary, FontStyles.Bold);
		valueLabel.alignment = TextAlignmentOptions.Center;
		valueLabel.enableWordWrapping = false;
		valueLabel.overflowMode = TextOverflowModes.Ellipsis;
		valueLabel.raycastTarget = false;
		LayoutElement valLe = valueLabel.gameObject.AddComponent<LayoutElement>();
		if (valueWidth > 0f) {
			UiPrimitives.SetFixedSize(valLe, valueWidth, height);
		} else {
			UiPrimitives.SetFixedHeight(valLe, height, flexibleWidth: 1f);
		}

		Button nextBtn = ScreenButtonBuilder.CreateCompactButton(
			row.transform, nextSymbol ?? "+", onNext, width: buttonWidth, height: height, fontSize: fontSize, variant: buttonVariant);

		return (row, prevBtn, valueLabel, nextBtn);
	}
}
