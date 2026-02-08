# URP Invert

A simple Unity URP post-processing effect to invert colors.

![img](docs/images/invert-sample.png)

## Requirements

- Unity 6.0 or later
- URP 17.0 or later

## Installation

Open the Package Manager and enter the following URL in `+` > `Add package from git URL...`:

```
https://github.com/nuskey8/URPInvert.git?path=/Assets/URPInvert
```

## Setup

1. Add `InvertRenderFeature` to the Render Asset.
2. Attach the `InvertController` component to the target camera.
3. Set `Invert.shader` to the `Shader` field.

## Scripting Interface

```csharp
var invert = GetComponent<InvertController>();
invert.enabled = true;
```

## License

This library is under the [MIT License](/LICENSE).
