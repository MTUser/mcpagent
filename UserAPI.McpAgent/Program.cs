using UserAPI.McpAgent.Tools;

var builder = WebApplication.CreateBuilder(args);

// Register the MCP server, use HTTP transport and expose the tool classes.
builder.Services
    .AddMcpServer()
    .WithHttpTransport(options => options.Stateless = true)
    .WithTools<RandomNumberTools>()
    .WithTools<OrderTools>();

var app = builder.Build();

// The MCP endpoint that clients connect to.
app.MapMcp("/mcp");

app.Run();
