# Copilot prompts

**Purpose:** the starter prompts for handing a ticket to GitHub Copilot. The repository instructions (`.github/copilot-instructions.md`) already hold the standing rules, so the prompts stay short and only add the delivery steps. Use one prompt per ticket.

## A. Implement one issue (Copilot coding agent)

Assign the issue to Copilot on GitHub and paste this into the optional prompt box. The same text works as the task in editor agent mode.

```
Implement this issue (and only this issue).

Before you write any code
1. Read .github/copilot-instructions.md and every document this issue references. Follow them.
2. Check the issue's "Dependencies". Each ticket listed must already be merged into the `development` branch. If any is missing, stop, comment on the issue naming the missing tickets, and write no code.

How to work
3. Branch from `development` as ticket/<ticket-id>-<short-title>. Open the pull request against `development`, never `main`.
4. Stay inside the ticket's scope and honour its exclusions. Do not start another ticket, even if you finish early or the next one looks easy.
5. Write the tests the ticket requires. Run the build, tests, analyzers and format check, and the reconciler where the ticket touches data. Report only what actually ran and what it returned.
6. If a rule is missing or unclear, or the ticket conflicts with the documents, stop and comment on the issue instead of guessing.

How to deliver
7. Deliver the whole ticket as ONE commit using Conventional Commits:
   <type>(<scope>): <imperative summary, 72 characters or fewer>
   (blank line)
   <body: what changed and why, and what you did not do>
   (blank line)
   Refs #<issue number>
   Types: feat, fix, test, docs, refactor, perf, build, ci, chore, revert.
   Scope is the area, for example domain, sqlite, ui, printing, backup, security, spikes, docs, repo.
8. Use the same subject as the pull request title. Fill in the pull request template honestly, including failures and known gaps, and link the issue with "Closes #<issue number>".
9. Stop after opening the pull request. Do not merge, approve, or start the next ticket.
```

## B. Take the next ready ticket (editor agent mode)

Use this in Copilot agent mode or Copilot Chat in your editor when you want Copilot to choose the ticket itself.

```
Take the next ready ticket and implement it.

1. One at a time: if a pull request from you is still open against `development`, stop and tell me which one is waiting for review.
2. Read docs/planning/BACKLOG.md and list the open GitHub issues labelled `ticket`. Pick the lowest-numbered open ticket whose dependencies are all merged into `development`. Only pick tickets that are marked "detailed" in the backlog and have a GitHub issue. If nothing is ready, stop and list the missing dependencies.
3. For that ticket, follow prompt A in docs/COPILOT_PROMPTS.md, steps 1 to 9, exactly. Push the branch and open the pull request against `development`; if you cannot open it yourself, give me the exact commands.
```

## Why this is not fully automatic

The coding agent works on one assigned issue per session. It does not move to the next ticket by itself, and it should not: the next ticket usually depends on the previous one being reviewed and merged by you, and every pull request needs your review. The practical rhythm is assign, review, squash-merge, assign the next. Prompt B gives the closest thing to automatic selection in your editor.

## One commit per ticket

Copilot aims for one commit. The coding agent can make several while it works, so the guarantee comes from your merge setting: squash merge with the default message set to the pull request title. History on `development` then has one Conventional Commit per ticket whatever Copilot did on the branch.

## Optional later improvements

- A small CI check that fails a pull request whose title is not a Conventional Commit (add it to a CI ticket after T-002).
- A workflow that assigns the next ready issue to Copilot after a merge. It would need a personal access token and extra review of its security; do not add it before the first sprint works by hand.
