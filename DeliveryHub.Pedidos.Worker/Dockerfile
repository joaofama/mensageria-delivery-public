# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

# This stage is used when running from VS in fast mode (Default for Debug configuration)
FROM mcr.microsoft.com/dotnet/runtime:8.0 AS base
USER $APP_UID
WORKDIR /app


# This stage is used to build the service project
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["DeliveryHub.Pedidos.Worker/DeliveryHub.Pedidos.Worker.csproj", "DeliveryHub.Pedidos.Worker/"]
COPY ["DeliveryHub.Contracts/DeliveryHub.Contracts.csproj", "DeliveryHub.Contracts/"]
COPY ["DeliveryHub.Pedidos.Application/DeliveryHub.Pedidos.Application.csproj", "DeliveryHub.Pedidos.Application/"]
COPY ["DeliveryHub.Pedidos.Domain/DeliveryHub.Pedidos.Domain.csproj", "DeliveryHub.Pedidos.Domain/"]
COPY ["DeliveryHub.Pedidos.Infrastructure/DeliveryHub.Pedidos.Infrastructure.csproj", "DeliveryHub.Pedidos.Infrastructure/"]
RUN dotnet restore "./DeliveryHub.Pedidos.Worker/DeliveryHub.Pedidos.Worker.csproj"
COPY . .
WORKDIR "/src/DeliveryHub.Pedidos.Worker"
RUN dotnet build "./DeliveryHub.Pedidos.Worker.csproj" -c $BUILD_CONFIGURATION -o /app/build

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./DeliveryHub.Pedidos.Worker.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "DeliveryHub.Pedidos.Worker.dll"]