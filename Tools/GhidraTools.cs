using ModelContextProtocol.Server;
using System.ComponentModel;
using GhidraMCP.Services;

namespace GhidraMCP.Tools;

[McpServerToolType]
public class GhidraTools
{
    private readonly IGhidraClient _ghidraClient;

    public GhidraTools(IGhidraClient ghidraClient)
    {
        _ghidraClient = ghidraClient;
    }

    #region List Methods

    [McpServerTool(Name = "list_functions"), Description("List all functions in the database.")]
    public async Task<List<string>> ListFunctionsAsync()
    {
        return await _ghidraClient.SafeGetAsync("list_functions");
    }

    [McpServerTool(Name = "list_strings"), Description("List all defined strings in the program with their addresses.")]
    public async Task<List<string>> ListStringsAsync(int offset = 0, int limit = 2000, string? filter = null)
    {
        var parameters = new Dictionary<string, string>
        {
            ["offset"] = offset.ToString(),
            ["limit"] = limit.ToString()
        };

        if (!string.IsNullOrEmpty(filter))
        {
            parameters["filter"] = filter;
        }

        return await _ghidraClient.SafeGetAsync("strings", parameters);
    }

    [McpServerTool(Name = "list_methods"), Description("List all function names in the program with pagination.")]
    public async Task<List<string>> ListMethodsAsync(int offset = 0, int limit = 100)
    {
        return await _ghidraClient.SafeGetAsync("methods", new Dictionary<string, string>
        {
            ["offset"] = offset.ToString(),
            ["limit"] = limit.ToString()
        });
    }

    [McpServerTool(Name = "list_classes"), Description("List all namespace/class names in the program with pagination.")]
    public async Task<List<string>> ListClassesAsync(int offset = 0, int limit = 100)
    {
        return await _ghidraClient.SafeGetAsync("classes", new Dictionary<string, string>
        {
            ["offset"] = offset.ToString(),
            ["limit"] = limit.ToString()
        });
    }

    [McpServerTool(Name = "list_segments"), Description("List all memory segments in the program with pagination.")]
    public async Task<List<string>> ListSegmentsAsync(int offset = 0, int limit = 100)
    {
        return await _ghidraClient.SafeGetAsync("segments", new Dictionary<string, string>
        {
            ["offset"] = offset.ToString(),
            ["limit"] = limit.ToString()
        });
    }

    [McpServerTool(Name = "list_imports"), Description("List imported symbols in the program with pagination.")]
    public async Task<List<string>> ListImportsAsync(int offset = 0, int limit = 100)
    {
        return await _ghidraClient.SafeGetAsync("imports", new Dictionary<string, string>
        {
            ["offset"] = offset.ToString(),
            ["limit"] = limit.ToString()
        });
    }

    [McpServerTool(Name = "list_exports"), Description("List exported functions/symbols with pagination.")]
    public async Task<List<string>> ListExportsAsync(int offset = 0, int limit = 100)
    {
        return await _ghidraClient.SafeGetAsync("exports", new Dictionary<string, string>
        {
            ["offset"] = offset.ToString(),
            ["limit"] = limit.ToString()
        });
    }

    [McpServerTool(Name = "list_namespaces"), Description("List all non-global namespaces in the program with pagination.")]
    public async Task<List<string>> ListNamespacesAsync(int offset = 0, int limit = 100)
    {
        return await _ghidraClient.SafeGetAsync("namespaces", new Dictionary<string, string>
        {
            ["offset"] = offset.ToString(),
            ["limit"] = limit.ToString()
        });
    }

    [McpServerTool(Name = "list_data_items"), Description("List defined data labels and their values with pagination.")]
    public async Task<List<string>> ListDataItemsAsync(int offset = 0, int limit = 100)
    {
        return await _ghidraClient.SafeGetAsync("data", new Dictionary<string, string>
        {
            ["offset"] = offset.ToString(),
            ["limit"] = limit.ToString()
        });
    }

    #endregion

    #region Search and Query

    [McpServerTool(Name = "search_functions_by_name"), Description("Search for functions whose name contains the given substring.")]
    public async Task<List<string>> SearchFunctionsByNameAsync(string query, int offset = 0, int limit = 100)
    {
        if (string.IsNullOrEmpty(query))
            return ["Error: query string is required"];

        return await _ghidraClient.SafeGetAsync("searchFunctions", new Dictionary<string, string>
        {
            ["query"] = query,
            ["offset"] = offset.ToString(),
            ["limit"] = limit.ToString()
        });
    }

    [McpServerTool(Name = "get_function_by_address"), Description("Get a function by its address.")]
    public async Task<string> GetFunctionByAddressAsync(string address)
    {
        var result = await _ghidraClient.SafeGetAsync("get_function_by_address", new Dictionary<string, string>
        {
            ["address"] = address
        });
        return string.Join("\n", result);
    }

    [McpServerTool(Name = "get_current_address"), Description("Get the address currently selected by the user.")]
    public async Task<string> GetCurrentAddressAsync()
    {
        var result = await _ghidraClient.SafeGetAsync("get_current_address");
        return string.Join("\n", result);
    }

    [McpServerTool(Name = "get_current_function"), Description("Get the function currently selected by the user.")]
    public async Task<string> GetCurrentFunctionAsync()
    {
        var result = await _ghidraClient.SafeGetAsync("get_current_function");
        return string.Join("\n", result);
    }

    #endregion

    #region Decompilation and Disassembly

    [McpServerTool(Name = "decompile_function"), Description("Decompile a specific function by name and return the decompiled C code.")]
    public async Task<string> DecompileFunctionAsync(string name)
    {
        return await _ghidraClient.SafePostAsync("decompile", name);
    }

    [McpServerTool(Name = "decompile_function_by_address"), Description("Decompile a function at the given address.")]
    public async Task<string> DecompileFunctionByAddressAsync(string address)
    {
        var result = await _ghidraClient.SafeGetAsync("decompile_function", new Dictionary<string, string>
        {
            ["address"] = address
        });
        return string.Join("\n", result);
    }

    [McpServerTool(Name = "disassemble_function"), Description("Get assembly code (address: instruction; comment) for a function.")]
    public async Task<List<string>> DisassembleFunctionAsync(string address)
    {
        return await _ghidraClient.SafeGetAsync("disassemble_function", new Dictionary<string, string>
        {
            ["address"] = address
        });
    }

    #endregion

    #region Renaming

    [McpServerTool(Name = "rename_function"), Description("Rename a function by its current name to a new user-defined name.")]
    public async Task<string> RenameFunctionAsync(string oldName, string newName)
    {
        return await _ghidraClient.SafePostAsync("renameFunction", new Dictionary<string, string>
        {
            ["oldName"] = oldName,
            ["newName"] = newName
        });
    }

    [McpServerTool(Name = "rename_function_by_address"), Description("Rename a function by its address.")]
    public async Task<string> RenameFunctionByAddressAsync(string functionAddress, string newName)
    {
        return await _ghidraClient.SafePostAsync("rename_function_by_address", new Dictionary<string, string>
        {
            ["function_address"] = functionAddress,
            ["new_name"] = newName
        });
    }

    [McpServerTool(Name = "rename_data"), Description("Rename a data label at the specified address.")]
    public async Task<string> RenameDataAsync(string address, string newName)
    {
        return await _ghidraClient.SafePostAsync("renameData", new Dictionary<string, string>
        {
            ["address"] = address,
            ["newName"] = newName
        });
    }

    [McpServerTool(Name = "rename_variable"), Description("Rename a local variable within a function.")]
    public async Task<string> RenameVariableAsync(string functionName, string oldName, string newName)
    {
        return await _ghidraClient.SafePostAsync("renameVariable", new Dictionary<string, string>
        {
            ["functionName"] = functionName,
            ["oldName"] = oldName,
            ["newName"] = newName
        });
    }

    #endregion

    #region Comments

    [McpServerTool(Name = "set_decompiler_comment"), Description("Set a comment for a given address in the function pseudocode.")]
    public async Task<string> SetDecompilerCommentAsync(string address, string comment)
    {
        return await _ghidraClient.SafePostAsync("set_decompiler_comment", new Dictionary<string, string>
        {
            ["address"] = address,
            ["comment"] = comment
        });
    }

    [McpServerTool(Name = "set_disassembly_comment"), Description("Set a comment for a given address in the function disassembly.")]
    public async Task<string> SetDisassemblyCommentAsync(string address, string comment)
    {
        return await _ghidraClient.SafePostAsync("set_disassembly_comment", new Dictionary<string, string>
        {
            ["address"] = address,
            ["comment"] = comment
        });
    }

    #endregion

    #region Type and Prototype

    [McpServerTool(Name = "set_function_prototype"), Description("Set a function's prototype.")]
    public async Task<string> SetFunctionPrototypeAsync(string functionAddress, string prototype)
    {
        return await _ghidraClient.SafePostAsync("set_function_prototype", new Dictionary<string, string>
        {
            ["function_address"] = functionAddress,
            ["prototype"] = prototype
        });
    }

    [McpServerTool(Name = "set_local_variable_type"), Description("Set a local variable's type.")]
    public async Task<string> SetLocalVariableTypeAsync(string functionAddress, string variableName, string newType)
    {
        return await _ghidraClient.SafePostAsync("set_local_variable_type", new Dictionary<string, string>
        {
            ["function_address"] = functionAddress,
            ["variable_name"] = variableName,
            ["new_type"] = newType
        });
    }

    #endregion

    #region Cross References

    [McpServerTool(Name = "get_xrefs_to"), Description("Get all references to the specified address (xref to).")]
    public async Task<List<string>> GetXrefsToAsync(string address, int offset = 0, int limit = 100)
    {
        return await _ghidraClient.SafeGetAsync("xrefs_to", new Dictionary<string, string>
        {
            ["address"] = address,
            ["offset"] = offset.ToString(),
            ["limit"] = limit.ToString()
        });
    }

    [McpServerTool(Name = "get_xrefs_from"), Description("Get all references from the specified address (xref from).")]
    public async Task<List<string>> GetXrefsFromAsync(string address, int offset = 0, int limit = 100)
    {
        return await _ghidraClient.SafeGetAsync("xrefs_from", new Dictionary<string, string>
        {
            ["address"] = address,
            ["offset"] = offset.ToString(),
            ["limit"] = limit.ToString()
        });
    }

    [McpServerTool(Name = "get_function_xrefs"), Description("Get all references to the specified function by name.")]
    public async Task<List<string>> GetFunctionXrefsAsync(string name, int offset = 0, int limit = 100)
    {
        return await _ghidraClient.SafeGetAsync("function_xrefs", new Dictionary<string, string>
        {
            ["name"] = name,
            ["offset"] = offset.ToString(),
            ["limit"] = limit.ToString()
        });
    }

    #endregion

    #region Data and Memory Operations

    [McpServerTool(Name = "get_data_by_label"), Description("Get information about a data label.")]
    public async Task<string> GetDataByLabelAsync(string label)
    {
        var result = await _ghidraClient.SafeGetAsync("get_data_by_label", new Dictionary<string, string>
        {
            ["label"] = label
        });
        return string.Join("\n", result);
    }

    [McpServerTool(Name = "get_bytes"), Description("Read raw bytes from memory and dump them in hex.")]
    public async Task<string> GetBytesAsync(string address, int size = 1)
    {
        var result = await _ghidraClient.SafeGetAsync("get_bytes", new Dictionary<string, string>
        {
            ["address"] = address,
            ["size"] = size.ToString()
        });
        return string.Join("\n", result);
    }

    [McpServerTool(Name = "search_bytes"), Description("Search the whole program for a specific byte sequence.")]
    public async Task<List<string>> SearchBytesAsync(string bytesHex, int offset = 0, int limit = 100)
    {
        return await _ghidraClient.SafeGetAsync("search_bytes", new Dictionary<string, string>
        {
            ["bytes"] = bytesHex,
            ["offset"] = offset.ToString(),
            ["limit"] = limit.ToString()
        });
    }

    #endregion
}
