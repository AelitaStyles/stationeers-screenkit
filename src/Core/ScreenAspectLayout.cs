// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using Stationeers.UiKit;

namespace Stationeers.ScreenKit;

/// <summary>
/// Broad aspect-ratio bucket for WorldSpace console viewports (1x1/2x2/3x3 square, 2x1 wide, 1x2 tall).
/// </summary>
public enum ScreenAspectLayout {
	/// <summary>Square or near-square viewport (aspect ratio between 0.74 and 1.35).</summary>
	Square,

	/// <summary>Wide landscape viewport such as a 2x1 console (aspect ratio &gt;= 1.35).</summary>
	Wide,

	/// <summary>Tall portrait viewport such as a 1x2 console (aspect ratio &lt;= 0.74).</summary>
	Tall
}

/// <summary>
/// Pure, engine-independent aspect-ratio classification helper for WorldSpace screens.
/// </summary>
public static class ScreenAspectClassifier {
	/// <summary>Classifies a virtual viewport width and height into Square, Wide (2x1), or Tall (1x2).</summary>
	public static ScreenAspectLayout Classify(float width, float height) {
		if (float.IsNaN(width) || float.IsInfinity(width)
			|| float.IsNaN(height) || float.IsInfinity(height)
			|| width <= 1f || height <= 1f) {
			return ScreenAspectLayout.Square;
		}
		float aspect = width / height;
		if (aspect >= 1.35f) {
			return ScreenAspectLayout.Wide;
		}
		if (aspect <= 0.74f) {
			return ScreenAspectLayout.Tall;
		}
		return ScreenAspectLayout.Square;
	}

	/// <summary>
	/// Computes a normalised UV rectangle that fills the viewport completely (Cover scaling)
	/// without distortion or letterbox bars, cropping excess width or height symmetrically.
	/// </summary>
	public static (float x, float y, float w, float h) ComputeCoverUv(float viewAspect, float texAspect) =>
		UiMediaLayout.ComputeCoverUv(viewAspect, texAspect);
}
