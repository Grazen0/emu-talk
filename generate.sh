#!/usr/bin/env bash
set -euo pipefail

SRC_DIR="src"
OUTPUT_DIR="outputs"

rm -rf "$OUTPUT_DIR"
mkdir -p "$OUTPUT_DIR"

for file in "$SRC_DIR"/*; do
    base=$(basename "$file")
    dest="$OUTPUT_DIR/${base%.*}.png"
    echo "$file -> $dest"

    silicon \
        --output "$dest" \
        -b '#878787' \
        --no-window-controls \
        --no-line-number \
        --no-round-corner \
        --shadow-blur-radius 0 \
        --pad-horiz 6 \
        --pad-vert 6 \
        --theme ~/themes/vague.tmTheme \
        -f "JetBrainsMono Nerd Font=96" \
        "$file"
done

python py/graphics.py
