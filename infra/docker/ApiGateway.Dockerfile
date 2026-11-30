FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY backend/Directory.Build.props ./backend/
COPY backend/gateways/ApiGateway/src/RestaurantManagement.ApiGateway/RestaurantManagement.ApiGateway.csproj ./backend/gateways/ApiGateway/src/RestaurantManagement.ApiGateway/

RUN dotnet restore ./backend/gateways/ApiGateway/src/RestaurantManagement.ApiGateway/RestaurantManagement.ApiGateway.csproj

COPY backend/gateways/ApiGateway/ ./backend/gateways/ApiGateway/
RUN dotnet publish ./backend/gateways/ApiGateway/src/RestaurantManagement.ApiGateway/RestaurantManagement.ApiGateway.csproj \
    -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "RestaurantManagement.ApiGateway.dll"]
