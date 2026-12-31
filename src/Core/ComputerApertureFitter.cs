// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using Assets.Scripts.Objects;
using Assets.Scripts.UI;
using UnityEngine;

using Stationeers.UiKit;

namespace Stationeers.ScreenKit;

/// <summary>
/// Synchronises a host computer's <see cref="InWorldUIScreen"/> raycast <see cref="BoxCollider"/>
/// and optional <c>InteractiveScreenLod</c> capture bounds when <see cref="ScreenViewportScaler"/>
/// fits a screen to the physical bezel aperture.
/// </summary>
internal static class ComputerApertureFitter {
	/// <summary>
	/// Expands the host computer's dedicated <see cref="InWorldUIScreen"/> <see cref="BoxCollider"/>
	/// on X and Y when the fitted aperture extends beyond its prefab collider (e.g. Modular Consoles
	/// Reloaded's wide <c>ModularDeviceComputer</c>), keeping edge controls clickable without resizing
	/// the structure's root physics collider.
	/// </summary>
	public static void EnsureHostScreenColliderCoversAperture(Thing hostThing, Canvas canvas, ComputerApertureFit fit) {
		if (UiPrimitives.IsHeadless || hostThing == null || canvas == null) {
			return;
		}

		InWorldUIScreen uiScreen = canvas.GetComponentInParent<InWorldUIScreen>();
		if (uiScreen == null || ReferenceEquals(uiScreen.gameObject, hostThing.gameObject)) {
			return;
		}

		if (!uiScreen.TryGetComponent(out BoxCollider collider)) {
			return;
		}

		Transform canvasTf = canvas.transform;
		Transform colliderTf = collider.transform;
		Vector3 c0 = colliderTf.InverseTransformPoint(canvasTf.TransformPoint(new Vector3(fit.MinX, fit.MinY, fit.ScreenZ)));
		Vector3 c1 = colliderTf.InverseTransformPoint(canvasTf.TransformPoint(new Vector3(fit.MaxX, fit.MinY, fit.ScreenZ)));
		Vector3 c2 = colliderTf.InverseTransformPoint(canvasTf.TransformPoint(new Vector3(fit.MinX, fit.MaxY, fit.ScreenZ)));
		Vector3 c3 = colliderTf.InverseTransformPoint(canvasTf.TransformPoint(new Vector3(fit.MaxX, fit.MaxY, fit.ScreenZ)));

		float apMinX = Mathf.Min(Mathf.Min(c0.x, c1.x), Mathf.Min(c2.x, c3.x));
		float apMaxX = Mathf.Max(Mathf.Max(c0.x, c1.x), Mathf.Max(c2.x, c3.x));
		float apMinY = Mathf.Min(Mathf.Min(c0.y, c1.y), Mathf.Min(c2.y, c3.y));
		float apMaxY = Mathf.Max(Mathf.Max(c0.y, c1.y), Mathf.Max(c2.y, c3.y));

		Vector3 center = collider.center;
		Vector3 size = collider.size;
		if (!ComputerApertureSpecs.TryExpandColliderBounds2D(
			center.x, center.y, size.x, size.y,
			apMinX, apMaxX, apMinY, apMaxY,
			out float newCenterX, out float newCenterY, out float newSizeX, out float newSizeY)) {
			return;
		}

		collider.center = new Vector3(newCenterX, newCenterY, center.z);
		collider.size = new Vector3(newSizeX, newSizeY, size.z);
	}
}
