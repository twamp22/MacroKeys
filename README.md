# MacroKeys

A Windows app for programming cheap CH552-based USB macro keyboards commonly sold on AliExpress. Configure your keys, click Write, and the settings are stored directly on the device's flash memory — no background software required.

## Supported Device

- **Chipset:** WCH CH552
- **USB ID:** VID `0x5131` / PID `0x2019`
- **Layout:** 6-key (3x2 grid)

These are the generic 6-key programmable macro pads widely available on AliExpress, usually for around $5-15. They typically ship with a Chinese-only configuration app — this is an English replacement.

## Features

- Assign any standard key (A-Z, 0-9, F1-F24, arrows, numpad, etc.) to each button
- Add modifier combos (Ctrl, Shift, Alt, Win) per key
- Assign mouse actions (left/right/middle click)
- Assign media controls (volume, play/pause, next/prev track, mute)
- Writes directly to device flash — settings persist across reboots and work on any computer
- No background process or drivers needed

## Physical Key Layout

```
 Key 1  |  Key 2
 Key 3  |  Key 4
 Key 5  |  Key 6
```

## Requirements

- Windows 10/11
- [.NET 8 Runtime](https://dotnet.microsoft.com/download/dotnet/8.0)

## Build

```
dotnet build -c Release
```

The output will be in `bin/Release/net8.0-windows/`.

## Usage

1. Plug in your macro keyboard
2. Run `MacroKeys.exe`
3. Click **Test Connection** to verify the device is detected
4. Select the key, modifiers, mouse action, or media action for each button
5. Click **Write to Device**
6. Close the app — your keys are programmed

## How It Works

The app communicates with the keyboard over USB HID using the vendor-defined interface (Interface 1, Usage Page `0xFF00`). It sends a sequence of 64-byte HID output reports that write key mappings directly to the CH552's DataFlash. The protocol is based on the [TabbycatPie/CustomKeyboard](https://github.com/TabbycatPie/CustomKeyboard) firmware.

### Protocol Summary

| Command | Purpose |
|---------|---------|
| `0x01` | Set HID keycodes (10 slots) |
| `0x02` | Set modifier bitmasks |
| `0x03` | Set macro flags |
| `0x04`-`0x07` | Macro configuration |
| `0x08` | Set mouse button codes |
| `0x09` | Set media key codes |
| `0x0A`-`0x0B` | Macro delay configuration |

Each command receives a `0x55 0x55 0x55` ACK from the device.

## Dependencies

- [HidSharp](https://www.nuget.org/packages/HidSharp/) 2.6.4 — cross-platform HID library

## License

MIT
