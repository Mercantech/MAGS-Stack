FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["Directory.Packages.props", "./"]
COPY ["Directory.Build.props", "./"]
COPY ["src/MAGS.Stack.ServiceDefaults/MAGS.Stack.ServiceDefaults.csproj", "src/MAGS.Stack.ServiceDefaults/"]
COPY ["src/MAGS.Stack.Api/MAGS.Stack.Api.csproj", "src/MAGS.Stack.Api/"]

RUN dotnet restore "src/MAGS.Stack.Api/MAGS.Stack.Api.csproj"
COPY src/ src/
RUN dotnet publish "src/MAGS.Stack.Api/MAGS.Stack.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
USER root
RUN apt-get update \
    && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/*
WORKDIR /app

COPY --from=build --chown=app:app /app/publish .
USER app

EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

ENTRYPOINT ["dotnet", "MAGS.Stack.Api.dll"]
