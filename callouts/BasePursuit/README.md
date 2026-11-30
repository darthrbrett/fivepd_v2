# Base Pursuit Callout

A starter FivePD callout addon built around the existing `FivePD.Server.API.Callout` lifecycle.

## Build

From the repository root:

```powershell
dotnet build .\callouts\BasePursuit\BasePursuit.csproj -c Release
```

The project outputs `BasePursuit.dll` beside the project. Copy these files into your FivePD resource:

- `BasePursuit.dll`
- `metadata.json`

Destination:

```
fivepd/Libraries/Addons/BasePursuit/
```

The metadata file is already configured to load `BasePursuit.dll`.

## Customize

- Change the title and description in `BasePursuitCallout.cs`.
- Replace the sample spawn locations with your preferred locations.
- Implement pursuit vehicle/ped creation and chase behavior in the lifecycle hooks. Those actions are intentionally left as clearly marked extension points; this starter does not yet spawn an AI suspect or start a pursuit.
- Add cleanup in `OnCompleted` so spawned entities are removed safely.

The callout loader discovers concrete classes derived from `Callout` in the compiled addon assembly. Keep the entry callout class non-abstract if you want it to appear in FivePD's callout list.
