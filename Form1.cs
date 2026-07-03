//-----------------------------------------------------------------------
// <copyright file="Form1.cs" company="程序员Linc">
// Copyright (c) 程序员Linc. All rights reserved.
// </copyright>
// <author>程序员Linc</author>
// <website>
// https://github.com/lincyang/OnnxOCRSharp
// </website>
// <wechat>公众号：程序员Linc</wechat>
//-----------------------------------------------------------------------

using OnnxOcr.App.Models;
using OnnxOcr.App.Services;
using OnnxOcr.Core.Configuration;

namespace OnnxOCRSharp.Demo;

public partial class Form1 : Form
{
    private OcrService? _ocrService;
    private string? _imagePath;

    public Form1()
    {
        InitializeComponent();
    }

    private async void Form1_Load(object sender, EventArgs e)
    {
        btnRecognize.Enabled = false;
        btnSelectImage.Enabled = false;
        await InitOcrAsync();
        btnSelectImage.Enabled = true;
    }

    private async Task InitOcrAsync()
    {
        try
        {
            lblStatus.Text = "首次运行，正在准备 OCR 模型…";
            await Program.EnsureModelsAsync(
                onStatus: msg => SetStatus(msg),
                onProgress: p => SetStatus($"下载进度: {p:P0}"));

            lblStatus.Text = "正在加载 OCR 引擎…";
            _ocrService?.Dispose();
            _ocrService = new OcrService(OcrModelPreset.PpOcrV6Tiny);
            lblStatus.Text = "就绪，请选择图片进行识别";
        }
        catch (Exception ex)
        {
            lblStatus.Text = "初始化失败";
            MessageBox.Show(
                $"OCR 初始化失败：{ex.Message}",
                "错误",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void SetStatus(string text)
    {
        if (InvokeRequired)
            BeginInvoke(() => lblStatus.Text = text);
        else
            lblStatus.Text = text;
    }

    private void btnSelectImage_Click(object sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Filter = "图片文件|*.jpg;*.jpeg;*.png;*.bmp;*.webp|所有文件|*.*",
            Title = "选择要识别的图片"
        };

        if (dialog.ShowDialog() != DialogResult.OK)
            return;

        _imagePath = dialog.FileName;
        pictureBox1.Image?.Dispose();
        pictureBox1.Image = Image.FromFile(_imagePath);
        txtResult.Clear();
        btnRecognize.Enabled = _ocrService != null;
        lblStatus.Text = $"已选择: {Path.GetFileName(_imagePath)}";
    }

    private async void btnRecognize_Click(object sender, EventArgs e)
    {
        if (_ocrService == null || string.IsNullOrEmpty(_imagePath))
            return;

        btnRecognize.Enabled = false;
        btnSelectImage.Enabled = false;
        lblStatus.Text = "识别中…";

        try
        {
            OcrRunResult result = await _ocrService.RecognizeAsync(_imagePath);

            txtResult.Clear();
            foreach (var line in result.Lines)
                txtResult.AppendText($"[{line.Index}] {line.Text}  (置信度: {line.Score:P0}){Environment.NewLine}");

            if (result.Lines.Count == 0)
                txtResult.Text = "未识别到文字";

            lblStatus.Text =
                $"完成 | {result.ImageWidth}x{result.ImageHeight} | 耗时 {result.Elapsed.TotalMilliseconds:F0}ms | 共 {result.Lines.Count} 行";
        }
        catch (Exception ex)
        {
            lblStatus.Text = "识别失败";
            MessageBox.Show(
                $"识别失败：{ex.Message}",
                "错误",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            btnRecognize.Enabled = true;
            btnSelectImage.Enabled = true;
        }
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _ocrService?.Dispose();
        pictureBox1.Image?.Dispose();
        base.OnFormClosed(e);
    }
}
