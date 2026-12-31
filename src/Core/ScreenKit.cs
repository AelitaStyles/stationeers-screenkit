// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using Stationeers.UiKit;

namespace Stationeers.ScreenKit;

/// <summary>
/// Unified session-reset and plugin-shutdown entry points for <c>Stationeers.ScreenKit</c>
/// WorldSpace screen assets, hosts, focus state, and Harmony bridges.
/// </summary>
public static class ScreenKit {
	/// <summary>
	/// Resets active inline input focus, circuitboard/device host caches, and cached procedural
	/// screen sprites on world unload or prefab reload.
	/// </summary>
	public static void ResetSession() {
		ScreenInlineInput.ClearActiveInput();
		CircuitboardScreenHost.ClearSessionState();
		DeviceScreenHost.Reset();
		ScreenAssets.Reset();
	}

	/// <summary>
	/// Performs a full session reset and detaches all static ScreenKit Harmony hooks and LOD bridges
	/// on plugin shutdown.
	/// </summary>
	public static void Shutdown() {
		ResetSession();
		ScreenLodBridge.Reset();
		ManagedCircuitboardHost.Shutdown();
	}
}
