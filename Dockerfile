FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

COPY MyGlicemiaToday.slnx ./
COPY src/MyGlicemiaToday.Domain/MyGlicemiaToday.Domain.csproj src/MyGlicemiaToday.Domain/
COPY src/MyGlicemiaToday.Contracts/MyGlicemiaToday.Contracts.csproj src/MyGlicemiaToday.Contracts/
COPY src/MyGlicemiaToday.Application/MyGlicemiaToday.Application.csproj src/MyGlicemiaToday.Application/
COPY src/MyGlicemiaToday.Infrastructure/MyGlicemiaToday.Infrastructure.csproj src/MyGlicemiaToday.Infrastructure/
COPY src/MyGlicemiaToday.Client/MyGlicemiaToday.Client.csproj src/MyGlicemiaToday.Client/
COPY src/MyGlicemiaToday.Api/MyGlicemiaToday.Api.csproj src/MyGlicemiaToday.Api/

RUN dotnet restore src/MyGlicemiaToday.Api/MyGlicemiaToday.Api.csproj

COPY src/ src/
RUN dotnet publish src/MyGlicemiaToday.Api/MyGlicemiaToday.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENTRYPOINT ["dotnet", "MyGlicemiaToday.Api.dll"]
