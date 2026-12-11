import os

import pygame

pygame.init()

ROWS, COLS = 3, 24
CELL = 48

WIDTH = COLS * CELL
HEIGHT = ROWS * CELL

BG = (25, 25, 25)
GREY = (110, 110, 110)
RED = (230, 55, 55)
WHITE = (255, 255, 255)
BLACK = (0, 0, 0)

pixels = [
    [0, 0, 0, 1, 0, 0, 1, 0, 0, 1, 0, 0, 0, 0, 1, 0, 1, 0, 0, 1, 0, 0, 0, 1],
    [0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0, 1, 0, 0, 0, 0, 1, 1, 0, 0, 1, 0],
    [1, 0, 0, 0, 0, 1, 0, 1, 1, 0, 0, 1, 0, 0, 0, 1, 0, 0, 0, 0, 0, 1, 0, 0],
]

screen = pygame.Surface((WIDTH, HEIGHT))
screen.fill(BG)

font = pygame.font.SysFont("JetBrainsMono Nerd Font", 22, bold=True)

for row in range(ROWS):
    for col in range(COLS):
        x = col * CELL
        y = row * CELL

        value = pixels[row][col]
        color = WHITE if value else BLACK
        text_color = BLACK if value else WHITE

        pygame.draw.rect(screen, color, (x, y, CELL, CELL))

        text = font.render(str(value), True, text_color)
        screen.blit(text, text.get_rect(center=(x + CELL // 2, y + CELL // 2)))

for row in range(ROWS + 1):
    y = row * CELL
    pygame.draw.line(screen, RED, (0, y), (COLS * CELL, y), 4)

for col in range(0, COLS + 1, 8):
    x = col * CELL
    pygame.draw.line(screen, RED, (x, 0), (x, ROWS * CELL), 4)

pygame.draw.rect(screen, RED, (0, 0, COLS * CELL, ROWS * CELL), 4)

os.makedirs("outputs", exist_ok=True)
pygame.image.save(screen, "outputs/Graphics.png")
