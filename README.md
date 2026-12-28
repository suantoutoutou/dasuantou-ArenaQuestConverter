# 蒜头竞技场任务转换器 · Arena Quest Converter

**1.0.1** 支持 SPT 5.0.0 和 5.0.1。只调整版本兼容范围，玩法和默认设置不变。请关闭服务端后替换旧 DLL。

**v1.0.1 | SPT 5.0.x | 服务端 Mod | Server only**

**[下载玩家包 v1.0.1](https://github.com/suantoutoutou/dasuantou-ArenaQuestConverter/releases/download/v1.0.1/dasuantou-ArenaQuestConverter-1.0.1.zip)** · [发布说明](https://github.com/suantoutoutou/dasuantou-ArenaQuestConverter/releases/tag/v1.0.1) · [SHA-256 校验值](https://github.com/suantoutoutou/dasuantou-ArenaQuestConverter/releases/download/v1.0.1/SHA256.txt)

[English](README.en.md) · [测试清单](TESTING.md) · [编译和打包](BUILD.md) · [许可](LICENSE.md) · [第三方声明](THIRD_PARTY_NOTICES.md)

在普通 PMC 战局完成 Ref 的 11 个竞技场相关任务。保留原任务 ID、前置条件、交付条件和奖励。需要自己完成任务，不会自动解锁 Ref、直接发奖励或补算历史战局。中英文任务描述开头会出现适配提示，原剧情仍会提到竞技场，以更新后的目标为准。

## 安装

1. 关闭游戏和服务端。将服务端的 `SPT_Runtime/user/profiles` 目录备份到游戏目录以外。建议先用测试档，特别是已经接取这些任务的玩家。
2. 使用玩家包 `dasuantou-ArenaQuestConverter-1.0.1.zip`。将包里的 `SPT_Runtime` 文件夹合并到与游戏中同名文件夹对应的位置。独立服务器也可以将最内层的 `Suantou.ArenaQuestConverter` 文件夹放进 `SPT_Runtime/user/mods`。
3. 确认路径为 `SPT_Runtime/user/mods/Suantou.ArenaQuestConverter/Suantou.ArenaQuestConverter.dll`。不要装进 BepInEx。只装在实际运行 SPT 服务端的机器上，联机队员和无头客户端无需安装。
4. 先启动服务端，看到 `[Suantou.ArenaQuestConverter] Converted 11 quests, 12 objectives (ch/en).` 后再启动游戏。12 条计数记录中包括第 4 部分的失败提示和实际失败判定。

无需 Fika，无需客户端插件，无需配置。适用 SPT 5.0.x（测试数据库对应 EFT 1.3.5.1.48982）。仅供独立 SPT 安装使用。

## 目标对照

| Ref 任务 | 普通 PMC 战局目标 |
| --- | --- |
| 专业热身 - 1 | 成功撤离 1 次 |
| 专业热身 - 2 | 击杀 20 名 PMC |
| 再创新高！- 1 | 成功撤离 1 次 |
| 再创新高！- 2 | 成功撤离 1 次 |
| 再创新高！- 3 | 成功撤离 2 次 |
| 再创新高！- 4 | 保留上交 100 万卢布，成功撤离 3 次。累计死亡或失踪 4 次即失败 |
| 再创新高！- 5 | 成功撤离 1 次 |
| 再创新高！- 6 | 连续成功撤离 2 次 |
| 保持领先 | 击杀 75 名 PMC |
| 良心作祟 - 2 | 击杀 100 名 PMC |
| 竞技场差事 | 保留完成「专业热身 - 2」「再创新高！- 6」「保持领先」的条件，只切换任务来源并补充提示 |

撤离目标只接受 `Survived`，快速撤离（Run Through）不计成功。击杀目标使用 `AnyPmc`，不包含普通 Scav。第 4 部分使用 `Killed` 和 `MissingInAction`，第 6 部分沿用游戏的连续完成标志。具体结算以游戏判定为准。

## 兼容、排查和卸载

- 已在用 Suantou.SpecialServer 1.4.0 的服主，如果只想保留旧版功能，不需要再安装本插件。要改用独立版，请停服并备份原配置，单独将旧版 config.json 内 `QuestSettings.ConvertArenaTasks` 设为 `false` 后重启。不要覆盖整个配置。
- `Skipped: all 11 quests already use EFT` 表示发现已有转换，独立版未写入。若出现 `Conversion skipped`，请检查版本以及改写相同任务的其他 Mod。若没有以上任何日志，先检查文件夹层级。旧档不会被强制重置或迁移。
- 不会编辑原始数据库文件。游戏仍会按正常流程保存进度。卸载时停服并移出整个插件目录，重启服务端与客户端。已有任务进度不会随插件自动回滚。如需还原，停服并先另外备份当前进度，再恢复安装前的测试档，这会丢失备份后的进度。
- 遇到异常请提供版本、任务名、结算状态和脱敏后的本插件日志，请勿上传个人存档或完整服务端配置。

## 源码与许可

作者 suantoutoutou（蒜头）。原创部分采用 [Suantou.ArenaQuestConverter License 1.0](LICENSE.md)，中文为准。保留署名、完整许可及第三方声明。禁止收费获取、付费整合、付费更新或解锁。公开修改版须同步以同一许可免费公开完整对应源码，在发布页和包内保留无需注册或审核的链接。自用及相识朋友间私下免费分享修改版无需公开源码。

[项目地址](https://github.com/suantoutoutou/dasuantou-ArenaQuestConverter) · [v1.0.1 对应源码](https://github.com/suantoutoutou/dasuantou-ArenaQuestConverter/tree/v1.0.1) · [源码包](https://github.com/suantoutoutou/dasuantou-ArenaQuestConverter/releases/download/v1.0.1/dasuantou-ArenaQuestConverter-1.0.1-Source.zip)
