FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY UserAPI.McpAgent/ UserAPI.McpAgent/
RUN dotnet publish UserAPI.McpAgent/UserAPI.McpAgent.csproj -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_HTTP_PORTS=10000
EXPOSE 10000
ENTRYPOINT ["dotnet", "UserAPI.McpAgent.dll"]
