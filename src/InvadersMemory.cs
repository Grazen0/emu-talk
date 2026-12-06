class InvadersMemory : Memory {
    u8[] rom = new u8[0x2000]; // 8 KiB
    u8[] ram = new u8[0x2000]; // 8 KiB

    u8 read(u16 addr) {
        if (addr < 0x2000)
            return rom[addr];

        return ram[(addr - 0x2000) % 0x2000];
    }

    void write(u16 addr, u8 value) {
        if (addr < 0x2000)
            rom[addr] = value;
        else
            ram[(addr - 0x2000) % 0x2000] = value;
    }
};
