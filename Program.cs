using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using CodeWalker.GameFiles;

var all = args.Contains("--all");
var paths = args.Where(a => a != "--all").ToArray();
if (paths.Length != 2)
{
    Console.Error.WriteLine("Usage: ymap-dumper <GTA V folder> <output.csv> [--all]");
    return 1;
}

var gta = paths[0];
if (!File.Exists(Path.Combine(gta, "GTA5.exe")))
{
    Console.Error.WriteLine($"GTA5.exe not found in {gta}");
    return 1;
}

GTA5Keys.LoadFromPath(gta);
var gfc = new GameFileCache(2L << 30, 10, gta, false, "", false, "")
{
    EnableDlc = true,
    LoadVehicles = false,
    LoadPeds = false,
    LoadAudio = false,
};
gfc.Init(s => { }, e => Console.Error.WriteLine(e));

var ymaps = all ? gfc.AllYmapsDict : gfc.YmapDict;
using var csv = new StreamWriter(paths[1]);
csv.WriteLine("ymap,model,hash,x,y,z,qx,qy,qz,qw,scaleXY,scaleZ,lod,flags,interior,entitySet");
int rows = 0, bad = 0;

Parallel.ForEach(ymaps.Values, new ParallelOptions { MaxDegreeOfParallelism = 6 }, entry =>
{
    var sb = new StringBuilder();
    int n = 0;

    void Add(YmapEntityDef e, string interior, string set)
    {
        var d = e._CEntityDef;
        var p = e.Position;
        var q = e.Orientation;
        sb.Append(FormattableString.Invariant($"{entry.Name},{d.archetypeName},{d.archetypeName.Hash},{p.X},{p.Y},{p.Z},{q.X},{q.Y},{q.Z},{q.W},{d.scaleXY},{d.scaleZ},{d.lodLevel},{d.flags},{interior},{set}\n"));
        n++;
    }

    try
    {
        var ymap = gfc.RpfMan.GetFile<YmapFile>(entry);
        if (ymap?.AllEntities == null) return;
        ymap.InitYmapEntityArchetypes(gfc);

        foreach (var e in ymap.AllEntities)
        {
            Add(e, "", "");
            if (!e.IsMlo) continue;

            var mlo = e._CEntityDef.archetypeName.ToString();
            foreach (var c in e.MloInstance?.Entities ?? Array.Empty<YmapEntityDef>())
                Add(c, mlo, "");
            foreach (var s in e.MloInstance?.EntitySets ?? Array.Empty<MloInstanceEntitySet>())
                foreach (var c in s.Entities)
                    Add(c, mlo, s.EntitySet.Name);
        }

        lock (csv) csv.Write(sb);
        Interlocked.Add(ref rows, n);
    }
    catch (Exception ex)
    {
        Interlocked.Increment(ref bad);
        Console.Error.WriteLine($"{entry.Path}: {ex.Message}");
    }
});

Console.WriteLine($"{rows} placements, {ymaps.Count} ymaps, {bad} failed, dlc {gfc.SelectedDlc}");
return bad == 0 ? 0 : 2;
