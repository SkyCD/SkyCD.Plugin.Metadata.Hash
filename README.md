[![License](https://img.shields.io/github/license/SkyCD/SkyCD.Plugin.Metadata.Hash?style=flat-square)](LICENSE)
[![Latest release](https://img.shields.io/github/v/release/SkyCD/SkyCD.Plugin.Metadata.Hash?style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.Metadata.Hash/releases)
[![Build status](https://img.shields.io/github/actions/workflow/status/SkyCD/SkyCD.Plugin.Metadata.Hash/nuget.yml?branch=main&style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.Metadata.Hash/actions/workflows/nuget.yml?branch=main)
[![Downloads](https://img.shields.io/github/downloads/SkyCD/SkyCD.Plugin.Metadata.Hash/total?style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.Metadata.Hash/releases)
[![SkyCD v3.0+](https://img.shields.io/badge/SkyCD-v3.0%2B-blue?style=flat-square)](https://github.com/SkyCD/SkyCD/releases)

# P2P File Hashes

A hash is a short fingerprint of a file's contents. Identical files produce the same hash and a single changed byte produces a different one, so hashes let you confirm that a file has not been altered and find duplicate files that carry different names. This plugin adds three fingerprints to each file in your catalog: the [eD2k](https://en.wikipedia.org/wiki/Ed2k_URI_scheme) and [Tiger Tree Hash](https://en.wikipedia.org/wiki/Tiger_(hash_function)) identifiers used by peer-to-peer file-sharing clients, and a [SHA-256](https://csrc.nist.gov/pubs/fips/180-4/upd1/final) digest, a widely used general-purpose checksum. It works with every file type.

## What this plugin supports

Select one or more files and choose **Tools → Fill missing data…**. SkyCD reads each file once and stores three properties on the entry:

- `ed2k`: the eD2k file hash as 32 lowercase hexadecimal characters. Files up to 9,728,000 bytes are hashed in a single pass; larger files are split into chunks of that size, each chunk is hashed, and the chunk digests are hashed again, as the eD2k scheme requires.
- `tth`: the Tiger Tree Hash root as 39 base32 characters, in the form P2P clients display it.
- `sha256`: the SHA-256 digest of the whole file as 64 lowercase hexadecimal characters.

The values appear on the file's Properties page (Alt+Enter). Hashing streams the file in bounded buffers, so memory use does not grow with file size and there is no file size limit.

### Not supported

- Hashes are never computed during a scan. The plugin is opt-in and runs only through the fill-missing-data flow.
- A file is skipped when it is not on disk at the recorded path, or when its size or timestamp no longer matches the catalog entry.
- If a file ends before its recorded length, hashing fails and no digest is stored for that file.
- Only these three values are produced. There are no other algorithms, such as MD5 or BLAKE2.

## Installation

### From the SkyCD marketplace (recommended)

1. Open SkyCD and go to **Options → Plugins**.
2. Search for "P2P File Hashes" in the marketplace and choose **Install**.
3. SkyCD activates the plugin; restart is not required.

### Manual installation

1. Download the latest `SkyCD.Plugin.Metadata.Hash.<version>.nupkg` from the [releases page](https://github.com/SkyCD/SkyCD.Plugin.Metadata.Hash/releases).
2. Rename the extension to `.zip`, extract it, and copy the files under `lib/net10.0` into a new folder under your SkyCD plugin folder (set under **Options → Plugins → Plugin folder**). The package carries the plugin assembly and its BouncyCastle.Cryptography dependency.
3. In **Options → Plugins**, rescan the plugin folder if SkyCD does not pick the plugin up.

## Contributing

- Report bugs and request features through [GitHub Issues](https://github.com/SkyCD/SkyCD.Plugin.Metadata.Hash/issues).
- To fix a bug or add a feature, fork the repository and open a pull request against `main`.
- Development setup: the current .NET SDK; check out [SkyCD](https://github.com/SkyCD/SkyCD) at `main` under `.host/SkyCD` (or point the MSBuild property `SkyCDHostRoot` at that checkout); restore requires access to the SkyCD GitHub Packages feed.
- The repository has no solution file. Build and test each project:
  - `dotnet build src/SkyCD.Plugin.Metadata.Hash/SkyCD.Plugin.Metadata.Hash.csproj -c Release`
  - `dotnet test tests/SkyCD.Plugin.Metadata.Hash.Tests/SkyCD.Plugin.Metadata.Hash.Tests.csproj -c Release`
- The tests hash synthetic in-memory byte patterns and never write temporary files. They compare results against published MD4 and SHA-256 vectors and an independent whole-buffer reference implementation of the eD2k and Tiger Tree Hash schemes.

## License

[MIT](LICENSE). Bundled dependencies retain their own licenses.