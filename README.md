# fivem-ymap-dumper

Dumps every object placed on the GTA V map to a CSV file.

| model | x | y | z | interior | ymap |
| --- | --- | --- | --- | --- | --- |
| prop_fleeca_atm | 147.47 | -1036.22 | 28.37 | | hei_dt1_23_strm_0.ymap |
| v_ilev_genbankdoor1 | -351.26 | -46.41 | 49.39 | v_genbank | apa_bt1_02_interior_v_genbank_milo_.ymap |

About 924,000 objects in 20 seconds, DLC and interiors included. Each row also has the model hash, rotation, scale, LOD level, flags and entity set.

## Required

- [.NET SDK](https://dotnet.microsoft.com/download) 7 or newer
- [CodeWalker](https://github.com/dexyfex/CodeWalker) 

## Usage

1. Download the tool and [CodeWalker](https://github.com/dexyfex/CodeWalker), which it uses to read the game files:

   ```
   git clone https://github.com/dexyfex/CodeWalker
   git clone https://github.com/devbynx/fivem-ymap-dumper
   cd fivem-ymap-dumper
   ```

2. Run it with your GTA V folder:

   ```
   dotnet run -c Release -- "C:\path\to\Grand Theft Auto V" map.csv
   ```

Add `--all` to include map files replaced by later DLC.

## Good to know

- For real objects only, keep rows where `lod` is `LODTYPES_DEPTH_HD` or `LODTYPES_DEPTH_ORPHANHD`.
- Some rows overlap, because map variants that scripts switch between are all included.
- Grass, script-spawned objects, mods and FiveM server maps are not included.
- `ytyp file was not in meta format` messages are normal.

## Discord

Support and more FiveM releases: [discord.gg/kEUCbfySZu](https://discord.gg/kEUCbfySZu)

## License

By [devbynx](https://github.com/devbynx). No redistribution, editing or selling. Use at your own risk. See [LICENSE](LICENSE).
