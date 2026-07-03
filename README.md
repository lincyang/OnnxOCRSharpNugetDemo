# OnnxOCRSharp.Demo

[![NuGet](https://img.shields.io/nuget/v/OnnxOCRSharp.svg?logo=nuget)](https://www.nuget.org/packages/OnnxOCRSharp/)
[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)

[OnnxOCRSharp](https://www.nuget.org/packages/OnnxOCRSharp/) 的官方示例项目，演示如何在 .NET 8 应用中集成 PP-OCRv6 文字识别。

提供 **WinForms 图形界面** 与 **控制台** 两种运行方式，代码尽量贴近 NuGet 包文档，方便直接复制到你的项目。

## 功能

- WinForms GUI：选图 → 识别 → 显示文本与置信度
- 控制台模式：适合 CI / 脚本 / 快速验证
- 首次运行自动从 ModelScope 下载 PP-OCRv6 tiny 模型

## 环境要求

- Windows 10/11
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Visual Studio 2022（可选，用于 GUI 设计器）

## 快速开始

```bash
git clone https://github.com/YOUR_USERNAME/OnnxOCRSharp.Demo.git
cd OnnxOCRSharp.Demo
dotnet restore
```

### WinForms 图形界面

```bash
dotnet run
```

或在 Visual Studio 中打开 `OnnxOCRSharp.Demo.sln`，按 **F5** 运行。

### 控制台演示

```bash
dotnet run -- --console samples/test.jpg
```

预期输出：

```
识别图片: .../samples/test.jpg

[1] Hello OCR 123 (置信度: 96%)

图片尺寸: 400x120
识别耗时: 380ms
```

## 项目结构

```
OnnxOCRSharp.Demo/
├── Program.cs           # 入口 + 控制台演示 + 模型下载
├── Form1.cs             # WinForms 界面
├── samples/
│   └── test.jpg         # 示例图片
├── models/              # OCR 模型（首次运行自动下载，不提交 Git）
│   └── README.md
└── .github/workflows/   # CI 构建与控制台冒烟测试
```

## 核心代码

与 NuGet 包文档一致，只需几行：

```csharp
using OnnxOcr.App.Services;
using OnnxOcr.Core.Configuration;

using var service = new OcrService(OcrModelPreset.PpOcrV6Tiny);
var result = await service.RecognizeAsync("samples/test.jpg");

foreach (var line in result.Lines)
    Console.WriteLine($"[{line.Index}] {line.Text} (置信度: {line.Score:P0})");
```

首次运行需下载模型，见 `Program.EnsureModelsAsync()`。

## 安装 NuGet 包

```bash
dotnet add package OnnxOCRSharp
```

## 模型说明

模型不包含在仓库中。首次运行时会下载 PP-OCRv6 tiny（det + rec + inference.yml）到 `models/ppocrv6/`。

也支持 `PpOcrV6Small`、`PpOcrV6Medium`，详见 NuGet 文档。

## 相关链接

- NuGet：[OnnxOCRSharp](https://www.nuget.org/packages/OnnxOCRSharp/)
- 主库仓库：`https://github.com/lincyang/OnnxOCRSharp`

## 开源许可证

本项目采用 Apache License Version 2.0 许可证，详见 [LICENSE](LICENSE) 文件。

## 联系方式

- GitHub: https://github.com/lincyang/OnnxOCRSharp
- 微信公众号: 程序员Linc

欢迎关注公众号获取更多技术文章和项目更新！
