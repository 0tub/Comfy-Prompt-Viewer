#!/bin/bash
# Publishes ComfyPromptViewer for Linux x64 as a native AOT executable. Skia and HarfBuzz ship as .so files beside
# it, so distribute the whole publish folder. Needs clang and zlib development headers.
set -e

PUBLISH_DIR="src/ComfyPromptViewer/bin/Release/net10.0/linux-x64/publish"

dotnet publish src/ComfyPromptViewer/ComfyPromptViewer.csproj -c Release -r linux-x64 --self-contained true
rm -f "$PUBLISH_DIR"/*.dbg

echo "Published to $PUBLISH_DIR/"
