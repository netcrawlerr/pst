# PST ( "ph-st" )

> A lightweight terminal HTTP workspace built with .NET and Spectre.Console.

<div align="center">

![.NET](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)
![License](https://img.shields.io/badge/License-MIT-green)
![Platform](https://img.shields.io/badge/Platform-Linux%20%7C%20Windows%20%7C%20macOS-blue)

</div>

---

## Overview

PST is a simple terminal HTTP client for developers who prefer working in the command line.

It provides a clean text-based interface for creating, sending, and inspecting HTTP requests without needing a full desktop application like Postman or Insomnia.

Built with **.NET 10** and **Spectre.Console**, PST focuses on simplicity, and a keyboard-first workflow.

> [!NOTE]
> PST is a personal learning project and an experiment in building a terminal HTTP client with .NET and Spectre.Console. It is **not** intended to replace tools like Postman or Insomnia and does not aim to match their feature set. While it is suitable for basic API testing, it has not been thoroughly tested and you may encounter bugs or missing features.

> [!WARNING]
> it is still under active development. features may change, some parts may be incomplete, and breaking changes can happen as the project evolves.

---

## Visuals

<table>
  <tr>
    <td width="50%">
      <img src="screenshots/1.png" alt="wshare UI" style="width: 100%;" />
    </td>
    <td width="50%">
      <img src="screenshots/2.png" alt="wshare Server" style="width: 100%;" />
    </td>
  </tr>
</table>

## Installation

### Clone the repository

```bash
git clone https://github.com/netcrawlerr/pst.git
cd pst
dotnet run
```

## Build Debian Package

PST includes a build script that creates a standalone `.deb` package for Debian-based Linux distributions.

Make the script executable:

```bash
chmod +x build.sh
```

Run the build:

```bash
./build.sh
```

The script will:

- Publish a self-contained single-file binary
- Create the Debian package structure
- Package PST as a `.deb` file
- Place the executable in `/usr/local/bin/pst`

The generated files will be available in:

```text
dist/
├── pst_1.0.0.deb
└── publish/
    └── pst
```

---

### Install Debian Package

Install the generated package:

```bash
cd dist && sudo apt install ./pst_1.0.0.deb
```

After installation, run PST from anywhere:

```bash
pst
```

To remove PST:

```bash
sudo apt remove --purge pst
```

---

## Usage

Launch the application:

```bash
pst
```

---

## Features

- Terminal-based HTTP client
- Support for common HTTP methods
- JSON body editor with external editor support
- Header management
- JSON formatting
- cURL export
- Clipboard integration
- Request history
- Standalone single-file builds

---

## License

PST is licensed under the [MIT License](LICENSE).
