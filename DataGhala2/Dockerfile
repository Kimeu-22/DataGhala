#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:3.1 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:3.1 AS build
WORKDIR /src
COPY ["DataGhala2/DataGhala2.csproj", "DataGhala2/"]
RUN dotnet restore "DataGhala2/DataGhala2.csproj"
COPY . .
WORKDIR "/src/DataGhala2"
RUN dotnet build "DataGhala2.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "DataGhala2.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "DataGhala2.dll"]