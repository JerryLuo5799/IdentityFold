FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 5002

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/IdentityFold.OpenApi/IdentityFold.OpenApi.csproj", "src/IdentityFold.OpenApi/"]
COPY ["src/IdentityFold.Core/IdentityFold.Core.csproj",           "src/IdentityFold.Core/"]
COPY ["src/IdentityFold.Infrastructure/IdentityFold.Infrastructure.csproj", "src/IdentityFold.Infrastructure/"]
RUN dotnet restore "src/IdentityFold.OpenApi/IdentityFold.OpenApi.csproj"
COPY . .
RUN dotnet publish "src/IdentityFold.OpenApi/IdentityFold.OpenApi.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "IdentityFold.OpenApi.dll"]
