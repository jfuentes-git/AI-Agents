# 1. Etapa de compilación con el SDK de .NET 10
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build-env
WORKDIR /app

# Copiar el archivo de proyecto y restaurar dependencias
COPY *.csproj ./
RUN dotnet restore

# Copiar el resto del código y compilar
COPY . ./
RUN dotnet publish -c Release -o out

# 2. Etapa de ejecución con ASP.NET Core 10
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

COPY --from=build-env /app/out .

# Puerto de la aplicación para Render
ENV ASPNETCORE_URLS=http://+:10000
EXPOSE 10000

# Arrancar la aplicación Blazor
ENTRYPOINT ["dotnet", "BlazorIA.dll"]