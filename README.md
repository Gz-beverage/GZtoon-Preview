# GZtoon 基础版

适用于 Unity 6.6 / URP 17.6 的角色着色包。安装后可从 Base、Face、Hair、Eyes 四种材质入口开始。

## 安装

在 Unity Package Manager 选择 **Install package from git URL**，输入：

    https://github.com/Gz-beverage/GZtoon-Preview.git#v0.1.0-preview.2

也可解压源码后，用 **Install package from disk** 选择包内的 package.json。通过包详情的 **Samples → Basic Demo → Import** 导入示例。新项目可选用示例内的 DemoPipeline；已有项目可使用 **Tools → GZtoon Preview → Install Outline on Current Renderer** 安装描边。

## 材质

| 入口 | 用途 |
| --- | --- |
| Base | 身体、服装和普通表面 |
| Face | 使用脸部 SDF 贴图和 Preview Head Basis 组件 |
| Hair | 共用主高光，可用 UV 遮罩控制高光带 |
| Eyes | 共用基础着色，可叠加视空间 MatCap |

四种入口共用一层 URP GGX 主高光和一层可选的布料 Sheen。高光 Ramp 调整 GGX 的亮度分布。MatCap 用视空间法线投影，提供贴图、染色、强度、投影缩放和遮罩。

随包贴图为 DefaultRamp（漫反射 Ramp）和 SpecularRamp（高光 Ramp）。角色材质需要的底色、法线、RMO、脸部 SDF、头发遮罩与 MatCap 贴图由项目自行指定。

## 后处理与 DLSS

**Tools → GZtoon Preview → Create Basic Post-processing Volume** 创建 URP 原生 Bloom、Neutral Tonemapping 和 Color Adjustments。角色阴影使用 URP 主光与材质 SDF。

**Tools → GZtoon Preview → Portable DLSS 4.5** 可在 Windows PC 项目中选择已有的 GZtoon-DLSS-4.5-URP.unitypackage 离线档案并安装，或打开 [UnityRHI 官方项目](https://github.com/Kuan-Mi/UnityDLSSNR) 获取包和设置说明。启用 DLSS 需要兼容的 NVIDIA GPU、Windows x64 和 Direct3D 12；首次嵌入原生包后重启 Unity。公开源码包提供安装入口，原生二进制通过其各自的分发渠道获取。

[反馈问题](https://github.com/Gz-beverage/GZtoon-Preview/issues) · [第三方声明](Third%20Party%20Notices.md) · [MIT License](LICENSE)