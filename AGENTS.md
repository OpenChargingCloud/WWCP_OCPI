# Working on WWCP_OCPI

WWCP_OCPI implements OCPI 2.1.1, 2.2.1 and 2.3.0, and a preview of 3.0, in C# on
.NET 11: for CPOs, EMSPs and hubs, over HTTP, WebSocket and SSH. An EMSP, a CSMS
and a roaming hub build on it as a submodule. Use English for code, comments,
documentation and commit messages, and German with the maintainer.

## Find the right file

Each version is a set of projects of its own. `<v>` is `v2.1.1`, `v2.2.1`,
`v2.3.0` or `v3.0`.

| Area | Where |
| --- | --- |
| What all versions share: requests, responses, tokens, HTTP | `WWCP_OCPI_Common/` |
| OCPI over a WebSocket or SSH: frames, gates, permissions of the actions | `WWCP_OCPI_Common/Transport/` |
| A version: its data structures | `WWCP_OCPI<v>/DataStructures/` |
| Its state: parties, partners, locations, tokens, files | `WWCP_OCPI<v>/Common/CommonAPI*.cs` |
| Its servers and clients | `WWCP_OCPI<v>/`, one folder per role: `CPO`, `EMSP`, and `HUB` where the version has it |
| Its messages over a WebSocket or SSH, in 2.2.1 and 2.3.0 | `WWCP_OCPI<v>/Transport/` |
| Its mapping to WWCP | `WWCP_OCPI<v>_Adapter/` |
| Its web interface | `WWCP_OCPI<v>_WebAPI/`, `WWCP_OCPI_Common_WebAPI/` |
| OCPI as a protocol of a node's message server | `WWCP_OCPI_Node/` |
| Tests of a version, and those across versions | `WWCP_OCPI<v>_Tests/`, `WWCP_OCPI_Tests/` |

Where this implementation departs from the specification is written down in the
README of each version. Read it before you "correct" something.

## Rules to keep

- **The versions are copies of each other, not layers.** A defect in one is
  often in the others. Look for it in all of them, and say in the commit which
  ones have it and which you fixed.
- **Only `WWCP_OCPI_Node` knows WWCP_Node.** The other projects stay free of the
  node, and WWCP_Node stays free of OCPI.
- **A new action over a WebSocket or SSH needs an entry in
  `OCPIActionPermissions`**, as "resource:operation". `RequestGate` and
  `SendGate` ask for it, on the way in as on the way out.
- **Who sent a message over a line is the party of its login**, not what the
  message says.
- **What a removed or changed partner was reached with is not used again**: no
  cached client with its old token or URL.
- **A log or event stream is for who is signed in.** It tells what goes through
  the API. Say `RequireAuthentication` where it is mapped.
- **Do not change an object that is already stored.** Build the changed one and
  put it in the place of the old one, so that a refused change leaves nothing
  behind.
- Public members are the API of repositories you cannot see from here. Removing
  or renaming one breaks their build.
- No token, TOTP secret or private key in a commit, a log or a test's output.

## Build and test

There is no solution file and no CI here: the superprojects build and test this
repository. You need the .NET 11 SDK and Node.js, and beside this repository, at
the least, `Hermod`, `Styx`, `Norn`, `WWCP_Core`, `WWCP_POI`, `WWCP_Node`,
`Urdr`, `TOTP.NET`, `COSE.NET`, `MetrologicalCBOR.NET` and `DCC.NET`. The
projects refer to them by relative path. The easiest place to work is a
superproject that has them all in its `libs/`.

The `_WebAPI` projects run `tsc` from the `PATH`, and embed CSS that git
ignores. Install the tools once, and compile the CSS before the first build and
whenever the SCSS changed:

```sh
npm install --global typescript@6 sass@1
for script in *_WebAPI/compileSASS.sh; do bash "$script"; done    # needs jq
```

```sh
dotnet test WWCP_OCPIv2.3.0_Tests/WWCP_OCPIv2.3.0_Tests.csproj --configuration Release
```

- Run the suite of every version you touched. After a change in
  `WWCP_OCPI_Common`, run all five: `WWCP_OCPI_Tests` and 2.1.1, 2.2.1, 2.3.0
  and 3.0.
- `tsc` runs in every build. Some of the `*.js.map` it writes are in git: do not
  commit them when no `*.ts` changed.
- On Windows, git checks `compileSASS.sh` out with CRLF, as nothing here says
  otherwise. Where bash refuses it, convert a copy to LF.
- Take ports from the operating system (`IPPort.Zero`). Suites run side by side.
- A suite that was not run was not green: say which ones you ran.

## Style

Follow the file you are in: block-scoped namespaces, `#region` per member,
framework type names (`String`, `Boolean`, `UInt32`), aligned declarations,
parameters in PascalCase, nullable reference types and XML documentation on
public members. New files start with the header of the existing ones. A comment
says why, not what.

## Prepare the change

- Add a test that fails without the change.
- Update the README of the version, and the one here for what all share.
- Commit and push only when the maintainer asks for it. Sign commits, stage
  files by path, never `git add -A`: several sessions may work in this checkout.
- The subject says what is true now, with the version in front where it is about
  one: `OCPI 2.3.0: ...`. The body says why, and names the suites and counts.
- Push to all three remotes and check each one: `origin` (GitHub), `git1` and
  `git2`.
