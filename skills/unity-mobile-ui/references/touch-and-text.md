# Touch and readability

## Contents

- [Converting points and dp to canvas units](#converting-points-and-dp-to-canvas-units)
- [Touch targets](#touch-targets)
- [Thumb reach](#thumb-reach)
- [Text](#text)
- [Contrast and accessibility](#contrast-and-accessibility)
- [Localization](#localization)
- [Sources](#sources)

## Converting points and dp to canvas units

A typical phone is about 390 pt (iOS) or 411 dp (Android) wide in portrait. With a 1080-wide reference, 1 pt ≈ 2.77 canvas units and 1 dp ≈ 2.63 canvas units. For another reference width `W`: `units = pt × W / 390`. For landscape, use the height instead.

## Touch targets

- Apple: 44×44 pt by default, 28×28 pt at the very least. Android: at least 48×48 dp. Both are **≈ 120 canvas units** at a 1080 reference.
- The hit area can be larger than the art. Add a transparent `Image` (alpha 0, `raycastTarget` on) as the button's target graphic, or as a parent, sized 120+. Don't scale the visual up.
- Spacing: about 24 canvas units (≈ 8 pt) between targets at the least, and more around small icons.
- Give buttons a press state (scale to 0.95, or a darker tint) and, if the game uses them, a haptic or sound within one frame.

## Thumb reach

Players hold phones one-handed. Put the main call to action and frequent controls in the bottom half, and settings, close buttons and rare actions at the top. Keep confirm and cancel apart, and put the destructive action where it's harder to reach. This is the usual mobile-UX guidance, not a Unity or platform rule.

## Text

- Apple's default body size is 17 pt and the minimum is 11 pt. In canvas units at a 1080 reference: body text 40–48, secondary text at least 30, headings 56+.
- Use TextMeshPro with an outline or shadow on text over busy art.
- Clamp numbers that grow (scores, currencies) with a set width and number abbreviations (12.4K), and test with the longest values.

## Contrast and accessibility

- Contrast: 4.5:1 for normal text, 3:1 for large or bold text (Apple, Android and WCAG).
- Don't carry meaning by colour alone. Add icons or labels for colour-blind players.
- Offer a text-size option where the game is text-heavy. Apple asks apps to support up to 200% text size.
- Offer toggles for screen shake, flashes and haptics (see `unity-game-feel`).
- The full set of options (text scaling, subtitles, colour-blind palettes, OS font scale, screen readers) is in `unity-game-accessibility`.

## Localization

Strings in German, French or Russian can run about 30% longer than English. Leave room in text boxes, avoid fixed-width buttons that are full of text, and test with a pseudo-localized long string. Add TMP fallback fonts for CJK, Arabic and Cyrillic if you ship them.

## Sources

- [Apple HIG: Accessibility](https://developer.apple.com/design/human-interface-guidelines/accessibility) and [Layout](https://developer.apple.com/design/human-interface-guidelines/layout)
- [Android: make apps more accessible](https://developer.android.com/guide/topics/ui/accessibility/apps): 48 dp targets, contrast ratios
- Thumb reach, the 30% expansion, and the canvas-unit conversions are common practice and derived maths, not platform rules.
