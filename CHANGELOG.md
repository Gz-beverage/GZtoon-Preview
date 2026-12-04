# 更新记录

## 0.1.0-preview.4

- 皮肤展示使用《明日方舟：终末地》洛茜的正面与侧后渲染原图，并注明模型作者。
- 八球 GIF 中的闪粉亮点会移动、闪烁，亮度提高。
- 本版 GZtoon Shader 改为仅供非商业使用，详见许可证。

## 0.1.0-preview.3

- Basic Demo 增加八颗球体的材质对照场景。
- README 和展示页增加完整版功能介绍、球体对照 GIF 和当前场景的皮肤渲染 GIF。

## 0.1.0-preview.2

- 基础版提供 Base、Face、Hair、Eyes 四个材质入口。
- 固定一层 URP GGX 主高光和一种可选的布料 Sheen。
- 新增视空间 MatCap 和主高光 Ramp。随包贴图仅包含两张 Ramp。
- 提供 Portable DLSS 离线安装入口；默认管线沿用 URP 原生后处理。

## 0.1.0-preview.1

- 提供 Base、Face、Hair 三个入口与共用光照实现。
- 提供完整漫反射 Ramp、基础法线、粗糙度、金属度与 AO。
- 提供通用脸部 SDF、UV 头发高光和描边。
- 描边支持 RenderGraph 与 Compatibility Mode。
- 提供 URP 原生基础后处理配置与生成的示例场景。
