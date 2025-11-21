# .NET CLI Cookiecutter Template

A [Cookiecutter](https://github.com/cookiecutter/cookiecutter) template for bootstrapping .NET console applications with sensible defaults.

## Features

- .NET 10.0 CLI application structure
- Pre-configured Serilog logging
- Environment variable support via `.env` files
- Graceful shutdown handling (CTRL-C)

## Usage

```bash
cookiecutter gh:olohmann/dotnet-cli-template
```

You'll be prompted for:
- `author`: Your name
- `email`: Your email address
- `github_username`: Your GitHub username
- `app_name`: Name of your application
- `year`: Copyright year
