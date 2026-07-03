//-----------------------------------------------------------------------
// <copyright file="Program.cs" company="程序员Linc">
// Copyright (c) 程序员Linc. All rights reserved.
// </copyright>
// <author>程序员Linc</author>
// <website>
// https://github.com/lincyang/OnnxOCRSharp
// </website>
// <wechat>公众号：程序员Linc</wechat>
//-----------------------------------------------------------------------

using System.Runtime.InteropServices;
using OnnxOcr.App.Models;
using OnnxOcr.App.Services;
using OnnxOcr.Core;
using OnnxOcr.Core.Configuration;

namespace OnnxOCRSharp.Demo;

internal static class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        // 控制台演示：dotnet run -- --console [图片路径]
        if (args.Contains("--console", StringComparer.OrdinalIgnoreCase))
        {
            RunConsoleDemoAsync(args).GetAwaiter().GetResult();
            return;
        }

        // GUI 模式：隐藏控制台，避免双击 exe 时弹出黑框
        NativeConsole.Hide();

        ApplicationConfiguration.Initialize();
        Application.Run(new Form1());
    }

    /// <summary>
    /// 控制台 OCR 演示（与 NuGet README 快速开始一致）
    /// </summary>
    private static async Task RunConsoleDemoAsync(string[] args)
    {
        var imagePath = args.FirstOrDefault(a =>
            !a.StartsWith('-') &&
            !string.Equals(a, "--console", StringComparison.OrdinalIgnoreCase))
            ?? "samples/test.jpg";

        if (!Path.IsPathRooted(imagePath))
            imagePath = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), imagePath));

        await EnsureModelsAsync(
            onStatus: msg => Console.WriteLine(msg),
            onProgress: p => Console.WriteLine($"进度: {p:P0}"));

        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"找不到测试图片: {imagePath}");
            Console.WriteLine("用法: dotnet run -- --console [图片路径]");
            Console.WriteLine("示例: dotnet run -- --console samples/test.jpg");
            return;
        }

        Console.WriteLine($"识别图片: {imagePath}");
        Console.WriteLine();

        using var service = new OcrService(OcrModelPreset.PpOcrV6Tiny);
        OcrRunResult result = await service.RecognizeAsync(imagePath);

        foreach (var line in result.Lines)
            Console.WriteLine($"[{line.Index}] {line.Text} (置信度: {line.Score:P0})");

        Console.WriteLine();
        Console.WriteLine($"图片尺寸: {result.ImageWidth}x{result.ImageHeight}");
        Console.WriteLine($"识别耗时: {result.Elapsed.TotalMilliseconds:F0}ms");
    }

    /// <summary>
    /// 首次运行时从 ModelScope 下载模型到 models/ppocrv6/
    /// </summary>
    internal static async Task EnsureModelsAsync(
        Action<string>? onStatus = null,
        Action<double>? onProgress = null,
        CancellationToken cancellationToken = default)
    {
        var modelsDir = GetModelsPpOcrDir();
        var detOnnx = Path.Combine(modelsDir, "PP-OCRv6_tiny_det_onnx", "inference.onnx");
        var recOnnx = Path.Combine(modelsDir, "PP-OCRv6_tiny_rec_onnx", "inference.onnx");

        if (File.Exists(detOnnx) && File.Exists(recOnnx))
            return;

        Directory.CreateDirectory(modelsDir);

        var downloadService = new ModelDownloadService();
        if (onStatus != null)
            downloadService.StatusChanged += onStatus;
        if (onProgress != null)
            downloadService.ProgressChanged += onProgress;

        await downloadService.DownloadPresetModelsAsync(
            OcrModelPreset.PpOcrV6Tiny,
            modelsDir,
            cancellationToken);
    }

    internal static string GetModelsPpOcrDir()
    {
        var dir = AppContext.BaseDirectory;
        for (var i = 0; i < 6 && !string.IsNullOrEmpty(dir); i++)
        {
            var candidate = Path.Combine(dir, "models", "ppocrv6");
            if (Directory.Exists(Path.GetDirectoryName(candidate)))
                return candidate;

            dir = Directory.GetParent(dir)?.FullName ?? string.Empty;
        }

        return Path.Combine(AppContext.BaseDirectory, "models", "ppocrv6");
    }

    private static class NativeConsole
    {
        private const int SwHide = 0;

        [DllImport("kernel32.dll")]
        private static extern IntPtr GetConsoleWindow();

        [DllImport("user32.dll")]
        private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        public static void Hide()
        {
            var handle = GetConsoleWindow();
            if (handle != IntPtr.Zero)
                ShowWindow(handle, SwHide);
        }
    }
}
