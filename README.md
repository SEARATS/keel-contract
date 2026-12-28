# keel-contract

What [Keel](https://github.com/SEARATS/sp-rats-keel), the Sea Power mod loader, and its parts build against: public interfaces, no code.

| | |
|---|---|
| **Version** | 1.0.0 |
| **DLL** | `SeaPowerKeel.Contract.dll`, comes with Keel |
| **For** | parts of Keel: DLLs in Keel's own folder that add something to the loader |
| **Not for** | mods: they use Keel itself, see [for mod authors](https://github.com/SEARATS/sp-rats-keel/blob/main/docs/for-mod-authors.md) |
| **How to write a part** | [keel-parts.md](https://github.com/SEARATS/sp-rats-keel/blob/main/docs/keel-parts.md) |

## What is in it

- `IKeelPart`: what a part implements. It never changes.
- `IKeelHost` and the interfaces it leads to: what Keel lends a part. Only Keel implements them.
- `build/KeelPart.targets`: imported by a part's project; references the contract and writes the part's manifest.

## Rules

- It only grows: nothing in a released version is changed or taken away.
- The assembly version stays 1.0.0.0, so a part built against an older contract runs with a newer one. The release version is in
  `build/KeelContract.props`.
- New members mean a new minor version, a line in the CHANGELOG and a tag (`v1.1.0`). Dependabot brings the tag into Keel and every part.
- No reference to the game, Unity or BepInEx.

Source on GitHub under the [R.A.T.S. Source License](LICENSE).
