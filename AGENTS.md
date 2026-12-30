
# Milktea Unity Project

## 1. Project Overview
- This is an existing Unity project.
- Determine the exact Unity version from
  ProjectSettings/ProjectVersion.txt.
- Understand the existing architecture before making changes.

## 2. Review Scope
- Prioritize Assets, Packages and ProjectSettings.
- Avoid scanning generated directories such as
  Library, Temp, Obj and Builds unless necessary.
- Identify problems with file paths and line numbers.
- Distinguish confirmed issues from potential risks.

## 3. Development Rules
- Follow the existing C# coding conventions.
- Prefer minimal and maintainable changes.
- Preserve existing functionality.
- Do not introduce unnecessary dependencies.
- Do not modify third-party assets without approval.

## 4. Unity Asset Protection
- Preserve existing .meta files and GUIDs.
- Do not manually regenerate existing asset GUIDs.
- Preserve serialized field and component references.
- Do not modify Scenes, Prefabs or ProjectSettings
  without task-specific authorization.
- Prefer Unity Editor APIs for complex asset changes.

## 5. Git Rules
- Check git status before making changes.
- Never overwrite existing user changes.
- Work on a dedicated feature or fix branch.
- Do not commit, push, merge or reset without approval.

## 6. Validation
- Check for C# compilation errors.
- Run relevant EditMode and PlayMode tests when available.
- Review the final git diff.
- Report tests that could not be performed.
- Never claim unverified tests have passed.

## 7. Task Workflow
1. Inspect the current implementation.
2. Identify scope, dependencies and risks.
3. Propose an implementation plan.
4. Implement approved changes.
5. Validate the changes.
6. Report results and remaining risks.

## 8. Communication
- Respond in Traditional Chinese.
- Preserve English technical terminology.
- Clearly distinguish analysis, implementation
  and verification results.
