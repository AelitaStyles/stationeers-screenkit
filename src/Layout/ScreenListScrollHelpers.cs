// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

using Stationeers.UiKit;

namespace Stationeers.ScreenKit;

/// <summary>
/// Internal scroll-container and grid-layout helpers backing <see cref="ScreenListBuilder"/>.
/// </summary>
internal static class ScreenListScrollHelpers {
	internal static bool HandleScrollDelta(ScrollRect scroll, Vector2 scrollDelta, float stepPixels) {
		if (scroll == null || scrollDelta == Vector2.zero) {
			return false;
		}
		float contentHeight = scroll.content != null ? scroll.content.rect.height : 0f;
		float viewportHeight = scroll.viewport != null ? scroll.viewport.rect.height : 0f;
		float scrollable = contentHeight - viewportHeight;
		if (scrollable <= 1f) {
			return true;
		}
		scroll.verticalNormalizedPosition = Mathf.Clamp01(
			scroll.verticalNormalizedPosition + ((scrollDelta.y * stepPixels) / scrollable)
		);
		return true;
	}

	internal static (ScrollRect scroll, RectTransform content, Button stepUpButton, Button stepDownButton) Create(
		Transform parent,
		float height,
		bool showFrame,
		bool autoHideStepButtons,
		bool showStepButtons,
		float itemSpacing,
		bool lcdBackdrop
	) {
		GameObject wrapper = ScreenBuilder.CreateRow(parent, "ScrollList", height, spacing: 6f);

		GameObject well = UiPrimitives.CreateChild(
			wrapper.transform, "Well", typeof(RectTransform), typeof(Image), typeof(ScrollRect), typeof(LayoutElement));
		Image wellBg = well.GetComponent<Image>();
		if (showFrame) {
			UiPrimitives.ConfigureSlicedImage(wellBg, ScreenAssets.FramedWell, Color.white);
		} else {
			wellBg.color = Color.clear;
			wellBg.raycastTarget = true;
		}
		if (lcdBackdrop) {
			ScreenListEmptyHelpers.AttachLcdBackdrop(well.transform);
		}
		LayoutElement wellLayout = well.GetComponent<LayoutElement>();
		wellLayout.flexibleWidth = 1f;
		wellLayout.flexibleHeight = 1f;

		float pad = showFrame ? 6f : 0f;
		float expandedRight = showFrame ? -16f : -12f;
		RectTransform viewport = UiPrimitives.CreateScrollViewport(
			well.transform, new Vector2(pad, pad), new Vector2(-pad, -pad));
		RectTransform content = UiCanvasHelper.CreateVerticalScrollContent(viewport, spacing: itemSpacing);

		Scrollbar scrollbar = CreateFlatScrollbar(well.transform, width: 6f, inset: 4f);
		ScrollRect scroll = UiPrimitives.ConfigureVerticalScrollRect(
			well.GetComponent<ScrollRect>(), viewport, content, scrollbar, sensitivity: 28f);

		Button stepUp = null;
		Button stepDown = null;
		GameObject sideColumn = null;
		if (showStepButtons) {
			(sideColumn, stepUp, stepDown) = ScreenListEmptyHelpers.CreateStepButtons(wrapper.transform, scroll, StepScroll);
		}

		ScrollGutterAutoLayout autoLayout = wrapper.AddComponent<ScrollGutterAutoLayout>();
		autoLayout.Scroll = scroll;
		autoLayout.CollapsedRightOffset = -pad;
		autoLayout.ExpandedRightOffset = expandedRight;
		if (showStepButtons && autoHideStepButtons) {
			autoLayout.StepColumn = sideColumn;
			sideColumn.SetActive(false);
		}

		return (scroll, content, stepUp, stepDown);
	}

	internal static Scrollbar CreateFlatScrollbar(Transform parent, float width, float inset) =>
		UiPrimitives.CreateVerticalScrollbar(
			parent, width, inset,
			ScreenAssets.FlatFill, ScreenTheme.ScrollbarTrack,
			ScreenAssets.FlatFill, ScreenTheme.ScrollbarHandleColors
		);

	private static void StepScroll(ScrollRect scroll, float direction) {
		if (scroll == null || scroll.content == null || scroll.viewport == null) return;
		float overflow = scroll.content.rect.height - scroll.viewport.rect.height;
		if (overflow <= 1f) return;

		float pageStep = Mathf.Clamp(scroll.viewport.rect.height * 0.75f / overflow, 0.05f, 1f);
		scroll.verticalNormalizedPosition = Mathf.Clamp01(scroll.verticalNormalizedPosition + direction * pageStep);
	}
}

/// <summary>
/// Internal LCD backdrop, step-button column, and empty-state helpers backing <see cref="ScreenListBuilder"/>.
/// </summary>
internal static class ScreenListEmptyHelpers {
	internal static void ClearRows(Transform listContent, GameObject keep) {
		if (listContent == null) {
			return;
		}
		for (int i = listContent.childCount - 1; i >= 0; i--) {
			GameObject child = listContent.GetChild(i).gameObject;
			if (child != keep) {
				UnityEngine.Object.Destroy(child);
			}
		}
	}

	internal static void AttachLcdBackdrop(Transform wellTransform) {
		Image backdrop = UiPrimitives.CreateStretchedImage(
			wellTransform, "LcdBackdrop", null, ScreenTheme.LcdBlack,
			raycastTarget: false, sliced: false,
			offsetMin: new Vector2(1f, 1f), offsetMax: new Vector2(-1f, -1f));
		backdrop.transform.SetAsFirstSibling();
	}

	internal static (GameObject SideColumn, Button StepUp, Button StepDown) CreateStepButtons(
		Transform wrapperTransform,
		ScrollRect scroll,
		Action<ScrollRect, float> onStep
	) {
		GameObject sideColumn = ScreenBuilder.CreateColumn(wrapperTransform, "StepButtons", width: 38f, spacing: 6f);
		Button stepUp = ScreenButtonBuilder.CreateIconButton(
			sideColumn.transform, "StepUp", ScreenAssets.ChevronUp, () => onStep(scroll, 1f));
		Button stepDown = ScreenButtonBuilder.CreateIconButton(
			sideColumn.transform, "StepDown", ScreenAssets.ChevronDown, () => onStep(scroll, -1f));
		return (sideColumn, stepUp, stepDown);
	}

	internal static GameObject CreateEmptyState(
		Transform listContent,
		string title,
		string subtitle,
		Sprite icon,
		float minHeight
	) => ScreenEmptyState.Create(listContent, title, subtitle, icon, minHeight).Root;

	internal static ScreenEmptyState CreateEmptyStateHandle(
		Transform listContent,
		string title,
		string subtitle,
		Sprite icon,
		float minHeight
	) => ScreenEmptyState.Create(listContent, title, subtitle, icon, minHeight);

	internal static void SetItemSelected(Button item, bool selected) {
		if (item == null) return;
		item.colors = selected
			? ScreenTheme.InteractiveColors(ScreenVariant.Light)
			: ScreenTheme.RowColors;
		TMPro.TextMeshProUGUI label = item.GetComponentInChildren<TMPro.TextMeshProUGUI>();
		if (label != null) {
			label.color = selected ? ScreenTheme.TextDark : ScreenTheme.TextPrimary;
		}
	}

	internal static TMPro.TextMeshProUGUI AttachRightTag(
		Button item,
		string tagText,
		bool selected,
		float tagWidth,
		Color? color
	) {
		if (item == null || string.IsNullOrEmpty(tagText)) {
			return null;
		}
		TMPro.TextMeshProUGUI primary = item.GetComponentInChildren<TMPro.TextMeshProUGUI>();
		if (primary != null) {
			primary.rectTransform.offsetMax = new Vector2(-(tagWidth + 2f), primary.rectTransform.offsetMax.y);
		}
		TMPro.TextMeshProUGUI tag = UiPrimitives.CreateLabel(
			item.transform,
			tagText,
			11f,
			color ?? (selected ? ScreenTheme.TextDark : ScreenTheme.TextMuted),
			TMPro.FontStyles.Bold
		);
		tag.alignment = TMPro.TextAlignmentOptions.MidlineRight;
		tag.enableWordWrapping = false;
		tag.raycastTarget = false;
		RectTransform rt = tag.rectTransform;
		rt.anchorMin = new Vector2(1f, 0f);
		rt.anchorMax = new Vector2(1f, 1f);
		rt.offsetMin = new Vector2(-tagWidth, 2f);
		rt.offsetMax = new Vector2(-8f, -2f);
		return tag;
	}

	internal static void CreateGridSpacer(Transform rowParent) {
		GameObject spacer = UiPrimitives.AddFlexSpacer(rowParent);
		LayoutElement le = spacer.GetComponent<LayoutElement>();
		le.minWidth = 0f;
		le.preferredWidth = 0f;
	}
}

/// <summary>
/// Internal multi-column grid layout helpers backing <see cref="ScreenListBuilder"/>.
/// </summary>
internal static class ScreenListGridHelpers {
	internal static void ScrollToChild(ScrollRect scroll, RectTransform target) {
		if (scroll == null || scroll.content == null || scroll.viewport == null || target == null || !target.gameObject.activeInHierarchy) {
			return;
		}

		float contentHeight = scroll.content.rect.height;
		float viewportHeight = scroll.viewport.rect.height;
		float scrollable = contentHeight - viewportHeight;
		if (scrollable <= 1f) {
			return;
		}

		Vector3 targetTopWorld = target.TransformPoint(new Vector3(0f, target.rect.yMax, 0f));
		Vector3 localPos = scroll.content.InverseTransformPoint(targetTopWorld);
		float distanceFromTop = scroll.content.rect.yMax - localPos.y;
		scroll.verticalNormalizedPosition = Mathf.Clamp01(1f - (distanceFromTop / scrollable));
	}

	internal static void CreateMultiColumnGrid<T>(
		Transform parent,
		IReadOnlyList<T> items,
		int columns,
		string rowPrefix,
		float rowHeight,
		float spacing,
		Action<Transform, T> renderCell,
		int maxItems,
		Predicate<T> isWide,
		List<GameObject> createdRows = null
	) {
		if (parent == null || items == null || items.Count == 0 || renderCell == null) return;

		int cols = Math.Max(1, columns);
		int limit = Math.Min(items.Count, maxItems);
		if (isWide == null) {
			RenderGridRows(parent, items, limit, cols, rowPrefix, rowHeight, spacing, renderCell, createdRows);
			return;
		}

		PartitionItems(items, limit, isWide, out List<T> compact, out List<T> wide);
		RenderGridRows(parent, compact, compact.Count, cols, rowPrefix, rowHeight, spacing, renderCell, createdRows);
		for (int i = 0; i < wide.Count; i++) {
			GameObject row = ScreenBuilder.CreateRow(parent, $"{rowPrefix}_Wide_{i}", height: rowHeight, spacing: spacing);
			createdRows?.Add(row);
			renderCell(row.transform, wide[i]);
		}
	}

	private static void RenderGridRows<T>(
		Transform parent,
		IReadOnlyList<T> items,
		int count,
		int cols,
		string rowPrefix,
		float rowHeight,
		float spacing,
		Action<Transform, T> renderCell,
		List<GameObject> createdRows
	) {
		for (int i = 0; i < count; i += cols) {
			GameObject row = ScreenBuilder.CreateRow(parent, $"{rowPrefix}_{i}", height: rowHeight, spacing: spacing);
			createdRows?.Add(row);
			for (int c = 0; c < cols; c++) {
				if (i + c < count) {
					renderCell(row.transform, items[i + c]);
				} else {
					ScreenListBuilder.CreateGridSpacer(row.transform);
				}
			}
		}
	}

	private static void PartitionItems<T>(
		IReadOnlyList<T> items,
		int limit,
		Predicate<T> isWide,
		out List<T> compact,
		out List<T> wide
	) {
		compact = new List<T>(limit);
		wide = new List<T>();
		for (int i = 0; i < limit; i++) {
			T item = items[i];
			if (isWide(item)) {
				wide.Add(item);
			} else {
				compact.Add(item);
			}
		}
	}
}
