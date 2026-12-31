// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

using Stationeers.UiKit;

namespace Stationeers.ScreenKit;

/// <summary>
/// Internal composite widget helpers backing <see cref="ScreenLayoutBuilder"/>.
/// </summary>
internal static class ScreenLayoutWidgetHelpers {
	internal static RectTransform CreateMaskedSurface(
		RectTransform viewport,
		Color backgroundColor,
		string name,
		RectOffset padding,
		float spacing
	) {
		var (surface, _) = ScreenBuilder.CreateRoundedSurface(viewport, backgroundColor, name);
		UnityEngine.UI.Mask mask = surface.gameObject.AddComponent<UnityEngine.UI.Mask>();
		mask.showMaskGraphic = true;
		UiPrimitives.ConfigureVerticalLayout(surface.gameObject.AddComponent<VerticalLayoutGroup>(), spacing, padding);
		return surface;
	}

	internal static void CreateFramedColorChip(Transform parent, Color color, bool dimmed, Action onClick) {
		GameObject frame = UiPrimitives.CreateChild(
			parent, "SwatchFrame", typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
		UiPrimitives.SetFixedSize(frame.GetComponent<LayoutElement>(), 28f, 28f);
		Image frameImg = UiPrimitives.ConfigureSlicedImage(
			frame.GetComponent<Image>(), ScreenAssets.FlatFill, ScreenTheme.PanelBorder);

		Button btn = frame.GetComponent<Button>();
		btn.navigation = UiPrimitives.NoNavigation;
		btn.targetGraphic = frameImg;
		btn.onClick.AddListener(() => onClick?.Invoke());
		ScreenAudio.Attach(frame);

		Color fillColor = dimmed ? new Color(color.r, color.g, color.b, 0.35f) : color;
		UiPrimitives.CreateStretchedImage(
			frame.transform, "Fill", ScreenAssets.FlatFill, fillColor,
			raycastTarget: false, sliced: true, offsetMin: new Vector2(2f, 2f), offsetMax: new Vector2(-2f, -2f));
	}

	internal static void CreateColoredToggleRow(
		Transform parent,
		string rowName,
		bool isOn,
		Color chipColor,
		string label,
		Action onToggle,
		Action onSelect
	) {
		GameObject row = ScreenBuilder.CreateRow(parent, rowName, height: 30f, spacing: 5f);
		ScreenButtonBuilder.Create(
			row.transform, isOn ? "ON" : "OFF", onToggle,
			height: 28f, width: 46f, isOn ? ScreenVariant.Success : ScreenVariant.Neutral);
		CreateFramedColorChip(row.transform, chipColor, dimmed: !isOn, onSelect);
		ScreenButtonBuilder.Create(row.transform, label, onSelect, height: 28f, width: -1f, ScreenVariant.Neutral);
	}

	internal static GameObject CreateWellBar(Transform parent, string name, float height, float spacing) {
		GameObject bar = UiPrimitives.CreateChild(
			parent, name, typeof(RectTransform), typeof(Image), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
		UiPrimitives.ConfigureSlicedImage(bar.GetComponent<Image>(), ScreenAssets.FlatFill, ScreenTheme.WellFill, raycastTarget: false);
		UiPrimitives.ConfigureHorizontalLayout(
			bar.GetComponent<HorizontalLayoutGroup>(),
			spacing: spacing,
			padding: new RectOffset(8, 6, 3, 3),
			expandHeight: false,
			alignment: TextAnchor.MiddleLeft
		);
		UiPrimitives.SetFixedHeight(bar.GetComponent<LayoutElement>(), height, flexibleWidth: 1f);
		return bar;
	}

	internal static GameObject CreateWell(
		Transform parent,
		string name,
		bool verticalLayout,
		int padding,
		float spacing
	) {
		GameObject well = verticalLayout
			? UiPrimitives.CreateChild(
				parent, name, typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup), typeof(LayoutElement))
			: UiPrimitives.CreateChild(
				parent, name, typeof(RectTransform), typeof(Image), typeof(LayoutElement));

		UiPrimitives.ConfigureSlicedImage(
			well.GetComponent<Image>(), ScreenAssets.FramedWell, Color.white, raycastTarget: false);

		if (verticalLayout) {
			UiPrimitives.ConfigureVerticalLayout(
				well.GetComponent<VerticalLayoutGroup>(),
				spacing: spacing,
				padding: new RectOffset(padding, padding, padding, padding),
				alignment: TextAnchor.MiddleCenter
			);
		}

		LayoutElement wellLe = well.GetComponent<LayoutElement>();
		wellLe.flexibleWidth = 1f;
		wellLe.flexibleHeight = 1f;
		return well;
	}

	internal static GameObject CreateStatStrip(
		Transform parent,
		string name,
		float height,
		float spacing,
		int paddingX,
		int paddingY
	) {
		GameObject strip = UiPrimitives.CreateChild(
			parent, name, typeof(RectTransform), typeof(Image), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
		UiPrimitives.ConfigureSlicedImage(strip.GetComponent<Image>(), ScreenAssets.FramedWell, Color.white, raycastTarget: false);
		UiPrimitives.ConfigureHorizontalLayout(
			strip.GetComponent<HorizontalLayoutGroup>(), spacing: spacing, padding: new RectOffset(paddingX, paddingX, paddingY, paddingY));
		UiPrimitives.SetFixedHeight(strip.GetComponent<LayoutElement>(), height, flexibleWidth: 1f);
		return strip;
	}
}

/// <summary>Internal badged-header and dark LCD well helpers backing <see cref="ScreenLayoutBuilder"/>.</summary>
internal static class ScreenLayoutHeaderHelpers {
	internal static (TextMeshProUGUI title, TextMeshProUGUI badge) CreateBadgedHeader(
		Transform parent,
		string defaultTitle,
		string defaultBadge,
		float height,
		float titleSize,
		float badgeSize,
		Color? badgeColor,
		string rowName,
		Sprite icon,
		Color? iconColor
	) {
		GameObject header = ScreenBuilder.CreateRow(parent, rowName, height: height, spacing: 6f);
		if (icon != null) {
			UiPrimitives.CreateInlineIcon(header.transform, "HeaderIcon", icon, Mathf.Clamp(titleSize, 12f, 16f), iconColor ?? ScreenTheme.TextPrimary);
		}

		TextMeshProUGUI title = UiPrimitives.CreateLabel(
			header.transform, defaultTitle, titleSize, ScreenTheme.TextPrimary, FontStyles.Bold);
		title.enableWordWrapping = false;
		title.overflowMode = TextOverflowModes.Ellipsis;
		title.raycastTarget = false;
		LayoutElement titleLe = title.gameObject.AddComponent<LayoutElement>();
		titleLe.flexibleWidth = 1f;
		titleLe.preferredHeight = height;

		TextMeshProUGUI badge = UiPrimitives.CreateLabel(
			header.transform, defaultBadge, badgeSize, badgeColor ?? ScreenTheme.TextMuted, FontStyles.Bold);
		badge.alignment = TextAlignmentOptions.MidlineRight;
		badge.enableWordWrapping = false;
		badge.raycastTarget = false;
		LayoutElement badgeLe = badge.gameObject.AddComponent<LayoutElement>();
		badgeLe.preferredHeight = height;

		return (title, badge);
	}

	internal static GameObject CreateLcdWell(
		Transform parent,
		string name,
		float height,
		int padX,
		int padY,
		float spacing
	) {
		GameObject well = UiPrimitives.CreateChild(
			parent, name, typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup), typeof(LayoutElement));
		UiPrimitives.ConfigureSlicedImage(well.GetComponent<Image>(), ScreenAssets.FlatFill, ScreenTheme.LcdBlack, raycastTarget: false);
		UiPrimitives.ConfigureVerticalLayout(
			well.GetComponent<VerticalLayoutGroup>(),
			spacing: spacing,
			padding: new RectOffset(padX, padX, padY, padY),
			expandHeight: false,
			alignment: TextAnchor.MiddleLeft
		);
		LayoutElement le = well.GetComponent<LayoutElement>();
		if (height > 0f) {
			UiPrimitives.SetFixedHeight(le, height, flexibleWidth: 1f);
		} else {
			le.flexibleWidth = 1f;
			le.flexibleHeight = 1f;
		}
		return well;
	}

	internal static TextMeshProUGUI CreateSubPageHeader(
		Transform parent,
		string title,
		Action onBack,
		string rowName,
		bool ellipsis
	) {
		GameObject header = ScreenBuilder.CreateRow(parent, rowName, height: 32f, spacing: 8f);
		ScreenButtonBuilder.Create(header.transform, "< Back", onBack, height: 30f, width: 78f, ScreenVariant.Neutral);
		TextMeshProUGUI label = UiPrimitives.CreateLabel(header.transform, title, 18f, ScreenTheme.TextPrimary, FontStyles.Bold);
		label.alignment = TextAlignmentOptions.MidlineLeft;
		if (ellipsis) {
			label.overflowMode = TextOverflowModes.Ellipsis;
		}
		label.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;
		return label;
	}

	internal static TextMeshProUGUI CreateFooterLabel(
		Transform parent,
		string initialText,
		float fontSize,
		float height,
		Color? color,
		FontStyles style
	) {
		TextMeshProUGUI label = UiPrimitives.CreateLabel(
			parent, initialText, fontSize, color ?? ScreenTheme.TextMuted, style);
		label.alignment = TextAlignmentOptions.Center;
		label.enableWordWrapping = false;
		label.overflowMode = TextOverflowModes.Ellipsis;
		label.raycastTarget = false;
		LayoutElement le = label.gameObject.AddComponent<LayoutElement>();
		le.flexibleWidth = 1f;
		le.preferredHeight = height;
		return label;
	}

	internal static (RectTransform Left, RectTransform Right) CreateSplitPane(
		Transform parent,
		string name,
		float leftWeight,
		float leftMinWidth,
		float leftPreferredWidth,
		float rightMinWidth,
		float rightPreferredWidth,
		int panePadding,
		float paneSpacing,
		float gap
	) {
		GameObject splitRow = ScreenBuilder.CreateRow(parent, name, height: -1f, spacing: gap);
		LayoutElement splitLe = splitRow.GetComponent<LayoutElement>();
		splitLe.flexibleHeight = 1f;
		splitLe.flexibleWidth = 1f;

		float clampedLeft = Mathf.Clamp(leftWeight, 0.15f, 0.85f);

		RectTransform leftPanel = ScreenBuilder.CreateFramedPanel(
			splitRow.transform, "LeftPane", padding: panePadding, spacing: paneSpacing);
		LayoutElement leftLe = leftPanel.GetComponent<LayoutElement>();
		leftLe.minWidth = leftMinWidth;
		leftLe.preferredWidth = leftPreferredWidth;
		leftLe.flexibleWidth = clampedLeft;
		leftLe.flexibleHeight = 1f;

		RectTransform rightPanel = ScreenBuilder.CreateFramedPanel(
			splitRow.transform, "RightPane", padding: panePadding, spacing: paneSpacing);
		LayoutElement rightLe = rightPanel.GetComponent<LayoutElement>();
		rightLe.minWidth = rightMinWidth;
		rightLe.preferredWidth = rightPreferredWidth;
		rightLe.flexibleWidth = 1f - clampedLeft;
		rightLe.flexibleHeight = 1f;

		return (leftPanel, rightPanel);
	}
}

/// <summary>
/// Internal rich-text block and link-chip grid helpers backing <see cref="ScreenLayoutBuilder"/>.
/// </summary>
internal static class ScreenLayoutBlockHelpers {
	private static readonly Regex MultiNewlineRegex = new(
		@"\r?\n(\s*\r?\n)+",
		RegexOptions.Compiled,
		TimeSpan.FromSeconds(1)
	);

	internal static TextMeshProUGUI AddRichBlock(
		Transform parent,
		string text,
		Action<string> onLinkClick,
		Color? color,
		float fontSize,
		float lineSpacing,
		float paragraphSpacing
	) {
		if (string.IsNullOrWhiteSpace(text)) {
			return null;
		}

		// Normalise single and double newlines so TMP paragraphSpacing (in 0.01em units) applies uniformly.
		string normalised = MultiNewlineRegex.Replace(text, "\n").Replace("\r\n", "\n");
		TextMeshProUGUI label = ScreenDisplayBuilder.CreateWrappedText(
			parent, normalised, color ?? ScreenTheme.TextPrimary, fontSize: fontSize);
		label.lineSpacing = lineSpacing;
		label.paragraphSpacing = paragraphSpacing;
		label.margin = new Vector4(0f, 2f, 0f, 2f);

		if (onLinkClick != null && normalised.IndexOf("<link=", StringComparison.OrdinalIgnoreCase) >= 0) {
			ScreenDisplayBuilder.AttachLinkHandler(label, onLinkClick);
		}

		return label;
	}

	internal static void AddLinkChips(
		Transform parent,
		IReadOnlyList<(string key, string label)> links,
		Action<string> onSelect,
		int maxItems,
		float rowHeight,
		float spacing,
		string rowPrefix,
		Sprite icon,
		Color? iconColor,
		int columns
	) {
		if (links == null || links.Count == 0) {
			return;
		}

		Sprite resolvedIcon = icon != null ? icon : ScreenAssets.ChevronRight;
		Color resolvedIconColor = iconColor ?? ScreenTheme.TextMuted;

		ScreenListBuilder.CreateMultiColumnGrid(
			parent,
			links,
			columns: columns,
			rowPrefix,
			rowHeight: rowHeight,
			spacing: spacing,
			(row, link) => {
				string key = link.key;
				Action click = onSelect != null ? () => onSelect(key) : null;
				ScreenListBuilder.CreateGridCard(
					row, link.label, resolvedIcon, click, height: rowHeight, iconColor: resolvedIconColor);
			},
			maxItems: maxItems
		);
	}
}
