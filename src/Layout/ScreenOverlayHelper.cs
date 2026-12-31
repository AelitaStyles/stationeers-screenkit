// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using Stationeers.UiKit;
using UnityEngine;
using UnityEngine.UI;

namespace Stationeers.ScreenKit;

/// <summary>
/// Shared full-viewport click-catcher / dimmed scrim builder for WorldSpace overlays, popups, and dialogs.
/// </summary>
public static class ScreenOverlayHelper {
	/// <summary>Default dark translucent scrim tint used behind in-screen dialogs.</summary>
	public static readonly Color DefaultScrimColor = new(0.03f, 0.04f, 0.05f, 0.78f);

	/// <summary>
	/// Creates a layout-ignored stretched click-catcher overlay inside <paramref name="hostRoot"/>
	/// that invokes <paramref name="onDismiss"/> when clicked.
	/// </summary>
	public static GameObject CreateDismissScrim(
		Transform hostRoot,
		string name,
		Color color,
		Action onDismiss
	) {
		GameObject scrim = UiPrimitives.CreateChild(
			hostRoot, name, typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
		UiPrimitives.StretchFull(scrim.GetComponent<RectTransform>());
		scrim.GetComponent<LayoutElement>().ignoreLayout = true;

		Image bg = scrim.GetComponent<Image>();
		bg.color = color;
		bg.raycastTarget = true;

		Button btn = scrim.GetComponent<Button>();
		btn.navigation = UiPrimitives.NoNavigation;
		btn.transition = Selectable.Transition.None;
		btn.onClick.AddListener(() => onDismiss?.Invoke());
		return scrim;
	}
}
