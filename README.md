# Windows Defender Blocker

[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)
[![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.8-blue.svg)](https://dotnet.microsoft.com/download/dotnet-framework/net48)
[![Windows](https://img.shields.io/badge/Platform-Windows%2010%2F11-brightgreen.svg)](https://www.microsoft.com/windows)

**Windows Defender Blocker** is a lightweight Windows Forms application that allows you to **enable or disable Windows Defender** (including Real‑Time Protection, Cloud‑delivered Protection, Automatic Sample Submission, and Tamper Protection) with a single click.

The app uses **official Group Policy registry keys** – it does **not** delete or permanently break Windows Defender. All changes are fully reversible.

---

## 📸 Screenshots

![Main UI](./assets/app.webp)

*The app's main interface: simple, clean, and easy to use.*

---

## ✨ Features

- 🔒 **Disable Windows Defender** – turns off Real‑Time Protection, Cloud Protection, and sample submission using Group Policy.
- 🔓 **Enable Windows Defender** – restores all settings to their default state.
- 🛡️ **Tamper Protection Check** – prompts the user to manually turn off Tamper Protection before disabling Defender (with a direct link to the settings page).
- 🌍 **Multi‑Language Support** – switch between **English, Arabic, Russian, and French** at runtime.
- 🖥️ **Open Security Center** – opens the Windows Security app directly to the *Virus & Threat Protection* settings page.
- ⚡ **Simple & Clean UI** – KISS (Keep It Simple, Stupid) design.
- 🚀 **Self‑Elevation** – automatically requests administrator privileges when launched.

---

## 📋 Requirements

- **Windows 10** (version 1809 or later) or **Windows 11**
- **[.NET Framework 4.8](https://dotnet.microsoft.com/download/dotnet-framework/net48)** (pre‑installed on most Windows 10/11 systems)
- **Administrator privileges** (required to modify Windows Defender settings)

---

## 🚀 How to Use

1. **Download** the latest `WindowsDefenderBlocker.exe` from the [Releases](https://github.com/AliAl-ojeely/WindowsDefenderBlocker/releases) page.
2. **Run** the executable – it will automatically request administrator privileges.
3. **To disable Windows Defender**:
   - Click **Disable Windows Security**.
   - If Tamper Protection is ON, a message box will appear. Click **OK** to open Windows Security.
   - Manually turn off **Tamper Protection** (Virus & threat protection → Manage settings).
   - Go back to the app and click **Disable Windows Security** again – Defender will be disabled.
4. **To re‑enable Windows Defender**:
   - Click **Enable Windows Security** – all settings will be restored immediately.
5. **Change Language** – click the **Menu** button → **Languages** → select your preferred language.

---

## 🔧 Building from Source

If you want to build the app yourself:

1. Clone this repository.
2. Open the solution file (`WindowsDefenderBlocker.sln`) in **Visual Studio 2019** or later.
3. Restore NuGet packages (none are required; it’s pure .NET).
4. Build the solution (Release configuration).
5. The executable will be in `bin\Release\`.

---

## 🌐 Language Support

The app currently supports the following languages:

| Language | Code |
|----------|------|
| English  | en   |
| العربية  | ar   |
| Русский  | ru   |
| Français | fr   |

To add a new language, edit the `Languages.cs` file and add a new dictionary entry with the translations.

---

## 🛡️ How It Works

The app uses **Group Policy registry keys** (under `HKLM\Software\Policies\Microsoft\Windows Defender`) to enable/disable Defender features. This is the official method used by enterprise administrators and does not involve any file deletion or service modification that could break your system. All changes are reversible by clicking **Enable Windows Security**.

---

## 📄 License

This project is licensed under the **MIT License** – see the [LICENSE](LICENSE) file for details.

---

## 🙏 Acknowledgements

- Inspired by various community scripts for managing Windows Defender.
- Multi‑language support built with simple resource‑style dictionaries.

---

## 📞 Contact & Support

- **Author**: Ali Al‑ojeely
- **GitHub**: [AliAl-ojeely](https://github.com/AliAl-ojeely)
- **Email**: <alialojeely@gmail.com>

For issues, feature requests, or contributions, please open an [issue](https://github.com/AliAl-ojeely/WindowsDefenderBlocker/issues) or submit a pull request.

---

**Enjoy a simple, reversible way to control Windows Defender!** 🛡️
