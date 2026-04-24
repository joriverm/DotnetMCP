# GhidraMCP

![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)

This repository was used as a live demo during a lecture and is now being made public.

It has two branches with different purposes:

- **`main`** — An intentionally minimal starting point. Use it as a blank slate to scaffold your own MCP server project.
- **`GhidraMCP`** — A fully implemented MCP server for [Ghidra](https://ghidra-sre.org/). Switch to this branch if you want to see or use the complete implementation.

---

## Starting a new MCP server project (main branch)

The `main` branch contains a shell script, `MakeProject.sh`, that scaffolds a fresh C# MCP server using the official .NET template. Run it in an empty directory to get started:

```bash
./MakeProject.sh
```

This runs the following commands:

```bash
dotnet new install Microsoft.McpServer.ProjectTemplates
dotnet new mcpserver -n GhidraMCP -t remote -o .
```

That's it — you now have a working MCP server skeleton to build on.

---

## Full Ghidra MCP implementation

The `GhidraMCP` branch contains a complete MCP server that integrates with Ghidra. Switch to it with:

```bash
git checkout GhidraMCP
```

---

## Running the server locally

Start the server with:

```bash
dotnet run
```

When the server starts, it will print the URL it is listening on — check the console output for the port. The port is randomly assigned by the .NET template when you scaffold a new project, so it will differ between projects. The full `GhidraMCP` branch implementation uses port `6246`.

---

## Inspecting the MCP server with MCP Inspector

[MCP Inspector](https://github.com/modelcontextprotocol/inspector) is a browser-based tool for exploring and testing MCP servers interactively — useful for verifying your tools are registered correctly before wiring up an IDE.

Run it with `npx` (no install needed):

```bash
npx @modelcontextprotocol/inspector
```

When it opens in your browser, connect it to the running server:

- **Transport type:** `Streamable HTTP`
- **URL:** `http://localhost:<port>/mcp` — replace `<port>` with the port shown in your `dotnet run` output

You can then browse the available tools, send test requests, and inspect responses directly in the UI.

Alternatively, run MCP Inspector via Docker. The `--network host` flag is required so the container can reach the MCP server running on localhost:

```bash
docker run -it --rm \
  --network host \
  --name MCPInspector \
  -e CLIENT_PORT=6274 \
  -e SERVER_PORT=6277 \
  -e HOST=0.0.0.0 \
  -e DANGEROUSLY_OMIT_AUTH=true \
  -e MCP_AUTO_OPEN_ENABLED=false \
  ghcr.io/modelcontextprotocol/inspector:latest
```

Then open `http://localhost:6274` in your browser.

---

## Configuring the MCP server in VS Code

Add the following to your `.vscode/mcp.json` (create it if it doesn't exist):

```json
{
  "servers": {
    "GhidraMCP": {
      "type": "http",
      "url": "http://localhost:<port>/mcp"
    }
  }
}
```

Replace `<port>` with the port shown in your `dotnet run` output. Once added, VS Code will detect the server and make its tools available in GitHub Copilot Chat. Make sure the server is running before you try to use it.

> **Note:** Use `http://` not `https://`. Connecting to `https://localhost` with a self-signed dev certificate is a known VS Code limitation.

- [Use MCP servers in VS Code (Preview)](https://code.visualstudio.com/docs/copilot/chat/mcp-servers)
- [Use MCP servers in Visual Studio (Preview)](https://learn.microsoft.com/visualstudio/ide/mcp-servers)

---

## More information

- [Official MCP Documentation](https://modelcontextprotocol.io/)
- [MCP C# SDK](https://modelcontextprotocol.github.io/csharp-sdk)
- [ModelContextProtocol.AspNetCore NuGet package](https://www.nuget.org/packages/ModelContextProtocol.AspNetCore)
