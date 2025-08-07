# 1. Base image
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80

# 2. Build aþamasý
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# 3. Proje referanslarýný kopyala ve restore yap
COPY ["ContentService/CmsApp.ContentService.csproj", "ContentService/"]
COPY ["CmsApp.Shared/CmsApp.Shared.csproj", "CmsApp.Shared/"]
RUN dotnet restore "ContentService/CmsApp.ContentService.csproj"

# 4. Tüm kaynaklarý kopyala
COPY . .

WORKDIR "/src/ContentService"
RUN dotnet build "CmsApp.ContentService.csproj" -c Release -o /app/build

# 5. Yayýnla
FROM build AS publish
RUN dotnet publish "CmsApp.ContentService.csproj" -c Release -o /app/publish

# 6. Final image
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "CmsApp.ContentService.dll"]