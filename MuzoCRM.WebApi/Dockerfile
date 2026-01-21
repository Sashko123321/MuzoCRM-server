FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["MuzoCRM.WebApi/MuzoCRM.WebApi.csproj", "MuzoCRM.WebApi/"]
COPY ["MuzoCRM.Domain/MuzoCRM.Domain.csproj", "MuzoCRM.Domain/"]
COPY ["MuzoCRM.Storage/MuzoCRM.Storage.csproj", "MuzoCRM.Storage/"]
RUN dotnet restore "MuzoCRM.WebApi/MuzoCRM.WebApi.csproj"
COPY . .
WORKDIR "/src/MuzoCRM.WebApi"
RUN dotnet build "./MuzoCRM.WebApi.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./MuzoCRM.WebApi.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "MuzoCRM.WebApi.dll"]
