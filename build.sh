#!/bin/bash

# Build script for DeathHomeSetter mod
# Creates a release zip in the Releases folder

set -e

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
MOD_NAME="DeathHomeSetter"
VERSION=$(grep -oP '"version":\s*"\K[^"]+' "$SCRIPT_DIR/modinfo.json")
RELEASE_DIR="$SCRIPT_DIR/Releases"
BUILD_DIR="$SCRIPT_DIR/bin/Release/net8.0"
STAGING_DIR="$SCRIPT_DIR/staging"
ZIP_NAME="${MOD_NAME}_v${VERSION}.zip"

echo "Building $MOD_NAME v$VERSION..."

# Clean previous builds
rm -rf "$SCRIPT_DIR/bin" "$SCRIPT_DIR/obj" "$SCRIPT_DIR/staging"
rm -f "$RELEASE_DIR/$ZIP_NAME"

# Build the project
dotnet build "$SCRIPT_DIR/$MOD_NAME.csproj" -c Release

# Create staging directory
mkdir -p "$STAGING_DIR"

# Copy required files to staging (flat structure)
cp "$BUILD_DIR/$MOD_NAME.dll" "$STAGING_DIR/"
cp "$SCRIPT_DIR/modinfo.json" "$STAGING_DIR/"

# Create Releases directory
mkdir -p "$RELEASE_DIR"

# Create the zip file (files at root level)
cd "$STAGING_DIR"
zip "$RELEASE_DIR/$ZIP_NAME" ./*

# Clean up staging
rm -rf "$SCRIPT_DIR/staging"

echo ""
echo "Build complete!"
echo "Release created: $RELEASE_DIR/$ZIP_NAME"
echo ""
echo "Contents:"
unzip -l "$RELEASE_DIR/$ZIP_NAME"
