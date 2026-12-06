# crosshair-x

Custom reticle geometry calculator and borderless overlay profile bank for **Crosshair X**—tuned for **Valorant**, **CS2**, and **Fortnite** with crisp pixel-aligned center dots, bloom rings, and gap sliders.

<p align="center">
<img width="225" height="225" alt="images1" src="https://github.com/user-attachments/assets/d7c9cde0-6357-491a-a2b5-80162d625de3" />
<img width="571" height="350" alt="images2" src="https://github.com/user-attachments/assets/c6d3b24b-188d-4bc8-932c-046eb43c9e4c" />

## Reticle Scaling & Overlay Presets

- **Pixel-Exact Centering (`src/ReticleMath.cs`)** — computes even/odd center offsets across `1080p`, `1440p`, and `4K` monitors.
- **Game Profiles (`configs/valorant_cs2.json`)** — stores line length, thickness, outline alpha, and toggle hotkeys.
<img width="578" height="346" alt="images3" src="https://github.com/user-attachments/assets/360ae289-2ce6-49a1-9240-2f019f89d544" />
<img width="578" height="346" alt="images4" src="https://github.com/user-attachments/assets/8fdffd51-51d1-4ba7-a1a1-b5ce78cef8be" />

```bash
dotnet run --project CrosshairOverlay.csproj -- --width 2560 --height 1440 --gap 3
```

<p align="center">
<img width="1315" height="786" alt="images5" src="https://github.com/user-attachments/assets/c24daee2-a56f-41fe-9a60-9dbb0451e1ee" />
<img width="576" height="219" alt="images6" src="https://github.com/user-attachments/assets/fa7f29ac-7b9b-4403-96ae-1e48f3f76623" />

