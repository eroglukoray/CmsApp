# 1. Base image
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80

# 2. Build image
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["UserService/CmsApp.UserService.csproj", "UserService/"]
COPY ["CmsApp.Shared/CmsApp.Shared.csproj", "CmsApp.Shared/"]
RUN dotnet restore "UserService/CmsApp.UserService.csproj"

COPY . .
WORKDIR "/src/UserService"
RUN dotnet build "CmsApp.UserService.csproj" -c Release -o /app/build
RUN dotnet publish "CmsApp.UserService.csproj" -c Release -o /app/publish

# 3. Final image
FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "CmsApp.UserService.dll"]
