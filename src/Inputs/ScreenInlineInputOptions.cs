// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;

namespace Stationeers.ScreenKit;

/// <summary>
/// Options object for creating a WorldSpace <see cref="ScreenInlineInput"/> via
/// <see cref="ScreenInputBuilder.CreateInlineInput(UnityEngine.Transform, ScreenInlineInputOptions)"/>.
/// </summary>
public sealed class ScreenInlineInputOptions {
	/// <summary>Placeholder text shown when empty.</summary>
	public string Placeholder { get; set; } = "Search...";

	/// <summary>Initial raw value.</summary>
	public string InitialValue { get; set; } = string.Empty;

	/// <summary>Callback invoked whenever the edited text changes.</summary>
	public Action<string> OnValueChanged { get; set; }

	/// <summary>Callback invoked on explicit submit.</summary>
	public Action<string> OnSubmitted { get; set; }

	/// <summary>Fixed height (or &lt;= 0 for flexible height in multi-line mode).</summary>
	public float Height { get; set; } = 34f;

	/// <summary>Text font size.</summary>
	public float FontSize { get; set; } = 14f;

	/// <summary>Whether focusing unlocks the cursor (handheld tablets).</summary>
	public bool UnlockCursorWhenFocused { get; set; }

	/// <summary>Optional validator checked each frame while focused.</summary>
	public Func<bool> FocusValidator { get; set; }

	/// <summary>Whether multiple lines are allowed.</summary>
	public bool MultiLine { get; set; }

	/// <summary>Whether live in-place Markdown rendering is enabled.</summary>
	public bool Markdown { get; set; }

	/// <summary>Whether a vertical scrollbar is attached in multi-line mode.</summary>
	public bool ShowScrollbar { get; set; }
}
