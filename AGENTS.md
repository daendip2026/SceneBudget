# Repository Instructions

## Audience and scope

- This file is the shared baseline for every contributor and coding agent working in this repository. Do not put contributor-specific preferences or local-only workflows here.
- Keep instructions factual and current. Do not document commands, directories, or workflows that do not yet exist in the repository.

## Repository boundaries

- Repository documentation, build steps, and verification evidence must depend only on tracked files and explicitly documented external inputs.
- Do not commit machine-specific state. When environment characteristics matter, document a sanitized and reproducible description instead.
- Preserve unrelated work already present in the worktree. Keep changes focused on the requested scope.

## Engineering quality

- Treat the project as maintained production work, not as a disposable portfolio demo. Apply a quality bar appropriate to a well-maintained open-source or internal project.
- Prefer simple, explicit designs with clear ownership and maintenance paths. Avoid speculative infrastructure and abstractions without a current consumer.
- Before adding a file, template, dependency, or process, identify its current purpose, consumer, and verification path.
- Prevent placeholders, duplicate documents, and disposable artifacts instead of creating cleanup or deletion-history documents later.
- Existing documents and templates are inputs to evaluate, not requirements to preserve unchanged. Replace them only when the result has a clear current use and improves correctness, clarity, or maintainability.

## Code style

- C# whitespace formatting follows `.editorconfig`. Once a contributor installs the pre-commit hook defined in `.pre-commit-config.yaml`, the hook checks the formatting before each commit by running `tools/check_csharp_format.py`.
- Follow the naming rules in `.editorconfig`. The hook does not check them.
- C# comments
  - Follow the comment style of Microsoft's [.NET C# coding conventions](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/coding-style/coding-conventions): put each comment on a separate line, not at the end of a line of code; begin it with an uppercase letter; end it with a period; put one space after `//`; and avoid `/* */`. Unlike those conventions, do not add XML comments to all public members by default. Add one only where a caller needs to know the member's contract: what the member returns or changes, and what the caller must do.
  - A caller is code that calls the member.
  - A person who sets a component's fields in the Inspector reads the field's tooltip, not its comments. Put what that person must enter, and the value's meaning or unit when the name does not show it, in a `[Tooltip]` on the field. Keep it to one or two sentences, and do not repeat it in a comment.
  - Use `///` with `<summary>` for the contract. A caller who reads only the declaration and the comment must be able to learn what the member returns or changes and what they must do.
    - Leave out what the name and the declared type already show.
    - Do not mention names that only the body defines, private fields that the Inspector does not show, other state that the caller cannot see, or how the member produces its result.
    - You may refer to public types and members, Inspector fields (including private fields marked `[SerializeField]`), and contracts that other types state in their own comments.
    - State a known limitation when the caller must work around it.
  - Use other block tags only in the cases below. Inline tags such as `<paramref>` may appear inside any tag.
    - `<param>`: when a parameter's name and declared type do not show its meaning, unit, or allowed range, and explaining them in the summary would make it long or ambiguous. Describe only those parameters. If the `GenerateDocumentationFile` property is enabled, the compiler reports CS1573 for each parameter without a `<param>` tag; this project does not enable it.
    - `<returns>`: when neither the declaration nor the summary shows what the member returns, or when the meaning of a special value such as `null` needs to be stated.
    - `<exception>`: when code in this repository catches the exception type that the tag documents.
    - `<remarks>`: when a caller needs information that is too long for the summary. Do not describe in it how the member produces its result.
  - Use `//` for what a maintainer needs and the code does not show: the reason for a line, what breaks if it changes, a known limitation, or a fact such as a unit or a formula. When a `//` comment gives a reason, state what the code does or must keep doing first and the reason after it, such as after "because".
  - Do not write:
    - the current state of data kept elsewhere, such as scene contents, asset settings, or data files. If the code depends on that state, add code that verifies it.
    - section numbers of requirements documents. Write the reason itself.
    - step numbers of plans that are not in this repository.
    - an undecided design as the reason for the code. State what the code does now.
    - how a fact was found, such as "the docs do not say", unless the finding itself is the reason for the code below the comment.
    - names of other projects that this code does not reference. Use a generic name such as "the tracking program".
  - Write in English. Use verbs that state the result, such as "returns null", "throws", or "logs", instead of verbs such as "handles". Do not use metaphors or idioms.
  - No tool checks these comment rules. Check them when you write or change a comment.

## Evidence and verification

- Base architecture, compatibility, performance, and workflow claims on evidence appropriate to their risk. Prefer current primary sources such as official documentation, specifications, and original research.
- Distinguish sourced facts, inferences, and recommendations. Record material assumptions and comparison conditions.
- Do not generalize from a single measurement or example beyond the conditions it actually supports.
- Make performance claims reproducible by recording the relevant environment, configuration, workload, metric, and comparison method.
- Run validation proportionate to the change. Report what was changed, what was verified, and what remains unverified.

## Collaboration and review

- Surface conflicting or ambiguous repository requirements before changing the affected area. Continue safe work that is independent of the conflict.
- Explain material tradeoffs when proposing a direction or disagreeing with a request.
- Keep pull requests and commits reviewable: use focused changes, describe the reason and verification evidence, and avoid mixing unrelated cleanup.
