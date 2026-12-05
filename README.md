# ProjectUtilitiesConsole

A C# console application for exploring ID encryption and decryption, with demonstration options related to JSON Web Tokens (JWTs).

> **Status:** Demonstration project in development. The current security service is a dummy, and JWT reading has not been implemented.

## Features

- Interactive console menu built with [Spectre.Console](https://spectreconsole.net/).
- Accepts multiple IDs in a single encryption or decryption operation.
- A separate `Security` project for security operations, intended to be replaced with the appropriate DLL.
- A JWT generation option with sample claims; it must not be used in production.
- Processing takes place locally in the application.

## Requirements

- [.NET 7 SDK](https://dotnet.microsoft.com/download/dotnet/7.0) or compatible SDK to build this project.
- Windows, macOS, or Linux with the corresponding .NET runtime.

> [!NOTE]
> .NET 7 is no longer supported. For real-world use, upgrade the project to a currently supported .NET version.

## Download and run

Clone the repository and enter the project directory:

```bash
git clone https://github.com/danielzuibarra/ProjectUtilitiesConsole.git
cd ProjectUtilitiesConsole
```

Restore dependencies and run the application:

```bash
dotnet restore ProjectUtilitiesConsole.slnx
dotnet run --project ProjectUtilitiesConsole/ProjectUtilitiesConsole.csproj
```

You can also build the solution:

```bash
dotnet build ProjectUtilitiesConsole.slnx
```

## Usage

When the application starts, use the arrow keys to select an option from the menu and press `Enter`.

### Encrypting or decrypting IDs

1. Select **Encrypt** or **Decrypt**.
2. Type or paste one ID per line.
3. When you are done entering data, press `Enter` twice to submit the batch and start processing.

You can process multiple IDs in one operation. Both options display their results in a table. To exit the application, close the console window or interrupt the process with `Ctrl+C`.

> **Important:** the `Security` service is still a dummy. `Encryp` returns the fixed text `valorEncriptado`, and `DecrypID` returns the fixed integer `12345`; therefore, these results do not represent actual encryption or decryption.

### JWT

The generate and read JWT options are marked **Unavailable** and are still in development. Token generation uses sample data and a hardcoded secret key. JWT reading is unfinished; it does not validate tokens or extract claims.

## Demos

### 1. Main menu

<img src="https://github.com/danielzuibarra/ProjectUtilitiesConsole/blob/master/DEMO/01-main-menu.jpg" alt="01-main-menu" width="480">

The console menu provides options to encrypt or decrypt IDs and access the JWT utilities. JWT options are marked as unavailable or under development.

### 2. Decrypting IDs

<img src="https://github.com/danielzuibarra/ProjectUtilitiesConsole/blob/master/DEMO/02-decrypt.jpg" alt="02-decrypt" width="480">

The application accepts multiple IDs in one batch and displays each input alongside its decryption result. The current security service is a dummy and returns a fixed value, so these results are for demonstration only.

### 3. Encrypting IDs

<img src="https://github.com/danielzuibarra/ProjectUtilitiesConsole/blob/master/DEMO/03-encrypt.jpg" alt="03-encrypt" width="480">

The application accepts multiple IDs in one batch and displays each ID alongside its encryption result. The current security service returns the same placeholder value for every ID; no actual encryption is performed.

### 4. JWT generation

<img src="https://github.com/danielzuibarra/ProjectUtilitiesConsole/blob/master/DEMO/04-jwt-generator.jpg" alt="04-jwt-generator" width="480">

The application generates and displays a sample JWT with demonstration claims. The signing key is hardcoded, so this feature is for demonstration only and must not be used in production.
## Project structure

```text
ProjectUtilitiesConsole/
├── ProjectUtilitiesConsole.slnx
├── ProjectUtilitiesConsole/
│   ├── ProjectUtilitiesConsole.csproj
│   └── Program.cs
└── Security/
    ├── Security.csproj
    └── Security.cs
```

- `ProjectUtilitiesConsole`: menu, input handling, and display of results.
- `Security`: provisional implementation of the encryption and decryption methods.

## Pending work and security considerations

- Replace the dummy `Security` service with the appropriate encryption/decryption DLL and integrate its configuration.
- Complete and test JWT reading, including the required validation.
- Replace the hardcoded token signing secret with a secure secret configured outside the source code (for example, through a secrets manager or environment variables).
- Replace the sample claims and other example data with values appropriate for the intended use case.
- **Do not use the current implementation to protect data or issue tokens in production.**

## Advantages

- Easy to use and understand.
- Quick to run from a console.
- Can run on systems with a compatible .NET runtime.
- The intended operations are performed locally.

## Contact

- **Author:** [Daniel Zuñiga](https://danielzuibarra.com/)
- **GitHub:** [@danielzuibarra](https://github.com/danielzuibarra)
- **Email:** danielzuibarra@gmail.com
- **LinkedIn:** [danielzuibarra](https://www.linkedin.com/in/danielzuibarra/)
