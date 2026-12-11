class InvadersMemory : Memory {
    u8[] rom = load_rom();
    u8[] ram = new u8[0x2000]; // 8 KiB

    u8 read(u16 addr) {
        if (addr < 0x2000)
            return rom[addr]; // leer de ROM

        return ram[(addr - 0x2000) % 0x2000]; // leer de (V)RAM
    }

    // write() es similar
}
