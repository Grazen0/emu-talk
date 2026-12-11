class Cpu {
    void step(Memory mem) {
        // fetch
        u8 opcode = mem.read(pc);
        pc += 1;

        // decode & execute
        switch (opcode) {
            // ...
            case 0x41: // MOV B,C
                b = c;
                break;
            case 0x81: // ADD C
                a += c;
                break;
            // ...
        }
    }
}
