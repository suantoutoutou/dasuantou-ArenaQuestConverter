# Arena Quest Converter for SPT 5.0.x

**1.0.1** supports SPT 5.0.0 and 5.0.1. This patch changes the version check only. Stop the server and replace the old DLL. Gameplay and defaults are unchanged.

**v1.0.1 by suantoutoutou · Server only · Fika optional**

**[Download v1.0.1 for players](https://github.com/suantoutoutou/dasuantou-ArenaQuestConverter/releases/download/v1.0.1/dasuantou-ArenaQuestConverter-1.0.1.zip)** · [Release notes](https://github.com/suantoutoutou/dasuantou-ArenaQuestConverter/releases/tag/v1.0.1) · [SHA-256 checksums](https://github.com/suantoutoutou/dasuantou-ArenaQuestConverter/releases/download/v1.0.1/SHA256.txt)

Complete 11 Arena-related Ref quests in regular PMC raids. The mod keeps quest IDs, prerequisites, handovers, rewards and existing counter IDs. It does not unlock Ref, grant instant completion or import previous raid results. English and Simplified Chinese objectives are updated. Original story text can still mention Arena. Other languages retain the original wording.

## Install and check

1. Stop the game and server. Back up `SPT_Runtime/user/profiles` outside the installation. Use a test profile first, especially for active quests.
2. Extract `dasuantou-ArenaQuestConverter-1.0.1.zip` at your SPT root. Verify `SPT_Runtime/user/mods/Suantou.ArenaQuestConverter/Suantou.ArenaQuestConverter.dll`. Only the SPT server needs the mod. No BepInEx files, headless client changes, web services or separate configuration.
3. Start the server before the game. Look for `[Suantou.ArenaQuestConverter] Converted 11 quests, 12 objectives (ch/en).`

If SpecialServer 1.4.0 already handles Arena tasks, either keep it alone or back up its config and set only `QuestSettings.ConvertArenaTasks` to `false` before using this mod. An already converted set is skipped. An unexpected quest layout stops the conversion before edits. Avoid other mods rewriting the same objectives.

## Objectives

| Quest | Regular PMC raid objective |
| --- | --- |
| Professional Fitness 1 / 2 | Survive and extract once / eliminate 20 PMCs |
| To Great Heights! 1 / 2 / 3 | Survive and extract 1 / 1 / 2 times respectively |
| To Great Heights! 4 | Hand over 1,000,000 roubles and survive 3 raids. Four deaths or missing-in-action results in total trigger failure |
| To Great Heights! 5 / 6 | Survive once / survive twice in a row |
| Hold the Lead | Eliminate 75 PMCs |
| Against the Conscience 2 | Eliminate 100 PMCs |
| Arena Business | Complete Professional Fitness 2, To Great Heights! 6 and Hold the Lead as before |

Only Survived counts as a successful extraction. Run Through does not count. Kills use AnyPmc. The 12 counter records include both the visible failure condition and the actual failure check. Streak and quest resolution are handled by the game.

Stop the server and move the mod directory out to uninstall. Restart the server and clients. Database files stay untouched. Normal profile progression persists. Back up current progress separately before restoring an older profile, as restoring discards subsequent progress.

[Chinese guide](README.md) · [Build](BUILD.md) · [Test scope](TESTING.md) · [Third-party notices](THIRD_PARTY_NOTICES.md)

Original work under [Suantou.ArenaQuestConverter License 1.0](LICENSE.md). Keep credit, notices and the full license. No paid access or paid bundles. Publish the complete corresponding source of public modifications at the same time under the same license, free of charge, with registration-free links in the listing and package. The Chinese text controls.

[Source for v1.0.1](https://github.com/suantoutoutou/dasuantou-ArenaQuestConverter/tree/v1.0.1) · [Source ZIP](https://github.com/suantoutoutou/dasuantou-ArenaQuestConverter/releases/download/v1.0.1/dasuantou-ArenaQuestConverter-1.0.1-Source.zip)
