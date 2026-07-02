# Build Stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

WORKDIR /src

COPY . .

RUN dotnet restore "CRNProductManagement.API/CRNProductManagement.API.csproj"

RUN dotnet publish "CRNProductManagement.API/CRNProductManagement.API.csproj" \
    -c Release \
    -o /app/publish

# Runtime Stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0

WORKDIR /app

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet","CRNProductManagement.API.dll"]