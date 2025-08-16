# Asistente Contextual en Pantalla (MVP Windows)

Este repositorio contiene un proyecto **experimental** para Windows que sirve como punto de partida para construir un asistente contextual que funciona como una barra flotante.  
Su objetivo es mostrar cómo capturar una región de la pantalla, extraer texto mediante OCR y enviar preguntas a un proveedor de IA, además de integrar búsquedas web y un modo de estudio básico.  

## Características incluidas en este MVP

* **Overlay flotante**: una “píldora” arrastrable que se mantiene siempre visible y que permite activar tres modos mediante botones.
* **Modo "Captura & Pregunta"**: selecciona con el ratón una región de la pantalla, realiza una captura usando `Windows.Graphics.Capture`, aplica OCR con `Windows.Media.Ocr` y abre un panel para formular preguntas sobre el texto capturado. El proveedor de IA se sustituye aquí por un *stub* que siempre devuelve una respuesta de ejemplo.
* **Modo "Estudio"**: observa de forma periódica la región seleccionada, detecta frases que parezcan preguntas y muestra un icono sobre ellas para pedir una explicación. No responde automáticamente; simplemente ofrece información explicativa usando un proveedor de IA simulado.
* **Modo "Side‑Search"**: permite realizar una búsqueda en la web (implementada como *stub*), obtener resultados y resúmenes y enviarlos al panel de preguntas.
* **Privacidad por defecto**: las capturas y los textos obtenidos se mantienen en memoria y no se guardan en disco. Incluye una lista negra para evitar procesar ventanas sensibles.

## Requisitos de ejecución

* Windows 10 versión 2004 (10.0.19041) o superior.
* .NET 8 con soporte para WinUI 3 (se recomienda Visual Studio 2022 17.8 o posterior).
* El paquete NuGet `Microsoft.WindowsAppSDK` (versión 1.5.4 o superior).

## Estructura del proyecto

```
flowAPP/
├── FlowApp.sln
├── FlowApp/
│   ├── FlowApp.csproj
│   ├── App.xaml
│   ├── App.xaml.cs
│   ├── MainWindow.xaml
│   ├── MainWindow.xaml.cs
│   ├── Overlay/
│   │   ├── OverlayView.xaml
│   │   └── OverlayView.xaml.cs
│   ├── Capture/
│   │   └── Services/
│   │       ├── ICaptureService.cs
│   │       └── CaptureService.cs
│   ├── OCR/
│   │   └── Services/
│   │       ├── IOcrEngine.cs
│   │       └── WindowsOcrEngine.cs
│   ├── AI/
│   │   └── Services/
│   │       ├── IAIProvider.cs
│   │       └── CloudProviderStub.cs
│   ├── Search/
│   │   └── Services/
│   │       ├── ISearchProvider.cs
│   │       ├── IWebSummarizer.cs
│   │       ├── SearchProviderStub.cs
│   │       └── WebSummarizerStub.cs
│   ├── NLP/
│   │   └── Services/
│   │       ├── INlpService.cs
│   │       └── NlpService.cs
│   ├── Privacy/
│   │   └── Services/
│   │       ├── IPrivacyGuard.cs
│   │       └── PrivacyGuard.cs
│   └── Models/
│       ├── CapturedFrame.cs
│       ├── OcrResultData.cs
│       ├── Answer.cs
│       └── SearchModels.cs
└── README.md
```

Este MVP se entrega como base para seguir iterando. Está listo para abrir en Visual Studio y compilar, aunque requiere de los paquetes NuGet mencionados. Los servicios de IA y de búsqueda son *stubs* y deben sustituirse por integraciones reales en el futuro.