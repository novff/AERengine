#!/bin/bash

echo "Building AERengine Voxel Game..."
echo "================================"
echo ""

# Check if dotnet is installed
if ! command -v dotnet &> /dev/null
then
    echo "Error: .NET SDK is not installed!"
    echo "Please install .NET 6.0 SDK from: https://dotnet.microsoft.com/download"
    exit 1
fi

# Restore dependencies
echo "Restoring dependencies..."
dotnet restore

if [ $? -ne 0 ]; then
    echo "Failed to restore dependencies!"
    exit 1
fi

# Build the project
echo ""
echo "Building project..."
dotnet build --configuration Release

if [ $? -ne 0 ]; then
    echo "Build failed!"
    exit 1
fi

echo ""
echo "Build successful!"
echo "Run the game with: dotnet run"
echo "Or execute: ./bin/Release/net6.0/AERengine"
