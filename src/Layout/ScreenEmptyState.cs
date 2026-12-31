// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using TMPro;
using UnityEngine;
using UnityEngine.UI;

using Stationeers.UiKit;

namespace Stationeers.ScreenKit;

/// <summary>
/// Reusable handle for a centred empty-state block created by
/// <see cref="ScreenListBuilder.CreateEmptyStateHandle"/>, allowing in-place updates and visibility
/// toggling without destroying and recreating GameObjects.
/// </summary>
public sealed class ScreenEmptyState {
	private readonly Image _icon;
	private readonly TextMeshProUGUI _title;
	private readonly TextMeshProUGUI _subtitle;

	/// <summary>Root container GameObject of this empty-state block.</summary>
	public GameObject Root { get; }

	internal ScreenEmptyState(GameObject root, Image icon, TextMeshProUGUI title, TextMeshProUGUI subtitle) {
		Root = root;
		_icon = icon;
		_title = title;
		_subtitle = subtitle;
	}

	/// <summary>Shows the empty state and updates its icon, title, and optional subtitle.</summary>
	public void Show(string title, string subtitle = null, Sprite icon = null) {
		if (Root != null) {
			Root.SetActive(true);
		}
		if (_icon != null) {
			_icon.sprite = icon;
			_icon.gameObject.SetActive(icon != null);
		}
		if (_title != null) {
			bool hasTitle = !string.IsNullOrEmpty(title);
			UiPrimitives.SetTextIfChanged(_title, title);
			_title.gameObject.SetActive(hasTitle);
		}
		if (_subtitle != null) {
			bool hasSub = !string.IsNullOrEmpty(subtitle);
			UiPrimitives.SetTextIfChanged(_subtitle, subtitle);
			_subtitle.gameObject.SetActive(hasSub);
		}
	}

	/// <summary>Hides the empty-state block.</summary>
	public void Hide() {
		if (Root != null) {
			Root.SetActive(false);
		}
	}

	internal static ScreenEmptyState Create(
		Transform listContent,
		string title,
		string subtitle,
		Sprite icon,
		float minHeight
	) {
		GameObject box = UiPrimitives.CreateChild(
			listContent, "EmptyState", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
		UiPrimitives.ConfigureVerticalLayout(
			box.GetComponent<VerticalLayoutGroup>(),
			spacing: 4f,
			padding: new RectOffset(8, 8, 24, 12),
			expandHeight: false,
			alignment: TextAnchor.MiddleCenter
		);
		LayoutElement le = box.GetComponent<LayoutElement>();
		le.flexibleWidth = 1f;
		le.minHeight = minHeight;

		Image iconImg = UiPrimitives.CreateInlineIcon(box.transform, "EmptyIcon", icon, 26f, UiTheme.WithAlpha(ScreenTheme.TextMuted, 0.55f));
		TextMeshProUGUI titleLbl = UiPrimitives.CreateLabel(box.transform, title ?? string.Empty, 12f, ScreenTheme.TextMuted, FontStyles.Bold);
		titleLbl.alignment = TextAlignmentOptions.Center;
		titleLbl.raycastTarget = false;
		TextMeshProUGUI subLbl = UiPrimitives.CreateLabel(box.transform, subtitle ?? string.Empty, 10f, ScreenTheme.TextMuted, FontStyles.Normal);
		subLbl.alignment = TextAlignmentOptions.Center;
		subLbl.raycastTarget = false;

		ScreenEmptyState handle = new(box, iconImg, titleLbl, subLbl);
		handle.Show(title, subtitle, icon);
		return handle;
	}
}
