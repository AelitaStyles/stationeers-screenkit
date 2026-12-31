// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

using Stationeers.UiKit;

namespace Stationeers.ScreenKit;

/// <summary>
/// Reusable console navigation row (<c>&lt; Title (1/N) &gt;</c>) with auto-sizing ellipsis title
/// and automatic single-item arrow hiding.
/// </summary>
public sealed class ScreenDeviceNavRow {
	private readonly GameObject _row;
	private readonly Button _prevBtn;
	private readonly Button _nextBtn;
	private readonly TextMeshProUGUI _titleLabel;

	/// <summary>Root GameObject of the navigation row.</summary>
	public GameObject Root => _row;

	/// <summary>Creates a prev/next navigation row inside <paramref name="parent"/>.</summary>
	public ScreenDeviceNavRow(
		Transform parent,
		Action onPrev,
		Action onNext,
		string name = "DeviceNav",
		float height = 30f,
		float buttonWidth = 34f,
		float fontSize = 14f,
		string initialText = ""
	) {
		_row = ScreenBuilder.CreateRow(parent, name, height: height, spacing: 6f);
		_prevBtn = ScreenButtonBuilder.Create(_row.transform, "<", onPrev, height: height, width: buttonWidth);
		_titleLabel = CreateTitleLabel(_row.transform, initialText, height, fontSize);
		_nextBtn = ScreenButtonBuilder.Create(_row.transform, ">", onNext, height: height, width: buttonWidth);
	}

	/// <summary>
	/// Updates visibility, arrow button states, and formatted title. When <paramref name="hideRowWhenEmpty"/>
	/// is <c>true</c>, hides the entire row when <paramref name="hasItem"/> is <c>false</c>.
	/// </summary>
	public void Render(
		bool hasItem,
		string title,
		int index,
		int count,
		bool hideRowWhenEmpty = false,
		string emptyText = "NONE"
	) {
		if (hideRowWhenEmpty) {
			_row.SetActive(hasItem);
			if (!hasItem) {
				return;
			}
		}

		if (!hasItem) {
			_prevBtn.gameObject.SetActive(false);
			_nextBtn.gameObject.SetActive(false);
			_titleLabel.text = emptyText ?? string.Empty;
			return;
		}

		bool multi = count > 1;
		_prevBtn.gameObject.SetActive(multi);
		_nextBtn.gameObject.SetActive(multi);
		_titleLabel.text = multi ? $"{title} ({index + 1}/{count})" : title;
	}

	private static TextMeshProUGUI CreateTitleLabel(Transform parent, string initialText, float height, float fontSize) {
		TextMeshProUGUI label = UiPrimitives.CreateLabel(parent, initialText ?? string.Empty, fontSize, ScreenTheme.TextPrimary, FontStyles.Bold);
		label.alignment = TextAlignmentOptions.Center;
		label.enableWordWrapping = false;
		label.enableAutoSizing = true;
		label.fontSizeMin = 10f;
		label.fontSizeMax = fontSize;
		label.overflowMode = TextOverflowModes.Ellipsis;
		label.raycastTarget = false;
		LayoutElement le = label.gameObject.AddComponent<LayoutElement>();
		le.flexibleWidth = 1f;
		le.preferredHeight = height;
		return label;
	}
}
