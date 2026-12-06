class FlatMemory : Memory {
    u8[] mem = new u8[0x10000]; // 2^16 bytes

    u8 read(u16 addr) {
        return mem[addr];
    }

    void write(u16 addr, u8 value) {
        mem[addr] = value;
    }
}
