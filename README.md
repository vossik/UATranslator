# UA Translator

Windows desktop aplikace pro překlad XLSX souborů přes DeepL API. Přeložené věty se cachují v lokální SQLite databázi (zvlášť pro každý cílový jazyk), takže opakované překlady stejných vět nestojí žádné kredity.

## Požadavky

- **Windows** (kvůli WinForms; sestavit lze i z Linuxu/WSL, ale spustit jen na Windows)
- **.NET SDK 3.1** (nebo novější s `--framework netcoreapp3.1`) — [stáhnout](https://dotnet.microsoft.com/download/dotnet/3.1)
- DeepL API klíč (zdarma na <https://www.deepl.com/pro-api>)

## První spuštění po klonu

`UATranslator/data/api_key.txt` je v `.gitignore` (klíč nepatří do repa). Po klonu zkopírujte šablonu a vložte svůj klíč:

```powershell
copy UATranslator\data\api_key.txt.example UATranslator\data\api_key.txt
notepad UATranslator\data\api_key.txt
```

Klíč jde také vložit přímo v UI po prvním spuštění (pole **API Klíč** → **Upravit** → **Uložit**).

## Build do jednoho .exe

Self-contained single-file build (nepotřebuje nainstalovaný .NET runtime na cílovém stroji):

```powershell
dotnet publish UATranslator/UATranslator.csproj -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true /p:IncludeNativeLibrariesForSelfExtract=true
```

Výstup: `UATranslator/bin/Release/netcoreapp3.1/win-x64/publish/UATranslator.exe`

Vedle `UATranslator.exe` musí ležet složka `data/` s `api_key.txt` (vytváří se automaticky z projektu při buildu, pokud existuje, jinak ji vytvořte ručně). SQLite cache `translations_{lang}.sqlite` si aplikace dotvoří sama.

### Varianty buildu

| Co chci | Příkaz |
|---|---|
| Menší exe, vyžaduje .NET 3.1 runtime na cílovém PC | bez `--self-contained true` |
| Framework-dependent single file | přidat `/p:PublishSingleFile=true` bez `--self-contained` |
| Trimmed (menší, riziko že něco vypadne) | přidat `/p:PublishTrimmed=true` |
| Debug build pro vývoj | `dotnet build` z VS / `dotnet run --project UATranslator` |

> Pozn: `IncludeNativeLibrariesForSelfExtract=true` zabalí i nativní DLL (SQLite). Bez něj zůstanou vedle exe jako samostatné soubory.

## Spuštění z Visual Studia

Otevřít `UATranslator.sln`, F5. Working dir je `bin/Debug/netcoreapp3.1/`, takže `data/api_key.txt` musí být tam (csproj to kopíruje automaticky z `UATranslator/data/api_key.txt`).

## Použití

1. Vytvořit soubor data/api_key.txt
2. Vložit DeepL klíč do pole **API Klíč** → **Upravit** / **Uložit**
3. **Vybrat** XLSX soubor (sloupec B = anglický originál, řádek 1 = hlavička)
4. Vybrat cílový jazyk
5. **PŘELOŽIT** — výsledek se zapíše do sloupce C, nepřeložené věty do sloupce D
