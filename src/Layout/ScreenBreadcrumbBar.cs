// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

using Stationeers.UiKit;

namespace Stationeers.ScreenKit;

/// <summary>
/// Sunken clickable path breadcrumb bar for WorldSpace workstation file browsers
/// (matching Delightful Diegetics' <c>FramedWell</c> address-bar standard).
/// </summary>
public sealed class ScreenBreadcrumbBar {
	/// <summary>Root container of the framed breadcrumb well.</summary>
	public RectTransform Root { get; }

	private string _lastSignature = string.Empty;

	private ScreenBreadcrumbBar(RectTransform root) {
		Root = root;
	}

	/// <summary>Creates a flexible framed breadcrumb bar inside <paramref name="parent"/>.</summary>
	public static ScreenBreadcrumbBar Create(Transform parent, float height = 25f, float minWidth = 70f, string name = "BreadcrumbWell") {
		GameObject well = UiPrimitives.CreateChild(
			parent, name,
			typeof(RectTransform), typeof(Image), typeof(RectMask2D), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
		UiPrimitives.ConfigureSlicedImage(well.GetComponent<Image>(), ScreenAssets.FramedWell, Color.white);
		HorizontalLayoutGroup hlg = well.GetComponent<HorizontalLayoutGroup>();
		UiPrimitives.ConfigureHorizontalLayout(
			hlg, spacing: 1f, padding: new RectOffset(6, 6, 2, 2), expandHeight: false, alignment: TextAnchor.MiddleLeft);
		hlg.childForceExpandWidth = false;

		LayoutElement le = well.GetComponent<LayoutElement>();
		le.minWidth = minWidth;
		le.flexibleWidth = 1f;
		le.minHeight = height;
		le.preferredHeight = height;
		return new ScreenBreadcrumbBar(well.GetComponent<RectTransform>());
	}

	/// <summary>
	/// Rebuilds the clickable slash-separated breadcrumb trail for <paramref name="rootLabel"/>
	/// and slash-delimited <paramref name="currentDir"/>, skipping work when unchanged.
	/// </summary>
	public void SetPath(string rootLabel, string currentDir, Action<string> onNavigate) {
		string cleanRoot = rootLabel ?? "/";
		string cleanDir = string.IsNullOrEmpty(currentDir) ? "/" : currentDir;
		string sig = $"{cleanRoot}|{cleanDir}";
		if (sig == _lastSignature) return;
		_lastSignature = sig;

		string[] parts = cleanDir == "/" ? Array.Empty<string>() : cleanDir.Trim('/').Split('/');
		List<(string Label, string Target)> segments = new(parts.Length + 1) {
			(cleanRoot, parts.Length == 0 ? null : "/")
		};

		StringBuilder pathBuilder = new(64);
		for (int i = 0; i < parts.Length; i++) {
			pathBuilder.Append('/').Append(parts[i]);
			bool isLast = i == parts.Length - 1;
			segments.Add((parts[i], isLast ? null : pathBuilder.ToString()));
		}
		ScreenBreadcrumbSegmentBuilder.Render(Root, segments, onNavigate);
	}
}

/// <summary>Renders clickable segment buttons and slash separators for <see cref="ScreenBreadcrumbBar"/>.</summary>
internal static class ScreenBreadcrumbSegmentBuilder {
	private static readonly ColorBlock SegmentColors = UiTheme.CreateColorBlock(
		normal: Color.clear,
		highlighted: UiTheme.Rgb(58, 62, 72),
		pressed: UiTheme.Rgb(76, 80, 92),
		disabled: Color.clear
	);

	internal static void Render(
		RectTransform root,
		IReadOnlyList<(string Label, string Target)> segments,
		Action<string> onNavigate
	) {
		UiPrimitives.ClearChildren(root);
		if (segments == null) return;
		for (int i = 0; i < segments.Count; i++) {
			if (i > 0) AddSeparator(root);
			bool isLast = i == segments.Count - 1;
			AddSegment(root, segments[i].Label, segments[i].Target, isLast, onNavigate);
		}
	}

	private static void AddSeparator(Transform root) {
		TextMeshProUGUI sep = UiPrimitives.CreateLabel(root, "/", 10.5f, ScreenTheme.TextMuted, FontStyles.Normal);
		sep.raycastTarget = false;
		sep.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
	}

	private static void AddSegment(Transform root, string label, string targetPath, bool isCurrent, Action<string> onNavigate) {
		if (targetPath == null || onNavigate == null) {
			TextMeshProUGUI txt = UiPrimitives.CreateLabel(
				root, label ?? string.Empty, 11f,
				isCurrent ? ScreenTheme.TextPrimary : ScreenTheme.TextMuted,
				isCurrent ? FontStyles.Bold : FontStyles.Normal);
			txt.enableWordWrapping = false;
			txt.raycastTarget = false;
			txt.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
			return;
		}

		GameObject go = UiPrimitives.CreateChild(
			root, $"Crumb_{label}", typeof(RectTransform), typeof(Image), typeof(Button), typeof(HorizontalLayoutGroup));
		Image bg = UiPrimitives.ConfigureSlicedImage(go.GetComponent<Image>(), ScreenAssets.FlatFill, Color.white);
		UiPrimitives.ConfigureButton(go.GetComponent<Button>(), bg, SegmentColors, () => onNavigate(targetPath));
		ScreenAudio.Attach(go);
		UiPrimitives.ConfigureHorizontalLayout(go.GetComponent<HorizontalLayoutGroup>(), spacing: 0f, padding: new RectOffset(4, 4, 1, 1));
		go.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;

		TextMeshProUGUI lbl = UiPrimitives.CreateLabel(go.transform, label ?? string.Empty, 11f, ScreenTheme.TextMuted, FontStyles.Normal);
		lbl.enableWordWrapping = false;
		lbl.raycastTarget = false;
	}
}
