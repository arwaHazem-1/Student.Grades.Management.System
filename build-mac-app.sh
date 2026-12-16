#!/usr/bin/env bash
# Builds a double-clickable macOS .app bundle in dist/StudentGrades.app.
# Owner: Ahmed Tamer (Member #7)
set -euo pipefail

APP_NAME="StudentGrades"
PROJECT="src/StudentGrades/StudentGrades.fsproj"
ARCH="$(uname -m)"
RID="${RID:-$([ "$ARCH" = "arm64" ] && echo "osx-arm64" || echo "osx-x64")}"

PUBLISH_DIR="dist/publish-$RID"
APP_DIR="dist/$APP_NAME.app"
CONTENTS_DIR="$APP_DIR/Contents"
MACOS_DIR="$CONTENTS_DIR/MacOS"
RESOURCES_DIR="$CONTENTS_DIR/Resources"

echo "Publishing $APP_NAME for $RID..."
dotnet publish "$PROJECT" \
    -c Release \
    -r "$RID" \
    --self-contained true \
    -p:PublishSingleFile=false \
    -o "$PUBLISH_DIR"

echo "Creating $APP_DIR..."
rm -rf "$APP_DIR"
mkdir -p "$MACOS_DIR" "$RESOURCES_DIR"
cp -R "$PUBLISH_DIR/"* "$MACOS_DIR/"
chmod +x "$MACOS_DIR/$APP_NAME"

cat > "$CONTENTS_DIR/Info.plist" <<EOF
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE plist PUBLIC "-//Apple//DTD PLIST 1.0//EN" "http://www.apple.com/DTDs/PropertyList-1.0.dtd">
<plist version="1.0">
<dict>
    <key>CFBundleName</key>
    <string>Student Grades Management System</string>
    <key>CFBundleDisplayName</key>
    <string>Student Grades</string>
    <key>CFBundleIdentifier</key>
    <string>com.studentgrades.app</string>
    <key>CFBundleVersion</key>
    <string>1.0.0</string>
    <key>CFBundleShortVersionString</key>
    <string>1.0.0</string>
    <key>CFBundlePackageType</key>
    <string>APPL</string>
    <key>CFBundleExecutable</key>
    <string>$APP_NAME</string>
    <key>NSHighResolutionCapable</key>
    <true/>
</dict>
</plist>
EOF

echo "Done! Launch with: open $APP_DIR"
