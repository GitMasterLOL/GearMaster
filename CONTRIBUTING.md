# Contributing to GearMaster Gear Generator (GMGG)

Thanks for helping. The most useful contributions right now are **test reports**: several gear types still need to be regenerated in Onshape for the first time (see *Testing status* in the README).

## Reporting a bug

Search the [existing issues](../../issues) first. When opening a new one, use the **Bug report** template and include:

- the gear type and every parameter value you used, or a screenshot of the feature dialog
- the exact error or warning text shown in the feature dialog (or in the FeatureScript notices panel)
- a link to a public Onshape document that shows the problem, if you can share one

## Suggesting a feature

Open an issue with the **Feature request** template. Say what you want to model, and why the current options don't cover it. For larger changes, please agree on the approach in the issue before writing code.

## Developing

1. Make a copy of the [public GMGG document](https://cad.onshape.com/documents/1154a106e8a4327509bb5077/w/2bc1a8559a9c343cbfafe5a7/e/de5ce1d97fdc296bd0a099ef) in Onshape, or create a Feature Studio and paste in `src/GMGG.fs`.
2. Edit the FeatureScript and click **Commit**. Part Studios in the same document pick up the change straight away.
3. Before opening a pull request, regenerate every gear type your change can affect. Check both **Fast compute** on and off, at least one Metric and one English case, and at least one helical case if the change touches shared geometry code.
4. Copy the final source back into `src/GMGG.fs`.

### Code conventions

- Geometry helpers work in plain numbers (millimetres and radians). Convert to units only at the Onshape API boundary.
- Every operation inside one gear uses a sub-id of that gear's namespace (for example `id + "gear" + ...`) so that `solidsOf()` finds its bodies.
- When a tool body is created inside the same namespace as its target, exclude it from the targets (see `boreHole`).
- Report recoverable problems through the returned notes, which are shown as one feature warning or info message. Throw `regenError` only when no sensible geometry can be built.
- Keep the file ASCII-only and match the existing formatting.

## Pull requests

- Reference the issue the PR addresses (for example `Closes #12`).
- Describe what you tested in Onshape, including gear types, parameters and results.
- Add a line to `CHANGELOG.md` under *Unreleased*.
- AI-assisted code is welcome, but you are responsible for having reviewed and tested it.

## Releases

Onshape users stay pinned to the document version they added, so every release is a new **Onshape document version** that matches a tagged release here. Released behaviour should not change silently. If a fix changes the geometry of existing gears, say so in the changelog.

## License

By contributing, you agree that your contributions are licensed under the project's [BSD 3-Clause License](LICENSE).
