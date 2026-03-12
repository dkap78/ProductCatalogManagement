# Contributing

Thank you for contributing to this repository. This document outlines the standards and practices contributors must follow.

## Code style
- This repo uses an `.editorconfig` to enforce formatting and style rules. Ensure your editor/IDE honors it (Visual Studio 2022 respects `.editorconfig` by default).
- Follow C# conventions: PascalCase for public types/methods/properties, camelCase for private fields with leading underscore (`_field`).
- Prefer `var` for built-in types where the type is apparent. Avoid obscure expression-bodied members unless they improve readability.
- Use dependency injection and register services with the appropriate lifetime: `Singleton` for stateless application-wide services, `Scoped` for per-request services, `Transient` for lightweight stateless services.

## Branches & Pull Requests
- Fork the repository and create feature branches named `feature/<short-description>` or `bugfix/<short-description>`.
- Keep PRs small and focused. Include a description, related issue, and testing steps.
- All PRs require at least one approving review and passing CI checks before merge.

## Commit messages
- Use present-tense, imperative messages: `Add caching for product queries`.
- Reference issue numbers where applicable.

## Testing
- Add unit tests for business logic and integration tests for data access and APIs.
- Aim for meaningful coverage; do not add tests that only increase coverage without asserting behavior.

## Continuous Integration
- The repository should run static analysis (dotnet format / analyzers), unit tests, and build on each PR.
- Fail builds for warnings treated as errors in the CI pipeline.

## Security & Secrets
- Never commit secrets (JWT keys, database connection strings). Use environment variables or a secret store (Azure Key Vault, GitHub Secrets).
- Validate authentication and authorization configuration; do not disable HTTPS or validation in production.

## Releases
- Tag release versions using semantic versioning (vMAJOR.MINOR.PATCH).
- Include release notes summarizing user-facing changes.

## Formatting and tooling
- Run `dotnet format` before submitting a PR.
- Fix analyzer warnings; the team treats warnings as actionable items.

## Contact
- For questions about architecture or design choices, open an issue or contact the repository maintainers.