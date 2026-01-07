using ModelContextProtocol.Server;
using System.ComponentModel;

namespace MyMCP;

[McpServerToolType]
public static class MyTools
{
    [McpServerTool(Name = "add")]
    [Description("Add two numbers")]
    public static int Add(
        [Description("First number")] int a,
        [Description("Second number")] int b)
    {
        return a + b;
    }
}

