# -------- BUILD --------
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /app

# Copiar todo
COPY . .

# Restaurar y publicar directamente
RUN dotnet publish src/Identify.API/Identify.API.csproj -c Release -o /app/publish

# -------- RUNTIME --------
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app

# Copiar resultado del build
COPY --from=build /app/publish .

# Ejecutar
ENTRYPOINT ["dotnet", "Identify.API.dll"]