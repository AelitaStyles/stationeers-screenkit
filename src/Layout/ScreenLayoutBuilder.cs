// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

using Stationeers.UiKit;

namespace Stationeers.ScreenKit;

/// <summary>
/// Shared WorldSpace screen layout and composite widget helpers for in-game consoles, computers, and tablets.
/// </summary>
public static class ScreenLayoutBuilder {
	/// <summary>
	/// Creates a rounded, masked screen surface with a vertical layout group.
	/// </summary>
	public static RectTransform CreateMaskedSurface(
		RectTransform viewport,
		Color backgroundColor,
		string name,
		RectOffset padding,
		float spacing
	) => ScreenLayoutWidgetHelpers.CreateMaskedSurface(viewport, backgroundColor, name, padding, spacing);

	/// <summary>
	/// Creates a full-stretch vertical view container inside a parent stage.
	/// </summary>
	public static GameObject CreateVerticalView(RectTransform parent, string name, RectOffset padding, float spacing) {
		GameObject view = UiPrimitives.CreateChild(parent, name, typeof(RectTransform), typeof(VerticalLayoutGroup));
		UiPrimitives.StretchFull(view.GetComponent<RectTransform>());
		UiPrimitives.ConfigureVerticalLayout(view.GetComponent<VerticalLayoutGroup>(), spacing, padding);
		return view;
	}

	/// <summary>
	/// Creates a sub-page header row with a "&lt; Back" button and a bold title label.
	/// </summary>
	public static TextMeshProUGUI CreateSubPageHeader(
		Transform parent,
		string title,
		Action onBack,
		string rowName = "SubPageHeader",
		bool ellipsis = false
	) => ScreenLayoutHeaderHelpers.CreateSubPageHeader(parent, title, onBack, rowName, ellipsis);

	/// <summary>
	/// Creates a framed 28x28 clickable colour chip aligned with configuration list row buttons.
	/// </summary>
	public static void CreateFramedColorChip(Transform parent, Color color, bool dimmed, Action onClick) =>
		ScreenLayoutWidgetHelpers.CreateFramedColorChip(parent, color, dimmed, onClick);

	/// <summary>
	/// Creates a list row with an ON/OFF toggle button, a 28x28 colour chip, and a selectable label button.
	/// </summary>
	public static void CreateColoredToggleRow(
		Transform parent,
		string rowName,
		bool isOn,
		Color chipColor,
		string label,
		Action onToggle,
		Action onSelect
	) => ScreenLayoutWidgetHelpers.CreateColoredToggleRow(parent, rowName, isOn, chipColor, label, onToggle, onSelect);

	/// <summary>
	/// Adds a word-wrapped rich-text block with normalised paragraph breaks, comfortable line/paragraph spacing,
	/// and optional inline TMP <c>&lt;link="Id"&gt;</c> click handling. Returns <c>null</c> if <paramref name="text"/> is blank.
	/// </summary>
	public static TextMeshProUGUI AddRichBlock(
		Transform parent,
		string text,
		Action<string> onLinkClick = null,
		Color? color = null,
		float fontSize = 13f,
		float lineSpacing = 22f,
		float paragraphSpacing = 85f
	) => ScreenLayoutBlockHelpers.AddRichBlock(
		parent, text, onLinkClick, color, fontSize, lineSpacing, paragraphSpacing);

	/// <summary>
	/// Renders a list of keyed labels as a wrapping 2-column grid of clickable navigation chips.
	/// </summary>
	public static void AddLinkChips(
		Transform parent,
		IReadOnlyList<(string key, string label)> links,
		Action<string> onSelect,
		int maxItems = 12,
		float rowHeight = 26f,
		float spacing = 5f,
		string rowPrefix = "LinkRow",
		Sprite icon = null,
		Color? iconColor = null,
		int columns = 2
	) => ScreenLayoutBlockHelpers.AddLinkChips(
		parent, links, onSelect, maxItems, rowHeight, spacing, rowPrefix, icon, iconColor, columns);

	/// <summary>
	/// Creates a single-row screen header with an ellipsised left-aligned title and a right-aligned status badge.
	/// </summary>
	public static (TextMeshProUGUI title, TextMeshProUGUI badge) CreateBadgedHeader(
		Transform parent,
		string defaultTitle,
		string defaultBadge,
		float height = 28f,
		float titleSize = 16f,
		float badgeSize = 12f,
		Color? badgeColor = null,
		string rowName = "Header"
	) => ScreenLayoutHeaderHelpers.CreateBadgedHeader(
		parent, defaultTitle, defaultBadge, height, titleSize, badgeSize, badgeColor, rowName, icon: null, iconColor: null);

	/// <summary>
	/// Creates a single-row screen header with a left monochrome icon, ellipsised title, and right-aligned status badge.
	/// </summary>
	public static (TextMeshProUGUI title, TextMeshProUGUI badge) CreateIconBadgedHeader(
		Transform parent,
		string defaultTitle,
		string defaultBadge,
		Sprite icon,
		float height = 28f,
		float titleSize = 16f,
		float badgeSize = 12f,
		Color? badgeColor = null,
		Color? iconColor = null,
		string rowName = "Header"
	) => ScreenLayoutHeaderHelpers.CreateBadgedHeader(
		parent, defaultTitle, defaultBadge, height, titleSize, badgeSize, badgeColor, rowName, icon, iconColor);

	/// <summary>
	/// Creates a high-contrast <see cref="ScreenTheme.LcdBlack"/> vertical readout well.
	/// Pass <paramref name="height"/> &lt;= 0 to expand vertically.
	/// </summary>
	public static GameObject CreateLcdWell(
		Transform parent,
		string name,
		float height = -1f,
		int padX = 10,
		int padY = 6,
		float spacing = 2f
	) => ScreenLayoutHeaderHelpers.CreateLcdWell(parent, name, height, padX, padY, spacing);

	/// <summary>
	/// Creates a sunken <see cref="ScreenTheme.WellFill"/> horizontal toolbar or banner bar.
	/// </summary>
	public static GameObject CreateWellBar(Transform parent, string name, float height = 30f, float spacing = 6f) =>
		ScreenLayoutWidgetHelpers.CreateWellBar(parent, name, height, spacing);

	/// <summary>
	/// Creates a flexible recessed framed well that expands to fill remaining horizontal and vertical space.
	/// </summary>
	public static GameObject CreateWell(
		Transform parent,
		string name,
		bool verticalLayout = false,
		int padding = 14,
		float spacing = 4f
	) => ScreenLayoutWidgetHelpers.CreateWell(parent, name, verticalLayout, padding, spacing);

	/// <summary>
	/// Creates a centred, single-line ellipsised footer or caption label.
	/// </summary>
	public static TextMeshProUGUI CreateFooterLabel(
		Transform parent,
		string initialText,
		float fontSize = 13f,
		float height = 22f,
		Color? color = null,
		FontStyles style = FontStyles.Normal
	) => ScreenLayoutHeaderHelpers.CreateFooterLabel(parent, initialText, fontSize, height, color, style);

	/// <summary>
	/// Creates a framed horizontal well locked to <paramref name="height"/> for side-by-side
	/// <see cref="ScreenDisplayBuilder.CreateStatTile"/> readouts.
	/// </summary>
	public static GameObject CreateStatStrip(
		Transform parent,
		string name,
		float height = 68f,
		float spacing = 8f,
		int paddingX = 14,
		int paddingY = 8
	) => ScreenLayoutWidgetHelpers.CreateStatStrip(parent, name, height, spacing, paddingX, paddingY);

	/// <summary>
	/// Creates a flexible two-panel framed split layout (left list pane + right detail pane)
	/// for wide Console and Computer terminal screens.
	/// </summary>
	public static (RectTransform Left, RectTransform Right) CreateSplitPane(
		Transform parent,
		string name = "SplitBody",
		float leftWeight = 0.35f,
		float leftMinWidth = 160f,
		float leftPreferredWidth = 200f,
		float rightMinWidth = 260f,
		float rightPreferredWidth = 380f,
		int panePadding = 8,
		float paneSpacing = 6f,
		float gap = 8f
	) => ScreenLayoutHeaderHelpers.CreateSplitPane(
		parent, name, leftWeight, leftMinWidth, leftPreferredWidth, rightMinWidth, rightPreferredWidth, panePadding, paneSpacing, gap);

	/// <summary>
	/// Creates a flexible horizontal container used to arrange two-column layouts on wide (2x1) screens.
	/// </summary>
	public static GameObject CreateWideRow(Transform parent, string name, float spacing = 10f) {
		GameObject row = UiPrimitives.CreateChild(
			parent, name, typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
		UiPrimitives.ConfigureHorizontalLayout(row.GetComponent<HorizontalLayoutGroup>(), spacing: spacing);
		LayoutElement le = row.GetComponent<LayoutElement>();
		le.flexibleWidth = 1f;
		le.flexibleHeight = 1f;
		row.SetActive(false);
		return row;
	}

	/// <summary>
	/// Creates a flexible vertical column inside a multi-column layout container.
	/// </summary>
	public static GameObject CreateFlexColumn(Transform parent, string name, float flexibleWidth = 1f, float spacing = 8f) {
		GameObject column = UiPrimitives.CreateChild(
			parent, name, typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
		UiPrimitives.ConfigureVerticalLayout(column.GetComponent<VerticalLayoutGroup>(), spacing: spacing);
		LayoutElement le = column.GetComponent<LayoutElement>();
		le.flexibleWidth = flexibleWidth;
		le.flexibleHeight = 1f;
		return column;
	}

	/// <summary>
	/// Clears fixed height constraints on <paramref name="layoutElement"/> so it expands flexibly in both axes.
	/// </summary>
	public static void SetFlexibleLayout(LayoutElement layoutElement, float flexibleWidth = 1f, float flexibleHeight = 1f) {
		if (layoutElement == null) {
			return;
		}
		layoutElement.minHeight = 0f;
		layoutElement.preferredHeight = -1f;
		layoutElement.flexibleWidth = flexibleWidth;
		layoutElement.flexibleHeight = flexibleHeight;
	}

	/// <summary>
	/// Moves each non-null child under <paramref name="parent"/> and sets contiguous sibling indices starting at
	/// <paramref name="startSiblingIndex"/>.
	/// </summary>
	public static void ReparentInOrder(Transform parent, int startSiblingIndex, params Transform[] children) {
		if (parent == null || children == null) {
			return;
		}
		int siblingIndex = startSiblingIndex;
		for (int i = 0; i < children.Length; i++) {
			Transform child = children[i];
			if (child == null) {
				continue;
			}
			child.SetParent(parent, worldPositionStays: false);
			child.SetSiblingIndex(siblingIndex++);
		}
	}
}
