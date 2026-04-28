# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project

Windows Forms desktop app (.NET Core 3.1, `WinExe`, `UseWindowsForms=true`) that translates Excel sheets via the DeepL API and caches results in a per-language SQLite file. Solution root is `UATranslator.sln`; the only project is `UATranslator/UATranslator.csproj`. NuGet deps: `DeepL.net`, `EPPlus` (uses `LicenseContext.NonCommercial`), `sqlite-net-pcl`. UI strings + code comments are in Czech.

## Build / run

```
dotnet restore UATranslator.sln
dotnet build UATranslator.sln -c Debug
dotnet run --project UATranslator/UATranslator.csproj      # Windows only
dotnet publish UATranslator/UATranslator.csproj -c Release -r win-x64 --self-contained
```

`csproj` sets `EnableWindowsTargeting=true`, so build works from Linux/WSL but the `WinExe` cannot run there. No tests, no linter configured.

## Runtime data layout (relative to the executable's working dir)

- `data/api_key.txt` — DeepL auth key, plain text. Read on startup; missing file shows Czech warning. Editable from the form (button toggles `ReadOnly` on `textBox2`, save writes back to this file).
- `data/translations_{lang}.sqlite` — SQLite cache, one file per target language code (`cs`, `sk`, `ru`, ...). Auto-created. Single table `Translation` mapped by `DTranslation.cs`.

Both come from `Environment.CurrentDirectory`. Working dir matters; `csproj` copies `api_key.txt` to output (`PreserveNewest`).

## Architecture

`Form1` (UI) → `Worker` (orchestration, per-language) → `Database` (SQLite cache) + `Translator` (DeepL client) + `Excel` (EPPlus I/O).

Translation pipeline (`Worker.Work`, `Excel.cs`):

1. `Excel.GetUniqueSentences` opens the workbook (sheet 0), iterates rows skipping the header, runs `normalizeCell` on column 2 (source text), splits on `.`, trims, drops sentences < 5 chars, re-appends a trailing `.`, dedupes. The workbook is **saved** at this point because normalization mutates column 2 in place.
2. For each unique sentence: lookup in SQLite cache; misses are batched in chunks of 30 (`ListExtensions.SplitList`) and sent to `Translator.TranslateMultiple` (DeepL `TranslateTextAsync` with a list). Results are inserted into the cache one-by-one.
3. `Excel.Translate` re-iterates rows, re-splits col 2 the same way, looks up each sentence in the in-memory `List<KeyValuePair<string,string>>` (linear `FirstOrDefault`), writes joined translation to **column 3** and any not-found sentences to **column 4**, then saves.

Two-stage scan is required — stage 1 normalizes/saves so stage 2 sees identical sentence boundaries. Don't reorder.

`normalizeCell` is intentionally lossy and order-sensitive: `;&;` → `and`, `&` → `and`, then `2.0/3.0/4.0` → `2/3/4` (so version numbers don't break sentence splitting), then `;` → `.`, then any newline → `.`, then ensure trailing `.`. Any new replacement must run before semicolon→period.

Language mapping is duplicated in two places — `Form1.GetStateShortcut` (Czech display name → 2-letter code) and `Worker.GetLanguageCode` (2-letter code → DeepL `LanguageCode.*`). Adding a language requires updating both. The `comboBox1` items in `Form1.Designer.cs` must match `GetStateShortcut`'s keys. Note `"sp"` is used internally for Spanish (not the standard `es`), and `"en"` maps to `EnglishBritish`.

Sentence-split via `string.Split('.')` is naive — abbreviations and decimals will fragment, which is why `2.0/3.0/4.0` are preprocessed and short fragments are dropped. Translations under 5 chars are silently skipped in `Excel.Translate` (treated as empty result).

Concurrency: DeepL calls are `await`ed serially per chunk; the form is mutated from `await`-resumed UI thread via `UpdateStatus`/`UpdateUsage` (no `Invoke` needed because the continuation runs on the UI sync context).

Errors throughout surface as `MessageBox.Show` (Czech text) and either swallow or rethrow — keep that pattern when adding code paths the user triggers from the form.
