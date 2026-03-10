FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY NuGet.Config ./
COPY backend/src/MikePhones.API/MikePhones.API.csproj backend/src/MikePhones.API/
COPY backend/src/MikePhones.Application/MikePhones.Application.csproj backend/src/MikePhones.Application/
COPY backend/src/MikePhones.Infrastructure/MikePhones.Infrastructure.csproj backend/src/MikePhones.Infrastructure/
COPY backend/src/MikePhones.Domain/MikePhones.Domain.csproj backend/src/MikePhones.Domain/

RUN dotnet restore backend/src/MikePhones.API/MikePhones.API.csproj

COPY backend ./backend

RUN dotnet publish backend/src/MikePhones.API/MikePhones.API.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "MikePhones.API.dll"]
