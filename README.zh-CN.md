<div align="center">

# vatSys Event Slot

**vatSys活动Slot插件**

[English](README.md) | **简体中文**

[![Build](https://github.com/0x00A0/vatsys-eventslot/actions/workflows/build.yml/badge.svg)](https://github.com/0x00A0/vatsys-eventslot/actions/workflows/build.yml)
[![Release](https://img.shields.io/github/v/release/0x00A0/vatsys-eventslot?include_prereleases)](../../releases)
[![License: GPL v3 or later](https://img.shields.io/badge/license-GPL--3.0--or--later-blue.svg)](LICENSE)
[![.NET Framework 4.7.2](https://img.shields.io/badge/.NET%20Framework-4.7.2-512bd4.svg)](https://dotnet.microsoft.com/download/dotnet-framework/net472)
[![Language: C#](https://img.shields.io/badge/language-C%23-239120.svg)](src/VatsysEventSlot)

</div>

---

vatSys Event Slot是[vatSys](https://virtualairtrafficsystem.com/)的活动Slot显示插件

默认支持[VATCAN的预订](https://bookings.vatcan.ca/)，其他兼容的预订系统（参考[添加数据源](#添加数据源)）可以在数据源文件中添加。

![设置窗口和时刻列表](docs/images/slot-list.zh-CN.png)

## 目录

- [安装](#安装)
- [使用](#使用)
- [添加数据源](#添加数据源)
- [已知限制](#已知限制)
- [从源码构建](#从源码构建)
- [参与贡献](#参与贡献)
- [许可证](#许可证)

## 安装

需要Windows和vatSys。

1. 从[发布页](../../releases)下载`VatsysEventSlot-<version>.zip`。
2. 关闭vatSys。
3. 解压到profile的插件文件夹，解压后的路径是：

   ```
   Documents\vatSys Files\Profiles\<Profile>\Plugins\VatsysEventSlot\VatsysEventSlot.dll
   Documents\vatSys Files\Profiles\<Profile>\Plugins\VatsysEventSlot\VatsysEventSlot.sources.json
   ```

4. 可能需要打开文件属性勾选**解除锁定**
5. 启动vatSys，菜单栏会出现**Event Slot**。

卸载时关闭vatSys，删除`VatsysEventSlot`文件夹。

## 使用

1. 打开**Event Slot > Settings**，选择数据源，输入event code，点**Load**。
2. 可选：（对于多机场活动的场面管制员）在**Departures**中输入要显示的离场机场的ICAO代码，用空格分隔。
3. 可选：在**CTOT window**中设置变绿和变红的时间，单位是分钟，相对CTOT计算。
4. 打开**Event Slot > Slot List**。

| 行的颜色 | （默认 `-5` 到 `+10` ）含义 |
|---|---|
| 普通 | 距CTOT超过 5 分钟 |
| 绿色 | CTOT前 5 分钟到后 10 分钟 |
| 红色 | 超过CTOT 10 分钟 |

- 列表跟随绿色航班移动，并保持其下方两行可见。其他航班可以滚动查看，停止滚动 30 秒后列表自动回到原位。
- 在雷达或场面显示上选中航班后，列表中该航班会同步选中以便查看
- 机组按预约CID匹配，显示其当前连线的呼号。
- 机组上线后出现在列表里，断线后保留。重新加载活动会清空列表。
- 列表打开时，在线机组每 60 秒刷新一次，预订每 5 分钟刷新一次

## 添加数据源

数据源保存在`VatsysEventSlot.dll`同一文件夹的`VatsysEventSlot.sources.json`中。在`data_sources`中添加一项，然后重启vatSys。下例添加了`My division`：

```json
{
  "data_sources": [
    {
      "name": "VATCAN",
      "link": "https://bookings.vatcan.ca/api/event/{event_code}",
      "cid": "cid",
      "ctot": "slot"
    },
    {
      "name": "My division",
      "link": "https://example.org/events/{event_code}/slots",
      "cid": "booking.user.cid",
      "ctot": "enter_at"
    }
  ]
}
```

| 字段 | 含义 |
|---|---|
| `name` | 设置窗口里显示的名称 |
| `link` | `https://`或`http://`链接。`{event_code}`会换成输入的event code，链接里没有它就不需要输入 |
| `cid` | CID在每条数据里的位置，嵌套的对象用点分隔 |
| `ctot` | CTOT在每条数据里的位置，可以是 `1326`，也可以是 `2026-12-26T13:26:00Z` 这样的日期和时间 |

链接必须返回JSON数组，没有CID的条目会被忽略。

## 已知限制

- VATCAN的时刻没有日期，插件把活动放在离现在最近的一天。活动前一天晚上加载时，可能显示成已经过去
- 填了**Departures**后，没有提交飞行计划导致无起飞机场的机组不会被显示

## 从源码构建

需要Windows、[.NET SDK](https://dotnet.microsoft.com/download) 8 或更高版本，以及已安装的vatSys。

```
git clone https://github.com/0x00A0/vatsys-eventslot.git
cd vatsys-eventslot
dotnet build VatsysEventSlot.sln -c Release
```

插件和数据源文件输出到`src\VatsysEventSlot\bin\Release\`。vatSys不在`C:\Program Files (x86)\vatSys\`时，在构建命令后加`-p:VatSysDir=<安装目录>`。

运行测试：

```
dotnet test tests/VatsysEventSlot.Tests -c Release
```

## 参与贡献

欢迎提交Issue和PR。贡献前请先阅读本仓库的工程规范[CONTRIBUTING.md](CONTRIBUTING.md)

## 许可证

vatSys Event Slot是自由软件，使用[GNU GPL v3或更高版本](LICENSE)，并附带[LICENSE-EXCEPTION](LICENSE-EXCEPTION)中允许与vatSys链接的额外许可。

vatSys Event Slot与vatSys、VATSIM和VATCAN没有隶属关系。
