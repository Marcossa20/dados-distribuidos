FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /app

# Copiar todo (se construye desde la raíz porque el .proto está en contracts)
COPY . ./

# Restaurar dependencias
RUN dotnet restore src/Game.Client/Game.Client.csproj

# Compilar y publicar
RUN dotnet publish src/Game.Client/Game.Client.csproj -o out

# Imagen para ejecutar
FROM mcr.microsoft.com/dotnet/runtime:10.0
WORKDIR /app
COPY --from=build /app/out .

ENTRYPOINT ["dotnet", "Game.Client.dll"]
