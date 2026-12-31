// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using Stationeers.ScreenKit;
using Xunit;

namespace Stationeers.ScreenKit.Tests;

public sealed class ComputerApertureSpecsTests {
	[Theory]
	[InlineData("StructureComputer")]
	[InlineData("StructureComputerUpright")]
	[InlineData("StructureComputerBigScreen")]
	[InlineData("StructureComputerBigScreenWallMounted")]
	[InlineData("ItemLaptop")]
	[InlineData("ModularDeviceComputer")]
	public void TryGet_KnownPrefabs_ReturnValidApertureBounds(string prefabName) {
		Assert.True(ComputerApertureSpecs.TryGet(prefabName, out ComputerApertureFit fit));
		Assert.True(fit.MaxX > fit.MinX);
		Assert.True(fit.MaxY > fit.MinY);
		Assert.True(fit.ScreenZ > 0f);
		Assert.True(fit.CornerRadius >= 4f);
	}

	[Fact]
	public void TryGet_ModularDeviceComputer_SpansWideWidescreenAperture() {
		Assert.True(ComputerApertureSpecs.TryGet("ModularDeviceComputer", out ComputerApertureFit fit));

		float width = fit.MaxX - fit.MinX;
		float height = fit.MaxY - fit.MinY;
		Assert.True(width > 1050f && width < 1100f);
		Assert.True(height > 575f && height < 600f);
		Assert.Equal(ScreenAspectLayout.Wide, ScreenAspectClassifier.Classify(width, height));
	}

	[Theory]
	[InlineData(null)]
	[InlineData("")]
	[InlineData("StructureConsole")]
	[InlineData("ModularDeviceConsole")]
	public void TryGet_UnsupportedOrConsolePrefabs_ReturnFalse(string prefabName) {
		Assert.False(ComputerApertureSpecs.TryGet(prefabName, out _));
	}

	[Fact]
	public void TryExpandColliderBounds2D_ModularComputerCollider_ExpandsXWithoutShrinkingY() {
		// ModularDeviceComputer Screen BoxCollider in local units (scale 0.63):
		// center=(0, 0), size=(0.759968, 0.535770) -> X in [-0.379984, +0.379984], Y in [-0.267885, +0.267885].
		// Fitted aperture projected into Screen local space: X in [-0.4337, +0.4397], Y in [-0.2335, +0.2389].
		bool changed = ComputerApertureSpecs.TryExpandColliderBounds2D(
			curCenterX: 0f,
			curCenterY: 0f,
			curSizeX: 0.759968f,
			curSizeY: 0.535770f,
			apMinX: -0.4337f,
			apMaxX: 0.4397f,
			apMinY: -0.2335f,
			apMaxY: 0.2389f,
			out float newCenterX,
			out float newCenterY,
			out float newSizeX,
			out float newSizeY
		);

		Assert.True(changed);
		Assert.Equal(0.0030f, newCenterX, precision: 4);
		Assert.Equal(0f, newCenterY, precision: 4);
		Assert.Equal(0.8734f, newSizeX, precision: 4);
		Assert.Equal(0.535770f, newSizeY, precision: 4);

		// Re-running with the expanded bounds is an idempotent no-op.
		bool changedAgain = ComputerApertureSpecs.TryExpandColliderBounds2D(
			newCenterX, newCenterY, newSizeX, newSizeY,
			-0.4337f, 0.4397f, -0.2335f, 0.2389f,
			out _, out _, out _, out _
		);
		Assert.False(changedAgain);
	}

	[Fact]
	public void TryExpandColliderBounds2D_WhenApertureAlreadyInsideCollider_ReturnsFalse() {
		bool changed = ComputerApertureSpecs.TryExpandColliderBounds2D(
			curCenterX: 0.1f,
			curCenterY: -0.05f,
			curSizeX: 1.0f,
			curSizeY: 0.8f,
			apMinX: -0.2f,
			apMaxX: 0.4f,
			apMinY: -0.3f,
			apMaxY: 0.2f,
			out float newCenterX,
			out float newCenterY,
			out float newSizeX,
			out float newSizeY
		);

		Assert.False(changed);
		Assert.Equal(0.1f, newCenterX);
		Assert.Equal(-0.05f, newCenterY);
		Assert.Equal(1.0f, newSizeX);
		Assert.Equal(0.8f, newSizeY);
	}
}
