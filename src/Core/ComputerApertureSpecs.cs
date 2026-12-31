// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;

using Stationeers.UiKit;

namespace Stationeers.ScreenKit;

/// <summary>
/// Measured bezel aperture bounds and recessed screen depth in Canvas local units
/// for fitting a WorldSpace screen flush inside a non-Console <c>Computer</c> or <c>Laptop</c> bezel.
/// </summary>
internal readonly struct ComputerApertureFit {
	public readonly float MinX;
	public readonly float MaxX;
	public readonly float MinY;
	public readonly float MaxY;
	public readonly float ScreenZ;
	public readonly float CornerRadius;

	public ComputerApertureFit(
		float minX,
		float maxX,
		float minY,
		float maxY,
		float screenZ,
		float cornerRadius
	) {
		MinX = minX;
		MaxX = maxX;
		MinY = minY;
		MaxY = maxY;
		ScreenZ = screenZ;
		CornerRadius = cornerRadius;
	}
}

/// <summary>
/// Pure-data lookup table and collider-expansion maths for host computer bezel apertures.
/// </summary>
internal static class ComputerApertureSpecs {
	private const float ExpandEpsilon = 0.0005f;

	/// <summary>
	/// Resolves physical inner bezel aperture bounds and recessed screen depth in Canvas local units,
	/// measured directly from Stationeers' and supported mod 3D prefab meshes.
	/// </summary>
	public static bool TryGet(string prefabName, out ComputerApertureFit fit) {
		switch (prefabName) {
			case "StructureComputer":
				fit = new ComputerApertureFit(-439.0f, 441.5f, -304.8f, 298.8f, screenZ: 9.6f, cornerRadius: 38.0f);
				return true;
			case "StructureComputerUpright":
				fit = new ComputerApertureFit(-462.1f, 464.6f, -319.5f, 315.9f, screenZ: 6.0f, cornerRadius: 40.0f);
				return true;
			case "StructureComputerBigScreen":
				fit = new ComputerApertureFit(-445.1f, 445.1f, -304.2f, 305.7f, screenZ: 2.0f, cornerRadius: 39.0f);
				return true;
			case "StructureComputerBigScreenWallMounted":
				fit = new ComputerApertureFit(-445.1f, 445.1f, -304.9f, 304.9f, screenZ: 4.3f, cornerRadius: 39.0f);
				return true;
			case "ItemLaptop":
				fit = new ComputerApertureFit(-412.3f, 412.3f, -284.0f, 281.2f, screenZ: 8.5f, cornerRadius: 35.5f);
				return true;
			case "ModularDeviceComputer":
				// Modular Consoles Reloaded ConsoleGraphScreen pocket spans [-550.66, +543.21] x [-296.10, +302.76]
				// with a 3-segment 25 mm corner chamfer and recessed LCD quad at Z = +3.96 canvas units (0.0005103 m/u).
				// A uniform 4.0 mm (7.84 u) bezel border with a 41 u (20.9 mm) corner arc clears every chamfer chord.
				fit = new ComputerApertureFit(-542.8f, 535.4f, -288.3f, 294.9f, screenZ: 4.0f, cornerRadius: 41.0f);
				return true;
			default:
				fit = default;
				return false;
		}
	}

	/// <summary>
	/// Unions a 2D collider box with a projected aperture rectangle without shrinking any existing edge.
	/// Returns <c>true</c> only when at least one edge expanded beyond <see cref="ExpandEpsilon"/>.
	/// </summary>
	public static bool TryExpandColliderBounds2D(
		float curCenterX,
		float curCenterY,
		float curSizeX,
		float curSizeY,
		float apMinX,
		float apMaxX,
		float apMinY,
		float apMaxY,
		out float newCenterX,
		out float newCenterY,
		out float newSizeX,
		out float newSizeY
	) {
		float halfX = Math.Abs(curSizeX) * 0.5f;
		float halfY = Math.Abs(curSizeY) * 0.5f;
		float curMinX = curCenterX - halfX;
		float curMaxX = curCenterX + halfX;
		float curMinY = curCenterY - halfY;
		float curMaxY = curCenterY + halfY;

		float targetMinX = Math.Min(apMinX, apMaxX);
		float targetMaxX = Math.Max(apMinX, apMaxX);
		float targetMinY = Math.Min(apMinY, apMaxY);
		float targetMaxY = Math.Max(apMinY, apMaxY);

		float unionMinX = Math.Min(curMinX, targetMinX);
		float unionMaxX = Math.Max(curMaxX, targetMaxX);
		float unionMinY = Math.Min(curMinY, targetMinY);
		float unionMaxY = Math.Max(curMaxY, targetMaxY);

		bool expanded = (curMinX - unionMinX) > ExpandEpsilon
			|| (unionMaxX - curMaxX) > ExpandEpsilon
			|| (curMinY - unionMinY) > ExpandEpsilon
			|| (unionMaxY - curMaxY) > ExpandEpsilon;

		if (!expanded) {
			newCenterX = curCenterX;
			newCenterY = curCenterY;
			newSizeX = curSizeX;
			newSizeY = curSizeY;
			return false;
		}

		newCenterX = (unionMinX + unionMaxX) * 0.5f;
		newCenterY = (unionMinY + unionMaxY) * 0.5f;
		newSizeX = unionMaxX - unionMinX;
		newSizeY = unionMaxY - unionMinY;
		return true;
	}
}
