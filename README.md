# Лабораторная №4AR. Галерея 3D

Наведите камеру на [фотографию жёлтых цветов](Assets/GoldenTrumpet.jpg). Над ней появится шлем викинга. Каждое нажатие на шлем поворачивает его на 45° вокруг вертикальной оси.

В Unity компонент `ARTrackedImageManager` из AR Foundation отслеживает положение фотографии. Шлем привязан к ней, а скрипт [TrackedHelmet.cs](Assets/TrackedHelmet.cs) обрабатывает нажатия и скрывает модель, когда камера теряет метку.

## Демонстрация в XR Simulation

| Шлем над фотографией | После одного нажатия |
| --- | --- |
| ![Шлем над фотографией цветов](Screenshots/helmet.png) | ![Шлем повёрнут на 45 градусов](Screenshots/helmet-rotated.png) |

Фотография и модель шлема взяты из [Unity AR Foundation Samples](https://github.com/Unity-Technologies/arfoundation-samples/tree/6.4/Assets/Scenes/ImageTracking). [Лицензия](Unity-Samples-LICENSE.md).
