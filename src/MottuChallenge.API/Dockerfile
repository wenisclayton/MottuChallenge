#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["MottuChallenge.sln", "./"]
COPY ["src/MottuChallenge.API/MottuChallenge.API.csproj", "src/MottuChallenge.API/"]
COPY ["src/MottuChallenge.Application/MottuChallenge.Application.csproj", "src/MottuChallenge.Application/"]
COPY ["src/MottuChallenge.Domain/MottuChallenge.Domain.csproj", "src/MottuChallenge.Domain/"]
COPY ["src/MottuChallenge.Infrastructure/MottuChallenge.Infrastructure.csproj", "src/MottuChallenge.Infrastructure/"]
RUN dotnet restore "MottuChallenge.sln"
COPY . .
WORKDIR "/src/src/MottuChallenge.API"
RUN dotnet build "MottuChallenge.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "MottuChallenge.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "MottuChallenge.API.dll"]

