FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

<<<<<<< HEAD
FROM node:18 AS node-build
WORKDIR /src
COPY ["Pictify.Web/package.json", "Pictify.Web/package-lock.json", "./"]
RUN npm install
=======
>>>>>>> b6804e800371b4642e7a09babe024bd1284ec265

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

<<<<<<< HEAD
# Install dotnet-ef tool globally and add it to PATH
RUN dotnet tool install --global dotnet-ef
ENV PATH="$PATH:/root/.dotnet/tools"

=======
>>>>>>> b6804e800371b4642e7a09babe024bd1284ec265
COPY ["Pictify.Web/Pictify.Web.csproj", "Pictify.Web/"]
RUN dotnet restore "Pictify.Web/Pictify.Web.csproj"
COPY . .
WORKDIR "/src/Pictify.Web"
<<<<<<< HEAD
COPY --from=node-build /src/node_modules ./node_modules
=======
>>>>>>> b6804e800371b4642e7a09babe024bd1284ec265

# Build the project
RUN dotnet build "Pictify.Web.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "Pictify.Web.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Run migrations in publish stage, now that PATH is set correctly
RUN dotnet ef database update -c ImageContext && dotnet ef database update -c UserContext

FROM base AS final
USER root
WORKDIR /app
COPY --from=publish /app/publish .
USER app
ENTRYPOINT ["dotnet", "Pictify.Web.dll"]