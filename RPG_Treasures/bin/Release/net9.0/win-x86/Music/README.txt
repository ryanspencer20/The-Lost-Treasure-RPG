RPG Background Music Setup
==========================

To add background music to your RPG game:

1. Place your MP3 files in this Music folder
2. The game supports different music for different states:
   - "background.mp3" - Default/menu background music
   - "menu.mp3" - Main menu music (optional)
   - "game.mp3" - In-game music (optional)
   - "victory.mp3" - Victory/completion music (optional)
3. The game will automatically start playing music when launched
4. If specific music files aren't found, it will fall back to "background.mp3"

Current Features:
================
- Automatic music looping
- Music toggle option in main menu (option 4)
- Different music for different game states
- Graceful fallback if music files are missing
- Support for MP3, WAV, and other common audio formats
- Clean audio resource management

How to Use:
===========
1. Run the game: dotnet run
2. Use option 4 in the main menu to toggle music on/off
3. Music will automatically change when starting a new game
4. All audio resources are cleaned up when exiting

Recommended Music Types:
========================
- Fantasy/Medieval ambient music for general background
- Calm instrumental music for menus
- Adventure/quest themed music for gameplay
- Upbeat orchestral music for victories

Free Music Resources:
====================
- Freesound.org (requires free account)
- Zapsplat.com (requires free account)
- YouTube Audio Library (download as MP3)
- Pixabay Music (royalty-free)
- Incompetech.com (Kevin MacLeod's music)
- OpenGameArt.org (game-specific music)

Technical Notes:
===============
- Uses NAudio library for audio playback
- Music files are copied to output directory during build
- Supports various audio formats (MP3, WAV, FLAC, etc.)
- Thread-safe audio management
- Error handling for missing files

IMPORTANT: Make sure you have the rights to use any music files you add!