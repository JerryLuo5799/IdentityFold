FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 5001

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/IdentityFold.Web/IdentityFold.Web.csproj",             "src/IdentityFold.Web/"]
COPY ["src/IdentityFold.Core/IdentityFold.Core.csproj",           "src/IdentityFold.Core/"]
COPY ["src/IdentityFold.Infrastructure/IdentityFold.Infrastructure.csproj", "src/IdentityFold.Infrastructure/"]
RUN dotnet restore "src/IdentityFold.Web/IdentityFold.Web.csproj"
COPY . .
RUN dotnet publish "src/IdentityFold.Web/IdentityFold.Web.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "IdentityFold.Web.dll"]
