# ---- Build stage ----
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ShawnBookshop/ShawnBookshop.csproj ShawnBookshop/
RUN dotnet restore ShawnBookshop/ShawnBookshop.csproj

COPY ShawnBookshop/ ShawnBookshop/
RUN dotnet publish ShawnBookshop/ShawnBookshop.csproj -c Release -o /app/publish --no-restore

# ---- Runtime stage ----
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

# Persist the SQLite database outside the container image
RUN mkdir -p /app/data
VOLUME ["/app/data"]

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
ENV ConnectionStrings__DefaultConnection="Data Source=/app/data/ShawnBookshop.db"

EXPOSE 8080
ENTRYPOINT ["dotnet", "ShawnBookshop.dll"]
