# Multi-stage build for ASP.NET Core Web API (net8.0)

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy csproj first for better layer caching
COPY ["VeloParts.csproj", "./"]
RUN dotnet restore "./VeloParts.csproj"

# Copy the remaining source
COPY . .
RUN dotnet publish "./VeloParts.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "VeloParts.dll"]

