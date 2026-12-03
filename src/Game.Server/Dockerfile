FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /app

# Copiar todo (se construye desde la raíz porque el .proto está en contracts)
COPY . ./

# Restaurar dependencias
RUN dotnet restore src/Game.Server/Game.Server.csproj

# Compilar y publicar
RUN dotnet publish src/Game.Server/Game.Server.csproj -o out

# Imagen para ejecutar
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/out .

# Escuchar en todas las interfaces del contenedor
ENV GAME_SERVER_URL=http://0.0.0.0:5000
EXPOSE 5000

ENTRYPOINT ["dotnet", "Game.Server.dll"]
