# Testing a Local MCP Server in VS Code (ASP.NET)

This repo contains a minimal **ASP.NET** MCP (Model Context Protocol) server and a small VS Code “runner” folder with an MCP connection config.

## What’s here

- `MyMCP/` – ASP.NET app hosting an MCP server over HTTP
  - Tool implementations live in `MyMCP/MyMCP/MyTools.cs`
  - The MCP server is wired up in `MyMCP/MyMCP/Program.cs`
- `VSCodeMCPRunner/` – a convenience folder that contains `.vscode/mcp.json` pointing at the local server

## Prerequisites

- **.NET SDK 10** (project targets `net10.0`)
- Optional: VS Code with GitHub Copilot (or any MCP-capable client)

## Run the MCP server

From the repo root:

```bash
dotnet restore .\MyMCP\MyMCP\MyMCP.csproj
dotnet run --project .\MyMCP\MyMCP\MyMCP.csproj
```

By default, the launch settings use:

- `http://localhost:5159`
- `https://localhost:7043` (if you run the https profile)

## Test it from VS Code (using the included config)

1. Start the server (see “Run the MCP server”).
2. Open the `VSCodeMCPRunner/` folder in VS Code.
3. Confirm the MCP server entry in `VSCodeMCPRunner/.vscode/mcp.json`:

   ```jsonc
   {
     "servers": {
       "my-mcp": {
         "type": "http",
         "url": "http://localhost:5159"
       }
     }
   }
   ```

4. Use your MCP-enabled client feature (for example, in Copilot Chat) and select/enable the `my-mcp` server.

If you change the ASP.NET port, update the `url` in `VSCodeMCPRunner/.vscode/mcp.json` to match.

## Available tools

This sample server currently exposes one tool:

- `add(a, b)` – Adds two integers and returns the sum.

## Notes / troubleshooting

- If `http://localhost:5159` is in use, either stop the conflicting process or change the port in `MyMCP/MyMCP/Properties/launchSettings.json` (and then update `VSCodeMCPRunner/.vscode/mcp.json`).
- The server uses the `ModelContextProtocol.AspNetCore` package (see `MyMCP/MyMCP/MyMCP.csproj`).
