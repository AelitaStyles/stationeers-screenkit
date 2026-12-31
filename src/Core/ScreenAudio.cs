// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using Assets.Scripts.Sound;
using Assets.Scripts.Util;
using Audio;
using UnityEngine;

using Stationeers.UiKit;

namespace Stationeers.ScreenKit;

/// <summary>
/// Plays 3D positional, atmosphere-attenuated subtle vanilla UI sounds (<c>ClickLight</c>,
/// <c>HoverLight</c>, <c>ClickMedium</c>, <c>SFX_UI_Checkbox</c>, <c>SFX_UI_CheckboxOff</c>)
/// from in-world Console, Computer, Laptop, and Tablet UI controls via
/// <see cref="AudioManager.PlayAudioClipsData"/>.
/// </summary>
public static class ScreenAudio {
	private const float HoverCooldownSeconds = 0.055f;
	private const float PostClickHoverSuppressSeconds = 0.18f;
	private const float PostClickBlurSuppressSeconds = 0.08f;

	private static float _lastHoverSoundTime = -1f;
	private static float _suppressHoverUntil = -1f;
	private static float _lastClickSoundTime = -1f;

	/// <summary>
	/// Attaches diegetic 3D hover and click audio feedback to an interactive WorldSpace control.
	/// Safe to call on headless servers (no-op when <see cref="UiPrimitives.IsHeadless"/> is <c>true</c>).
	/// </summary>
	public static void Attach(GameObject target, bool playClick = true, bool playHover = true) {
		if (UiPrimitives.IsHeadless || target == null || (!playClick && !playHover)) return;

		ScreenControlAudio audio = target.GetComponent<ScreenControlAudio>();
		if (audio == null) {
			audio = target.AddComponent<ScreenControlAudio>();
		}
		audio.PlayClick = playClick;
		audio.PlayHover = playHover;
	}

	/// <summary>Plays a subtle Stationpedia-style light click from <paramref name="source"/>.</summary>
	public static void PlayClick(Transform source, float volume = 0.85f, float pitch = 1f) {
		MarkClickPlayed();
		PlayAt(source, UIAudioManager.ClickLightHash, volume, pitch);
	}

	/// <summary>Plays a subtle Stationpedia-style light hover tick from <paramref name="source"/>.</summary>
	public static void PlayHover(Transform source, float volume = 0.75f, float pitch = 1f) {
		float now = Time.unscaledTime;
		if (now < _suppressHoverUntil || now - _lastHoverSoundTime < HoverCooldownSeconds) return;
		_lastHoverSoundTime = now;
		PlayAt(source, UIAudioManager.HoverLightHash, volume, pitch);
	}

	/// <summary>Plays a crisp, subtle tick when a diegetic input acquires focus.</summary>
	public static void PlayFocus(Transform source) {
		MarkClickPlayed();
		PlayAt(source, UIAudioComponent.CheckBoxOnHash, volume: 0.80f, pitch: 1.05f);
	}

	/// <summary>Plays a clean confirmation click when a diegetic input is explicitly submitted.</summary>
	public static void PlaySubmit(Transform source) {
		MarkClickPlayed();
		PlayAt(source, UIAudioManager.ClickMediumHash, volume: 0.85f, pitch: 1.12f);
	}

	/// <summary>Plays a soft release tick when a diegetic input drops focus (suppressed if a button click just fired).</summary>
	public static void PlayBlur(Transform source) {
		float now = Time.unscaledTime;
		if (now - _lastClickSoundTime < PostClickBlurSuppressSeconds) return;
		_suppressHoverUntil = Mathf.Max(_suppressHoverUntil, now + PostClickHoverSuppressSeconds);
		PlayAt(source, UIAudioComponent.CheckBoxOffHash, volume: 0.70f, pitch: 0.95f);
	}

	internal static void PlayClickAt(IAudioParent audioParent, Vector3 worldPos, float volume = 0.85f, float pitch = 1f) {
		MarkClickPlayed();
		PlayAt(audioParent, worldPos, UIAudioManager.ClickLightHash, volume, pitch);
	}

	private static void MarkClickPlayed() {
		float now = Time.unscaledTime;
		_lastClickSoundTime = now;
		_suppressHoverUntil = now + PostClickHoverSuppressSeconds;
	}

	private static void PlayAt(Transform source, int clipHash, float volume, float pitch) {
		if (UiPrimitives.IsHeadless || source == null) return;
		PlayAt(source.GetComponentInParent<IAudioParent>(), source.position, clipHash, volume, pitch);
	}

	private static void PlayAt(IAudioParent audioParent, Vector3 worldPos, int clipHash, float volume, float pitch) {
		if (UiPrimitives.IsHeadless) return;

		AudioManager audioManager = Singleton<AudioManager>.Instance;
		if (audioManager == null) return;

		bool hasAliveParent = audioParent != null
			&& (audioParent is not UnityEngine.Object unityParent || unityParent != null)
			&& audioParent.Transform != null;
		if (hasAliveParent) {
			Vector3 localPos = audioParent.Transform.InverseTransformPoint(worldPos);
			audioManager.PlayAudioClipsData(audioParent, clipHash, localPos, volumeMultiplier: volume, pitchMultiplier: pitch);
		} else {
			audioManager.PlayAudioClipsData(clipHash, worldPos, volumeMultiplier: volume, pitchMultiplier: pitch);
		}
	}
}

/// <summary>
/// Lightweight pointer listener attached to WorldSpace screen controls by <see cref="ScreenAudio.Attach"/>.
/// </summary>
internal sealed class ScreenControlAudio : ControlAudioListener {
	private IAudioParent _pressedAudioParent;
	private Vector3 _pressedWorldPos;

	/// <inheritdoc />
	protected override void OnInteractablePointerDown() {
		_pressedAudioParent = GetComponentInParent<IAudioParent>();
		_pressedWorldPos = transform.position;
	}

	/// <inheritdoc />
	protected override void HandleHover() => ScreenAudio.PlayHover(transform);

	/// <inheritdoc />
	protected override void HandleClick(bool canPlay, bool wasPressedWhileInteractable) {
		bool hasPressedParent = _pressedAudioParent != null && !(_pressedAudioParent is UnityEngine.Object obj && obj == null);
		IAudioParent parent = hasPressedParent ? _pressedAudioParent : GetComponentInParent<IAudioParent>();
		Vector3 worldPos = wasPressedWhileInteractable ? _pressedWorldPos : transform.position;
		_pressedAudioParent = null;
		if (canPlay) {
			ScreenAudio.PlayClickAt(parent, worldPos);
		}
	}
}
