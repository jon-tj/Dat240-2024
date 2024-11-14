FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM node:18 AS node-build
WORKDIR /src
COPY ["Pictify.Web/package*.json", "Pictify.Web/"]
RUN npm install

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Pictify.Web/Pictify.Web.csproj", "Pictify.Web/"]
RUN dotnet restore "Pictify.Web/Pictify.Web.csproj"
COPY . .
WORKDIR "/src/Pictify.Web"
COPY --from=node-build /src/node_modules ./node_modules
RUN dotnet build "Pictify.Web.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "Pictify.Web.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["sh", "-c", "dotnet ef database update -c ImageContext && dotnet ef database update -c UserContext && dotnet Pictify.Web.dll"]
