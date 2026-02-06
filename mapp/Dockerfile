# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy solution and project files
COPY mapp.sln ./
COPY mapp/mapp.csproj mapp/

# Restore dependencies
RUN dotnet restore mapp/mapp.csproj

# Copy the rest of the source code
COPY . ./

# Build the application
RUN dotnet publish mapp/mapp.csproj -c Release -o /app/publish

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

# Copy published output
COPY --from=build /app/publish .

# Expose port
EXPOSE 8080

# Set environment variables
ENV ASPNETCORE_URLS=http://+:8080

# Run the application
ENTRYPOINT ["dotnet", "mapp.dll"]

