# MusicRecognitionProject

A Windows desktop app that listens to your microphone or any other input device, recognizes the song that is playing and shows where to listen to it: Apple Music, Spotify, Deezer, Napster and MusicBrainz. Think a desktop Shazam.

## Features

- **Recognition from any input device.** Pick a microphone or line-in in the settings; the app records 10-second samples and sends them to the [AudD](https://audd.io) recognition API, retrying up to three times before it gives up.
- **Rich track info.** Title, artist, album, release date and artwork, with links to the track on Apple Music, Spotify, Deezer, Napster and MusicBrainz.
- **History.** Every recognized track is saved locally and listed on the Tracks page.
- **Two languages.** The UI is translated into English and Ukrainian, switchable at runtime.
- **Clean MVVM.** Views, view models, DAOs and services are separated; navigation and events go through Prism.

## Tech stack

| Area | Technology |
|---|---|
| UI | WPF (.NET 9), [MahApps.Metro](https://mahapps.com) + IconPacks |
| Architecture | MVVM with [Prism](https://prismlibrary.com) (Unity container, regions, event aggregator) |
| Audio capture | [NAudio](https://github.com/naudio/NAudio) |
| Recognition | [AudD API](https://docs.audd.io) via [RestSharp](https://restsharp.dev) |
| Storage | JSON files (settings and history) via Newtonsoft.Json |
| Localization | XML translation dictionaries (`Resources/Translations`) |

## Getting started

Requirements: Windows 10/11 and the [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0).

1. Get a free API token at [dashboard.audd.io](https://dashboard.audd.io).
2. Set it as an environment variable (PowerShell):
   ```powershell
   setx AUDD_API_TOKEN "your-token"
   ```
   Open a new terminal afterwards so the variable is picked up.
3. Build and run:
   ```powershell
   git clone https://github.com/snpkhy/MusicRecognitionProject.git
   cd MusicRecognitionProject
   dotnet run --project MusicRecognitionProject
   ```
4. In **Settings**, choose your input device, then press the record button on the **Recognition** page while music is playing.

## Project structure

```
MusicRecognitionProject/
├── Views/            Recognition, Tracks, Settings and the main window (XAML)
├── ViewModels/       One view model per view (Prism BindableBase)
├── Services/         ApiService: sends the recorded sample to AudD
├── Dao/              Settings, input devices, recognition history, translations
├── Models/           AudD response and per-platform models (Apple Music, Spotify, Deezer, MusicBrainz)
├── Converters/       XAML value converters
├── Resources/        Translation dictionaries (en-GB, uk-UA)
└── Utils/            File logger
```

## How it works

```
input device ──NAudio──▶ 10 s WAV sample ──RestSharp──▶ AudD /recognize
                                                          │
          history (JSON) ◀── MusicRecognitionResult ◀─────┘
                │
                └──▶ Tracks page: artwork, metadata, links to streaming platforms
```
