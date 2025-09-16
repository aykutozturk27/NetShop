# docker/NetShop.WebApi.Dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ./src/ ./
RUN dotnet restore NetShop.WebApi/NetShop.WebApi.csproj
RUN dotnet publish NetShop.WebApi/NetShop.WebApi.csproj -c Release -o /out

FROM base AS final
WORKDIR /app
COPY --from=build /out ./
ENTRYPOINT ["dotnet", "NetShop.WebApi.dll"]