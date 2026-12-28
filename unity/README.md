# Modifiable Property

Stats with modifiers, filters and bounds for RPG-style games.

- **`BrunoCPF.Modifiable.Core`**: modifier stacks, delta pipelines, bounds and value math as plain data. No dependencies.
- **`BrunoCPF.Modifiable`**: `ModifiableProperty`, a reactive value you can subscribe to. Compiled only when
  [R3](https://github.com/Cysharp/R3) is installed.

## Turning on the reactive part

- **R3 as a Unity package** (`org.nuget.r3` or `com.cysharp.r3`): it turns on by itself. Get
  `org.nuget.r3` from OpenUPM: `openupm add org.nuget.r3`. `com.cysharp.r3` (R3.Unity)
  also needs R3's own `R3.dll`, from `org.nuget.r3` or NuGetForUnity.
- **Only NuGetForUnity's R3:** add `MODIFIABLE_R3` to **Project Settings > Player > Scripting Define Symbols**, for each
  platform you build.

Don't set `MODIFIABLE_R3` without R3 in the project: the reactive part won't compile.

Full documentation: https://github.com/brunocpf/modifiable-property#readme
