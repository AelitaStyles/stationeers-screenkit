// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

using Stationeers.UiKit;

namespace Stationeers.ScreenKit;

/// <summary>
/// Internal signal strength bar meter builders backing <see cref="ScreenDisplayBuilder"/>.
/// </summary>
internal static class ScreenSignalBarHelpers {
	internal static (GameObject Root, Image[] Bars) CreateSignalBars(
		Transform parent,
		int barCount,
		float barWidth,
		float gap
	) {
		int count = Mathf.Max(1, barCount);
		float totalWidth = (count * barWidth) + (Mathf.Max(0, count - 1) * gap);
		GameObject container = UiPrimitives.CreateChild(parent, "SignalBars", typeof(RectTransform), typeof(LayoutElement));
		UiPrimitives.SetFixedSize(container.GetComponent<LayoutElement>(), totalWidth, 16f);

		Image[] bars = new Image[count];
		Color dim = UiTheme.WithAlpha(ScreenTheme.PanelBorder, 0.35f);
		for (int i = 0; i < count; i++) {
			float h = 4f + (i * 2.5f);
			GameObject barGo = UiPrimitives.CreateChild(container.transform, $"Bar_{i}", typeof(RectTransform), typeof(Image));
			Image img = UiPrimitives.ConfigureSlicedImage(
				barGo.GetComponent<Image>(), ScreenAssets.FlatFill, dim, raycastTarget: false);
			RectTransform rt = barGo.GetComponent<RectTransform>();
			rt.anchorMin = Vector2.zero;
			rt.anchorMax = Vector2.zero;
			rt.pivot = Vector2.zero;
			rt.anchoredPosition = new Vector2(i * (barWidth + gap), 1f);
			rt.sizeDelta = new Vector2(barWidth, h);
			bars[i] = img;
		}
		return (container, bars);
	}

	internal static void RenderSignalBars(
		Image[] bars,
		float signal,
		Color activeColor,
		Color? inactiveColor,
		bool forceFull
	) {
		if (bars == null || bars.Length == 0) {
			return;
		}
		int lit = forceFull ? bars.Length : Mathf.Clamp(Mathf.CeilToInt(signal * bars.Length), 0, bars.Length);
		Color dim = inactiveColor ?? UiTheme.WithAlpha(ScreenTheme.PanelBorder, 0.35f);
		for (int i = 0; i < bars.Length; i++) {
			if (bars[i] != null) {
				bars[i].color = i < lit ? activeColor : dim;
			}
		}
	}
}

/// <summary>
/// Internal table, gauge, and expandable-drawer builders backing <see cref="ScreenDisplayBuilder"/>.
/// </summary>
internal static class ScreenDisplayWidgetHelpers {
	internal static void CreateExpandableMetricRow(
		Transform parent,
		RectTransform layoutRoot,
		string label,
		string value,
		string detail,
		float metricHeight,
		float buttonHeight
	) {
		string safeLabel = label ?? string.Empty;
		if (string.IsNullOrWhiteSpace(detail)) {
			ScreenDisplayBuilder.CreateMetricRow(parent, safeLabel, value ?? string.Empty, height: metricHeight);
			return;
		}

		GameObject drawer = null;
		bool open = false;
		string rowText = string.IsNullOrWhiteSpace(value) ? safeLabel : $"{safeLabel}  [{value}]";
		Button btn = null;
		btn = ScreenListBuilder.CreateItem(
			parent,
			rowText,
			ScreenAssets.ChevronRight,
			() => ScreenListBuilder.SetItemIcon(btn, ScreenBuilder.ToggleCollapsibleBody(drawer, layoutRoot, ref open)),
			height: buttonHeight,
			iconColor: ScreenTheme.TextMuted
		);
		TextMeshProUGUI btnLbl = btn.GetComponentInChildren<TextMeshProUGUI>();
		if (btnLbl != null) btnLbl.fontSize = 13f;

		drawer = ScreenDisplayBuilder.CreateInlineDrawer(parent, detail);
		drawer.SetActive(false);
	}

	internal static void CreateTable(Transform parent, IReadOnlyList<IReadOnlyList<string>> rows) {
		if (rows == null || rows.Count == 0) return;

		for (int r = 0; r < rows.Count; r++) {
			IReadOnlyList<string> cells = rows[r];
			if (cells == null || cells.Count == 0) continue;
			CreateTableRow(parent, r, cells);
		}
	}

	private static void CreateTableRow(Transform parent, int rowIndex, IReadOnlyList<string> cells) {
		bool isHeader = rowIndex == 0;
		GameObject rowObj = UiPrimitives.CreateChild(
			parent,
			$"TableRow_{rowIndex}",
			typeof(RectTransform),
			typeof(Image),
			typeof(HorizontalLayoutGroup),
			typeof(LayoutElement)
		);
		Color rowColor = GetTableRowColor(isHeader, rowIndex);
		UiPrimitives.ConfigureSlicedImage(rowObj.GetComponent<Image>(), ScreenAssets.FlatFill, rowColor, raycastTarget: false);

		UiPrimitives.ConfigureHorizontalLayout(
			rowObj.GetComponent<HorizontalLayoutGroup>(),
			spacing: 6f,
			padding: new RectOffset(6, 6, 4, 4),
			expandWidth: true,
			expandHeight: false,
			alignment: TextAnchor.UpperLeft
		);

		LayoutElement rowLayout = rowObj.GetComponent<LayoutElement>();
		rowLayout.flexibleWidth = 1f;
		rowLayout.minHeight = 22f;

		for (int c = 0; c < cells.Count; c++) {
			CreateTableCell(rowObj.transform, cells[c], isHeader);
		}
	}

	private static Color GetTableRowColor(bool isHeader, int rowIndex) {
		if (isHeader) return ScreenTheme.PanelFill;
		return rowIndex % 2 == 0 ? ScreenTheme.RowFill : ScreenTheme.WellFill;
	}

	private static void CreateTableCell(Transform rowParent, string value, bool isHeader) {
		TextMeshProUGUI cellText = UiPrimitives.CreateLabel(
			rowParent,
			value ?? string.Empty,
			isHeader ? 12f : 11f,
			isHeader ? ScreenTheme.TextPrimary : ScreenTheme.TextMuted,
			isHeader ? FontStyles.Bold : FontStyles.Normal
		);
		cellText.alignment = TextAlignmentOptions.TopLeft;
		cellText.enableWordWrapping = true;
		cellText.raycastTarget = false;
		LayoutElement le = cellText.gameObject.AddComponent<LayoutElement>();
		le.minWidth = 0f;
		le.preferredWidth = 0f;
		le.flexibleWidth = 1f;
		le.minHeight = 16f;
	}

	internal static ScreenGauge CreateGauge(
		Transform parent,
		float initialValue,
		ScreenVariant variant,
		bool vertical,
		float thickness,
		string initialLabel
	) {
		GameObject track = UiPrimitives.CreateChild(
			parent, "Gauge",
			typeof(RectTransform), typeof(Image), typeof(UnityEngine.UI.Mask), typeof(LayoutElement), typeof(ScreenGauge));

		UiPrimitives.ConfigureSlicedImage(
			track.GetComponent<Image>(), ScreenAssets.PillFill, ScreenTheme.GaugeTrack, raycastTarget: false);
		track.GetComponent<UnityEngine.UI.Mask>().showMaskGraphic = true;

		LayoutElement layoutElement = track.GetComponent<LayoutElement>();
		if (vertical) {
			layoutElement.preferredWidth = thickness;
			layoutElement.minWidth = thickness;
			layoutElement.flexibleWidth = 0f;
			layoutElement.flexibleHeight = 1f;
		} else {
			UiPrimitives.SetFixedHeight(layoutElement, thickness, flexibleWidth: 1f);
		}

		Color fillColor = ScreenTheme.GetVariantColors(variant).fill;
		Image fill = UiPrimitives.CreateStretchedImage(
			track.transform, "Fill", ScreenAssets.PillFill, fillColor, raycastTarget: false);

		TextMeshProUGUI label = null;
		if (initialLabel != null) {
			label = UiPrimitives.CreateCenteredLabel(
				track.transform, initialLabel, fontSize: 13f, color: ScreenTheme.TextPrimary,
				paddingX: 4f, paddingY: 2f, style: FontStyles.Bold);
			label.enableWordWrapping = false;
			if (vertical) {
				label.alignment = TextAlignmentOptions.Bottom;
				UiPrimitives.StretchFull(label.rectTransform, paddingX: 2f, paddingY: 6f);
			}
		}

		ScreenGauge gauge = track.GetComponent<ScreenGauge>();
		gauge.Fill = fill;
		gauge.Label = label;
		gauge.IsVertical = vertical;
		gauge.SetValue(initialValue);

		return gauge;
	}
}

/// <summary>Internal dark LCD result-well, drawer, and stat-card helpers backing <see cref="ScreenDisplayBuilder"/>.</summary>
internal static class ScreenDisplayResultHelpers {
	internal static (TextMeshProUGUI labelText, TextMeshProUGUI valueText) CreateCompactMetricRow(
		Transform parent,
		string label,
		string initialValue,
		float height
	) {
		GameObject row = ScreenBuilder.CreateRow(parent, "Metric_" + label, height: height, spacing: 6f);
		TextMeshProUGUI lbl = UiPrimitives.CreateLabel(row.transform, label, 12f, ScreenTheme.TextMuted, FontStyles.Bold);
		lbl.enableWordWrapping = false;
		lbl.overflowMode = TextOverflowModes.Ellipsis;
		lbl.raycastTarget = false;
		UiPrimitives.SetFixedHeight(lbl.gameObject.AddComponent<LayoutElement>(), height, flexibleWidth: 1f);

		TextMeshProUGUI val = UiPrimitives.CreateLabel(row.transform, initialValue, 12.5f, ScreenTheme.TextPrimary, FontStyles.Bold);
		val.alignment = TextAlignmentOptions.MidlineRight;
		val.enableWordWrapping = false;
		val.raycastTarget = false;
		LayoutElement valLe = val.gameObject.AddComponent<LayoutElement>();
		valLe.flexibleWidth = 0f;
		valLe.preferredHeight = height;
		return (lbl, val);
	}

	internal static GameObject CreateInlineDrawer(Transform parent, string detail, float fontSize) {
		GameObject drawer = UiPrimitives.CreateChild(
			parent,
			"InlineDrawer",
			typeof(RectTransform),
			typeof(Image),
			typeof(VerticalLayoutGroup),
			typeof(LayoutElement)
		);
		UiPrimitives.ConfigureSlicedImage(
			drawer.GetComponent<Image>(), ScreenAssets.FlatFill, ScreenTheme.WellFill, raycastTarget: false);
		UiPrimitives.ConfigureVerticalLayout(
			drawer.GetComponent<VerticalLayoutGroup>(),
			spacing: 2f,
			padding: new RectOffset(10, 8, 5, 5)
		);
		ScreenDisplayBuilder.CreateWrappedText(drawer.transform, detail, ScreenTheme.TextMuted, fontSize: fontSize);
		return drawer;
	}

	internal static (GameObject Card, TextMeshProUGUI Caption, TextMeshProUGUI Value) CreateLabeledStatCard(
		Transform parent,
		string caption,
		string initialValue,
		float height,
		TextAlignmentOptions alignment
	) {
		GameObject card = UiPrimitives.CreateChild(
			parent, $"Stat_{caption}", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup), typeof(LayoutElement));
		UiPrimitives.ConfigureSlicedImage(card.GetComponent<Image>(), ScreenAssets.FlatFill, ScreenTheme.RowFill, raycastTarget: false);
		UiPrimitives.ConfigureVerticalLayout(
			card.GetComponent<VerticalLayoutGroup>(), spacing: 1f, padding: new RectOffset(7, 7, 4, 4), alignment: TextAnchor.MiddleLeft);
		LayoutElement le = card.GetComponent<LayoutElement>();
		le.flexibleWidth = 1f;
		le.minHeight = height;
		le.preferredHeight = height;

		TextMeshProUGUI capLbl = UiPrimitives.CreateLabel(card.transform, caption, 10f, ScreenTheme.TextMuted, FontStyles.Bold);
		capLbl.alignment = alignment;
		capLbl.enableWordWrapping = false;
		capLbl.overflowMode = TextOverflowModes.Ellipsis;
		capLbl.raycastTarget = false;
		UiPrimitives.SetFixedHeight(capLbl, 13f, flexibleWidth: 1f);

		TextMeshProUGUI valLbl = UiPrimitives.CreateLabel(card.transform, initialValue, 14f, ScreenTheme.TextPrimary, FontStyles.Bold);
		valLbl.alignment = alignment;
		valLbl.enableWordWrapping = false;
		valLbl.enableAutoSizing = true;
		valLbl.fontSizeMin = 10f;
		valLbl.fontSizeMax = 15f;
		valLbl.overflowMode = TextOverflowModes.Ellipsis;
		valLbl.raycastTarget = false;
		UiPrimitives.SetFixedHeight(valLbl, 19f, flexibleWidth: 1f);

		return (card, capLbl, valLbl);
	}

	internal static TextMeshProUGUI CreateResultWell(
		Transform parent,
		string caption,
		string initialValue,
		float height,
		float fontSize
	) {
		GameObject well = ScreenLayoutBuilder.CreateLcdWell(parent, $"Well_{caption}", height: height, padX: 9, padY: 6, spacing: 3f);
		TextMeshProUGUI cap = UiPrimitives.CreateLabel(well.transform, caption ?? string.Empty, 9.5f, ScreenTheme.TextMuted, FontStyles.Bold);
		cap.raycastTarget = false;
		UiPrimitives.SetFixedHeight(cap, 12f, flexibleWidth: 1f);

		TextMeshProUGUI val = UiPrimitives.CreateLabel(well.transform, initialValue ?? string.Empty, fontSize, ScreenTheme.TextPrimary, FontStyles.Bold);
		val.alignment = TextAlignmentOptions.TopLeft;
		val.enableWordWrapping = true;
		val.lineSpacing = 8f;
		val.raycastTarget = false;
		LayoutElement valLe = val.gameObject.AddComponent<LayoutElement>();
		valLe.flexibleWidth = 1f;
		valLe.flexibleHeight = 1f;
		return val;
	}

	internal static (TextMeshProUGUI titleLabel, TextMeshProUGUI valueLabel, TextMeshProUGUI unitLabel) CreateReadout(
		Transform parent,
		string title,
		string initialValue,
		string unit,
		float height
	) {
		GameObject container = UiPrimitives.CreateChild(
			parent, "Readout", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));

		UiPrimitives.ConfigureVerticalLayout(
			container.GetComponent<VerticalLayoutGroup>(), spacing: 2f, alignment: TextAnchor.MiddleCenter);

		ScreenBuilder.ConfigureFlexibleHeight(container.GetComponent<LayoutElement>(), height);

		TextMeshProUGUI titleLabel = CreateReadoutLine(
			container.transform, "Title", (title ?? string.Empty).ToUpperInvariant(),
			minSize: 14f, maxSize: 22f, ScreenTheme.TextPrimary, preferredHeight: 28f, flexibleHeight: 0f);
		titleLabel.characterSpacing = 1f;

		TextMeshProUGUI valueLabel = CreateReadoutLine(
			container.transform, "Value", initialValue ?? "-",
			minSize: 24f, maxSize: 68f, ScreenTheme.TextPrimary, preferredHeight: 80f, flexibleHeight: 0f);

		TextMeshProUGUI unitLabel = CreateReadoutLine(
			container.transform, "Unit", unit ?? string.Empty,
			minSize: 14f, maxSize: 22f, ScreenTheme.TextPrimary, preferredHeight: 28f, flexibleHeight: 0f);
		unitLabel.gameObject.SetActive(!string.IsNullOrEmpty(unit));

		return (titleLabel, valueLabel, unitLabel);
	}

	internal static (Image background, TextMeshProUGUI label) CreateStatusBadge(
		Transform parent,
		string text,
		ScreenVariant variant,
		float height,
		float width
	) {
		GameObject badge = UiPrimitives.CreateChild(
			parent, "StatusBadge", typeof(RectTransform), typeof(Image), typeof(LayoutElement));

		var (fillColor, textColor) = ScreenTheme.GetVariantColors(variant);
		Image background = UiPrimitives.ConfigureSlicedImage(
			badge.GetComponent<Image>(), ScreenAssets.FlatFill, fillColor, raycastTarget: false);

		UiPrimitives.SetFixedSize(badge.GetComponent<LayoutElement>(), width, height);

		TextMeshProUGUI label = UiPrimitives.CreateCenteredLabel(
			badge.transform, (text ?? string.Empty).ToUpperInvariant(),
			fontSize: 15f, color: textColor, paddingX: 8f, paddingY: 2f,
			style: FontStyles.Bold, characterSpacing: 1f);
		label.enableWordWrapping = false;
		label.enableAutoSizing = true;
		label.fontSizeMin = 11f;
		label.fontSizeMax = 15f;

		return (background, label);
	}

	internal static void SetStatusBadge(Image background, TextMeshProUGUI label, string text, ScreenVariant variant) {
		var (fillColor, textColor) = ScreenTheme.GetVariantColors(variant);
		if (background != null) {
			background.color = fillColor;
		}
		if (label != null) {
			if (text != null) {
				label.text = text.ToUpperInvariant();
			}
			label.color = textColor;
		}
	}

	internal static (TextMeshProUGUI caption, TextMeshProUGUI value) CreateStatTile(
		Transform parent,
		string name,
		string captionText,
		string initialValue,
		TextAlignmentOptions alignment,
		float captionSize,
		float valueMinSize,
		float valueMaxSize,
		float captionHeight,
		float valueHeight
	) {
		GameObject cell = UiPrimitives.CreateChild(
			parent, name, typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
		UiPrimitives.ConfigureVerticalLayout(cell.GetComponent<VerticalLayoutGroup>(), spacing: 2f);
		LayoutElement le = cell.GetComponent<LayoutElement>();
		le.flexibleWidth = 1f;
		le.flexibleHeight = 1f;

		TextMeshProUGUI caption = UiPrimitives.CreateLabel(cell.transform, captionText, captionSize, ScreenTheme.TextMuted);
		caption.alignment = alignment;
		caption.enableWordWrapping = false;
		caption.raycastTarget = false;
		UiPrimitives.SetFixedHeight(caption.gameObject.AddComponent<LayoutElement>(), captionHeight, flexibleWidth: 1f);

		TextMeshProUGUI value = UiPrimitives.CreateLabel(cell.transform, initialValue, valueMaxSize, ScreenTheme.TextPrimary, FontStyles.Bold);
		value.alignment = alignment;
		value.enableWordWrapping = false;
		value.enableAutoSizing = true;
		value.fontSizeMin = valueMinSize;
		value.fontSizeMax = valueMaxSize;
		value.raycastTarget = false;
		UiPrimitives.SetFixedHeight(value.gameObject.AddComponent<LayoutElement>(), valueHeight, flexibleWidth: 1f);

		return (caption, value);
	}

	private static TextMeshProUGUI CreateReadoutLine(
		Transform parent,
		string name,
		string text,
		float minSize,
		float maxSize,
		Color color,
		float preferredHeight,
		float flexibleHeight
	) {
		TextMeshProUGUI label = UiPrimitives.CreateLabel(parent, text, maxSize, color, FontStyles.Bold);
		label.gameObject.name = name;
		label.alignment = TextAlignmentOptions.Center;
		label.enableWordWrapping = false;
		label.enableAutoSizing = true;
		label.fontSizeMin = minSize;
		label.fontSizeMax = maxSize;
		label.raycastTarget = false;

		LayoutElement layoutElement = label.gameObject.AddComponent<LayoutElement>();
		layoutElement.flexibleWidth = 1f;
		layoutElement.flexibleHeight = flexibleHeight;
		if (preferredHeight > 0f) {
			layoutElement.preferredHeight = preferredHeight;
			layoutElement.minHeight = preferredHeight;
		}

		return label;
	}
}
