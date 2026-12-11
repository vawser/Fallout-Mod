# CoverageReport

Writes `.Claude/Plans/Coverage - Mission Trees.md`: every country tag with its capital, region,
tech group, government, start size, suggested pack and class, and whether it has its own mission tree.
See `.Claude/Plans/Brainstorm - Mission Trees.md` §3.1–3.4 for the pack and class rules.

```
dotnet run --project .Claude/Tools/CoverageReport -- [modRoot] [outFile]
```

Both arguments are optional; the defaults are the mod root (three folders up from the working
directory's `.Claude/Tools/CoverageReport`, or the current directory if it has `common/`) and the
report path above.

How a tag counts as "has a tree": a mission series outside `Missions - Generic.txt` whose
`potential` contains `tag = XXX` (not inside a `NOT`), or a series keyed to a role modifier listed in
`RoleOwners` in `Program.cs` (the Mojave War outcome and Tree 3 roles belong to NCR / CAE).

Pack assignment: the explicit tag lists in `PackOverrides`, otherwise the capital's region
(`RegionPacks`). Class: explicit Class 1 list, otherwise by provinces owned at the 2290.1.1 start
(15+ Class 1, 7–14 Class 2, 1–6 Class 3; 0 means not on the map at start: formable or releasable).
Edit those tables in `Program.cs` as the roadmap's pack lists are confirmed.
