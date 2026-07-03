# PP-OCRv6 模型目录

本目录用于存放 OCR 推理模型，**不包含在 Git 仓库中**（体积较大）。

首次运行 Demo 时会自动从 [ModelScope（魔塔）](https://modelscope.cn/) 下载 PP-OCRv6 tiny 模型到此目录。

## 预期目录结构

```
models/ppocrv6/
├── PP-OCRv6_tiny_det_onnx/inference.onnx
└── PP-OCRv6_tiny_rec_onnx/
    ├── inference.onnx
    └── inference.yml
```

## 手动下载

也可参考 [OnnxOCRSharp NuGet 文档](https://www.nuget.org/packages/OnnxOCRSharp/) 使用 `ModelDownloadService` 自行下载。
