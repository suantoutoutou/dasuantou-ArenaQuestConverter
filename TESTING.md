# 1.0.1 · SPT 5.0.x

版本范围改为 `~5.0.0`，覆盖 5.0.0 和 5.0.1。自动测试同时检查不接受 4.1.7 和 5.1.0。下方保留 1.0.0 的测试记录供参考。

The compatibility tests accept SPT 5.0.0 and 5.0.1 and reject 4.1.7 and 5.1.0. The original 1.0.0 test notes follow.

# 验证记录 · Test report

版本 1.0.0，2026-12-27。验证环境为 Windows x64、SPT 5.0.0 RELEASE、EFT 数据版本 1.3.5.1.48982、.NET SDK 10.0.405。一名测试者在另一台纯净主机上安装并测试了此版本，未反馈异常。

## 已完成 / Verified

- 用 SPT JsonUtil 载入本地 866 个任务模板，执行与服务端相同的转换逻辑，再序列化比对。11 个任务切换至 EFT，其余 855 个模板序列化结果一致。目标任务的前置、奖励、ID、数量、交付与其他非目标字段不变。
- 12 条计数记录分别为 3 条 AnyPmc、7 条 Survived（其中 1 条连续）、2 条 Killed 或 MissingInAction（第 4 部分提示及失败判定均为 4）。校验中英文目标，重复执行不会追加说明或重写数据。
- 缺任务、部分任务已转、缺中文、失败阈值变化、上交金额变化、子条件丢失、连续标记变化、关联任务状态变化 8 个场景均停止转换，没有留下部分修改。
- 使用隔离的数据库和新测试环境启动 SPT 5.0.0。纯 SPT、SPT + Fika Server 3.0.0、再添加 SpecialServer 1.4.0 并关闭其竞技场转换时，均出现成功日志。开启旧转换时，独立版识别并跳过。未使用现有玩家档案。

Offline tests checked 866 serialized templates, 11 converted quests, 12 counters, unchanged fields, idempotence and eight unexpected input scenarios. Server startup succeeded with SPT alone, with Fika Server 3.0.0, and with the old SpecialServer 1.4.0 conversion enabled or disabled. The offline checks used no live client. A tester also installed the mod on a separate clean host and reported no issues. Individual results for all 11 quests have not been documented.

## 可选的进一步验证 / Additional checks

请先使用新测试档或独立的存档副本。不要直接在主存档反复切换插件。下列项目只在有对应实测记录时勾选。

- [ ] 查看 Ref 任务页，中英文目标和进度显示正确，前置未达到时不会提前解锁。
- [ ] 专业热身 1 对比 Run Through 与 Survived，仅后者应计数。交任务后核对奖励与下一环。
- [ ] 专业热身 2 先杀普通 Scav 再击杀 PMC，核对只有后者计数。保持领先与良心作祟 2 检查同一规则。
- [ ] 再创新高 4 在单独的测试档中先上交 100 万卢布，分两条路线测试。成功路线核对 3 次撤离及奖励，失败路线核对第 4 次死亡或失踪和重接表现。保留原有条件可见性与父子关系。
- [ ] 再创新高 6 在一次成功后失败，再连续成功两次，检查连续计数重置和完成。
- [ ] 竞技场差事在关联的 3 项任务完成后正常提交。联机时核对双方进度及重启后的持久化。
- [ ] 旧档已有部分进度、卸载回退、其他任务 Mod 兼容性需另测。

The report does not specify individual raid outcomes, rewards, streak resets, co-op progression or profile migration.
