# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

# This stage is used when running from VS in fast mode (Default for Debug configuration)
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080


# This stage is used to build the service project
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["DeliveryHub.Logistica.API/DeliveryHub.Logistica.API.csproj", "DeliveryHub.Logistica.API/"]
COPY ["DeliveryHub.Logistica.Application/DeliveryHub.Logistica.Application.csproj", "DeliveryHub.Logistica.Application/"]
COPY ["DeliveryHub.Logistica.Domain/DeliveryHub.Logistica.Domain.csproj", "DeliveryHub.Logistica.Domain/"]
COPY ["DeliveryHub.Logistica.Infrastructure/DeliveryHub.Logistica.Infrastructure.csproj", "DeliveryHub.Logistica.Infrastructure/"]
RUN dotnet restore "./DeliveryHub.Logistica.API/DeliveryHub.Logistica.API.csproj"
COPY . .
WORKDIR "/src/DeliveryHub.Logistica.API"
RUN dotnet build "./DeliveryHub.Logistica.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./DeliveryHub.Logistica.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "DeliveryHub.Logistica.API.dll"]