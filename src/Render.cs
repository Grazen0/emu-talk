void render() {
    u8[] vram = memory.get_vram();
    u8[][] pixels = compute_pixels(vram); // función mágica
    display(pixels);
}
