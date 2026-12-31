# Stationeers ScreenKit

WorldSpace 3D screen, Console, Computer, Laptop, Tablet, and monochrome LCD UI toolkit for Stationeers mods, layered cleanly on top of `stationeers-uikit` with zero dependency on `stationeers-modkit`.

## Usage

Import both `StationeersUiKit.props` and `StationeersScreenKit.props` in your mod `.csproj`:

```xml
<Import Project="../stationeers-uikit/StationeersUiKit.props" />
<Import Project="../stationeers-screenkit/StationeersScreenKit.props" />
```

Call `ScreenKit.ResetSession()` on `Prefab.Clear` / `WorldManager.ClearWorld` and `ScreenKit.Shutdown()` on plugin `OnDestroy`.
