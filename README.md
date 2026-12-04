# RimWorld Name Culture

A RimWorld 1.7 name generator that picks a **single culture per pawn** and writes the name in the **current game language**, so a pawn never ends up with a Japanese given name and an English surname.

## What it does

- One pawn = one culture. Given name and surname are drawn from the same pool.
- The written script follows the game language:
  - Chinese UI → all names written in Han characters (foreign names transliterated by sound)
  - Japanese UI → Han for Chinese/Japanese pools, katakana for other cultures
  - English / other Latin UIs → romanized forms
  - Korean UI → Hangul for the Korean pool (other cultures fall back to romanization for now)
- 32 culture pools: Chinese, Japanese, Korean, English, French, German, Spanish, Italian, Russian, Nordic, Arabic, Indian, Dutch, Polish, Turkish, Vietnamese, Brazilian, Swahili, Persian, Greek, Portuguese, Finnish, Hungarian, Czech, Romanian, Ukrainian, Hebrew, Thai, Indonesian, Filipino, Yoruba, Mongolian.
- The random-name dice in the pawn editor uses the same path, so the setting applies immediately.
- Culture can be pinned (e.g. always Japanese) or left on “global mix”.

## Name pools are data, not code

`NameCultures/*.txt`, one key=value per line, values written as `native|roman`:

```
id=japanese
name=Japanese
script=Japanese
order=given-first
last=佐藤|Sato
firstmale=蓮|Ren
firstfemale=結衣|Yui
```

Editing a pool requires no rebuild.

## Build

```
dotnet build Source/MicvChanChineseNames.csproj -c Release
```

References `Assembly-CSharp.dll` and `UnityStubs.dll` from the game root, plus Harmony.

## Self-test (no game needed)

```
dotnet run --project Test/TranslitTest.csproj -- <path-to-mod-root>
```

Checks that every culture loads, and that output script matches the selected language.

## License

MIT.
