# Stationeers ScreenKit

Shared MSBuild source-package (`StationeersScreenKit.props`) providing 3D WorldSpace screen hosts, inline text inputs, steppers, dialogs, kiosk idle views, boot overlays, and monochrome LCD builders under `namespace Stationeers.ScreenKit;`.

## Architecture & Invariants
- Layered one-way on `stationeers-uikit` (`using Stationeers.UiKit;`). Never import or reference `Stationeers.ModKit` or `Stationeers.PrefabKit`.
- Keep the AppDomain keys `"Stationeers.UiKit.PreferInlineInput"` (`ScreenInputBuilder`) and `"Stationeers.ScreenKit.ActiveInlineInputTransform"` (`ScreenInlineInput`) unchanged for cross-mod compatibility.
- Use `ScreenKit.ResetSession()` on world/prefab clear and `ScreenKit.Shutdown()` on plugin teardown.
