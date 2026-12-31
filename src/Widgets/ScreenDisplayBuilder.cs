// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

using Stationeers.UiKit;

namespace Stationeers.ScreenKit;

/// <summary>
/// Builds display widgets (readouts, metric rows, status badges, and gauges) that can be
/// updated in-place on in-game Consoles, Computers, and Laptops.
/// </summary>
public static class ScreenDisplayBuilder {
	/// <summary>
	/// Creates a centred readout (title, large value, and unit) and returns the text handles for live updates.
	/// </summary>
	public static (TextMeshProUGUI titleLabel, TextMeshProUGUI valueLabel, TextMeshProUGUI unitLabel) CreateReadout(
		Transform parent,
		string title,
		string initialValue = "-",
		string unit = null,
		float height = -1f
	) => ScreenDisplayResultHelpers.CreateReadout(parent, title, initialValue, unit, height);

	/// <summary>
	/// Creates a compact key-value metric row with a muted left label and bold right-aligned value.
	/// </summary>
	public static (TextMeshProUGUI labelText, TextMeshProUGUI valueText) CreateMetricRow(
		Transform parent,
		string label,
		string initialValue = "",
		float height = 26f
	) {
		GameObject row = ScreenBuilder.CreateRow(parent, "MetricRow", height, spacing: 8f);

		TextMeshProUGUI labelText = UiPrimitives.CreateLabel(row.transform, label, 15f, ScreenTheme.TextMuted);
		labelText.enableWordWrapping = false;
		labelText.overflowMode = TextOverflowModes.Ellipsis;
		labelText.raycastTarget = false;
		LayoutElement labelLayout = labelText.gameObject.AddComponent<LayoutElement>();
		labelLayout.flexibleWidth = 1f;
		labelLayout.preferredHeight = height;

		TextMeshProUGUI valueText = UiPrimitives.CreateLabel(
			row.transform, initialValue, 15f, ScreenTheme.TextPrimary, FontStyles.Bold);
		valueText.alignment = TextAlignmentOptions.MidlineRight;
		valueText.enableWordWrapping = false;
		valueText.raycastTarget = false;
		LayoutElement valueLayout = valueText.gameObject.AddComponent<LayoutElement>();
		valueLayout.flexibleWidth = 0f;
		valueLayout.preferredHeight = height;

		return (labelText, valueText);
	}

	/// <summary>
	/// Creates a compact workstation key-value metric row (<c>12pt</c> muted label, <c>12.5pt</c> bold value).
	/// </summary>
	public static (TextMeshProUGUI labelText, TextMeshProUGUI valueText) CreateCompactMetricRow(
		Transform parent,
		string label,
		string initialValue = "-",
		float height = 22f
	) => ScreenDisplayResultHelpers.CreateCompactMetricRow(parent, label, initialValue, height);

	/// <summary>
	/// Creates a vertical-stepped signal strength bar meter (default 5 bars) matching workstation comms panels.
	/// </summary>
	public static (GameObject Root, Image[] Bars) CreateSignalBars(
		Transform parent,
		int barCount = 5,
		float barWidth = 3.6f,
		float gap = 2f
	) => ScreenSignalBarHelpers.CreateSignalBars(parent, barCount, barWidth, gap);

	/// <summary>
	/// Updates a signal strength bar meter from a normalised <c>0..1</c> signal value.
	/// </summary>
	public static void RenderSignalBars(
		Image[] bars,
		float signal,
		Color activeColor,
		Color? inactiveColor = null,
		bool forceFull = false
	) => ScreenSignalBarHelpers.RenderSignalBars(bars, signal, activeColor, inactiveColor, forceFull);

	/// <summary>
	/// Creates a word-wrapped text label that expands vertically inside a <see cref="VerticalLayoutGroup"/>.
	/// </summary>
	public static TextMeshProUGUI CreateWrappedText(Transform parent, string text, Color color, float fontSize = 13f) {
		TextMeshProUGUI label = UiPrimitives.CreateLabel(parent, text ?? string.Empty, fontSize, color);
		label.alignment = TextAlignmentOptions.TopLeft;
		label.enableWordWrapping = true;
		label.overflowMode = TextOverflowModes.Overflow;
		label.lineSpacing = 18f;
		label.raycastTarget = false;
		LayoutElement le = label.gameObject.AddComponent<LayoutElement>();
		le.flexibleWidth = 1f;
		return label;
	}

	/// <summary>
	/// Creates a flat horizontal progress bar (track + anchor-scaled fill) with configurable colours and height.
	/// </summary>
	public static (RectTransform Fill, Image FillImage) CreateFlatProgressBar(
		Transform parent,
		string name,
		float height,
		Color trackColor,
		Color fillColor,
		float initialFill = 0f
	) {
		GameObject track = UiPrimitives.CreateChild(
			parent, name, typeof(RectTransform), typeof(Image), typeof(LayoutElement));
		Image trackImg = track.GetComponent<Image>();
		trackImg.color = trackColor;
		trackImg.raycastTarget = false;
		UiPrimitives.SetFixedHeight(track.GetComponent<LayoutElement>(), height, flexibleWidth: 1f);

		GameObject fillGo = UiPrimitives.CreateChild(track.transform, "Fill", typeof(RectTransform), typeof(Image));
		RectTransform fillRt = fillGo.GetComponent<RectTransform>();
		fillRt.anchorMin = Vector2.zero;
		fillRt.anchorMax = new Vector2(Mathf.Clamp01(initialFill), 1f);
		fillRt.offsetMin = Vector2.zero;
		fillRt.offsetMax = Vector2.zero;
		Image fillImg = fillGo.GetComponent<Image>();
		fillImg.color = fillColor;
		fillImg.raycastTarget = false;
		return (fillRt, fillImg);
	}

	/// <summary>
	/// Creates a recessed inline detail panel displaying wrapped metadata text.
	/// </summary>
	public static GameObject CreateInlineDrawer(Transform parent, string detail, float fontSize = 12f) =>
		ScreenDisplayResultHelpers.CreateInlineDrawer(parent, detail, fontSize);

	/// <summary>
	/// Adds a metric row, or a tap-to-expand button with an inline detail drawer when <paramref name="detail"/> is present.
	/// </summary>
	public static void CreateExpandableMetricRow(
		Transform parent,
		RectTransform layoutRoot,
		string label,
		string value,
		string detail,
		float metricHeight = 22f,
		float buttonHeight = 26f
	) => ScreenDisplayWidgetHelpers.CreateExpandableMetricRow(
		parent, layoutRoot, label, value, detail, metricHeight, buttonHeight);

	/// <summary>
	/// Renders a striped multi-column table with a styled header row and equal-width columns.
	/// </summary>
	public static void CreateTable(Transform parent, IReadOnlyList<IReadOnlyList<string>> rows) =>
		ScreenDisplayWidgetHelpers.CreateTable(parent, rows);

	/// <summary>
	/// Enables direct pointer clicking on TMP <c>&lt;link="Id"&gt;</c> spans inside a WorldSpace
	/// <see cref="TextMeshProUGUI"/> label.
	/// </summary>
	public static void AttachLinkHandler(
		TextMeshProUGUI label,
		Action<string> onLinkClick,
		Action onNonLinkClick = null
	) {
		if (label == null || onLinkClick == null) return;
		label.raycastTarget = true;
		if (!label.TryGetComponent(out ScreenTmpLinkHandler handler)) {
			handler = label.gameObject.AddComponent<ScreenTmpLinkHandler>();
		}
		handler.Label = label;
		handler.OnLinkClick = onLinkClick;
		handler.OnNonLinkClick = onNonLinkClick;
	}

	/// <summary>
	/// Creates a flat coloured status badge (e.g. <c>ONLINE</c>, <c>OFFLINE</c>, <c>PRESSURISING</c>).
	/// </summary>
	public static (Image background, TextMeshProUGUI label) CreateStatusBadge(
		Transform parent,
		string text,
		ScreenVariant variant = ScreenVariant.Neutral,
		float height = 30f,
		float width = -1f
	) => ScreenDisplayResultHelpers.CreateStatusBadge(parent, text, variant, height, width);

	/// <summary>
	/// Updates a status badge's text and colour in-place.
	/// </summary>
	public static void SetStatusBadge(Image background, TextMeshProUGUI label, string text, ScreenVariant variant) =>
		ScreenDisplayResultHelpers.SetStatusBadge(background, label, text, variant);

	/// <summary>
	/// Creates a horizontal pill bar or vertical column gauge with an optional text readout overlay.
	/// Update the fill level via <see cref="ScreenGauge.SetValue"/>.
	/// </summary>
	public static ScreenGauge CreateGauge(
		Transform parent,
		float initialValue = 0f,
		ScreenVariant variant = ScreenVariant.Success,
		bool vertical = false,
		float thickness = 24f,
		string initialLabel = null
	) => ScreenDisplayWidgetHelpers.CreateGauge(parent, initialValue, variant, vertical, thickness, initialLabel);

	/// <summary>
	/// Creates a compact vertical stat tile (muted caption above a bold auto-sizing value)
	/// suitable for horizontal stat strips on console displays.
	/// </summary>
	public static (TextMeshProUGUI caption, TextMeshProUGUI value) CreateStatTile(
		Transform parent,
		string name,
		string captionText,
		string initialValue = "-",
		TextAlignmentOptions alignment = TextAlignmentOptions.Left,
		float captionSize = 12f,
		float valueMinSize = 12f,
		float valueMaxSize = 19f,
		float captionHeight = 16f,
		float valueHeight = 26f
	) => ScreenDisplayResultHelpers.CreateStatTile(
		parent, name, captionText, initialValue, alignment, captionSize, valueMinSize, valueMaxSize, captionHeight, valueHeight);

	/// <summary>
	/// Creates a compact framed stat card (muted caption above a bold auto-sized value) suitable for
	/// tablet and compact terminal readouts.
	/// </summary>
	public static TextMeshProUGUI CreateStatCard(
		Transform parent,
		string caption,
		string initialValue = "-",
		float height = 42f,
		TextAlignmentOptions alignment = TextAlignmentOptions.Left
	) => CreateLabeledStatCard(parent, caption, initialValue, height, alignment).Value;

	/// <summary>
	/// Creates a dark <see cref="ScreenTheme.LcdBlack"/> result well with a muted uppercase caption
	/// above a word-wrapped bold readout label.
	/// </summary>
	public static TextMeshProUGUI CreateResultWell(
		Transform parent,
		string caption,
		string initialValue = "-",
		float height = 52f,
		float fontSize = 12.5f
	) => ScreenDisplayResultHelpers.CreateResultWell(parent, caption, initialValue, height, fontSize);

	/// <summary>
	/// Creates a compact framed stat card returning its root <see cref="GameObject"/>, caption label,
	/// and value label so callers can hide or relabel cards dynamically (e.g. species-specific views).
	/// </summary>
	public static (GameObject Card, TextMeshProUGUI Caption, TextMeshProUGUI Value) CreateLabeledStatCard(
		Transform parent,
		string caption,
		string initialValue = "-",
		float height = 42f,
		TextAlignmentOptions alignment = TextAlignmentOptions.Left
	) => ScreenDisplayResultHelpers.CreateLabeledStatCard(parent, caption, initialValue, height, alignment);
}

/// <summary>
/// Handles pointer clicks on WorldSpace TMP <c>&lt;link&gt;</c> tags and dispatches the link ID.
/// </summary>
internal sealed class ScreenTmpLinkHandler : MonoBehaviour, IPointerClickHandler {
	/// <summary>Target TMP label inspected for <c>&lt;link&gt;</c> intersections.</summary>
	public TextMeshProUGUI Label;

	/// <summary>Invoked with the clicked link ID when the pointer hits a <c>&lt;link&gt;</c> span.</summary>
	public Action<string> OnLinkClick;

	/// <summary>Optional fallback invoked when the label is clicked outside any link span.</summary>
	public Action OnNonLinkClick;

	/// <inheritdoc />
	public void OnPointerClick(PointerEventData eventData) {
		if (Label == null || eventData == null) return;
		Camera cam = eventData.pressEventCamera != null ? eventData.pressEventCamera : Camera.main;
		int linkIndex = TMP_TextUtilities.FindIntersectingLink(Label, eventData.position, cam);
		if (Label.textInfo != null && linkIndex >= 0 && linkIndex < Label.textInfo.linkCount) {
			string linkId = Label.textInfo.linkInfo[linkIndex].GetLinkID();
			if (!string.IsNullOrWhiteSpace(linkId)) {
				OnLinkClick?.Invoke(linkId);
				return;
			}
		}
		OnNonLinkClick?.Invoke();
	}
}
