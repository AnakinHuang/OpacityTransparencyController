# OTC status Buff consumer

Right-click the Status Buff to open OTC statistics. When SBM handles the icon, the same action opens its read-only panel. SBM is optional. If the buff bar is full, OTC waits for a free slot and leaves existing buffs in place.

右键状态 Buff 打开 OTC 的统计窗口。由 SBM 显示这个图标时，右键可打开对应的只读面板。没有空位时会等待，不挤掉已有 Buff。v5.0.0 完整统计共 46 项。

Register the panel through V1 at preferred index 3. During setup, check `GetStatusBuffRowsApiVersionV2` and publish typed rows if supported. The V1 registration still works with older providers. See [Statistics V2](api_statistics_v2.md) and the [release notes](../RELEASE_NOTES.md). Earlier test results below apply to the builds named there.

Same policy and Panel Mode as accepted MSL, pin index 3. Default-on ShowStatusBuff independent of render master, exact root small icon, real local ModBuff, no save/time/gameplay, inherited native drawing, native right-click toggles independent Statistics with input guard. Native quiet AddBuff 180, refresh <=60, retry 30; last free slot allowed, existing full retained, exact native array bounds, remove own on death/disable. No direct array writes or new network protocol (native sync remains possible). Native overflow remains possible. Debug membership evidence at most once per 120 ticks, not per-cell draw proof. Load-scoped optional registration; publish 46 rows only on actual SBM open demand at first observation and six ticks, opt out/unregister on rejected or throwing publish, native fallback/independent keys. EN/ZH full name, seven compact facts: enabled, separate player/projectile effective policy, minions, own/other friendly, hostile. Requested percentages include scaling. Gold labels, provider-accent values and neutral native action hint; no self footer or admission marker. No expanded rows or rule preparation on hover. The initial implementation changed no SBM/MSL/LMC source. Historical target acceptance is recorded in the joint evidence.

## v4.3.0 additions / 本版新增

v4.3.0 extends OTC Statistics to 44 rows; all 42 existing rows, publish lifecycle, native/SBM actions and seven hover facts remain unchanged. Existing action and lifecycle behavior are retained.

v4.3.0 统计增加至 44 项，原有 42 项、发布生命周期、右键行为及七项悬停信息不变。

## v5.0.0 / 自定义弹幕

OTC appends `Projectiles.CustomProjectiles` and `Classification.CustomProjectileTypes`. The first 44 IDs retain their order. Both APIs publish 46 rows when available.

统计末尾新增自定义弹幕倍率和列表条目数，原有 44 项顺序不变。V1 和 V2 现在都提供 46 项统计。
