FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG SERVICE_NAME=BranchService
WORKDIR /src

COPY backend/Directory.Build.props ./backend/
COPY backend/shared/ ./backend/shared/
COPY backend/services/${SERVICE_NAME}/ ./backend/services/${SERVICE_NAME}/

RUN dotnet restore ./backend/services/${SERVICE_NAME}/src/RestaurantManagement.${SERVICE_NAME}.HttpApi.Host/RestaurantManagement.${SERVICE_NAME}.HttpApi.Host.csproj
RUN dotnet publish ./backend/services/${SERVICE_NAME}/src/RestaurantManagement.${SERVICE_NAME}.HttpApi.Host/RestaurantManagement.${SERVICE_NAME}.HttpApi.Host.csproj \
    -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
ARG SERVICE_NAME=BranchService
ENV SERVICE_DLL=RestaurantManagement.${SERVICE_NAME}.HttpApi.Host.dll
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
COPY --from=build /app/publish .
ENTRYPOINT ["sh", "-c", "dotnet \"$SERVICE_DLL\""]
