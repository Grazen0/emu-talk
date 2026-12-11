{
  pkgs ? import <nixpkgs> { },
}:
pkgs.mkShell {
  packages = with pkgs; [
    silicon
    (python3.withPackages (
      ps: with ps; [
        pygame
      ]
    ))
  ];
}
