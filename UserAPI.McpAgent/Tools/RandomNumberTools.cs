using System.ComponentModel;
using ModelContextProtocol;
using ModelContextProtocol.Server;

namespace UserAPI.McpAgent.Tools;

[McpServerToolType]
public sealed class RandomNumberTools
{
    [McpServerTool, Description("Generates a random whole number between min and max, both inclusive.")]
    public static int GetRandomNumber(
        [Description("The lowest number that can be returned")] int min = 1,
        [Description("The highest number that can be returned")] int max = 100)
    {
        if (min > max)
        {
            // McpException messages are passed back to the caller.
            throw new McpException($"min ({min}) cannot be greater than max ({max}).");
        }

        // NextInt64 excludes the upper bound; using long avoids overflow when max is int.MaxValue.
        return (int)Random.Shared.NextInt64(min, (long)max + 1);
    }
}
