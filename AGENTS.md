# Autonomous PR Workflow Rules

## Branching & Git
- Always run `git checkout main && git pull origin main` before starting work.
- Create a new branch named `feat/issue-<number>-<short-slug>` (or `fix/issue-<number>-<short-slug>`).
- Never commit directly to `main`.

## Coding & Verification
- Follow existing architecture, coding standards, and conventions in this repository.
- Run the full build and test suite (`npm run build` / `dotnet test`) and fix any errors before pushing.

## Pull Request
- Push the branch to `origin` and open a Pull Request targeting `main`.
- Include `Closes #<number>` in the Pull Request description.