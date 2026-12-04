using System.ComponentModel;
using ModelContextProtocol.Server;

namespace UserAPI.McpAgent.Tools;

// 1. Mark the class as a container for MCP tools
[McpServerToolType]
public sealed class OrderTools
{
    // 2. Expose the method as a tool and describe it for the LLM
    [McpServerTool, Description("Retrieves the current shipping status for a given order ID.")]
    public static string GetOrderStatus(
        [Description("The unique numeric ID of the customer order")] int orderId)
    {
        // Simulated business logic / database lookup
        return orderId switch
        {
            101 => "Order #101: Shipped via BlueDart (Tracking: BD99812)",
            102 => "Order #102: Processing in warehouse",
            _ => $"Order #{orderId}: Not found"
        };
    }
}
