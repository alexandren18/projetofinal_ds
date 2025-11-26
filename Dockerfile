FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copiar apenas os arquivos de projeto necessários para restore
COPY ["src/NourriFast.Domain/NourriFast.Domain.csproj", "src/NourriFast.Domain/"]
COPY ["src/NourriFast.Application/NourriFast.Application.csproj", "src/NourriFast.Application/"]
COPY ["src/NourriFast.Infrastructure/NourriFast.Infrastructure.csproj", "src/NourriFast.Infrastructure/"]
COPY ["src/NourriFast.API/NourriFast.API.csproj", "src/NourriFast.API/"]

# Restaurar dependências
RUN dotnet restore "src/NourriFast.API/NourriFast.API.csproj"

# Copiar todo o código fonte
COPY . .

# Build do projeto
WORKDIR "/src/src/NourriFast.API"
RUN dotnet build "NourriFast.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "NourriFast.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "NourriFast.API.dll"]
