const int CYCLES_PER_FRAME = 2_000_000 / 60;

void frame() {
    cpu.elapsed_cycles = 0;

    // ejecutar 42% del frame
    while (cpu.elapsed_cycles < 0.42 * CYCLES_PER_FRAME)
        cpu.step();

    cpu.interrupt();

    // ejecutar lo que falta
    while (cpu.elapsed_cycles < CYLES_PER_FRAME)
        cpu.step();

    cpu.interrupt();

    render();
}
