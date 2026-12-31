// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

using Stationeers.UiKit;

namespace Stationeers.ScreenKit;

/// <summary>
/// Manages a WorldSpace title label that toggles in place into a <see cref="ScreenInlineInput"/>
/// for diegetic renaming without 2D modal popups.
/// </summary>
public sealed class ScreenInlineRename {
	private readonly TextMeshProUGUI _label;
	private readonly ScreenInlineInput _input;
	private readonly Button _button;
	private readonly Action<string> _onCommit;
	private string _currentText = string.Empty;
	private bool _editing;

	/// <summary>Read-only title label shown while not editing.</summary>
	public TextMeshProUGUI Label => _label;

	/// <summary>Inline text field shown while editing.</summary>
	public ScreenInlineInput Input => _input;

	/// <summary><c>RENAME</c> / <c>SAVE</c> toggle button.</summary>
	public Button Button => _button;

	/// <summary><c>true</c> while the inline input holds keyboard focus.</summary>
	public bool IsFocused => _editing && _input != null && _input.IsFocused;

	internal ScreenInlineRename(TextMeshProUGUI label, ScreenInlineInput input, Button button, Action<string> onCommit) {
		_label = label;
		_input = input;
		_button = button;
		_onCommit = onCommit;
	}

	/// <summary>Updates the displayed title text when not actively editing.</summary>
	public void SetText(string text) {
		_currentText = text ?? string.Empty;
		if (!_editing && _label != null && _label.text != _currentText) {
			_label.text = _currentText;
		}
	}

	/// <summary>Begins editing, or commits the current input text if already editing.</summary>
	public void Toggle() {
		if (_editing) {
			Commit(_input != null ? _input.Value : _currentText);
		} else {
			Begin();
		}
	}

	/// <summary>Enters inline rename mode and focuses the input with all text selected.</summary>
	public void Begin() {
		if (_editing || _input == null) return;
		_editing = true;
		if (_label != null) {
			_label.gameObject.SetActive(false);
		}
		_input.gameObject.SetActive(true);
		_input.SetValue(_currentText, notify: false);
		_input.Focus(selectAllOnFocus: true);
		if (_button != null) {
			ScreenButtonBuilder.SetLabel(_button, "SAVE");
		}
	}

	/// <summary>Exits inline rename mode without committing and releases keyboard focus.</summary>
	public void Cancel() {
		_editing = false;
		if (_input != null) {
			_input.Blur();
			_input.gameObject.SetActive(false);
		}
		if (_label != null) {
			_label.gameObject.SetActive(true);
		}
		if (_button != null) {
			ScreenButtonBuilder.SetLabel(_button, "RENAME");
		}
	}

	internal void Commit(string value) {
		if (!_editing) return;
		Cancel();
		_onCommit?.Invoke(value);
	}
}
