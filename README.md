# CICD-Pipeline-example

[![CI](https://github.com/WakenUK/CICD-Pipeline-example/actions/workflows/ci.yml/badge.svg)](https://github.com/WakenUK/CICD-Pipeline-example/actions/workflows/ci.yml)

A small .NET calculator used to learn CI/CD with GitHub Actions. Every pull request
into `main` is built and tested automatically, and it can't be merged unless all the
tests pass.

## Project layout

```
CalcDemo.slnx                       Solution file
src/Calc/
  Calculator.cs                     Add, Subtract, Multiply, Divide, Power
  CommandRunner.cs                  Turns text like "add 2 3" into "5"
tests/Calc.Tests/
  CalculatorTests.cs                Unit tests (8)
  CommandRunnerIntegrationTests.cs  Integration tests (6)
.github/workflows/ci.yml            The CI pipeline
```

## Running locally

Requires the .NET 9 SDK (or Visual Studio 2022 17.12+).

```bash
dotnet build
dotnet test
```

In Visual Studio, open `CalcDemo.slnx` and use **Test → Test Explorer → Run All Tests**.

## Tests

- **Unit tests** check a single `Calculator` method on its own, e.g. `Add(2, 3)` is `5`.
- **Integration tests** send a command through `CommandRunner` and check the text that
  comes out, so parsing, calculation and formatting are tested together.

## CI/CD pipeline

[`.github/workflows/ci.yml`](.github/workflows/ci.yml) runs on every pull request into
`main` and on every push to `main`. On a fresh Ubuntu machine it:

1. Checks out the code
2. Installs the .NET 9 SDK
3. Restores NuGet packages (`dotnet restore`)
4. Builds in Release mode (`dotnet build`)
5. Runs all tests (`dotnet test`)

If any step fails, the `build-and-test` check fails.

## Branch protection

A ruleset called **Protect main** (Settings → Rules → Rulesets) enforces that:

- changes reach `main` only through a pull request
- the `build-and-test` check must pass, on a branch up to date with `main`, before merging
- `main` can't be force-pushed or deleted

## Workflow

1. Create a branch from `main`
2. Make changes and run `dotnet test` locally
3. Push the branch and open a pull request
4. Wait for `build-and-test` to go green, then merge
