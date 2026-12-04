# GZtoon 基础版

适用于 Unity 6.6 / URP 17.6 的角色着色包。安装后可从 Base、Face、Hair、Eyes 四种材质入口开始。

**Shader 禁止商用。** 本版 `Shaders/` 下的 GZtoon Shader 源码仅供非商业使用。其他自有内容及第三方素材的授权见[许可证](LICENSE)和[第三方声明](Third%20Party%20Notices.md)。既有发行标签按各自附带的许可证使用。

## 安装

在 Unity Package Manager 选择 **Install package from git URL**，粘贴下面的地址。

    https://github.com/Gz-beverage/GZtoon-Preview.git#v0.1.0-preview.4

也可解压源码后，用 **Install package from disk** 选择包内的 package.json。通过包详情的 **Samples → Basic Demo → Import** 导入示例。新项目可选用示例内的 DemoPipeline；已有项目可使用 **Tools → GZtoon Preview → Install Outline on Current Renderer** 安装描边。

导入示例后，打开 `Material Spheres/Material Spheres.unity`。八颗球使用相同的网格和灯光，通过各自的材质展示 Ramp、GGX 金属、高光 Ramp、布料 Sheen、描边、脸部 SDF、MatCap 和自发光泛光。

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

## 完整版功能

| 模块 | 完整版支持的功能 |
| --- | --- |
| 材质和贴图 | 按部位选择身体、脸、眼睛、头发、丝袜等入口。可配置细节底色、混合法线、RMO 通道和分层 UV。 |
| 明暗与高光 | 漫反射 Ramp 的贴图选行与区域遮罩、明暗分级、暗部 LUT、各向异性 GGX、Blinn–Phong、副高光和清漆层。 |
| 脸、眼、头发 | 脸部 SDF、头部方向同步、脸部区域与贴花、虹膜视差和高光、发丝高光与发束暗线。 |
| 表面效果 | 皮肤厚度背光、丝袜透肤、Shell 绒毛、视角染色、闪粉、多层自发光和深度边缘光。 |
| 透明与描边 | 不透明、Alpha 裁剪和透明混合，支持透明投影、深度偏移、Stencil、平滑外扩描边和材质补绘。 |
| 光照与屏幕空间 | 多灯风格化控制、环境反射和 FGD、角色自阴影、GTAO、SSR、屏幕空间间接光与角色遮罩。 |
| 后处理 | 角色与材质范围调色、场景泛光和金属星芒、AgX、UE4 Film ACES、锐化与冲击帧。 |
| 制作工具 | Ramp 编辑、RGBA 通道合成、法线和 FGD 烘焙、材质与后处理预设、按占屏大小切换材质品质，以及 Shader 预编译与工程检查。 |

### 完整版球体渲染

场景复制了同一个球体八次。镜头和球体固定，GIF 中主光左右扫动，闪粉球上的亮点也会移动、闪烁。八个球从左到右、从上到下依次展示漫反射 Ramp、各向异性 GGX、布料 Sheen、清漆、皮肤透光、边缘光、闪粉和自发光泛光。

![GZtoon 完整版八颗球体的灯光扫描，闪粉球上的亮点随时间移动和闪烁](https://github.com/Gz-beverage/GZtoon-Preview/releases/download/v0.1.0-preview.4/GZtoon-Full-Spheres-Sparkle.gif)

[球体渲染静帧](https://github.com/Gz-beverage/GZtoon-Preview/releases/download/v0.1.0-preview.4/GZtoon-Full-Spheres-Sparkle.jpg)

### 当前场景的皮肤渲染

两张原始渲染图来自 Unity `SampleScene` 的皮肤单独显示状态，分别展示正面与侧后视角。角色为《明日方舟：终末地》的洛茜，模型由茶叶味香皂制作，图像用于非商业渲染展示。

![正面皮肤渲染，展示面部明暗交界、锁骨和手臂](https://github.com/Gz-beverage/GZtoon-Preview/releases/download/v0.1.0-preview.4/GZtoon-Scene-Skin-Front.jpg)

![侧后皮肤渲染，展示后颈、肩背和手臂](https://github.com/Gz-beverage/GZtoon-Preview/releases/download/v0.1.0-preview.4/GZtoon-Scene-Skin-Rear.jpg)

[反馈问题](https://github.com/Gz-beverage/GZtoon-Preview/issues) · [第三方声明](Third%20Party%20Notices.md) · [许可证](LICENSE)
