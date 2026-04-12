# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

COPY Task3Api/*.csproj ./Task3Api/
RUN dotnet restore Task3Api/Task3Api.csproj

COPY Task3Api/. ./Task3Api/
WORKDIR /app/Task3Api
RUN dotnet publish -c Release -o out

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app

COPY --from=build /app/Task3Api/out ./

ENV ASPNETCORE_URLS=http://+:10000
EXPOSE 10000

ENTRYPOINT ["dotnet", "Task3Api.dll"]