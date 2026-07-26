#!/usr/bin/env bash
set -e

APP_NAME="pst"
VERSION="1.0.0"

DIST_DIR="dist"
DEB_STAGE="${DIST_DIR}/${APP_NAME}_${VERSION}"

echo "🧹 Cleaning previous builds..."
rm -rf "${DIST_DIR}"
mkdir -p "${DIST_DIR}/publish"
mkdir -p "${DEB_STAGE}/usr/local/bin"
mkdir -p "${DEB_STAGE}/DEBIAN"

echo "🚀 Publishing single-file release executable..."

dotnet publish pst.csproj -c Release -r linux-x64 --self-contained true \
  /p:PublishSingleFile=true \
  /p:IncludeNativeLibrariesForSelfExtract=true \
  /p:EnableCompressionInSingleFile=true \
  -o "${DIST_DIR}/publish"

echo "📋 Copying executable to staging..."
cp "${DIST_DIR}/publish/${APP_NAME}" "${DEB_STAGE}/usr/local/bin/${APP_NAME}"
chmod +x "${DEB_STAGE}/usr/local/bin/${APP_NAME}"

echo "⚙️ Writing DEBIAN/control..."
cat <<EOF > "${DEB_STAGE}/DEBIAN/control"
Package: ${APP_NAME}
Version: ${VERSION}
Section: utils
Priority: optional
Architecture: amd64
Maintainer: netcrawler <netcrawler@local>
Description: Terminal HTTP Workspace
 A lightweight, keyboard-driven terminal HTTP client built with .NET and Spectre.Console.
EOF

echo "📦 Building Debian package..."

dpkg-deb --build "${DEB_STAGE}" "${DIST_DIR}/${APP_NAME}_${VERSION}.deb"

rm -rf "${DEB_STAGE}"

echo ""
echo "✅ Build complete!"
echo "├── Binary:      ${DIST_DIR}/publish/${APP_NAME}"
echo "└── Package:     ${DIST_DIR}/${APP_NAME}_${VERSION}.deb"
