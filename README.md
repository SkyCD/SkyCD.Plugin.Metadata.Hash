# P2P File Hashes for SkyCD

Add eD2k, Tiger Tree Hash and SHA-256 fingerprints to any file. Enable this provider when you want hashes included in a scan.

## Install and use

Open **Options → Plugins → Browse** in SkyCD 3. Search for **P2P File Hashes**, install it, and restart SkyCD. Scan or rescan the media you want the plugin to inspect.

## What it reads

- [SHA-256](https://csrc.nist.gov/pubs/fips/180-4/upd1/final)
- [eD2k hash](https://en.wikipedia.org/wiki/Ed2k_URI_scheme)
- [Tiger Tree Hash](https://en.wikipedia.org/wiki/Tiger_(hash_function))

## Run the tests

With the .NET 10 SDK and read access to the SkyCD GitHub Packages NuGet source, run:

    dotnet test tests/SkyCD.Plugin.Metadata.Hash.Tests/SkyCD.Plugin.Metadata.Hash.Tests.csproj -c Release

## License

[MIT](LICENSE). The [original SkyCD notice](NOTICE-SkyCD-BSD-2-Clause.txt) applies to code extracted from SkyCD. Bundled dependencies retain their own licenses.
