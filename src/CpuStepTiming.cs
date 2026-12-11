class Cpu {
    int elapsed_cycles = 0;

    void step(Memory mem) {
        // ...
        switch (opcode) {
            // ...
            case 0x41: // MOV B,C
                b = c;
                elapsed_cycles += 5; // 5 ciclos
                break;
            case 0x81: // ADD C
                a += c;
                elapsed_cycles += 4; // 4 ciclos
                break;
            // ...
        }
    }
}
