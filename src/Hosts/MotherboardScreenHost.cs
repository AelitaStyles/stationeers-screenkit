// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using Assets.Scripts;
using Assets.Scripts.Objects.Electrical;
using Assets.Scripts.Objects.Items;
using Stationeers.UiKit;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Stationeers.ScreenKit;

/// <summary>
/// Reusable lifecycle host for WorldSpace terminal screens mounted on a <see cref="Motherboard"/>
/// inside a <see cref="Computer"/> or Laptop, handling vanilla-screen stripping, mounting,
/// visibility polling, and teardown.
/// </summary>
public sealed class MotherboardScreenHost : IDisposable {
	private GameObject _root;

	/// <summary>Root screen <see cref="GameObject"/> mounted on the motherboard.</summary>
	public GameObject Root => _root;

	/// <summary>Mounted safe-area viewport <see cref="RectTransform"/>.</summary>
	public RectTransform Viewport { get; }

	/// <summary><c>true</c> while the mounted screen root is still alive.</summary>
	public bool IsMounted => _root != null;

	/// <summary>
	/// Strips any cloned vanilla screen canvases from <paramref name="board"/> and mounts a
	/// ScreenKit viewport on it.
	/// </summary>
	public MotherboardScreenHost(
		Motherboard board,
		string screenName,
		ScreenStyle style = ScreenStyle.Terminal,
		float referenceSize = 480f,
		ScreenScaleMode scaleMode = ScreenScaleMode.FitReference
	) {
		if (board == null || UiPrimitives.IsHeadless) {
			return;
		}

		ScreenFormHelpers.StripClonedVanillaScreens(board);
		(_root, Viewport) = ScreenBuilder.Mount(board, screenName, style, referenceSize, scaleMode);
	}

	/// <summary>Returns <c>true</c> when the mounted screen is active and <paramref name="parentComputer"/>'s display is on.</summary>
	public bool IsVisible(IComputer parentComputer) =>
		_root != null
		&& _root.activeInHierarchy
		&& parentComputer is Computer comp
		&& comp.ShowComputerScreen;

	/// <summary>Destroys the mounted screen root and releases references.</summary>
	public void Dispose() {
		if (_root != null) {
			Object.Destroy(_root);
			_root = null;
		}
	}
}
