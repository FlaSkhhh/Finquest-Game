# Finquest

Modular WebGL educational game (~7.5 MB initial load) designed for embedding inside mobile WebViews and web apps, using data-driven ScriptableObject routing and physics-free UI input.

# Highlights

- Custom WebGL HTML template uses 100dvh to prevent mobile URL bar clipping and exposes the Unity instance globally for a two-way JavaScript bridge with Flutter WebViews and web apps.
- Hierarchical ScriptableObjects decouple level data, UI assets, and dictionary definitions from code.
- Bitmask flags tag question ScriptableObjects with compatible game types to route questions dynamically across four mini-games at runtime.
- Swipe and drag-and-drop sorting evaluate screen-space deltas and RectTransform overlaps directly, bypassing 2D physics.
- Single-scene architecture preloads all mini-games into cached CanvasGroups toggled via alpha and raycast blocking to avoid browser scene-load hitches.
- Aggressive code stripping and ~2 MB of compressed assets keep initial load around 7.5 MB, paired with object pooling and DOTween UI sequences instead of Animator clips.
