# Inline sprites in UI Toolkit text

This project uses TextCore Sprite Assets to put small icons directly into a wrapping `Label`.

## One-time setup

1. Pack the icon images into an atlas PNG with transparent background.
2. Import the atlas as **Sprite (2D and UI)** with **Sprite Mode: Multiple**.
3. In Sprite Editor, slice the atlas and give each slice a stable name, such as `mouse-left-click` and `mouse-right-click`.
4. Select the atlas and choose **Create > Text Core > Sprite Asset**. Put the Sprite Asset under `Assets/Resources/Sprite Assets/` (the path configured by this project's Text Settings).
5. In the Panel Settings' Text Settings asset, assign this Sprite Asset as **Default Sprite Asset**.

## Use it in UXML

Use one rich-text Label. XML-escape the rich-text tag inside the `text` attribute:

```xml
<ui:Label enable-rich-text="true"
    text="Press RMB &lt;sprite=&quot;MouseControlHints&quot; name=&quot;mouse-right-click&quot;&gt; to fire with &lt;sprite=&quot;MouseControlHints&quot; name=&quot;mouse-left-click&quot;&gt;." />
```

The first name in each tag is the Sprite Asset name; the second is a sprite name in that asset. Because each icon is part of the text flow, it wraps with the surrounding words. The `Label` width controls where lines wrap; text size can be set with USS.


## Align an inline icon

If an icon sits too low against the text, wrap its sprite tag in a `voffset` tag. For example, `&lt;voffset=0.3em&gt;&lt;sprite=&quot;MouseControlHints&quot; name=&quot;mouse-right-click&quot;&gt;&lt;/voffset&gt;`. Increase or decrease `0.3em` to tune the icon; `em` scales with the label font size.
