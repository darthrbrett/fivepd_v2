# FivePD Callouts

This folder contains source templates for community callouts. Each callout is built as a .NET class library and installed under `fivepd/Libraries/Addons/<AddonName>/`, where FivePD's addon loader looks for a `metadata.json` file and the compiled assembly.

## Base pursuit template

See [BasePursuit](BasePursuit/README.md) for the starter callout, project file, and addon metadata.

The starter demonstrates the FivePD `Callout` lifecycle. It is a framework/template, not a complete AI pursuit scenario yet; the pursuit vehicle/ped spawning and client-side chase behavior still need to be implemented and tested in-game.
