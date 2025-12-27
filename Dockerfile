# 1️⃣ Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /app

# Copy csproj and restore dependencies
COPY WEB-API.csproj .
RUN dotnet restore

# Copy all source code
COPY . .
RUN dotnet publish -c Release -o out

# 2️⃣ Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app

# Copy published output
COPY --from=build /app/out .

# Expose application port
EXPOSE 8080

# Start application
ENTRYPOINT ["dotnet","WEP-API.dll"]
