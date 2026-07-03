FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build

WORKDIR /src



COPY ["Directory.Build.props", "./"]

COPY ["EOP.sln", "./"]

COPY ["src/EOP.SharedKernel/EOP.SharedKernel.csproj", "src/EOP.SharedKernel/"]

COPY ["src/EOP.BuildingBlocks/EOP.BuildingBlocks.csproj", "src/EOP.BuildingBlocks/"]

COPY ["src/EOP.Domain/EOP.Domain.csproj", "src/EOP.Domain/"]

COPY ["src/EOP.Application/EOP.Application.csproj", "src/EOP.Application/"]

COPY ["src/EOP.Infrastructure/EOP.Infrastructure.csproj", "src/EOP.Infrastructure/"]

COPY ["src/EOP.Persistence.Migrations/EOP.Persistence.Migrations.csproj", "src/EOP.Persistence.Migrations/"]

COPY ["src/EOP.Api/EOP.Api.csproj", "src/EOP.Api/"]



RUN dotnet restore "src/EOP.Api/EOP.Api.csproj"



COPY . .

WORKDIR /src/src/EOP.Api

RUN dotnet publish "EOP.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false



FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final

WORKDIR /app



RUN apt-get update \

    && apt-get install -y --no-install-recommends curl \

    && rm -rf /var/lib/apt/lists/* \

    && mkdir -p /app/storage /app/logs



ENV ASPNETCORE_URLS=http://+:8080

EXPOSE 8080



COPY --from=build /app/publish .



HEALTHCHECK --interval=30s --timeout=5s --start-period=30s --retries=3 \

  CMD curl -fsS http://localhost:8080/health || exit 1



ENTRYPOINT ["dotnet", "EOP.Api.dll"]

