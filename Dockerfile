# Gunakan .NET SDK untuk build aplikasi
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

# Copy file csproj dan restore dependencies
COPY *.csproj ./
RUN dotnet restore

# Copy seluruh kode dan build
COPY . ./
RUN dotnet publish -c Release -o out

# Gunakan runtime .NET untuk menjalankan aplikasi
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/out .

# Render menggunakan port dinamis, .NET harus mendengarkan di port tersebut
ENV ASPNETCORE_URLS=http://+:10000

ENTRYPOINT ["dotnet", "FitTrack.API.dll"]