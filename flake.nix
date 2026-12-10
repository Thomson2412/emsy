{
  description = "emsy - simplified battery EMS (C# / .NET + Reqnroll BDD)";

  inputs = {
    nixpkgs.url = "github:NixOS/nixpkgs/nixos-unstable";
  };

  outputs =
    { self, nixpkgs }:
    let
      systems = [
        "x86_64-linux"
        "aarch64-linux"
        "x86_64-darwin"
        "aarch64-darwin"
      ];
      forAllSystems = f: nixpkgs.lib.genAttrs systems (system: f nixpkgs.legacyPackages.${system});
    in
    {
      devShells = forAllSystems (
        pkgs:
        let
          # .NET 10 is the current LTS. Reqnroll itself is a NuGet package
          # referenced from the test project, so it is restored by `dotnet`.
          dotnet = pkgs.dotnet-sdk_10;
        in
        {
          default = pkgs.mkShell {
            packages = [ dotnet ];

            # Needed for `dotnet tool`, apphosts and IDE tooling to find the SDK.
            DOTNET_ROOT = "${dotnet}/share/dotnet";
            DOTNET_CLI_TELEMETRY_OPTOUT = "1";
            DOTNET_NOLOGO = "1";

            shellHook = ''
              echo "emsy dev shell: dotnet $(dotnet --version)"
            '';
          };
        }
      );

      formatter = forAllSystems (pkgs: pkgs.nixfmt-rfc-style);
    };
}
