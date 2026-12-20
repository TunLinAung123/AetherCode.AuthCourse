# AetherCode AuthCourse

## Continuing the course

- Read [PROGRESS.md](PROGRESS.md), the relevant rows of the [course index](docs/00-Tableof_Contents.md), and the previous lesson. Open earlier sections only when needed to check a dependency. If progress is stale, reconcile it with the published files before picking a chapter.
- For “next” or “update repo and next”, publish one complete next chapter in the index order. For “update repo” alone, finish the pending update without advancing another chapter.
- GitHub is the reading copy. Put every explanation, example, code change, command, expected result, troubleshooting note and exercise in the lesson itself. Never rely on chat history for steps. In chat return only the push status and GitHub link, plus any unresolved blocker or verification gap. Explain in chat only when requested.

## Writing a lesson

- Write conversational Burmese with familiar English technical terms. Follow the previous chapter’s headings, file naming and navigation. Start with the goal and prerequisites. Show where each change goes and why. Finish with checks, a short recap and the next topic.
- Keep examples in Markdown. Preserve the .NET 10 controller API, PostgreSQL, Npgsql and Dapper conventions already taught. Follow the existing names, DI lifetimes and transaction boundaries. For endpoint lessons walk from the controller through service and repository and back to the response. Avoid introducing later chapters’ features early.
- Include complete changed methods, required imports, registrations and SQL where relevant. Give reproducible success and failure cases. Keep secrets and real credentials out of examples.

## Publishing

1. Check the latest main branch and preserve unrelated work. Add the lesson under docs/ and link its row in the index with the existing Burmese availability label. Preserve the Git and Docker labs.
2. Update PROGRESS.md in the same change with the last published chapter, next topic, dependencies and outstanding checks. Keep it short.
3. Check relative links, filenames, numbering and consistency of snippets. Run applicable tests when possible. Distinguish expected results from tests actually run in the lesson.
4. For requested publication, commit the related files together, push without force and verify the published files on GitHub.
