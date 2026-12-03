# Capsule Duel

Manuel Otero Jr. | CSCI-3354-01 | Professor Mehdi Mekni | December 3, 2026

## Run the game
Extract the entire Windows build ZIP and launch the included .exe. Keep its data folder and DLLs alongside it.

## Source setup
Open the project in Unity Hub using Unity 6000.6.0f1. Open MainMenu and press Play. In Build Profiles, enable MainMenu first and BattleArena second. Build for Windows x86_64.

## Controls
Two players share a mouse. Click an available move on your turn. Use the menu to adjust volume, view instructions or quit.

## Goal and core loop
Select a move with the mouse, resolve its effect, observe feedback, then pass control to the opponent. Reduce opposing HP to zero; after 25 rounds, higher remaining HP wins, or equal HP draws. Players can restart or return to the menu.

## Combat rules
Each fighter starts with 100 HP and 50 EP. Turns restore 5 EP; damaging non-ultimate moves build momentum. Both fighters have identical abilities.

## Abilities
Strike: 10 damage, free; Power Slash: 25 damage, 20 EP; Guard: 60% reduction on next hit, free; Recover: +20 EP, free; Heal: +15 HP, 25 EP; Energy Break: 8 damage and drains 15 EP, costs 10 EP; Rift Burst: 35 damage, requires 3 momentum.

## Player experience
Main menu, instructions, credits and persistent volume control introduce the game. HUD displays health, energy, momentum, turn and feedback. Colored capsules, lunges, hit flashes, projectiles and electronic sounds communicate actions.

## Scope and validation
One arena, two local players, no AI or networking. Three recorded durations: 5:00, 5:30 and 7:30 (mean 6:00). Standalone and second-machine testing reported successful. Minimalist visuals are intentional.

## Known limitations
Local multiplayer only; minimalist visuals; no AI, networking or saved matches. No game-breaking bugs reported in standalone checks.

## Credits
Manuel Otero Jr. — developer. Unity primitives and generated audio; no imported third-party art or sound assets reported. ChatGPT assisted with code and documentation.

## Repository
URL to be added before submission.
