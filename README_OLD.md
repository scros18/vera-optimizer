# 🚀 Vera Optimizer

<div align="center">

![Vera Optimizer Logo](Vera.png)

**A Modern, Professional Windows Optimization Tool**

[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)
[![.NET 8](https://img.shields.io/badge/.NET-8.0-purple.svg)](https://dotnet.microsoft.com/download/dotnet/8.0)
[![Platform](https://img.shields.io/badge/Platform-Windows%2010%2F11-blue.svg)](https://www.microsoft.com/windows)
[![PRs Welcome](https://img.shields.io/badge/PRs-welcome-brightgreen.svg)](CONTRIBUTING.md)

*Optimize your Windows system with style and precision*

[Features](#-features) • [Installation](#-installation) • [Usage](#-usage) • [Contributing](#-contributing) • [License](#-license)

</div>

---

## ✨ Features

### 🎯 **Optimization Score Dashboard**
- **Real-time system metrics** with beautiful circular progress indicators
- **Individual category scores**: Performance, Privacy, Startup, Storage, Network, Services
- **Smart recommendations** based on your system's current state
- **Color-coded status** for easy understanding (Excellent, Good, Fair, Needs Work)

### ⚡ **Performance Optimizations**
- Enable high-performance power plans
- Disable network throttling for better speeds
- Manage hibernation settings to free disk space
- Optimize system services for gaming and productivity
- Enable Windows Game Mode for better gaming performance

### 🔒 **Privacy & Security**
- Disable Windows telemetry and data collection
- Turn off Office telemetry
- Disable Nvidia telemetry
- Remove Windows 11 CoPilot AI
- Disable Cortana voice assistant
- Turn off SmartScreen filter

### 🚀 **Startup Manager**
- View all startup programs with detailed information
- Enable/disable startup items with a single click
- Improve boot times by managing startup applications
- See program locations and types (Registry, Startup Folder, etc.)

### 🧹 **System Cleaner**
- Scan for temporary files and system junk
- Clean Windows temp files
- Clear browser cache
- Remove Windows Update cache
- Empty Recycle Bin
- Clean prefetch data
- Clear thumbnail cache
- See estimated space savings before cleaning

### 💻 **System Information**
- Detailed hardware specifications
- Processor information
- Memory (RAM) details
- Graphics card information
- Storage drive statistics
- Operating system details

### 📋 **Activity Log**
- Real-time console-style activity logging
- See exactly what changes are being made
- Professional terminal-style interface
- Color-coded log levels (Info, Success, Warning, Error)
- Exportable log history

### 🎨 **Modern Glassmorphism UI**
- Beautiful glass-effect design inspired by macOS/iOS
- Smooth animations and transitions
- Dark mode optimized
- High-contrast text for readability
- Custom Mac-style window controls (Red, Orange, Green)
- Responsive layout

---

## 📦 Installation

### Option 1: Download Release (Recommended)
1. Go to [Releases](https://github.com/scros18/vera-optimizer/releases)
2. Download the latest `Vera.Optimizer.exe`
3. Right-click and select "Run as Administrator"
4. Start optimizing!

### Option 2: Build from Source

#### Prerequisites
- Windows 10 or Windows 11
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Git (optional)

#### Build Steps
```bash
# Clone the repository
git clone https://github.com/YourUsername/vera-optimizer.git
cd vera-optimizer

# Restore dependencies
dotnet restore

# Build the application
dotnet build -c Release

# Run the application
dotnet run
```

#### Create Standalone Executable
```bash
# Publish as single-file executable
dotnet publish -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true -o "./Release"
```

The executable will be in the `Release` folder.

---

## 🎯 Usage

### First Launch
1. **Run as Administrator** - Right-click the application and select "Run as Administrator"
   - This is required for system modifications to work properly
2. The application will load your current system settings
3. Navigate through different sections using the sidebar

### Dashboard
- Quick access to common optimizations
- One-click performance mode
- Quick privacy shield activation
- Fast system cleaning
- Startup manager access

### Optimization Stats
- View your overall optimization score (0-100)
- See individual category scores with visual graphs
- Get smart recommendations for improvement
- Track your optimization progress over time

### Optimizations Tab
- Toggle various performance tweaks on/off
- Changes are applied immediately
- Settings are saved automatically
- Activity log shows all modifications

### Privacy Tab
- Disable telemetry with single toggles
- Turn off tracking services
- Remove unwanted features like CoPilot
- Improve your privacy score

### Startup Manager
1. Click "Startup" in the sidebar
2. View all startup programs
3. Toggle switches to enable/disable programs
4. Click "Refresh List" to reload

### System Cleaner
1. Click "Cleaner" in the sidebar
2. Select cleaning categories (all selected by default)
3. Click "Scan System" to analyze
4. Review the estimated space to be freed
5. Click "Clean Now" to remove files
6. Confirm the action

### Activity Log
- View real-time system modifications
- See exactly what Vera Optimizer is doing
- Color-coded messages for easy reading
- Clear log when needed

---

## ⚙️ Configuration

Settings are automatically saved to:
```
C:\Users\YourUsername\AppData\Local\VeraOptimizer\settings.json
```

You can manually edit this file if needed, but it's recommended to use the UI.

---

## 🛡️ Safety & Reversibility

### What Gets Modified?
- Registry values (performance, telemetry, privacy settings)
- Windows services state
- Startup items
- Temporary file deletion
- Power plan settings

### Is It Safe?
- ✅ All modifications are common Windows optimizations
- ✅ No system files are deleted or modified
- ✅ Settings can be reverted by toggling options off
- ✅ Creates restore points automatically (when available)
- ✅ Activity log records all changes

### Reverting Changes
- Simply toggle any optimization off to revert
- For startup items, re-enable them in the Startup Manager
- System Cleaner deletions cannot be undone (files are permanently removed)

---

## 📊 System Requirements

### Minimum Requirements
- **OS**: Windows 10 version 1809 or later, Windows 11
- **RAM**: 256 MB (512 MB recommended)
- **Disk Space**: 50 MB
- **.NET**: .NET 8 Runtime (or use self-contained build)
- **Privileges**: Administrator rights required for system modifications

### Recommended
- Windows 11 for best experience
- 1080p or higher resolution
- Modern multi-core processor

---

## 🤝 Contributing

We welcome contributions from the community! Here's how you can help:

### Ways to Contribute
- 🐛 **Report bugs** - Open an issue with details
- 💡 **Suggest features** - Share your ideas
- 🔧 **Submit pull requests** - Fix bugs or add features
- 📚 **Improve documentation** - Help others understand
- ⭐ **Star the project** - Show your support

Please read our [Contributing Guidelines](CONTRIBUTING.md) for details on:
- Code of conduct
- Development setup
- Coding standards
- Pull request process

---

## 📝 Changelog

### Version 1.2.0 (Latest)
- ✨ Added Optimization Stats dashboard with score calculation
- ✨ Added circular progress indicators for visual feedback
- ✨ Added smart recommendations based on system state
- ✨ Improved UI consistency across all tabs
- 🐛 Fixed duplicate button in sidebar
- 🐛 Fixed tab navigation indices
- 📚 Added comprehensive documentation

### Version 1.1.0
- ✨ Added System Cleaner with multiple categories
- ✨ Added Startup Manager with enable/disable functionality
- ✨ Added real-time Activity Log
- ✨ Added professional toast notifications
- 🎨 Enhanced glassmorphism UI
- 🐛 Multiple bug fixes and improvements

### Version 1.0.0
- 🎉 Initial release
- ⚡ Performance optimizations
- 🔒 Privacy tweaks
- 💻 System information viewer
- 🎨 Modern glassmorphism UI

See [FIXES_v1.1.md](FIXES_v1.1.md) for detailed version history.

---

## 🙏 Acknowledgments

- Inspired by [hellzerg/optimizer](https://github.com/hellzerg/optimizer)
- UI design influenced by modern macOS and iOS aesthetics
- Community feedback and contributions
- Microsoft for .NET and WPF frameworks

---

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

```
MIT License

Copyright (c) 2025 Vera Optimizer Contributors

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.
```

---

## 📧 Contact & Support

### Get Help
- 📖 **Documentation**: Check the [Wiki](https://github.com/YourUsername/vera-optimizer/wiki)
- 💬 **Discussions**: Join our [GitHub Discussions](https://github.com/YourUsername/vera-optimizer/discussions)
- 🐛 **Issues**: Report bugs via [GitHub Issues](https://github.com/YourUsername/vera-optimizer/issues)

### Stay Connected
- ⭐ Star this repository to show support
- 👁️ Watch for updates and releases
- 🍴 Fork to create your own version

---

## ⚠️ Disclaimer

**USE AT YOUR OWN RISK**

This tool modifies Windows system settings and registry values. While all changes are reversible and tested, the developers are not responsible for any system issues, data loss, or damage that may occur from using this software.

**Always:**
- ✅ Create a system restore point before making changes
- ✅ Back up important data
- ✅ Read what each optimization does
- ✅ Run as administrator only when needed
- ✅ Keep Windows and drivers updated

---

## 🌟 Star History

If you find Vera Optimizer useful, please consider giving it a star ⭐

---

<div align="center">

**Made with ❤️ by the Vera Optimizer community**

[⬆ Back to Top](#-vera-optimizer)

</div>
