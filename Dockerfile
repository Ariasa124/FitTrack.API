# 1. Gunakan .NET SDK 10.0 untuk build aplikasi
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /app

# Copy file csproj dan restore dependencies
COPY *.csproj ./
RUN dotnet restore

# Copy seluruh kode dan build
COPY . ./
RUN dotnet publish -c Release -o out

# 2. Gunakan runtime ASP.NET Core 10.0 untuk menjalankan aplikasi
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/out .

# Port dinamis untuk Railway / Render
ENV ASPNETCORE_URLS=http://+:10000

ENTRYPOINT ["dotnet", "FitTrack.API.dll"]