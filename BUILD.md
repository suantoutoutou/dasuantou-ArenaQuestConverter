# 构建与打包 · Build and package

复现 v1.0.1 请使用 [v1.0.1 源码包](https://github.com/suantoutoutou/dasuantou-ArenaQuestConverter/releases/download/v1.0.1/dasuantou-ArenaQuestConverter-1.0.1-Source.zip) 或检出 `v1.0.1` 标签。

To reproduce the published archives, use the [v1.0.1 source ZIP](https://github.com/suantoutoutou/dasuantou-ArenaQuestConverter/releases/download/v1.0.1/dasuantou-ArenaQuestConverter-1.0.1-Source.zip) or check out the `v1.0.1` tag.

在独立的工作目录解压源码。需要 Windows x64、.NET SDK 10（验证版本 10.0.405）、Python 3.10+（打包脚本）及自己安装的 SPT 5.0.0。以下路径为示例，指向你的 SPT_Runtime。无需 Fika 或在线 NuGet 源。

From the source root, use your own SPT 5.0.0 runtime. No Fika or external NuGet feed is needed. The tests read the local database without writing to it.

```powershell
$runtime = 'D:\SPT\SPT_Runtime'
dotnet build .\Mod -c Release "-p:SptRuntime=$runtime"
dotnet run --project .\Tests -c Release "-p:SptRuntime=$runtime" -- "$runtime\SPT_Data\database\templates\quests.json"
python .\package.py "$runtime"
```

运行 package.py 会重新编译、执行离线测试并生成 dist 下的玩家包、源码包和 SHA256.txt。它不会自动安装或上传文件。只分发白名单内的文件，禁止直接打包 bin 或 obj。测试输出可能包含本地依赖。若数据库已由其他工具在磁盘上改动，请使用干净的 SPT 5.0.0 数据测试。修改版发布前请同步更新版本号、说明、完整源码链接与许可声明。

The packaging script builds, tests, then writes both ZIPs and checksums to dist. Do not distribute bin or obj. The test output can contain local dependencies. No runtime files are installed, uploaded or bundled.

Build the distribution DLL against 5.0.0 to keep the minimum assembly reference at 5.0.0. Run the same tests against a separate 5.0.1 runtime for patch compatibility.

分发版使用 5.0.0 编译，以便两个版本都能加载。可在独立副本使用 5.0.1 运行相同的测试。
