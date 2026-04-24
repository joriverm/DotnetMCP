#!/bin/bash

dotnet new install Microsoft.McpServer.ProjectTemplates
dotnet new mcpserver -n GhidraMCP -t remote -o .
