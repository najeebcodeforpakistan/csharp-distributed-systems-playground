# C# Distributed Systems Playground

Simulate at-least-once delivery, conflicting duplicates and version gaps in a C# projection.

**[Read the walkthrough](walkthrough.md)** · [Najeeb Ullah](https://devhub.loadlinkerhub.com/author/najeeb-ullah) · MIT

## Run locally

From the repository root, use the .NET 10 SDK. The first restore uses NuGet. No credentials are required.

```sh
dotnet test tests/Tests.csproj -c Release
dotnet run --project src -c Release
```

## How it works

```mermaid
flowchart TD
    Delivery --> Seen{Seen account and version}
    Seen -->|Yes| Compare[Duplicate or conflict]
    Seen -->|No| Ready{Next version}
    Ready -->|No| Gap[Request redelivery]
    Ready -->|Yes| Commit[Record version and update balance]
```

Start with [the implementation](src/Program.cs) and [the regression tests](tests/). This teaching project uses synthetic data. The walkthrough covers what to change before using the pattern in a deployed system.

## Contribute

Include a failing test or minimal reproduction, the SDK version and the expected result. Keep sample inputs synthetic.
